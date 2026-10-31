using UnityEngine;
using TMPro; // Required to access TextMeshPro components

public class SaveManager : MonoBehaviour
{
    public SaveData saveData = new SaveData();
    public TMP_InputField nameInputField; 

    private void Start()
    {
        LoadGame();
    }

    public void SaveGame()
    {
        if (nameInputField != null)
        {
            saveData.playerName = nameInputField.text;
        }

        string json = JsonUtility.ToJson(saveData);
        PlayerPrefs.SetString("GameSave", json);
        PlayerPrefs.Save();
        print("Data saved successfully.");
    }

    public void LoadGame()
    {
        if (PlayerPrefs.HasKey("GameSave"))
        {
            string json = PlayerPrefs.GetString("GameSave");
            saveData = JsonUtility.FromJson<SaveData>(json);
            
            if (nameInputField != null)
            {
                nameInputField.text = saveData.playerName;
            }
            
            Debug.Log("Game Loaded!");
        }
        else
        {
            Debug.Log("No save file found");
        }
    }
}