using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class playerScript : MonoBehaviour
{
    public float speed = 10f;
    public float jumpForce = 20f;
    public bool isGrounded;
    Rigidbody rb;
    Camera cam;
    Animator anim;
    public float currentSpeed;
    public bool dead;
    public LayerMask groundLayer;
    public bool onPlatform;
    public int groundContactCount=0;
    spideyCombat spideyCombat;
    public float swingDuration = 3f;
    public float swingSpeed = 12f;

    private bool isSwinging = false;
    public Animator web;

    [Header("Footsteps")]
    AudioSource audioSource;
    public AudioClip[] footstepClips;
    public float footstepInterval = 0.4f;

    private bool isPlayingFootsteps = false;

    [Header("Swing SFX")]
    public AudioClip swingClip;
    public float swingSFXInterval = 0.8f;
    private bool swingSFXPlaying = false;

    public AudioClip jump, land;
    private bool wasGrounded = false;
    public GameObject falling;



    void Start()
    {
        spideyCombat=GetComponent<spideyCombat>();
        rb = GetComponent<Rigidbody>();
        cam = Camera.main;
        Physics.gravity = new Vector3(0, -19.62f, 0);
        anim = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        wasGrounded = isGrounded;
        // Start footsteps if player is moving & grounded
        if (isGrounded && currentSpeed > 0.2f && !isPlayingFootsteps && !isSwinging)
        {
            StartCoroutine(PlayFootsteps());
        }

        // Stop footsteps if player stops moving or leaves ground
        if ((!isGrounded || currentSpeed <= 0.2f || isSwinging) && isPlayingFootsteps)
        {
            StopCoroutine(PlayFootsteps());
            isPlayingFootsteps = false;
        }

        anim.SetBool("isGrounded", isGrounded);
        if (!dead && !spideyCombat.attacking)
        {
            // Handle movement
            float xInput = Input.GetAxis("Horizontal");
            float zInput = Input.GetAxis("Vertical");

            Vector3 forward = cam.transform.forward;
            Vector3 right = cam.transform.right;

            forward.y = 0;
            right.y = 0;
            forward.Normalize();
            right.Normalize();

            Vector3 movement = forward * zInput + right * xInput;

            if (movement.magnitude > 1)
                movement.Normalize();

            if (isGrounded)
            {
                rb.linearVelocity = new Vector3(movement.x * speed, rb.linearVelocity.y, movement.z * speed);
            }

            currentSpeed = Mathf.Lerp(currentSpeed, movement.magnitude, 0.1f);
            anim.SetFloat("Speed", currentSpeed);

            if (movement.magnitude > 0)
            {
                Quaternion targetRotation = Quaternion.LookRotation(movement);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 10f * Time.deltaTime);
            }

            // Jump logic
            if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
            {
                Jump();
            }

        }
        // Start swing when airborne and Shift is pressed
        if (!isGrounded && Input.GetKeyDown(KeyCode.LeftShift) && !isSwinging)
        {
            StartCoroutine(SwingForward());
        }

    }


    void Jump()
    {
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        audioSource.PlayOneShot(jump);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("ground"))
        {
            groundContactCount++;

            // Check if this is a real landing
            if (!isGrounded && !wasGrounded)
            {
                audioSource.PlayOneShot(land);
            }

            isGrounded = true;
        }

        else if (other.CompareTag("poison"))
        {
            falling.SetActive(true);
            this.gameObject.SetActive(false);
        }
    }


    IEnumerator PlayFootsteps()
    {
        isPlayingFootsteps = true;

        while (isGrounded && currentSpeed > 0.2f && !isSwinging)
        {
            if (footstepClips.Length > 0)
            {
                AudioClip clip = footstepClips[Random.Range(0, footstepClips.Length)];
                audioSource.PlayOneShot(clip, 0.2f);
            }

            yield return new WaitForSeconds(footstepInterval);
        }

        isPlayingFootsteps = false;
    }


    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("ground"))
        {
            groundContactCount--;

            // Only set isGrounded to false if no ground triggers remain
            if (groundContactCount <= 0)
            {
                groundContactCount = 0; // Safety check to prevent negative counts
                isGrounded = false;
            }
        }
    }

    IEnumerator SwingForward()
    {
        isSwinging = true;
        anim.SetBool("swinging", true);

        StartCoroutine(PlaySwingSFX()); // <-- start audio

        // Disable gravity
        rb.useGravity = false;
        web.SetBool("swinging", true);

        float timer = 0f;

        while (timer < swingDuration)
        {
            // Move player forward (relative to camera direction)
            Vector3 forward = cam.transform.forward;
            forward.y = 0f;
            forward.Normalize();

            rb.linearVelocity = forward * swingSpeed;

            timer += Time.deltaTime;
            yield return null;
        }

        // End swing
        rb.useGravity = true;
        web.SetBool("swinging", false);
        rb.linearVelocity = Vector3.zero;
        anim.SetBool("swinging", false);
        isSwinging = false;
    }

    IEnumerator PlaySwingSFX()
    {
        swingSFXPlaying = true;

        for (int i = 0; i < 2; i++)
        {
            if (!isSwinging || swingClip == null) break;

            audioSource.pitch = Random.Range(0.95f, 1.05f);
            audioSource.PlayOneShot(swingClip, 0.5f);

            yield return new WaitForSeconds(swingSFXInterval);
        }

        swingSFXPlaying = false;
    }

}
