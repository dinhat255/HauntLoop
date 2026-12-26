using UnityEngine;
using UnityEngine.UI;

// Picture behind the menu. The moving parts are played by the Animator.
public class TitleBackground : MonoBehaviour
{
    [SerializeField] private GameObject titlePicture;
    [SerializeField] private GameObject logo;
    [SerializeField] private GameObject heroPicture;
    [Tooltip("Pictures that get darker behind text")]
    [SerializeField] private Image[] pictures;
    [SerializeField] private Color darkColor;

    public void Show(MenuPage page)
    {
        titlePicture.SetActive(page != MenuPage.Heroes);
        heroPicture.SetActive(page == MenuPage.Heroes);
        logo.SetActive(page == MenuPage.Title);
        foreach (var picture in pictures) picture.color = page == MenuPage.Title ? Color.white : darkColor;
    }
}
