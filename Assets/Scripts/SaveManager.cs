using UnityEngine;
using TMPro;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance;

    public SaveData saveData = new SaveData();

    [Header("UI Text References")]
    public TMP_Text completedText;
    public TMP_Text winRateText;
    public TMP_Text currentStreakText;
    public TMP_Text maxStreakText;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private void Start()
    {
        LoadGame();
        UpdateUI();
    }

    private void OnEnable()
    {
        UpdateUI();
    }

    public void RecordWin()
    {
        saveData.gamesPlayed++;
        saveData.gamesWon++;
        saveData.currentStreak++;
        if (saveData.currentStreak > saveData.maxStreak)
        {
            saveData.maxStreak = saveData.currentStreak;
        }

        SaveGame();
        UpdateUI();
        Debug.Log(">>> WIN RECORDED! Total Completed: " + saveData.gamesPlayed);
    }

    public void RecordLoss()
    {
        saveData.gamesPlayed++;
        saveData.currentStreak = 0;

        SaveGame();
        UpdateUI();
        Debug.Log(">>> LOSS RECORDED! Total Completed: " + saveData.gamesPlayed);
    }

    public void UpdateUI()
    {
        if (completedText != null) completedText.text = saveData.gamesPlayed.ToString();

        if (winRateText != null)
        {
            float winRate = saveData.gamesPlayed > 0 ? ((float)saveData.gamesWon / saveData.gamesPlayed) * 100f : 0f;
            winRateText.text = Mathf.RoundToInt(winRate) + "%";
        }

        if (currentStreakText != null) currentStreakText.text = saveData.currentStreak.ToString();
        if (maxStreakText != null) maxStreakText.text = saveData.maxStreak.ToString();
    }

    public void SaveGame()
    {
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

            Debug.Log("Game Loaded!");
        }
        else
        {
            Debug.Log("No save file found, creating a new one.");
            saveData = new SaveData();
            SaveGame();
        }
    }
}