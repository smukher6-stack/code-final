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

    [YarnCommand("final_change_scene")]
    public void SceneShiftTwo()
    {
        SceneManager.LoadScene("day3");
        Debug.Log("woo ok here we go count one Guilty count two Guilty count three");
    }

}
