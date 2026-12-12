using System.Collections;
using System.Threading;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public AudioClip[] beats;
    public int beat;
    AudioSource music;
    public float timer = 0;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        music = GetComponent<AudioSource>();
        beat = 2;
    }

    // Update is called once per frame
    void Update()
    {
        if (timer > 0)
        {
            timer -= Time.deltaTime;
            music.loop = true;
        }
        else
        {
            music.loop = false;
        }
    }

    public void PlayBeat1()
    {
        music.clip = beats[0];
        music.Play();
        timer = 5;
    }

    public void PlayBeat2()
    {
        if (beat == 2)
        {
            music.clip = beats[1];
            music.Play();
            timer = 5;
            beat = 3;
        }
        else
        {
            music.clip = beats[2];
            music.Play();
            timer = 5;
            beat = 2;
        }
    }



}
