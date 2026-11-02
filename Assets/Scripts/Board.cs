using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Board : MonoBehaviour
{
    private Row[] rows;
    private string[] solutions;
    private string[] validWords;

    private string word;
    private string definition;

    private int rowIndex;
    private int columnIndex;
    private bool gameOver;
    private bool isAnimating;

    [SerializeField] private VirtualKeyboardManager keyboardManager;
    [SerializeField] private PopupManager popupManager;
    [SerializeField] private WordManager wordManager;

    [Header("End Game UI References")]
    [SerializeField] private GameObject endPopupPanel;    // The end popup card (word, definition, buttons)
    [SerializeField] private TMP_Text endWordText;
    [SerializeField] private TMP_Text endDefinitionText;
    [SerializeField] private GameObject viewResultsButton; // The "View Results" button that appears on the board view

    [Header("States")]
    public Tile.State emptyState;
    public Tile.State occupiedState;
    public Tile.State correctState;
    public Tile.State wrongSpotState;
    public Tile.State incorrectState;

    private void Awake()
    {
        rows = GetComponentsInChildren<Row>(true);
    }

    private void Start()
    {
        if (endPopupPanel != null) endPopupPanel.SetActive(false);
        if (viewResultsButton != null) viewResultsButton.SetActive(false);

        validWords = Resources.Load<TextAsset>("tagalog_all")?.text.Split('\n');
        solutions = Resources.Load<TextAsset>("tagalog_common")?.text.Split('\n');

        if (solutions != null && solutions.Length > 0)
        {
            word = solutions[Random.Range(0, solutions.Length)].ToLower().Trim();
            definition = wordManager != null ? wordManager.GetDefinition(word) : "No definition available.";

            print("Word: " + word);
            print("Definition: " + definition);
        }

        ClearBoard();
    }

    private void Update()
    {
        if (gameOver || isAnimating || rows == null || rowIndex >= rows.Length) return;

        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            OnEnterClicked();
        }
        else if (Input.GetKeyDown(KeyCode.Backspace))
        {
            OnBackspaceClicked();
        }
        else
        {
            for (int i = 0; i < 26; i++)
            {
                if (Input.GetKeyDown(KeyCode.A + i))
                {
                    char letter = (char)('a' + i);
                    if (keyboardManager != null) keyboardManager.HighlightKey(letter);
                    OnCharClicked(letter);
                    break;
                }
            }
        }
    }

    public void OnCharClicked(char letter)
    {
        if (gameOver || isAnimating || rowIndex >= rows.Length) return;
        Row row = rows[rowIndex];

        if (columnIndex < row.tiles.Length)
        {
            row.tiles[columnIndex].SetLetter(char.ToUpper(letter));
            row.tiles[columnIndex].SetState(occupiedState);
            columnIndex++;
        }
    }

    public void OnBackspaceClicked()
    {
        if (gameOver || isAnimating || rowIndex >= rows.Length) return;
        Row row = rows[rowIndex];

        columnIndex = Mathf.Max(columnIndex - 1, 0);
        row.tiles[columnIndex].SetLetter('\0');
        row.tiles[columnIndex].SetState(emptyState);
    }

    public void OnEnterClicked()
    {
        if (gameOver || isAnimating || rows == null || rowIndex >= rows.Length) return;
        Row row = rows[rowIndex];

        if (columnIndex < row.tiles.Length)
        {
            if (popupManager != null) popupManager.createPopup(
                "Word must have 5 letters",
                1f,
                null,
                null,
                1
            );
            return;
        }


        if (!IsValidWord(row.word))
        {
            if (popupManager != null) popupManager.createPopup(
                "Invalid Word",
                1f,
                new Color32(181, 159, 59, 255),
                new Color32(181, 159, 59, 255),
                1
            );
            return;
        }

        StartCoroutine(SubmitRowRoutine(row));
    }

    private IEnumerator SubmitRowRoutine(Row row)
    {
        isAnimating = true;
        string remaining = word;
        Tile.State[] states = new Tile.State[row.tiles.Length];

        for (int i = 0; i < row.tiles.Length; i++)
        {
            char c = char.ToLower(row.tiles[i].letter);
            if (c == word[i])
            {
                states[i] = correctState;
                remaining = remaining.Remove(i, 1).Insert(i, " ");
            }
            else if (!word.Contains(c))
            {
                states[i] = incorrectState;
            }
        }

        for (int i = 0; i < row.tiles.Length; i++)
        {
            if (states[i] == null)
            {
                char c = char.ToLower(row.tiles[i].letter);
                if (remaining.Contains(c))
                {
                    states[i] = wrongSpotState;
                    int idx = remaining.IndexOf(c);
                    remaining = remaining.Remove(idx, 1).Insert(idx, " ");
                }
                else
                {
                    states[i] = incorrectState;
                }
            }
        }

        for (int i = 0; i < row.tiles.Length; i++)
        {
            row.tiles[i].Flip(states[i], i * 0.2f);
        }

        yield return new WaitForSeconds(row.tiles.Length * 0.2f + 0.4f);

        if (keyboardManager != null)
        {
            foreach (Tile t in row.tiles)
            {
                keyboardManager.UpdateKeyState(t.letter, t.state, correctState, wrongSpotState);
            }
        }

        if (HasWon(row))
        {
            if (popupManager != null) popupManager.createPopup(
                "Guessed",
                1f,
                new Color32(83, 141, 78, 255),
                new Color32(83, 141, 78, 255),
                2
            );

            if (SaveManager.Instance != null)
            {
                SaveManager.Instance.RecordWin();
            }

            gameOver = true;
            isAnimating = false;
            ShowEndScreen();
            yield break;
        }

        rowIndex++;
        columnIndex = 0;

        if (rowIndex >= rows.Length)
        {
            gameOver = true;

            if (SaveManager.Instance != null)
            {
                SaveManager.Instance.RecordLoss();
            }

            ShowEndScreen();
        }

        isAnimating = false;
    }

    private void ShowEndScreen()
    {
        if (endWordText != null) endWordText.text = word.ToUpper();
        if (endDefinitionText != null) endDefinitionText.text = definition;

        if (endPopupPanel != null) endPopupPanel.SetActive(true);
        if (viewResultsButton != null) viewResultsButton.SetActive(false);
    }

    // Called when clicking "View Stats" from the end popup
    public void ViewStats()
    {
        // Hide the end popup panel
        if (endPopupPanel != null) endPopupPanel.SetActive(false);

        // Hide the virtual keyboard UI
        if (keyboardManager != null)
        {
            keyboardManager.gameObject.SetActive(false);
        }

        // Show the "View Results" button so the player can go back
        if (viewResultsButton != null)
        {
            viewResultsButton.SetActive(true);
        }
    }

    // Called when clicking "View Results" from the board view
    public void ViewResults()
    {
        // Show the end popup panel again
        if (endPopupPanel != null) endPopupPanel.SetActive(true);

        // Bring back the virtual keyboard UI
        if (keyboardManager != null)
        {
            keyboardManager.gameObject.SetActive(true);
        }

        // Hide the "View Results" button
        if (viewResultsButton != null)
        {
            viewResultsButton.SetActive(false);
        }
    }

    public void PlayAgain()
    {
        if (endPopupPanel != null) endPopupPanel.SetActive(false);
        if (viewResultsButton != null) viewResultsButton.SetActive(false);

        // Bring back keyboard if it was hidden
        if (keyboardManager != null)
        {
            keyboardManager.gameObject.SetActive(true);
            keyboardManager.ResetKeyboard();
        }

        if (solutions != null && solutions.Length > 0)
        {
            word = solutions[Random.Range(0, solutions.Length)].ToLower().Trim();
            definition = wordManager != null ? wordManager.GetDefinition(word) : "No definition available.";

            print("New Word: " + word);
            print("Definition: " + definition);
        }

        ClearBoard();
    }

    bool HasWon(Row row)
    {
        foreach (Tile t in row.tiles)
        {
            if (t.state != correctState) return false;
        }
        return true;
    }

    void ClearBoard()
    {
        if (rows == null) return;
        foreach (Row r in rows)
        {
            foreach (Tile t in r.tiles)
            {
                t.SetLetter('\0');
                t.SetState(emptyState);
            }
        }
        rowIndex = 0;
        columnIndex = 0;
        gameOver = false;
        isAnimating = false;

        if (endPopupPanel != null) endPopupPanel.SetActive(false);
        if (viewResultsButton != null) viewResultsButton.SetActive(false);
    }

    bool IsValidWord(string target)
    {
        if (validWords == null) return false;
        string formatted = target.ToLower().Trim();
        foreach (string w in validWords)
        {
            if (w.Trim() == formatted) return true;
        }
        return false;
    }
}