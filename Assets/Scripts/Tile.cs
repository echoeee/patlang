using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.IO;

public class Tile : MonoBehaviour
{
    private TextMeshProUGUI text;
    private Image fill;
    private Outline outline;

    public State state { get; private set; }
    public char letter { get; private set; }

    [System.Serializable]
    public class State
    {
        public Color fillColor;
        public Color outlineColor;
    }

    private void Awake()
    {
        text = GetComponentInChildren<TextMeshProUGUI>();
        fill = GetComponent<Image>();
        outline = GetComponent<Outline>();

    }

    public void SetLetter(char letter)
    {
        this.letter = letter;
        text.text = letter.ToString();
    }

    public void SetState(State newState)
    {
        this.state = newState;
        fill.color = state.fillColor;
        outline.effectColor = state.outlineColor;
    }
}
