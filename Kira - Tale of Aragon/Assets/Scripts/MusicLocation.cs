using UnityEngine;

public class MusicLocation : MonoBehaviour
{
    public AudioClip music;
    public AudioSource speaker;
    public GameObject player;
    public AudioSource defaultMusic;

    void Start()
    {
        defaultMusic = player.GetComponentInChildren<AudioSource>();
        if (speaker != null) {
            speaker = GetComponent<AudioSource>();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision) {
        if(collision.CompareTag("Player")) {
            if(music != null) {
                speaker.Pause();
                speaker.clip = music;
                speaker.Play();
            }
        }
    }
    private void OnTriggerExit2D(Collider2D collision) {
        if (collision.CompareTag("Player")) {
            if (music != null) {
                speaker.Pause();
                defaultMusic.Play();
            }
        }
    }

}
