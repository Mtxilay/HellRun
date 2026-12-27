using UnityEngine;
using TMPro;
public class GuitarCard : MonoBehaviour
{
    public TextMeshProUGUI currentDamageText;
    public TextMeshProUGUI currentDurabilityText;

    public TextMeshProUGUI DurabilityUpgradeCost;

    public TextMeshProUGUI DamageUpgradeCost;

    public TextMeshProUGUI DurabilityUpgradeAmount;

    public TextMeshProUGUI DamageUpgradeAmount;

    public int guitarID;

    public TextMeshProUGUI titleText;
    public UnityEngine.UI.Image guitarImage;
    public UnityEngine.UI.Button damageUpgradeButton;
    public UnityEngine.UI.Button durabilityUpgradeButton;
    [SerializeField] private UnityEngine.UI.Button purchaseButton;
    [SerializeField] private TMP_Text purchaseText;

    private GuitarData guitar;
    private GuitarCollectionManager collection;

    public void Initialize(GuitarData data, GuitarCollectionManager manager)
    {
        guitar = data;
        guitarID = data.guitarID;
        collection = manager;
        damageUpgradeButton.onClick.AddListener(UpgradeDamage);
        durabilityUpgradeButton.onClick.AddListener(UpgradeDurability);
        if (purchaseButton != null) purchaseButton.onClick.AddListener(BuyOrEquip);
        if (titleText != null)
            titleText.text = data.guitarName;
        if (guitarImage != null && data.guitarImage != null)
        {
            guitarImage.sprite = data.guitarImage;
            guitarImage.preserveAspect = true;
        }
        Refresh();
    }

    public void Refresh()
    {
        GuitarProgression progression = MetaManager.GetGuitarProgression(guitarID);
        bool equipped = Services.Save.GetInt("CurrentGuitarID", 1) == guitarID;
        if (purchaseText != null)
            purchaseText.text = progression.unlocked ? (equipped ? "EQUIPPED" : "USE GUITAR")
                : $"UNLOCK FOR {guitar.purchasePrice} CRYSTALS";
        if (purchaseButton != null)
        {
            purchaseButton.interactable = progression.unlocked ? !equipped
                : Services.Save.GetInt("crystals") >= guitar.purchasePrice;
            var rect = (RectTransform)purchaseButton.transform;
            rect.sizeDelta = new Vector2(rect.sizeDelta.x, progression.unlocked ? 140 : 300);
            rect.anchoredPosition = new Vector2(0, progression.unlocked ? 140 : 520);
        }
        currentDamageText.gameObject.SetActive(progression.unlocked);
        currentDurabilityText.gameObject.SetActive(progression.unlocked);
        if (DamageUpgradeAmount != null) DamageUpgradeAmount.gameObject.SetActive(progression.unlocked);
        if (DurabilityUpgradeAmount != null) DurabilityUpgradeAmount.gameObject.SetActive(progression.unlocked);
        damageUpgradeButton.gameObject.SetActive(progression.unlocked);
        durabilityUpgradeButton.gameObject.SetActive(progression.unlocked);
        if (guitarImage != null)
            guitarImage.color = progression.unlocked ? Color.white : new Color(.4f, .4f, .4f, 1);
        currentDamageText.text = $"current damage:{guitar.baseDamage + guitar.damagePerUpgrade * progression.damageLevel:0.##}";
        currentDurabilityText.text = $"current durability:{guitar.maxDurability + guitar.durabilityPerUpgrade * progression.durabilityLevel:0.##}";
        RefreshUpgrade(progression.damageLevel, guitar.damagePerUpgrade,
            DamageUpgradeCost, DamageUpgradeAmount, damageUpgradeButton, progression.unlocked);
        RefreshUpgrade(progression.durabilityLevel, guitar.durabilityPerUpgrade,
            DurabilityUpgradeCost, DurabilityUpgradeAmount, durabilityUpgradeButton, progression.unlocked);
    }

    private void RefreshUpgrade(int level, float amount, TextMeshProUGUI costText,
        TextMeshProUGUI amountText, UnityEngine.UI.Button button, bool unlocked)
    {
        bool maxed = level >= Services.Config.Economy.upgradeMaxLevel;
        int cost = maxed ? 0 : Services.Config.Economy.GetUpgradeCost(level + 1);
        costText.text = maxed ? "MAX" : $"cost :{cost} crystals";
        if (amountText != null)
            amountText.text = maxed ? "" : $"Upgrade bonus +{amount:0.##}";
        button.interactable = unlocked && !maxed && cost > 0 && Services.Save.GetInt("crystals") >= cost;
    }

    public void UpgradeDamage()
    {
        collection.UpgradeDamage(guitarID);
    }

    private void BuyOrEquip()
    {
        collection.BuyOrEquipGuitar(guitar);
    }

    public void UpgradeDurability()
    {
        collection.UpgradeDurability(guitarID);
    }
}
