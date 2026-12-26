public readonly struct CardData
{
    public readonly Ability Ability;
    public readonly int Level;
    // Owned ability that forms a fusion with this one.
    public readonly Ability Partner;

    public CardData(Ability ability, int level, Ability partner = null)
    {
        Ability = ability;
        Level = level;
        Partner = partner;
    }
}
