using System.Collections;
using UnityEngine;

public class Cutscene1 : MonoBehaviour
{

    public Animator spidey, blackcat, cutscene1;
    public AudioSource audio;
    public float audioDelay;
    public GameObject realSpidey, realCam, cutCam, healthbar,compass,blackScreen;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        blackScreen.SetActive(true);
        StartCoroutine(StartCutscene());
        StartCoroutine(AudioPlay());
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator StartCutscene()
    {
        yield return new WaitForSeconds(audioDelay);
        StartCoroutine(Cutscene());
        yield return new WaitForSeconds(4.35f);
        cutCam.SetActive(true);
        realCam.SetActive(false);
        
    }

    IEnumerator Cutscene()
    {
        cutscene1.enabled = true;
        yield return new WaitForSeconds(5.13f);
        spidey.SetTrigger("idle");
        yield return new WaitForSeconds(1.06f);
        spidey.SetTrigger("run");
        yield return new WaitForSeconds(1.21f);
        spidey.SetTrigger("talk");
        yield return new WaitForSeconds(5.3f);
        spidey.SetTrigger("idle");
        yield return new WaitForSeconds(3.4f);
        blackcat.SetTrigger("talk");
        yield return new WaitForSeconds(0.5f);
        compass.SetActive(true) ;
        yield return new WaitForSeconds(2f);
        spidey.SetTrigger("run");
        yield return new WaitForSeconds(1f);
        realCam.GetComponent<cameraScript>().enabled = true;
        realCam.GetComponent<Animator>().enabled = false;
        realSpidey.SetActive(true);
        healthbar.SetActive(true);
        realCam.SetActive(true);
        this.gameObject.SetActive(false);
        
    }

    IEnumerator AudioPlay()
    {
        yield return new WaitForSeconds(audioDelay);
        audio.enabled = true;
    }
}
