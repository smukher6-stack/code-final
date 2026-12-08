using UnityEngine;
using UnityEngine.UI;
using Yarn.Unity;
public class SaveLoadSystemm : MonoBehaviour
{
    public DialogueRunner runner;
    


    [YarnCommand ("SaveGame")]
    public void SaveGame(string saveSlotName)
    {
        runner.SaveStateToPersistentStorage(saveSlotName);

        PlayerPrefs.SetString(saveSlotName + "_CurrentNode", runner.Dialogue.CurrentNode);
        PlayerPrefs.Save();
    }

    [YarnCommand ("LoadGame")]
    public void LoadGame(string saveSlotName)
    {
        runner.LoadStateFromPersistentStorage(saveSlotName);
        string savedNode = PlayerPrefs.GetString(saveSlotName + "_CurrentNode", "Start");
        runner.StartDialogue(savedNode);
    }

    
}
