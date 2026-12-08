using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using Yarn.Unity;

public class BackgroundChange : MonoBehaviour
{
    public List<Sprite> backgroundSprites;
    public GameObject backgroundScene;


    [YarnCommand("background_switch")]
    public void backgroundSwitch(string bgName)
    {
        switch(bgName)
        {
            case "Blank":
                backgroundScene.GetComponent<Image>().sprite = backgroundSprites[0];           
                break;

            case "Bedroom":
                backgroundScene.GetComponent<Image>().sprite = backgroundSprites[1];
                break;

            case "Library":
                backgroundScene.GetComponent<Image>().sprite = backgroundSprites[2];
                break;

            case "Labs":
                backgroundScene.GetComponent<Image>().sprite = backgroundSprites[3];
                break;

            case "Class":
                backgroundScene.GetComponent<Image>().sprite = backgroundSprites[4];
                break;
        }
    }

    
}
