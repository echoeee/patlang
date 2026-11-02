using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class VirtualKeyboardManager : MonoBehaviour
{
    private Board board;
    private Dictionary<char, Button> keys = new Dictionary<char, Button>();
    private Dictionary<char, Tile.State> states = new Dictionary<char, Tile.State>();
    private Dictionary<Button, Color> originalButtonColors = new Dictionary<Button, Color>();

    void Awake()
    {
        board = FindAnyObjectByType<Board>();

        foreach (Button btn in GetComponentsInChildren<Button>(true))
        {
            Image img = btn.GetComponent<Image>();
            if (img != null && !originalButtonColors.ContainsKey(btn))
            {
                originalButtonColors.Add(btn, img.color);
            }

            TextMeshProUGUI t = btn.GetComponentInChildren<TextMeshProUGUI>();
            if (t != null && t.text.Length == 1)
            {
                char c = char.ToLower(t.text[0]);
                if (!keys.ContainsKey(c))
                {
                    keys.Add(c, btn);
                    char temp = c;
                    btn.onClick.AddListener(() => {
                        if (board != null) board.OnCharClicked(temp);
                    });
                }
            }
            else
            {
                string n = btn.gameObject.name.ToLower();
                if (n.Contains("enter") || (t != null && t.text.ToLower() == "enter"))
                {
                    btn.onClick.AddListener(() => {
                        if (board != null) board.OnEnterClicked();
                    });
                }
                else if (n.Contains("backspace") || (t != null && t.text.ToLower() == "backspace"))
                {
                    btn.onClick.AddListener(() => {
                        if (board != null) board.OnBackspaceClicked();
                    });
                }
            }
        }
    }

    public void HighlightKey(char letter)
    {
        char c = char.ToLower(letter);
        if (keys.TryGetValue(c, out Button btn) && btn != null)
        {
            StartCoroutine(Flash(btn));
        }
    }

    IEnumerator Flash(Button btn)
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
        char c = char.ToLower(letter);
        if (!keys.TryGetValue(c, out Button btn) || btn == null) return;

        if (states.TryGetValue(c, out Tile.State current))
        {
            if (current == correctState) return;
            if (current == wrongSpotState && newState != correctState) return;
        }

        states[c] = newState;

        Image img = btn.GetComponent<Image>();
        if (img != null) img.color = newState.fillColor;
    }

    public void ResetKeyboard()
    {
        states.Clear();

        foreach (KeyValuePair<Button, Color> kvp in originalButtonColors)
        {
            if (kvp.Key != null)
            {
                Image img = kvp.Key.GetComponent<Image>();
                if (img != null)
                {
                    img.color = kvp.Value;
                }
            }
        }
    }
}