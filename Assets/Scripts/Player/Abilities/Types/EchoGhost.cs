using UnityEngine;

// Still image of the player that repeats an attack.
public class EchoGhost : MonoBehaviour
{
    [SerializeField] private SpriteRenderer body;
    [SerializeField] private SpriteRenderer weapon;
    [SerializeField] private SpriteRenderer arm;

    public void Show(HeldWeapon player)
    {
        transform.position = player.Body.transform.position;
        CopySprite(player.Body, body);
        CopySprite(player.Weapon, weapon);
        CopySprite(player.Arm, arm);
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    private static void CopySprite(SpriteRenderer source, SpriteRenderer copy)
    {
        copy.sprite = source.sprite;
        copy.flipX = source.flipX;
        copy.transform.position = source.transform.position;
    }
}
