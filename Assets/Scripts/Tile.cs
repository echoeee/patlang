using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Tile : MonoBehaviour
{
    [System.Serializable]
    public class State
    {
        public Color fillColor;
        public Color outlineColor;
    }

    public State state { get; private set; }
    public char letter { get; private set; }

    private TextMeshProUGUI text;
    private Image fill;
    private Outline outline;
    private Coroutine routine;

    void Awake()
    {
        text = GetComponentInChildren<TextMeshProUGUI>();
        fill = GetComponent<Image>();
        outline = GetComponent<Outline>();
    }

    public void SetLetter(char newLetter)
    {
        letter = newLetter;
        text.text = letter == '\0' ? "" : letter.ToString();
        Pop();
    }

    public void SetState(State newState)
    {
        state = newState;

        if (fill != null)
        {
            fill.color = state.fillColor;
        }

        if (outline != null)
        {
            outline.effectColor = state.outlineColor;
        }
    }

    public void Pop()
    {
        if (routine != null)
        {
            StopCoroutine(routine);
        }

        transform.localScale = Vector3.one;
        routine = StartCoroutine(PopRoutine());
    }

    IEnumerator PopRoutine()
    {
        float t = 0f;

        while (t < 0.075f)
        {
            t += Time.deltaTime;
            transform.localScale = Vector3.Lerp(Vector3.one, Vector3.one * 1.2f, t / 0.075f);
            yield return null;
        }

        t = 0f;

        while (t < 0.075f)
        {
            t += Time.deltaTime;
            transform.localScale = Vector3.Lerp(Vector3.one * 1.2f, Vector3.one, t / 0.075f);
            yield return null;
        }

        transform.localScale = Vector3.one;
    }

    public void Flip(State targetState, float delay)
    {
        if (routine != null)
        {
            StopCoroutine(routine);
        }

        transform.localScale = Vector3.one;
        routine = StartCoroutine(FlipRoutine(targetState, delay));
    }

    IEnumerator FlipRoutine(State targetState, float delay)
    {
        yield return new WaitForSeconds(delay);

        float t = 0f;

        while (t < 0.2f)
        {
            t += Time.deltaTime;
            transform.localScale = Vector3.Lerp(Vector3.one, new Vector3(1f, 0f, 1f), t / 0.2f);
            yield return null;
        }

        SetState(targetState);

        t = 0f;

        while (t < 0.2f)
        {
            t += Time.deltaTime;
            transform.localScale = Vector3.Lerp(new Vector3(1f, 0f, 1f), Vector3.one, t / 0.2f);
            yield return null;
        }

        transform.localScale = Vector3.one;
    }
}