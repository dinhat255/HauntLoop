using System;
using System.Collections.Generic;

// Selected hero, weapon and mode. Static, so it survives scene changes.
public static class PlayerLoadout
{
    // Every hero remembers its last weapon.
    private static readonly Dictionary<HeroData, WeaponData> selectedWeapons = new Dictionary<HeroData, WeaponData>();

    private static HeroData selectedHero;

    public static bool IsEndless { get; set; }
    public static HeroData Hero => selectedHero ? selectedHero : HeroDatabase.Instance.heroes[0];
    public static WeaponData Weapon => GetWeapon(Hero);

    public static WeaponData GetWeapon(HeroData hero)
    {
        return selectedWeapons.TryGetValue(hero, out var weapon) ? weapon : hero.weapons[0];
    }

    public static void Select(HeroData hero, WeaponData weapon)
    {
        if (hero.comingSoon || Array.IndexOf(hero.weapons, weapon) < 0) return;
        selectedHero = hero;
        selectedWeapons[hero] = weapon;
    }
}
