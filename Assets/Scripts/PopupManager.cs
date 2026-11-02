using UnityEngine;

public class PopupManager : MonoBehaviour
{
    public GameObject popupPrefab;
    public Transform canvasParent;

    public void createPopup(string message, Color? bgColor = null)
    {
        GameObject obj = Instantiate(popupPrefab, canvasParent, false);
        Color col = bgColor ?? new Color32(18, 18, 19, 255);
        obj.GetComponent<Popup>().showPopup(message, col);
    }
}