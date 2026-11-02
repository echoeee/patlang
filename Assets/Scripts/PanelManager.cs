using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class PanelManager : MonoBehaviour
{
    private RectTransform rectTransform;
    private GameObject currentActivePanel;

    private bool isOpen;
    private bool isAnimating;

    [SerializeField] private GameObject statsPanel;
    [SerializeField] private GameObject tutorialPanel;
    [SerializeField] private GameObject endPanel;

    private float animDuration = 0.25f;

    private void Awake()
    {
        if (statsPanel != null) statsPanel.SetActive(false);
        if (tutorialPanel != null) tutorialPanel.SetActive(false);
        if (endPanel != null) endPanel.SetActive(false);

        isOpen = false;
        isAnimating = false;
    }

    public void OpenStats() => OpenMenu(statsPanel);
    public void OpenTutorial() => OpenMenu(tutorialPanel);
    public void OpenEnd() => OpenMenu(endPanel);

    private void OpenMenu(GameObject parentObject)
    {
        if (!isOpen && !isAnimating && parentObject != null)
        {
            currentActivePanel = parentObject;
            rectTransform = parentObject.transform.GetChild(0).GetComponent<RectTransform>();
            AnimateOpen(parentObject, rectTransform);
        }
    }

    private void AnimateOpen(GameObject panel, RectTransform rectTransform)
    {
        isOpen = true;
        isAnimating = true;

        panel.SetActive(true);

        rectTransform.anchoredPosition = new Vector2(0f, -800f);
        rectTransform.localScale = new Vector3(0f, 0f, 0f);

        LeanTween.scale(rectTransform, new Vector3(1f, 1f, 1f), animDuration).setEase(LeanTweenType.easeOutQuad);
        LeanTween.moveY(rectTransform, 0f, animDuration)
            .setEase(LeanTweenType.easeOutQuad)
            .setOnComplete(() => 
            {
                isAnimating = false;
            });
    }

    public void ClosePanel()
    {
        if (isOpen && !isAnimating && currentActivePanel != null)
        {
            isAnimating = true;

            LeanTween.scale(rectTransform, new Vector3(0f, 0f, 0f), animDuration).setEase(LeanTweenType.easeOutQuad);
            LeanTween.moveY(rectTransform, -800f, animDuration)
                .setEase(LeanTweenType.easeOutQuad)
                .setOnComplete(() =>
                {
                    currentActivePanel.SetActive(false);
                    currentActivePanel = null;
                    isOpen = false;
                    isAnimating = false;
                });
        }
    }
}