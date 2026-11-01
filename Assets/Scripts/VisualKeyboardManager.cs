using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class VirtualKeyboardManager : MonoBehaviour
{
    private Board board;
    private Dictionary<char, Button> keyDict = new Dictionary<char, Button>();
    private Dictionary<char, Tile.State> bestState = new Dictionary<char, Tile.State>();

    private void Awake()
    {
        board = FindAnyObjectByType<Board>();

        foreach (Button btn in GetComponentsInChildren<Button>(true))
        {
            TextMeshProUGUI txt = btn.GetComponentInChildren<TextMeshProUGUI>();
            if (txt != null && txt.text.Length == 1)
            {
                char c = char.ToLower(txt.text[0]);
                if (!keyDict.ContainsKey(c))
                {
                    keyDict.Add(c, btn);
                    char captured = c;
                    btn.onClick.AddListener(() => board?.OnCharClicked(captured));
                }
            }
            else
            {
                string name = btn.gameObject.name.ToLower();
                if (name.Contains("enter") || txt?.text.ToLower() == "enter")
                {
                    btn.onClick.AddListener(() => board?.OnEnterClicked());
                }
                else if (name.Contains("backspace") || txt?.text.ToLower() == "backspace")
                {
                    btn.onClick.AddListener(() => board?.OnBackspaceClicked());
                }
            }
        }
    }

    public void HighlightKey(char letter)
    {
        if (keyDict.TryGetValue(char.ToLower(letter), out Button btn) && btn != null)
        {
            StartCoroutine(FlashRoutine(btn));
        }
    }

    private IEnumerator FlashRoutine(Button btn)
    {
        ColorBlock cb = btn.colors;
        Color old = cb.selectedColor;
        cb.selectedColor = Color.gray;
        btn.colors = cb;
        yield return new WaitForSeconds(0.1f);
        cb.selectedColor = old;
        btn.colors = cb;
    }

    public void UpdateKeyState(char letter, Tile.State newState, Tile.State correctState, Tile.State wrongSpotState)
    {
        char lower = char.ToLower(letter);
        if (!keyDict.TryGetValue(lower, out Button btn) || btn == null) return;

        if (bestState.TryGetValue(lower, out Tile.State current))
        {
            if (current == correctState) return;
            if (current == wrongSpotState && newState != correctState) return;
        }

        bestState[lower] = newState;

        Image img = btn.GetComponent<Image>();
        if (img != null) img.color = newState.fillColor;
    }
}