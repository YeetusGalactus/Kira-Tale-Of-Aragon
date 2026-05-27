using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public List<AudioClip> clips;
    public AudioSource audioSr;
    private BoxCollider2D coll;

    private void Start() {
        audioSr = GetComponentInChildren<AudioSource>();
        AudioClip defaultClip = clips[0];
        coll = GetComponentInChildren<BoxCollider2D>();
    }

    private void OnTriggerEnter2D(Collider2D collision) {
        // add switch
    }

    private void OnTriggerExit2D(Collider2D collision) {
        if(collision.CompareTag("MusicLocation")) {
            audioSr.clip = clips[0];
            audioSr.Play();
        }
    }

}
