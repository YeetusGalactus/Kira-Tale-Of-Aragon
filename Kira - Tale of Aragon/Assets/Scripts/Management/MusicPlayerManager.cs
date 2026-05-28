using Unity.VisualScripting;
using UnityEngine;

public class MusicPlayerManager : MonoBehaviour
{
    public AudioClip defaultMusic;
    public AudioClip BattleMusic;
    public AudioClip fightMusic;
    public AudioClip shrineMusic;
    public AudioClip townMusic;
    private AudioSource speaker;

    private void Start() {
        speaker = GetComponent<AudioSource>();
        defaultMusic = speaker.clip;
    }

    private void OnTriggerEnter2D(Collider2D collision) {
        if(collision.CompareTag("Boss")) {
            speaker.clip = BattleMusic;
            speaker.Play();
        }
        if (collision.CompareTag("Enemy")) {
            speaker.clip = fightMusic;
            speaker.Play();
        }
        if (collision.CompareTag("Shrine")) {
            speaker.clip = shrineMusic;
            speaker.Play();
        }
        if (collision.CompareTag("Town")) {
            speaker.clip = townMusic;
            speaker.Play();
        }
    }

    private void OnTriggerExit2D(Collider2D collision) {
        if (collision.CompareTag("Boss") || collision.CompareTag("Enemy") || collision.CompareTag("Shrine") || collision.CompareTag("Town")) {
            speaker.clip = defaultMusic;
            speaker.Play();
        }
    }
}
