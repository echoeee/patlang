using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;

public class Board : MonoBehaviour
{
    private Row[] rows;
    private string[] solutions;
    private string[] validWords;

    private string word;
    private string rawDefinitionEntry;
    private string cleanDefinition;
    private string partOfSpeech;

    private int rowIndex;
    private int columnIndex;

    private bool gameOver;
    private bool isAnimating;

    [SerializeField] private VirtualKeyboardManager keyboardManager;
    [SerializeField] private PopupManager popupManager;
    [SerializeField] private WordManager wordManager;
    [SerializeField] private PanelManager panelManager;

    [SerializeField] private GameObject endPopupPanel;
    [SerializeField] private TMP_Text endWordText;
    [SerializeField] private TMP_Text endClassText;
    [SerializeField] private TMP_Text endDefinitionText;
    [SerializeField] private GameObject viewResultsButton;

    [Header("States")]
    public Tile.State emptyState;
    public Tile.State occupiedState;
    public Tile.State correctState;
    public Tile.State wrongSpotState;
    public Tile.State incorrectState;

    private static readonly Regex EntryHeaderRegex = new Regex(
        @"^\s*(?:[a-zA-Z]+(?:[,;]\s*[a-zA-Z]+)*!?\s+)?(?:\([^)]+\)\s+)?(?<posBlock>(?:\d+\.\s*,\s*)*(?:\d+\.\s*)?(?:pron\.|conj\.|expr\.|gram\.|interrog\.|intrj\.|idiom\.|prep\.|adv\.|adj\.|v\.|n\.)(?:[,;]\s*(?:\d+\.\s*)*[a-z]+\.?)*)\s*",
        RegexOptions.IgnoreCase | RegexOptions.Compiled
    );

    private static readonly Regex PrimaryPosRegex = new Regex(
        @"\b(pron|conj|expr|gram|interrog|intrj|idiom|prep|adv|adj|v|n)\.",
        RegexOptions.IgnoreCase | RegexOptions.Compiled
    );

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

        LoadNewWord();
        ClearBoard();
    }

    private void LoadNewWord()
    {
        if (solutions != null && solutions.Length > 0)
        {
            word = solutions[Random.Range(0, solutions.Length)].ToLower().Trim();

            if (wordManager != null)
            {
                rawDefinitionEntry = wordManager.GetDefinition(word);
            }
            else
            {
                rawDefinitionEntry = "No definition available.";
            }

            ParseDef(rawDefinitionEntry);

            print("Word: " + word);
            print("Part of Speech: " + partOfSpeech);
            print("Definition: " + cleanDefinition);
        }
    }

    private void ParseDef(string entry)
    {
        if (string.IsNullOrWhiteSpace(entry) || 
            entry == "No definition available." || 
            entry == "Definition not found.")
        {
            partOfSpeech = "";
            cleanDefinition = entry ?? "";
            return;
        }

        Match headerMatch = EntryHeaderRegex.Match(entry);

        if (headerMatch.Success)
        {
            string posBlock = headerMatch.Groups["posBlock"].Value;
            Match primaryPos = PrimaryPosRegex.Match(posBlock);

            partOfSpeech = primaryPos.Success
                ? MapTagToFullName(primaryPos.Groups[1].Value.ToLowerInvariant())
                : "";

            cleanDefinition = entry.Substring(headerMatch.Length).Trim();
        }
        else
        {
            partOfSpeech = "";
            cleanDefinition = entry.Trim();
        }
    }

    private string MapTagToFullName(string tag)
    {
        return tag switch
        {
            "adv"      => "adverb",
            "pron"     => "pronoun",
            "adj"      => "adjective",
            "conj"     => "conjunction",
            "expr"     => "expression",
            "gram"     => "gram",
            "prep"     => "preposition",
            "interrog" => "interrogative",
            "intrj"    => "interjection",
            "idiom"    => "idiom",
            "v"        => "verb",
            "n"        => "noun",
            _          => ""
        };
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
            if (popupManager != null) popupManager.createPopup(
                "Word was: " + word.ToUpper(),
                2f,
                new Color32(138, 43, 226, 255),
                new Color32(138, 43, 226, 255),
                2
            );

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
        if (endClassText != null) endClassText.text = partOfSpeech;
        if (endDefinitionText != null) endDefinitionText.text = cleanDefinition;

        panelManager.OpenEnd();

        if (viewResultsButton != null) viewResultsButton.SetActive(true);

        if (keyboardManager != null)
        {
            keyboardManager.gameObject.SetActive(false);
            keyboardManager.ResetKeyboard();
        }
    }

    public void PlayAgain()
    {   
        panelManager.ClosePanel();

        if (viewResultsButton != null) viewResultsButton.SetActive(false);

        if (keyboardManager != null)
        {
            keyboardManager.gameObject.SetActive(true);
        }

        LoadNewWord();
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