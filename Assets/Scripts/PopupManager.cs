using UnityEngine;

public class PopupManager : MonoBehaviour
{
    [SerializeField] private GameObject popupPrefab;
    [SerializeField] private Transform canvasParent;

    public void createPopup(string message, float delay = 1f)
    {
        GameObject popupInstance = Instantiate(popupPrefab, canvasParent, false);
        popupInstance.GetComponent<Popup>().showPopup(message, delay);
    }
}