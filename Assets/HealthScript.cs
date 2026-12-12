using System.Collections;
using UnityEngine;

public class HealthScript : MonoBehaviour
{
    spideyCombat spidey;
    public int increase = 25;
    bool delay;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spidey=FindAnyObjectByType<spideyCombat>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!delay && other.CompareTag("Player"))
        {
            
            if (spidey.health < spidey.maxHealth)
            {
                spidey.IncreaseHealth(increase);
                Destroy(this.gameObject);
            }
            else
            {
                spidey.IncreaseHealth(increase);
            }
            StartCoroutine(DelayNext());
        }
    }

    IEnumerator DelayNext()
    {
        delay = true;
        yield return new WaitForSeconds(2);
        delay = false;
    }
}
