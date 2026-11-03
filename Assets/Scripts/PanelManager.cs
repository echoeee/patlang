using UnityEngine;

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
        if (statsPanel != null)
        {
            statsPanel.SetActive(false);
        }

        if (tutorialPanel != null)
        {
            tutorialPanel.SetActive(false);
        }

        if (endPanel != null)
        {
            endPanel.SetActive(false);
        }
    }

    public void OpenStats()
    {
        OpenMenu(statsPanel);
    }
    public void OpenTutorial()
    {
        OpenMenu(tutorialPanel);
    }
    public void OpenEnd()
    {
        OpenMenu(endPanel);
    }

    private void OpenMenu(GameObject panel)
    {
        if (isOpen || isAnimating || panel == null)
        {
            return;
        }

        currentActivePanel = panel;
        rectTransform = panel.transform.GetChild(0).GetComponent<RectTransform>();

        isOpen = true;
        isAnimating = true;
        panel.SetActive(true);

        rectTransform.anchoredPosition = new Vector2(0f, -800f);
        rectTransform.localScale = Vector3.zero;

        LeanTween.scale(rectTransform, Vector3.one, animDuration).setEase(LeanTweenType.easeOutQuad);
        LeanTween.moveY(rectTransform, 0f, animDuration).setEase(LeanTweenType.easeOutQuad)
            .setOnComplete(() =>
            {
                isAnimating = false;
            });
    }

    public void ClosePanel()
    {
        if (!isOpen || isAnimating || currentActivePanel == null)
        {
            return;
        }

        isAnimating = true;
        LeanTween.scale(rectTransform, Vector3.zero, animDuration).setEase(LeanTweenType.easeOutQuad);
        LeanTween.moveY(rectTransform, -800f, animDuration).setEase(LeanTweenType.easeOutQuad)
            .setOnComplete(() =>
            {
                currentActivePanel.SetActive(false);
                currentActivePanel = null;
                isOpen = false;
                isAnimating = false;
            });
    }
}