using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Popup : MonoBehaviour
{
    private TextMeshProUGUI txt;
    private Image bg;

    void Awake()
    {
        txt = GetComponentInChildren<TextMeshProUGUI>();
        bg = GetComponent<Image>();
    }

    public void showPopup(string message, float delay, Color bgColor)
    {
        if (txt != null) txt.text = message;
        if (bg != null) bg.color = bgColor;
        StartCoroutine(Hide(delay));
    }

    IEnumerator Hide(float delay)
    {
        yield return new WaitForSeconds(delay);
        Destroy(gameObject);
    }
}