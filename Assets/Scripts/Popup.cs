using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class Popup : MonoBehaviour
{
    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;
    private TextMeshProUGUI text;
    private Image fill;
    private Outline outline;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
        text = GetComponentInChildren<TextMeshProUGUI>(true);
        fill = GetComponent<Image>();
        outline = GetComponent<Outline>();
    }

    [SerializeField] private Image icon;

    [Header("Icon States")]
    [SerializeField] private Sprite alertSprite;
    [SerializeField] private Sprite checkSprite;

    public void showPopup(string message, float delay, Color fillColor, Color outlineColor, int iconID)
    {
        text.text = message;
        fill.color = fillColor;
        outline.effectColor = outlineColor;
        UpdateIcon(iconID);

        LTSeq animation = LeanTween.sequence();
        animation.append(LeanTween.moveY(rectTransform, -104f, 0.5f).setEase(LeanTweenType.easeOutBack));
        animation.append(delay);
        animation.append(LeanTween.alphaCanvas(canvasGroup, 0f, 0.5f).setOnComplete(() => Destroy(gameObject)));
    }

    private void UpdateIcon(int iconID)
    {
        if (icon == null) return;

        switch (iconID)
        {
            case 1:
                icon.sprite = alertSprite;
                icon.gameObject.SetActive(true);
                break;

            case 2:
                icon.sprite = checkSprite;
                icon.gameObject.SetActive(true);
                break;

            case 0:
            default:
                icon.gameObject.SetActive(false);
                break;
        }
    }
}