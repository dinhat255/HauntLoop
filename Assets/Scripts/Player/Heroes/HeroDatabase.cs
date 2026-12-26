using UnityEngine;

// All heroes in the order of the hero select page. The first one is the default.
[CreateAssetMenu(menuName = "HauntLoop/Hero Database")]
public class HeroDatabase : ScriptableObject
{
    private static HeroDatabase instance;

    public HeroData[] heroes;

    public static HeroDatabase Instance
    {
        get
        {
            if (!instance) instance = Resources.Load<HeroDatabase>("Heroes");
            return instance;
        }
    }
}
