using System.Collections;
using UnityEngine;

public class Hitbox : MonoBehaviour
{
    public bool isPlayer, arms, legs;
    public spideyCombat spidey;
    public GoonScript thisGoon;
    public bool dead;

    [Header("Hit Effect")]
    public GameObject hitEffectPrefab;
    public float effectLifetime = 1f;

    [Header("Hit Sounds")]
    public AudioClip[] hitSounds;
    private AudioSource audioSource;

    [Header("Cooldown Settings")]
    private bool canDealDamage = true;
    public float playerCooldown = 0.5f;
    public float enemyCooldown = 1f;


    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!canDealDamage) return;

        if (isPlayer)
        {
            if (arms && other.CompareTag("enemy") && spidey.punching)
            {
                HitEnemy(other, 10);
                StartCoroutine(DamageDelay(playerCooldown));
            }
            if (legs && other.CompareTag("enemy") && spidey.kicking)
            {
                HitEnemy(other, 10);
                StartCoroutine(DamageDelay(playerCooldown));
            }
        }
        else // enemy hitbox damaging player
        {
            if (thisGoon.attacking && !dead && other.CompareTag("Player"))
            {
                spidey.DecreaseHealth(10);
                spidey.GetHit();
                SpawnHitEffect(transform.position);
                PlayRandomHitSound();
                StartCoroutine(DamageDelay(enemyCooldown));
            }
        }
    }

    void HitEnemy(Collider enemy, int damage)
    {
        GoonScript goon = enemy.GetComponent<GoonScript>();
        goon.DecreaseHealth(damage);
        goon.GetHit();

        Vector3 hitPoint = enemy.ClosestPoint(transform.position);

        SpawnHitEffect(hitPoint);
        PlayRandomHitSound();
    }

    IEnumerator DamageDelay(float duration)
    {
        canDealDamage = false;
        yield return new WaitForSeconds(duration);
        canDealDamage = true;
    }

    void SpawnHitEffect(Vector3 position)
    {
        if (hitEffectPrefab != null)
        {
            GameObject fx = Instantiate(hitEffectPrefab, position, Quaternion.identity);
            Destroy(fx, effectLifetime);
        }
    }

    void PlayRandomHitSound()
    {
        if (audioSource != null && hitSounds.Length > 0)
        {
            AudioClip clip = hitSounds[Random.Range(0, hitSounds.Length)];
            audioSource.PlayOneShot(clip);
        }
    }
}
