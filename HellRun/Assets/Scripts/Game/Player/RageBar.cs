using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RageBar : MonoBehaviour
{
    [SerializeField] private PlayerRage playerRage;
    [SerializeField] private Image fill;
    [SerializeField] private Slider slider;
    [SerializeField] private TMP_Text label;

    private void OnEnable()
    {
        playerRage.OnChanged += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        playerRage.OnChanged -= Refresh;
    }

    private void Refresh()
    {
        slider.value = playerRage.Fill;
        fill.color = Color.white;
        label.text = playerRage.IsActive ? "DOUBLE DAMAGE" : "RAGE";
        label.color = playerRage.IsActive ? new Color(1, 0.8f, 0.3f) : Color.white;
    }
}
