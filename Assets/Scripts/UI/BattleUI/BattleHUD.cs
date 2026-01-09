using UnityEngine;
using UnityEngine.UI;

public class BattleHUD : MonoBehaviour 
{
    public GameObject uiElementPrefab;
    public RectTransform targetPanel;

    public void CreateUIElementInstance() {
        if ((uiElementPrefab != null) && (targetPanel != null)) {
            GameObject newUIElement = Instantiate(uiElementPrefab) as GameObject;

            newUIElement.transform.SetParent(targetPanel.transform, false);
        }
        else {
            Debug.LogError("Missing Prefab or Target Panel reference in the Inspector!");
        }
    }

}
