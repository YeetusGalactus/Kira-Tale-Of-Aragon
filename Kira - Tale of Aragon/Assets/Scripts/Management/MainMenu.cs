using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{

    public void StartGame()
    {
        SceneManager.LoadScene("SampleScene");
    }

    public void OpenTutorial() {
        SceneManager.LoadScene("TutorialScene");
    }

    public void QuitGame() {
        Debug.Log("quitted the game");
        Application.Quit();
    }

    public void QuitToMenu() {
        SceneManager.LoadScene("MainMenu");
    }

}
