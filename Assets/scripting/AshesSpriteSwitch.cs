using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.UI;
using Yarn.Unity;

public class AshesSpriteSwitch : MonoBehaviour
{
    public List<Sprite> ashesSprites;
    public GameObject ashessCG;


    private void Awake()
    {
        ashessCG.gameObject.SetActive(false);
    }

    [YarnCommand("ashes_switch")]
    //had to make multiple scripts for each npc
    //augh
    //makes organizing easier tho
    public void characterSwitch(string ashesState)
    {

        ashessCG.gameObject.SetActive(true);

        switch (ashesState)
        {
            case "Ashes_Greeting":
                ashessCG.GetComponent<Image>().sprite = ashesSprites[0];
                break;

            case "Ashes_Happy":
                ashessCG.GetComponent<Image>().sprite = ashesSprites[1];
                break;

            case "Ashes_Concerned":
                ashessCG.GetComponent<Image>().sprite = ashesSprites[2];
                break;

            case "Ashes_Pissed":
                ashessCG.GetComponent<Image>().sprite = ashesSprites[3];
                break;

            case "Ashes_Illusion":
                ashessCG.GetComponent<Image>().sprite = ashesSprites[4];
                break;
        }

    }

    [YarnCommand("cgOff_Ashes")]
    public void ashesOff()
    {
        ashessCG.gameObject.SetActive(false);
    }



}
