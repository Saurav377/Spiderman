using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

public class GoonScript : MonoBehaviour
{
    [Header("Waypoints")]
    public Transform[] waypoints;
    public float moveSpeed = 2f;
    public float rotationSpeed = 8f;
    private int currentIndex = 0;

    [Header("Player Detection")]
    public float detectionRange = 10f;
    public float attackRange = 2f;
    public Transform player;

    Animator anim; // Assign in Inspector (optional)

    public bool dead;
    public int health = 30;

    private bool chasingPlayer = false;
    private bool canAttack = true;
    public bool attacking = false;

    public Hitbox[] hitboxes;
    AudioSource goonAudio;
    public AudioClip[] hitSounds;
    playerScript playerScript;
    public AudioClip[] hey,die;
    public bool playerDetected;
    MusicManager musicManager;

    private void Start()
    {
        canAttack = true;
        anim= GetComponent<Animator>(); 
        goonAudio = GetComponent<AudioSource>();
        playerScript=player.GetComponent<playerScript>();
        musicManager=FindAnyObjectByType<MusicManager>();
    }

    private void Update()
    {
        if (player == null || dead) return;

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        // Player detected
        if (distanceToPlayer <= detectionRange && playerScript.isGrounded)
        {
            if (!playerDetected)
            {
                goonAudio.PlayOneShot(hey[Random.Range(0, hey.Length)]);
                musicManager.PlayBeat1();
                playerDetected = true;
            }
            chasingPlayer = true;
        }

        if (chasingPlayer)
        {
            ChasePlayer(distanceToPlayer);
        }
        else
        {
            Patrol();
        }
    }

    void Patrol()
    {
        if (waypoints.Length == 0) return;

        // Animator state: walking
        if (anim) anim.SetBool("running", false);

        Transform target = waypoints[currentIndex];
        MoveTowards(target.position);

        if (Vector3.Distance(transform.position, target.position) < 0.2f)
        {
            currentIndex = (currentIndex + 1) % waypoints.Length;
        }
    }

    void ChasePlayer(float distanceToPlayer)
    {
        // Running animation
        if (anim) anim.SetBool("running", true);

        if (distanceToPlayer <= attackRange)
        {
            // Attack animation
            if (anim) anim.SetBool("attacking", true);
            if (canAttack)
            {
                StartCoroutine(StartAttacking());
            }

            // Stop moving
            return;
        }
        else
        {
            if (anim) anim.SetBool("attacking", false);
            attacking = false;
        }

        MoveTowards(player.position);
    }

    void MoveTowards(Vector3 targetPos)
    {
        // movement
        transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);

        // rotation
        Vector3 dir = (targetPos - transform.position).normalized;
        if (dir != Vector3.zero)
        {
            Quaternion lookRot = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRot, rotationSpeed * Time.deltaTime);
        }
    }

    public void DecreaseHealth(int damage)
    {
        health-=damage;
        if(health <= 0 && !dead)
        {
            goonAudio.PlayOneShot(die[Random.Range(0, die.Length)]);
            musicManager.PlayBeat2();
            anim.SetTrigger("dead");
            dead = true;
            GetComponent<CapsuleCollider>().enabled = false;
            foreach(Hitbox h in hitboxes)
            {
                h.dead = true;
            }
        }
    }

    public void GetHit()
    {
        if (health > 0)
        {
            anim.SetTrigger("hit");
            StartCoroutine(AttackCooldown());
            AudioClip clip = hitSounds[Random.Range(0, hitSounds.Length)];
            goonAudio.PlayOneShot(clip);
        }
    }

    IEnumerator AttackCooldown()
    {
        canAttack = false;
        attacking = false;
        yield return new WaitForSeconds(1.5f);
        canAttack = true;
    }

    IEnumerator StartAttacking()
    {
        yield return new WaitForSeconds(0.5f);
        attacking = true;
    }



}
