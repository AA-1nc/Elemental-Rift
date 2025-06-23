using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicPlayer : MonoBehaviour
{
    [SerializeField] private AudioClip loopClip;
    [SerializeField] private bool dontDestroy = false;
    [SerializeField] private float fadeInTime;

    private AudioSource loopSource;

    private void Awake()
    {
        if (dontDestroy) DontDestroyOnLoad(this);

        loopSource = gameObject.AddComponent<AudioSource>();
        loopSource.playOnAwake = false;
        loopSource.clip = loopClip;
        loopSource.loop = true;

        StartCoroutine(PlayIntroAndLoop());
    }

    private IEnumerator PlayIntroAndLoop()
    {
        double introStartTime = AudioSettings.dspTime + 0.5f;
        //double loopStartTime = introStartTime + introClip.length;
        //introSource.PlayScheduled(introStartTime);
        //loopSource.PlayScheduled(loopStartTime);
        loopSource.Play();

        loopSource.volume = 0;
        float timer = 0;
        while (timer < fadeInTime)
        {
            loopSource.volume = timer / fadeInTime;
            timer += Time.deltaTime;
            yield return null;
        }
        loopSource.volume = 1;
    }
}
