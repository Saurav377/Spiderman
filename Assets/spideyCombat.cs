using System.Collections;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class spideyCombat : MonoBehaviour
{
    Animator animator;

    public float comboResetTime = 0.4f;    // resets combo if no click
    public float comboDelayTime = 0.2f;    // delay before next combo can increase

    public int combo = 0;

    private float lastAttackTime;
    private float lastComboIncreaseTime;
    public bool attacking;
    public bool punching, kicking;
    Camera cam;
    public float attackTurnSpeed = 10f;   // adjust as needed
    playerScript playerScript;
    public int health=50;
    public int maxHealth = 50;
    public bool dead;
    bool canGetHit = true;
    AudioSource spideyAudio;
    public AudioClip[] attackSounds;
    public Slider healthBar;
    public AudioClip fullHealth;


    void Start()
    {
        health = maxHealth;
        animator = GetComponent<Animator>();
        cam = Camera.main;
        playerScript=GetComponent<playerScript>();
        spideyAudio = GetComponent<AudioSource>();
    }


    void Update()
    {
        if (Input.GetKeyDown(KeyCode.U))
        {
            DecreaseHealth(10);
        }
        if (playerScript.isGrounded)
        {
            // Left punch
            if (Input.GetMouseButtonDown(0))
            {
                if (TryIncreaseCombo())  // only animate if allowed
                {
                    RotateTowardsCamera();
                    animator.SetBool("punching", true);
                    animator.SetBool("kicking", false);
                    attacking = true;
                    punching = true;
                    kicking = false;
                }
            }

            // Right kick
            if (Input.GetMouseButtonDown(1))
            {
                if (TryIncreaseCombo())  // only animate if allowed
                {
                    RotateTowardsCamera();
                    animator.SetBool("kicking", true);
                    animator.SetBool("punching", false);
                    attacking = true;
                    kicking = true;
                    punching = false;
                }
            }
        }


        // Reset combo after inactivity
        if (Time.time - lastAttackTime > comboResetTime)
        {
            combo = 0;
            animator.SetInteger("combo", combo);
            animator.SetBool("punching", false);
            animator.SetBool("kicking", false);
            attacking = false;
            punching= false;
            kicking= false;
        }
    }

    void RotateTowardsCamera()
    {
        // get camera direction on XZ plane
        Vector3 camForward = cam.transform.forward;
        camForward.y = 0f;
        camForward.Normalize();

        if (camForward != Vector3.zero)
        {
            Quaternion targetRot = Quaternion.LookRotation(camForward);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRot,
                attackTurnSpeed * Time.deltaTime
            );
        }
    }

    // Return TRUE if combo increased
    bool TryIncreaseCombo()
    {
        // Can't increase combo if delay hasn't passed
        if (Time.time - lastComboIncreaseTime < comboDelayTime)
            return false;

        AudioClip clip = attackSounds[Random.Range(0, attackSounds.Length)];
        spideyAudio.PlayOneShot(clip);

        // Can't exceed combo 3
        if (combo < 3)
        {
            combo++;
            animator.SetInteger("combo", combo);

            lastComboIncreaseTime = Time.time;
            lastAttackTime = Time.time;

            return true;  // SUCCESS → animation allowed
        }

        return false; // FAIL → no animation
    }

    public void DecreaseHealth(int damage)
    {
        if (!attacking && health>0)
        {
            health -= damage;
            healthBar.value = 50 - health;

        }
        
        if (health <= 0)
        {
            animator.SetTrigger("dead");
            dead = true;
            playerScript.dead = true;
        }
    }
    public void IncreaseHealth(int increase)
    {
        if (health < maxHealth)
        {
            health += increase;
            if (health > maxHealth)
            {
                health = maxHealth;
                healthBar.value = 50 - health;

            }
        }
        else
        {
            spideyAudio.PlayOneShot(fullHealth);
        }
    }


    public void GetHit()
    {
        if (health > 0 && canGetHit && !attacking)
        {
            animator.SetTrigger("hit");
            StartCoroutine(HitDelay());
        }
    }

    IEnumerator HitDelay()
    {
        canGetHit = false;
        yield return new WaitForSeconds(1);
        canGetHit = true;
    }
}
