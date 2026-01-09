using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HealthBarSystem : MonoBehaviour
{
    [SerializeField]
    private Slider slider;
    [SerializeField]
    private Gradient gradient;
    [SerializeField]
    private Image fill;
    [SerializeField]
    private TextMeshProUGUI nameText;
    private RectTransform position;

    public void SetMaxHealth(int maxHealth) {
        slider.maxValue = maxHealth;
        slider.value = maxHealth;
        fill.color = gradient.Evaluate(1f);
    }

    public void SetHealth(int health) {
        slider.value = health;
        fill.color = gradient.Evaluate(slider.normalizedValue);
    }

    public void SetName(string name) {
        nameText.text = name;
    }

    public void SetHealthBarPosition(int slot) {
        switch (slot) {
            case 0:
                position.anchoredPosition = new Vector2(-930f, 330f);
                break;
            case 1:
                position.anchoredPosition = new Vector2(975f, 330f);
                break;
            case 2:
                position.anchoredPosition = new Vector2(-930f, 250f);
                break;
            case 3:
                position.anchoredPosition = new Vector2(975f, 250f);
                break;
            case 4:
                position.anchoredPosition = new Vector2(-930f, 170f);
                break;
            case 5:
                position.anchoredPosition = new Vector2(975f, 170f);
                break;
            default:
                break;
        }
    }
}
