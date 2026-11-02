using UnityEngine;

public class PopupManager : MonoBehaviour
{
    public GameObject popupPrefab;
    public Transform canvasParent;

    public void createPopup(string message, float delay = 1f, Color? bgColor = null)
    {
        GameObject obj = Instantiate(popupPrefab, canvasParent, false);
        Color col = bgColor ?? new Color32(40, 40, 40, 230);
        obj.GetComponent<Popup>().showPopup(message, delay, col);
    }
}