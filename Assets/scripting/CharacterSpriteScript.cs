using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using Yarn.Unity;

public class CharacterSpriteScript : MonoBehaviour
{
    public List<Sprite> characterSprites;
    public GameObject characterCG;
    //riffing on the bg script

    private void Awake()
    {
        characterCG.gameObject.SetActive(false);
        //bc if not they'll show up randomly
    }

    [YarnCommand ("baz_switch")]
    public void characterSwitch(string charName)
    {
        characterCG.gameObject.SetActive (true);
        //ok now they come in

        switch (charName)
            //yeehaw now we switch based on string
        {
            case "Baz_Greeting":
                characterCG.GetComponent<Image>().sprite = characterSprites[0];
                break;

            case "Baz_Happy":
                characterCG.GetComponent<Image>().sprite = characterSprites[1];
                break;

            case "Baz_Concerned":
                characterCG.GetComponent<Image>().sprite = characterSprites[2];
                break;

            case "Baz_Pissed":
                characterCG.GetComponent<Image>().sprite = characterSprites[3];
                break;

            case "Baz_Illusion":
                characterCG.GetComponent<Image>().sprite = characterSprites[4];
                break;

        }

      
    }

    [YarnCommand ("cgOff_Baz")]
    //i gotta manualy change this because
    //augh
    public void bazOff()
    {
        characterCG.gameObject.SetActive (false);
    }
    
}
