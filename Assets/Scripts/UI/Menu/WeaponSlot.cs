using System;
using UnityEngine;
using UnityEngine.UI;

public class WeaponSlot : MonoBehaviour
{
    private const int JumpHeight = 2;
    private const float JumpTime = 0.1f;

    [SerializeField] private Button button;
    [SerializeField] private RectTransform content;
    [SerializeField] private Image icon;
    [SerializeField] private GameObject questionMark;

    private float jumpTimer;
    private bool isEquipped;

    public WeaponData Weapon { get; private set; }

    public event Action<WeaponSlot> Clicked;

    private void Awake()
    {
        button.onClick.AddListener(() => Clicked?.Invoke(this));
    }

    private void Update()
    {
        jumpTimer -= UnscaledTime.DeltaTime;
        content.anchoredPosition = jumpTimer > 0 ? Vector2.up * JumpHeight : Vector2.zero;
    }

    // Without a weapon the slot is locked.
    public void Show(WeaponData weapon, bool equipped)
    {
        if (equipped && !isEquipped) jumpTimer = JumpTime;
        Weapon = weapon;
        isEquipped = equipped;
        icon.enabled = weapon;
        button.interactable = weapon;
        questionMark.SetActive(!weapon);
        if (!weapon) return;
        icon.sprite = weapon.icon;
        icon.color = equipped ? Color.white : Color.gray;
        var colors = button.colors;
        colors.normalColor = equipped ? UIColors.Highlight : UIColors.TextDisabled;
        colors.highlightedColor = equipped ? UIColors.Highlight : UIColors.Text;
        button.colors = colors;
    }
}
