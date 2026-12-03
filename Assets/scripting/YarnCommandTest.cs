using UnityEngine;
using Yarn.Unity;

using UnityEngine.SceneManagement;


public class YarnCommandTest : MonoBehaviour
{
    public Sprite bgImage;

    [YarnCommand("quit_Game")]
    public void GameQuit()
    {
        Application.Quit();
        Debug.Log("game over lol");
    }

    [YarnCommand("change_scene")]

    public void SceneShift()
    {
        SceneManager.LoadScene("day2");
        Debug.Log("ignore the meows im setting stuff up");
       
        
    }

    

}
