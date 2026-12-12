using System.Collections;
using UnityEngine;

public class Cutscene2 : MonoBehaviour
{
    public Animator spideyAnim;
    public GameObject web;
    public GameObject helicopter, fan1, fan2;
    public Animator logoclose;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(SpideyAnim());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator SpideyAnim()
    {
        yield return new WaitForSeconds(7);
        web.SetActive(true);
        yield return new WaitForSeconds(2);
        spideyAnim.SetTrigger("crawl");
        web.SetActive(false);
        yield return new WaitForSeconds(1.5f);
        spideyAnim.SetTrigger("look");
        yield return new WaitForSeconds(14.7f);
        fan1.SetActive(false);
        fan2.SetActive(false);
        SetBlack(helicopter);
        yield return new WaitForSeconds(9.9f);
        spideyAnim.SetTrigger("crawl");
        yield return new WaitForSeconds(0.5f);
        logoclose.SetTrigger("close");
    }

    void SetBlack(GameObject root)
    {
        // Get all renderers in this object and its children
        Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);

        foreach (Renderer renderer in renderers)
        {
            Material[] materials = renderer.materials;

            for (int i = 0; i < materials.Length; i++)
            {
                materials[i].color = Color.black;
            }

            renderer.materials = materials;
        }
    }
}
