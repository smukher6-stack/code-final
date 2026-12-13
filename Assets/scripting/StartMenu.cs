using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartButton : MonoBehaviour
{
    // starts the game
    public void StartGame()
    {
        SceneManager.LoadScene("day1");
    }

    public void GameQuit()
    {
        Application.Quit();
    }
}
