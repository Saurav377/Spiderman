using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody))]
public class WallCrawl : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float rayDistance = 1.2f;
    public LayerMask wallLayer;

    playerScript playerScript;
    spideyCombat spideyCombat;

    private Rigidbody rb;
    public bool isWallCrawling;
    private Vector3 wallNormal;
    public Transform body;
    Vector3 lastWallMoveDir;
    Quaternion originalBodyLocalRotation;

    bool restoringBody;
    Animator anim;
    [Header("Body Offset")]
    public float wallBodyOffset = 0.5f; // tweak in inspector

    Vector3 originalBodyLocalPosition;
    bool applyingWallOffset;
    [Header("Wall Jump")]
    public float wallJumpForce = 8f;
    public float wallJumpUpForce = 5f;
    [Header("Wall Contact")]
    public float wallContactRadius = 0.4f;
    CapsuleCollider capsuleCollider;
    SphereCollider sphereCollider;
    public Animator web;
    AudioSource spideyAudio;

    public float stopDistance = 0.2f;

    private Transform targetWall;
    private bool moveToWall;

    public BoxCollider[] hitboxes;
    bool suspendWallDetection;
    public bool crawlable=true;
    [Header("Corner Turn")]
    public float cornerMoveDistance = 1.2f;
    public float cornerTurnAngle = -90f;
    public BoxCollider isGroundTrigger;

    bool isCornerTurning;


    void Start()
    {
        rb = GetComponent<Rigidbody>();
        playerScript = GetComponent<playerScript>();
        spideyCombat = GetComponent<spideyCombat>();
        anim = GetComponent<Animator>();
        capsuleCollider = GetComponent<CapsuleCollider>();
        sphereCollider = GetComponent<SphereCollider>();
        spideyAudio = GetComponent<AudioSource>();
    }

    void FixedUpdate()
    {
        DetectWall();

        if (isWallCrawling)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                WallJump();
                return;
            }

            WallMovement();
            AlignBodyToWall();
            rb.useGravity = false;
            sphereCollider.enabled = true;
            capsuleCollider.enabled = false;
        }
        else
        {
            RestoreBodyRotation();
            rb.useGravity = true;
            sphereCollider.enabled = false;
            capsuleCollider.enabled = true;
        }
    }

    void WallJump()
    {
        // Exit wall crawl state first
        ExitWallCrawl();

        // Clear existing velocity
        rb.linearVelocity = Vector3.zero;

        // Jump direction: away from wall + upward
        Vector3 jumpDir =
            wallNormal * wallJumpForce +
            Vector3.up * wallJumpUpForce;

        rb.AddForce(jumpDir, ForceMode.VelocityChange);
    }




    // -------- WALL DETECTION (ONE FEET RAY) --------

    void DetectWall()
    {
        if (suspendWallDetection)
            return;

        RaycastHit hit;

        Vector3 rayOrigin = transform.position + transform.up * 0.1f;
        Vector3 rayDir = transform.forward;

        Debug.DrawRay(rayOrigin, rayDir * rayDistance, Color.red, 0.1f);

        if (Physics.Raycast(rayOrigin, rayDir, out hit, rayDistance, wallLayer))
        {
            Debug.DrawRay(rayOrigin, rayDir * hit.distance, Color.green, 0.1f);

            wallNormal = hit.normal;

            if (!isWallCrawling)
                EnterWallCrawl();
        }
        else
        {
            if (isWallCrawling)
                ExitWallCrawl();
        }
    }



    void AlignBodyToWall()
    {
        if (body == null) return;

        Quaternion standRotation = Quaternion.FromToRotation(
            body.up,
            wallNormal
        ) * body.rotation;

        if (lastWallMoveDir.sqrMagnitude > 0.001f)
        {
            Quaternion faceRotation = Quaternion.LookRotation(
                lastWallMoveDir,
                wallNormal
            );
            standRotation = faceRotation;
        }

        body.rotation = Quaternion.Slerp(
            body.rotation,
            standRotation,
            Time.fixedDeltaTime * 10f
        );

        // 👇 BODY OFFSET TOWARD WALL
        if (applyingWallOffset)
        {
            Vector3 localWallNormal =
                body.parent.InverseTransformDirection(wallNormal);

            Vector3 targetOffset = localWallNormal * wallBodyOffset;

            body.localPosition = Vector3.Lerp(
                body.localPosition,
                originalBodyLocalPosition + targetOffset,
                Time.fixedDeltaTime * 10f
            );
        }

    }


    private void Update()
    {
        if (!moveToWall || targetWall == null) return;

        Vector3 targetPos = new Vector3(
            transform.position.x,          // ⛔ keep own X
            targetWall.position.y,          // ✅ move in Y
            targetWall.position.z           // ✅ move in Z
        );

        Vector3 dir = (targetPos - transform.position).normalized;
        transform.position += dir * moveSpeed * Time.deltaTime;

        if (Vector3.Distance(transform.position, targetPos) <= stopDistance)
        {
            moveToWall = false;
            suspendWallDetection = false;  // 🔓 UNLOCK
            ExitWallCrawl();
        }
    }


    Transform FindNearestWall()
    {
        GameObject[] walls = GameObject.FindGameObjectsWithTag("wallclimb");

        Transform nearest = null;
        float minDist = Mathf.Infinity;

        foreach (GameObject wall in walls)
        {
            float dist = Vector3.Distance(transform.position, wall.transform.position);
            if (dist < minDist)
            {
                minDist = dist;
                nearest = wall.transform;
            }
        }

        return nearest;
    }


    // -------- ENTER / EXIT --------

    void EnterWallCrawl()
    {
        isGroundTrigger.enabled = false;
        foreach(BoxCollider h in hitboxes)
        {
            h.enabled = false;
        }
        spideyAudio.Stop();
        web.SetBool("swinging", false);
        isWallCrawling = true;
        rb.useGravity = false;
        rb.linearVelocity = Vector3.zero;

        originalBodyLocalRotation = body.localRotation;
        originalBodyLocalPosition = body.localPosition;

        applyingWallOffset = true;
        restoringBody = false;

        playerScript.enabled = false;
        spideyCombat.enabled = false;

        if (anim != null)
            anim.SetBool("isCrawling", true);
    }

    IEnumerator CornerRightTurn()
    {
        capsuleCollider.enabled = false;
        isCornerTurning = true;
        suspendWallDetection = true;
        crawlable = false;

        Vector3 startPos = transform.position;
        Quaternion startRot = transform.rotation;

        Vector3 targetPos = startPos + new Vector3(
            cornerMoveDistance,
            0f,
            cornerMoveDistance
        );

        Quaternion targetRot =
            Quaternion.Euler(0f, cornerTurnAngle, 0f) * startRot;

        float t = 0f;
        float duration = cornerMoveDistance / moveSpeed;

        while (t < 1f)
        {
            t += Time.deltaTime / duration;

            transform.position = Vector3.Lerp(startPos, targetPos, t);
            transform.rotation = Quaternion.Slerp(startRot, targetRot, t);

            yield return null;
        }

        transform.position = targetPos;
        transform.rotation = targetRot;

        crawlable = true;
        //suspendWallDetection = false;
        isCornerTurning = false;
        capsuleCollider.enabled = true;
    }




    void ExitWallCrawl()
    {
        isGroundTrigger.enabled = true;
        foreach (BoxCollider h in hitboxes)
        {
            h.enabled = true;
        }
        isWallCrawling = false;
        rb.useGravity = true;

        applyingWallOffset = false;
        restoringBody = true;

        playerScript.enabled = true;
        spideyCombat.enabled = true;

        if (anim != null)
            anim.SetBool("isCrawling", false);
    }



    void RestoreBodyRotation()
    {
        if (anim != null)
            anim.SetFloat("Speed", 0f);

        if (!restoringBody || body == null) return;

        body.localRotation = Quaternion.Slerp(
            body.localRotation,
            originalBodyLocalRotation,
            Time.fixedDeltaTime * 8f
        );

        body.localPosition = Vector3.Lerp(
            body.localPosition,
            originalBodyLocalPosition,
            Time.fixedDeltaTime * 8f
        );

        bool rotationDone =
            Quaternion.Angle(body.localRotation, originalBodyLocalRotation) < 0.5f;

        bool positionDone =
            Vector3.Distance(body.localPosition, originalBodyLocalPosition) < 0.005f;

        if (rotationDone && positionDone)
        {
            body.localRotation = originalBodyLocalRotation;
            body.localPosition = originalBodyLocalPosition;
            restoringBody = false;
        }
    }





    // -------- MOVEMENT ALONG WALL --------

    void WallMovement()
    {
        if (!crawlable) return;

        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 wallRight = Vector3.Cross(wallNormal, Vector3.up).normalized;
        Vector3 wallUp = -Vector3.Cross(wallNormal, wallRight).normalized;

        Vector3 moveDir = wallRight * h + wallUp * v;

        float speed01 = Mathf.Clamp01(moveDir.magnitude);

        if (moveDir.sqrMagnitude > 0.001f)
            lastWallMoveDir = moveDir.normalized;

        rb.linearVelocity = moveDir * moveSpeed;

        if (anim != null)
            anim.SetFloat("Speed", speed01);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("cornerright") && isWallCrawling && !isCornerTurning)
        {
            print("turning");
            StartCoroutine(CornerRightTurn());
            return;
        }

        if (other.CompareTag("ground") && isWallCrawling)
        {
            suspendWallDetection = true;
            targetWall = FindNearestWall();
            if (targetWall != null)
                moveToWall = true;
            print("climbing up");
            anim.SetTrigger("climb");
        }
    }



}
