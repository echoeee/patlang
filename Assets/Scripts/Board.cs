using System;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

public class Board : MonoBehaviour
{
    private Row[] rows;

    private int rowIndex;
    private int colIndex;

    private String[] solutions;
    private String[] validWords;

    private String word;

    [Header("States")]
    public Tile.State emptyState;
    public Tile.State occupiedState;
    public Tile.State correctState;
    public Tile.State wrongSpotState;
    public Tile.State incorrectState;

    public readonly String SOLUTIONS_FILE_NAME = "official_wordle_common";
    public readonly String VALIDWORDS_FILE_NAME = "official_wordle_all";

    private void Awake()
    {
        rows = GetComponentsInChildren<Row>();
    }

    private void OnEnable()
    {
        if (Keyboard.current != null) Keyboard.current.onTextInput += OnTextInput;
    }

    private void OnDisable()
    {
        if (Keyboard.current != null) Keyboard.current.onTextInput -= OnTextInput;
    }

    private void Start()
    {
        LoadData();
        SetRandomWord();
    }

    private void LoadData()
    {
        TextAsset textFile = (TextAsset)Resources.Load(VALIDWORDS_FILE_NAME);
        validWords = textFile.text.Split('\n');

        textFile = (TextAsset)Resources.Load(SOLUTIONS_FILE_NAME);
        solutions = textFile.text.Split('\n');
    }

    private void SetRandomWord()
    {
        word = solutions[UnityEngine.Random.Range(0, solutions.Length - 1)];
        word = word.ToLower().Trim();
    }

    public void OnTextInput(char letter)
    {
        Row currentRow = rows[rowIndex];

        if (Keyboard.current.backspaceKey.isPressed)
        {
            colIndex = math.max(colIndex-1, 0);
            currentRow.tiles[colIndex].SetLetter('\0');
            currentRow.tiles[colIndex].SetState(emptyState);
        } else if (colIndex >= currentRow.tiles.Length)
        {
            if (Keyboard.current.enterKey.isPressed) {
                SubmitRow(currentRow);
            }
        } else
        {
            if (char.IsLetter(letter))
            {
                currentRow.tiles[colIndex].SetLetter(letter);
                currentRow.tiles[colIndex].SetState(occupiedState);
                colIndex++;
            }
        }
    }

    private void SubmitRow(Row row)
    {
        if (!isValidWord(row.word))
        {
            // do something
            return;
        }

        string remaining = word;

        for (int i = 0; i < row.tiles.Length; i++)
        {
            Tile tile = row.tiles[i];

            if (tile.letter == word[i])
            {
                tile.SetState(correctState);
                remaining = remaining.Remove(i, 1);
                remaining = remaining.Insert(i, " ");
            } else if (!word.Contains(tile.letter))
            {
                tile.SetState(incorrectState);
                
            }
        }

        for (int i = 0; i < row.tiles.Length; i++)
        {
            Tile tile = row.tiles[i];
            if (tile.state != correctState && tile.state != incorrectState)
            {
                if (remaining.Contains(tile.letter))
                {
                    tile.SetState(wrongSpotState);

                    int index = remaining.IndexOf(tile.letter);
                    remaining = remaining.Remove(index, 1);
                    remaining = remaining.Insert(index, " ");
                } else
                {
                    tile.SetState(incorrectState);
                }
            }
        }

        rowIndex++;
        colIndex = 0;

        if (rowIndex >= rows.Length)
        {
            enabled = false;
        }
    }

    private bool isValidWord(string word)
    {
        for (int i = 0; i < validWords.Length; i++)
        {
            if(validWords[i] == word)
            {
                return true;
            }
        }

        return false;
    }
}
