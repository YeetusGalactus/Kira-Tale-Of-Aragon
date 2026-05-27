using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{

    public static GameManager Instance;

    public DialogueManager DialogueManager;
    public DialogueHistoryTracker DialogueHistoryTracker;
    public LocationHistoryTracker LocationHistoryTracker;


    [Header("Persistent Objects")]
    public GameObject[] persistentObjects;


    private void Awake() {
        if(Instance != null) {
            Destroy(gameObject);
            return;
        } else {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        if(SceneManager.GetActiveScene().name == "LoseScreen") {
            foreach(var manager in persistentObjects) {
                manager.SetActive(false);
            }
        }
    }


}
