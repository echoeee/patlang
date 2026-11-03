using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Board : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private VirtualKeyboardManager keyboardManager;
    [SerializeField] private PopupManager popupManager;
    [SerializeField] private WordManager wordManager;
    [SerializeField] private PanelManager panelManager;

    [Header("End Game UI")]
    [SerializeField] private GameObject endPopupPanel;
    [SerializeField] private TMP_Text endWordText;
    [SerializeField] private TMP_Text endClassText;
    [SerializeField] private TMP_Text endDefinitionText;
    [SerializeField] private GameObject viewResultsButton;

    [Header("Tile States")]
    public Tile.State emptyState;
    public Tile.State occupiedState;
    public Tile.State correctState;
    public Tile.State wrongSpotState;
    public Tile.State incorrectState;

    private Row[] rows;
    private string[] solutions;
    private string[] validWords;
    private string targetWord;
    private string cleanDefinition;
    private string partOfSpeech;

    private int rowIndex;
    private int columnIndex;
    private bool gameOver;
    private bool isAnimating;

    private void Awake()
    {
        rows = GetComponentsInChildren<Row>(true);
    }

    private void Start()
    {
        if (endPopupPanel != null)
        {
            endPopupPanel.SetActive(false);
        }

        if (viewResultsButton != null)
        {
            viewResultsButton.SetActive(false);
        }

        validWords = Resources.Load<TextAsset>("tagalog_all")?.text.Split('\n');
        solutions = Resources.Load<TextAsset>("tagalog_common")?.text.Split('\n');

        LoadNewWord();
        ClearBoard();
    }

    private void Update()
    {
        if (gameOver || isAnimating || rows == null || rowIndex >= rows.Length)
        {
            return;
        }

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
                    keyboardManager?.HighlightKey(letter);
                    OnCharClicked(letter);
                    break;
                }
            }
        }
    }

    public void OnCharClicked(char letter)
    {
        if (gameOver || isAnimating || rowIndex >= rows.Length)
        {
            return;
        }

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
        if (gameOver || isAnimating || rowIndex >= rows.Length)
        {
            return;
        }

        Row row = rows[rowIndex];
        columnIndex = Mathf.Max(columnIndex - 1, 0);
        row.tiles[columnIndex].SetLetter('\0');
        row.tiles[columnIndex].SetState(emptyState);
    }

    public void OnEnterClicked()
    {
        if (gameOver || isAnimating || rows == null || rowIndex >= rows.Length)
        {
            return;
        }

        Row row = rows[rowIndex];

        if (columnIndex < row.tiles.Length)
        {
            popupManager?.createPopup("Word must have 5 letters", 1f, null, null, 1);
            return;
        }

        if (!IsValidWord(row.word))
        {
            popupManager?.createPopup("Invalid Word", 1f, new Color32(181, 159, 59, 255), new Color32(181, 159, 59, 255), 1);
            return;
        }

        StartCoroutine(SubmitRowRoutine(row));
    }

    private IEnumerator SubmitRowRoutine(Row row)
    {
        isAnimating = true;
        string remaining = targetWord;
        Tile.State[] states = new Tile.State[row.tiles.Length];

        for (int i = 0; i < row.tiles.Length; i++)
        {
            char c = char.ToLower(row.tiles[i].letter);

            if (c == targetWord[i])
            {
                states[i] = correctState;
                remaining = remaining.Remove(i, 1).Insert(i, " ");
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
            popupManager?.createPopup("Guessed", 1f, new Color32(83, 141, 78, 255), new Color32(83, 141, 78, 255), 2);
            SaveManager.Instance?.RecordWin();
            EndGame();
            yield break;
        }

        rowIndex++;
        columnIndex = 0;

        if (rowIndex >= rows.Length)
        {
            popupManager?.createPopup("Word was: " + targetWord.ToUpper(), 2f, new Color32(138, 43, 226, 255), new Color32(138, 43, 226, 255), 2);
            SaveManager.Instance?.RecordLoss();
            EndGame();
        }

        isAnimating = false;
    }

    private void EndGame()
    {
        gameOver = true;
        isAnimating = false;

        if (endWordText != null)
        {
            endWordText.text = targetWord.ToUpper();
        }

        if (endClassText != null)
        {
            endClassText.text = partOfSpeech;
        }

        if (endDefinitionText != null)
        {
            endDefinitionText.text = cleanDefinition;
        }

        panelManager?.OpenEnd();

        if (viewResultsButton != null)
        {
            viewResultsButton.SetActive(true);
        }

        if (keyboardManager != null)
        {
            keyboardManager.gameObject.SetActive(false);
            keyboardManager.ResetKeyboard();
        }
    }

    private void LoadNewWord()
    {
        if (solutions == null || solutions.Length == 0)
        {
            return;
        }

        targetWord = solutions[Random.Range(0, solutions.Length)].ToLower().Trim();
        string rawDef = wordManager != null ? wordManager.GetDefinition(targetWord) : "No definition available.";
        string lower = rawDef.ToLower();

        if (lower.StartsWith("adv.") || lower.Contains(" adv."))
        {
            partOfSpeech = "adverb";
        }

        else if (lower.StartsWith("pron.") || lower.Contains(" pron."))
        {
            partOfSpeech = "pronoun";
        }

        else if (lower.StartsWith("adj.") || lower.Contains(" adj."))
        {
            partOfSpeech = "adjective";
        }

        else if (lower.StartsWith("conj.") || lower.Contains(" conj."))
        {
            partOfSpeech = "conjunction";
        }

        else if (lower.StartsWith("expr.") || lower.Contains(" expr."))
        {
            partOfSpeech = "expression";
        }

        else if (lower.StartsWith("gram.") || lower.Contains(" gram."))
        {
            partOfSpeech = "gram";
        }

        else if (lower.StartsWith("prep.") || lower.Contains(" prep."))
        {
            partOfSpeech = "preposition";
        }

        else if (lower.StartsWith("interrog.") || lower.Contains(" interrog."))
        {
            partOfSpeech = "interrogative";
        }

        else if (lower.StartsWith("intrj.") || lower.Contains(" intrj."))
        {
            partOfSpeech = "interjection";
        }

        else if (lower.StartsWith("idiom.") || lower.Contains(" idiom."))
        {
            partOfSpeech = "idiom";
        }

        else if (lower.StartsWith("v.") || lower.Contains(" v."))
        {
            partOfSpeech = "verb";
        }

        else if (lower.StartsWith("n.") || lower.Contains(" n."))
        {
            partOfSpeech = "noun";
        }

        else
        {
            partOfSpeech = "";
        }

        int spaceIdx = rawDef.IndexOf(' ');

        if (spaceIdx > 0 && partOfSpeech != "")
        {
            cleanDefinition = rawDef.Substring(spaceIdx + 1).Trim();
        }

        else
        {
            cleanDefinition = rawDef.Trim();
        }
    }

    public void PlayAgain()
    {
        panelManager?.ClosePanel();

        if (viewResultsButton != null)
        {
            viewResultsButton.SetActive(false);
        }

        if (keyboardManager != null)
        {
            keyboardManager.gameObject.SetActive(true);
        }

        LoadNewWord();
        ClearBoard();
    }

    private bool HasWon(Row row)
    {
        foreach (Tile t in row.tiles)
        {
            if (t.state != correctState)
            {
                return false;
            }
        }

        return true;
    }

    private void ClearBoard()
    {
        if (rows == null)
        {
            return;
        }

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

        if (endPopupPanel != null)
        {
            endPopupPanel.SetActive(false);
        }

        if (viewResultsButton != null)
        {
            viewResultsButton.SetActive(false);
        }
    }

    private bool IsValidWord(string target)
    {
        if (validWords == null)
        {
            return false;
        }

        string formatted = target.ToLower().Trim();
        foreach (string w in validWords)
        {
            if (w.Trim() == formatted)
            {
                return true;
            }
        }
        return false;
    }
}