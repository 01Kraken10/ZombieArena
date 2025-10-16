using UnityEngine;

public class CanvasSize : MonoBehaviour
{
    public RectTransform MainCanvas;
    public void Update()
    {
        if (MainCanvas.sizeDelta.x < 1920)
        {
            transform.localScale = new Vector3(MainCanvas.sizeDelta.x / 1920, MainCanvas.sizeDelta.y / 1080, 1);
        }
        if (MainCanvas.sizeDelta.y < 1080)
        {
            transform.localScale = new Vector3(MainCanvas.sizeDelta.x / 1920, MainCanvas.sizeDelta.y / 1080, 1);
        }
    }
}
