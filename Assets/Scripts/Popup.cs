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

    public void showPopup(string message, Color bgColor)
    {
        txt.text = message;
        if (bg != null) bg.color = bgColor;
        StartCoroutine(Hide());
    }

    IEnumerator Hide()
    {
        yield return new WaitForSeconds(1f);
        Destroy(gameObject);
    }
}