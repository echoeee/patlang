using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class Popup : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private TextMeshProUGUI text;
    [SerializeField] private Animator animator;

    private int popupEnter = Animator.StringToHash("PopupEnter");

    public void showPopup(string message, float delay)
    {
        text.text = message;
        StartCoroutine(CloseAfterDelay(delay));
    }

    private IEnumerator CloseAfterDelay(float delay)
    {
        animator.Play(popupEnter);
        yield return new WaitForSeconds(delay);
        yield return new WaitUntil(() => animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1.0f);
        Destroy(gameObject);
    }
}
