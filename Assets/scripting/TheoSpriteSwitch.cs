using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.UI;
using Yarn.Unity;


public class TheoSpriteSwitch : MonoBehaviour
{
    public List<Sprite> theoSprites;
    public GameObject theoCG;
    public bool theoSpriteActive = false;

    private void Awake()
    {
        theoCG.gameObject.SetActive(false);
    }

    [YarnCommand("theo_switch")]
    public void characterSwitch(string theoState)
    {
        theoCG.gameObject.SetActive(true);

        theoSpriteActive = true;

        switch (theoState)
        {
            case "Theo_Greeting":
                theoCG.GetComponent<Image>().sprite = theoSprites[0];
                break;

            case "Theo_Happy":
                theoCG.GetComponent<Image>().sprite = theoSprites[1];
                break;

            case "Theo_Concerned":
                theoCG.GetComponent<Image>().sprite = theoSprites[2];
                break;

            case "Theo_Pissed":
                theoCG.GetComponent<Image>().sprite = theoSprites[3];
                break;

            case "Theo_Illusion":
                theoCG.GetComponent<Image>().sprite = theoSprites[4];
                break;
        }

    }

    [YarnCommand("cgOff_Theo")]
    public void theoOff()
    {
        theoCG.gameObject.SetActive(false);
    }
}
