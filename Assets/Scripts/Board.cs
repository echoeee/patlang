using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

public class Board : MonoBehaviour
{
    private Row[] rows;

    private int rowIndex;
    private int colIndex;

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

    public void OnTextInput(char letter)
    {
        Row currentRow = rows[rowIndex];

        if (Keyboard.current.backspaceKey.isPressed)
        {
            colIndex = math.max(colIndex-1, 0);
            currentRow.tiles[colIndex].SetLetter('\0');
        } else if (colIndex >= currentRow.tiles.Length)
        {
            // submit
        } else
        {
            if (char.IsLetter(letter))
            {
                currentRow.tiles[colIndex].SetLetter(letter);
                colIndex++;
            }
        }
    }
}
