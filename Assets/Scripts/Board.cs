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

    [Header("States")]
    public Tile.State emptyState;
    public Tile.State occupiedState;
    public Tile.State correctState;
    public Tile.State wrongSpotState;
    public Tile.State incorrectState;

    private readonly string VALIDWORDS_FILE_NAME = "tagalog_all";
    private readonly string SOLUTIONS_FILE_NAME = "tagalog_common";

    private void Awake()
    {
        rows = GetComponentsInChildren<Row>(true);
    }

    private void Start()
    {
        validWords = Resources.Load<TextAsset>(VALIDWORDS_FILE_NAME)?.text.Split('\n');
        solutions = Resources.Load<TextAsset>(SOLUTIONS_FILE_NAME)?.text.Split('\n');

        if (solutions != null && solutions.Length > 0)
        {
            word = solutions[Random.Range(0, solutions.Length)].ToLower().Trim();
            definition = wordManager.GetDefinition(word);

            print($"{word} : {definition}");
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
            for (int i = 0; i <= 25; i++)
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
        if (gameOver || isAnimating || rowIndex >= rows.Length) return;
        Row row = rows[rowIndex];

        if (columnIndex >= row.tiles.Length)
        {
            if (IsValidWord(row.word))
            {
                StartCoroutine(SubmitRowRoutine(row));
            } else
            {
                popupManager.createPopup("Invalid word");
            }
        } else
        {
            popupManager.createPopup("Word must have 5 letters");
        }
    }

    private IEnumerator SubmitRowRoutine(Row row)
    {
        isAnimating = true;
        string remaining = word;
        Tile.State[] calculatedStates = new Tile.State[row.tiles.Length];

        for (int i = 0; i < row.tiles.Length; i++)
        {
            Tile tile = row.tiles[i];
            if (char.ToLower(tile.letter) == word[i])
            {
                calculatedStates[i] = correctState;
                remaining = remaining.Remove(i, 1).Insert(i, " ");
            }
            else if (!word.Contains(char.ToLower(tile.letter)))
            {
                calculatedStates[i] = incorrectState;
            }
        }

        for (int i = 0; i < row.tiles.Length; i++)
        {
            Tile tile = row.tiles[i];
            if (calculatedStates[i] == null)
            {
                char letter = char.ToLower(tile.letter);
                if (remaining.Contains(letter))
                {
                    calculatedStates[i] = wrongSpotState;
                    int index = remaining.IndexOf(letter);
                    remaining = remaining.Remove(index, 1).Insert(index, " ");
                }
                else
                {
                    calculatedStates[i] = incorrectState;
                }
            }
        }

        for (int i = 0; i < row.tiles.Length; i++)
        {
            row.tiles[i].Flip(calculatedStates[i], i * 0.2f);
        }

        yield return new WaitForSeconds(row.tiles.Length * 0.2f + 0.4f);

        if (keyboardManager != null)
        {
            foreach (Tile tile in row.tiles)
            {
                keyboardManager.UpdateKeyState(tile.letter, tile.state, correctState, wrongSpotState);
            }
        }

        if (HasWon(row))
        {
            gameOver = true;
            isAnimating = false;
            yield break;
        }

        rowIndex++;
        columnIndex = 0;

        if (rowIndex >= rows.Length)
        {
            gameOver = true;
        }

        isAnimating = false;
    }

    private bool HasWon(Row row)
    {
        foreach (Tile tile in row.tiles)
        {
            if (tile.state != correctState) return false;
        }
        return true;
    }

    private void ClearBoard()
    {
        if (rows == null) return;

        foreach (Row row in rows)
        {
            foreach (Tile tile in row.tiles)
            {
                tile.SetLetter('\0');
                tile.SetState(emptyState);
            }
        }

        rowIndex = 0;
        columnIndex = 0;
        gameOver = false;
        isAnimating = false;
    }

    private bool IsValidWord(string targetWord)
    {
        if (validWords == null) return false;
        string formatted = targetWord.ToLower().Trim();
        foreach (string w in validWords)
        {
            if (w.Trim() == formatted) return true;
        }
        return false;
    }
}