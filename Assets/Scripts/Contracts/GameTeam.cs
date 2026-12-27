/// <summary>
/// Official playable team identities shared by combat, match and multiplayer contracts.
/// Numeric values remain stable for compatibility with existing prototype data.
/// </summary>
public enum GameTeam
{
    Garuda = 0,
    Rajawali = 1,

    // Legacy aliases preserve compatibility with earlier prototype scripts.
    Aparat = Garuda,
    KelompokLawan = Rajawali,
    Blue = Garuda,
    Red = Rajawali
}
