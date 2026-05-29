using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class MusicPlayerManager : MonoBehaviour
{
    public AudioClip defaultMusic;
    public AudioClip BattleMusic;
    public AudioClip fightMusic;
    public AudioClip shrineMusic;
    public AudioClip townMusic;

    public AudioSource speakerA;
    public AudioSource speakerB;
    private AudioSource activeSpeaker;

    private int enemiesInRange = 0;
    private Coroutine musicRoutine;
    public float fadeDuration = 1.5f;


    private void Start() {

        speakerA.loop = true;
        speakerB.loop = true;

        activeSpeaker = speakerA;

        if(defaultMusic != null) {
            speakerA.clip = defaultMusic;
            speakerA.volume = 0.15f;
            speakerA.Play();
        }

        
    }

    private void PlayMusic(AudioClip clip) {
        if(clip == null) {
            return;
        }

        if(activeSpeaker.clip == clip) {
            return;
        }

        if(musicRoutine != null) {
            StopCoroutine(musicRoutine);
        }

        AudioSource newSource = (activeSpeaker == speakerA) ? speakerB : speakerA;

        newSource.clip = clip;
        newSource.volume = 0;
        newSource.Play();

        musicRoutine = StartCoroutine(CrossFade(activeSpeaker, newSource));
    }

    private void OnTriggerEnter2D(Collider2D collision) {
        if(collision.CompareTag("Boss")) {
            PlayMusic(BattleMusic);
        }
        if (collision.CompareTag("Enemy")) {
            enemiesInRange++;
            if(enemiesInRange == 1) {
                PlayMusic(fightMusic);
            }
            
        }
        if (collision.CompareTag("Shrine")) {
            PlayMusic(shrineMusic);
        }
        if (collision.CompareTag("Town")) {
            PlayMusic(townMusic);
        }
    }

    private void OnTriggerExit2D(Collider2D collision) {

        if(collision.CompareTag("Enemy")) {
            enemiesInRange = Mathf.Max(0, enemiesInRange - 1);

            if(enemiesInRange == 0) {
                PlayMusic(defaultMusic);
            }
        }

        if (collision.CompareTag("Boss") || collision.CompareTag("Shrine") || collision.CompareTag("Town")) {
            PlayMusic(defaultMusic);
        }
    }

    IEnumerator CrossFade(AudioSource from, AudioSource to) {

        float timer = 0f;

        float fromStart = from.volume;
        float toStart = to.volume;

        while(timer < fadeDuration) {
            timer += Time.deltaTime;
            float progress = timer / fadeDuration;

            from.volume = Mathf.Lerp(fromStart, 0f, progress);
            to.volume = Mathf.Lerp(toStart, 0.15f, progress);

            yield return null;

        }

        from.Stop();
        from.volume = 0;

        activeSpeaker = to;
    }
}
