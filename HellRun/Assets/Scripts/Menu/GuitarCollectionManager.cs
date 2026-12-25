
using System.Collections.Generic;
using UnityEngine;

public class GuitarCollectionManager : MonoBehaviour
{
    private readonly List<GuitarCard> guitarCards = new List<GuitarCard>();

    [SerializeField] private GameObject collectionHolder;

    [SerializeField] private GuitarCard cardPrefab;
    [SerializeField] private List<GuitarData> guitars;
    [SerializeField] private TMPro.TextMeshProUGUI crystalCounterText;
    void Start()
    {
        MetaManager.Initialize();
        foreach (var card in collectionHolder.GetComponentsInChildren<GuitarCard>(true))
            Destroy(card.gameObject);
        foreach (GuitarData guitar in guitars)
        {
            GuitarCard card = Instantiate(cardPrefab, collectionHolder.transform, false);
            card.Initialize(guitar, this);
            guitarCards.Add(card);
        }
        SetCollectionDisplayData();
    }

    public void SetCollectionDisplayData()
    {
        foreach (GuitarCard card in guitarCards)
            card.Refresh();
        if (crystalCounterText != null)
            crystalCounterText.text = Services.Save.GetInt("crystals").ToString();
    }


    public async void UpgradeDamage(int guitarID)
    {
        bool bought = MetaManager.BuyGuitarDamageUpgrade(guitarID);
        SetCollectionDisplayData();
        if (bought) await Services.Save.FlushAsync();
    }

    public async void BuyOrEquipGuitar(GuitarData guitar)
    {
        bool changed = MetaManager.GetGuitarProgression(guitar.guitarID).unlocked
            ? MetaManager.EquipGuitar(guitar.guitarID)
            : MetaManager.BuyGuitar(guitar);
        SetCollectionDisplayData();
        if (changed) await Services.Save.FlushAsync();
    }

    public async void UpgradeDurability(int guitarID)
    {
        bool bought = MetaManager.BuyGuitarDurabilityUpgrade(guitarID);
        SetCollectionDisplayData();
        if (bought) await Services.Save.FlushAsync();
    }

    private void OnEnable()
    {
        Services.Analytics?.ShopOpened("home");
        if (guitarCards.Count > 0)
            SetCollectionDisplayData();
    }
}
