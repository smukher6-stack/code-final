using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using Yarn.Unity;

public class CharacterSpriteScript : MonoBehaviour
{
    public List<Sprite> characterSprites;
    public GameObject characterCG;

    private void Awake()
    {
        characterCG.gameObject.SetActive(false);
    }

    [YarnCommand ("baz_switch")]
    public void characterSwitch(string charName)
    {
        characterCG.gameObject.SetActive (true);

        switch (charName)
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

            case "Baz_Illusion":
                characterCG.GetComponent<Image>().sprite = characterSprites[3];
                break;

        }

      
    }

    [YarnCommand ("cgOff_Baz")]
    public void bazOff()
    {
        characterCG.gameObject.SetActive (false);
    }
    
}
