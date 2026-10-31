using UnityEngine;

public class SaveManager : MonoBehaviour
{
    public SaveData saveData;

    public void SaveGame()
    {
        // set old save to new save

        string json = JsonUtility.ToJson(saveData);
        PlayerPrefs.SetString("GameSave", json);
        PlayerPrefs.Save();
        print("Data saved successfully.");
    }

    public void LoadGame()
    {
        if (PlayerPrefs.HasKey("GameSave"))
        {
            // Get JSON and convert back
            string json = PlayerPrefs.GetString("GameSave");
            saveData = JsonUtility.FromJson<SaveData>(json);
            // set current to save
            Debug.Log("Game Loaded!");
        }
        else
        {
            Debug.Log("No save file found");
        }
    }
}
