using UnityEngine;
using UnityEngine.LowLevelPhysics;

public class PopupManager : MonoBehaviour
{
    public GameObject popupPrefab;
    public Transform canvasParent;

    public void createPopup(string message, float delay = 1f, Color? fill = null, Color? outline = null, int iconID = 0)
    {
        GameObject obj = Instantiate(popupPrefab, canvasParent, false);
        Color fillColor = fill ?? new Color32(18, 18, 19, 255);
        Color outlineColor = outline ?? new Color32(58, 58, 60, 255);
        obj.GetComponent<Popup>().showPopup(message, delay, fillColor, outlineColor, iconID);
    }
}