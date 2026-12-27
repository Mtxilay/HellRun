using UnityEngine;
using TMPro;

public class CrystalCounter : MonoBehaviour
{
    private TextMeshProUGUI crystalCounterText;
    void Awake()
    {
        crystalCounterText = GetComponent<TextMeshProUGUI>();
    }

    private void OnEnable()
    {
        TimeManager.TimeUpdated += RefreshBalance;
        RefreshBalance();
    }

    private void OnDisable()
    {
        TimeManager.TimeUpdated -= RefreshBalance;
    }

    public void RefreshBalance()
    {
        if (crystalCounterText == null)
            crystalCounterText = GetComponent<TextMeshProUGUI>();
        int balance = Services.Save.GetInt("crystals");
        string text = balance.ToString();
        if (crystalCounterText.text != text)
            crystalCounterText.text = text;
    }

}
