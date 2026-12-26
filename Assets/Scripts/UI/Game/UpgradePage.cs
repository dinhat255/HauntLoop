using System.Collections;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(UIPage))]
public class UpgradePage : MonoBehaviour
{
    [SerializeField] private GameManager game;
    [SerializeField] private PlayerCombat player;
    [SerializeField] private TMP_Text header;
    [SerializeField] private UpgradeCard[] cards;

    private UIPage page;
    private bool isPicking;

    private void Awake()
    {
        page = GetComponent<UIPage>();
    }

    public void Open()
    {
        isPicking = false;
        page.Open();
        header.text = player.IsChoosingRelic ? "PICK A RELIC" : "LEVEL " + player.CurrentLevel;
        for (int i = 0; i < cards.Length; i++) cards[i].Show(player.GetCard(i), i);
    }

    // Also called by the buttons of the cards.
    public void Pick(int slot)
    {
        if (page.IsReady && !isPicking) StartCoroutine(HideCards(slot));
    }

    private IEnumerator HideCards(int slot)
    {
        isPicking = true;
        for (int i = 0; i < cards.Length; i++) cards[i].Hide(i == slot);
        for (float time = 0; time < UpgradeCard.HideTime; time += UnscaledTime.DeltaTime) yield return null;
        game.ChooseUpgrade(slot);
    }
}
