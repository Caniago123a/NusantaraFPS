using UnityEngine;

/// <summary>
/// Identifies a combatant's side and selected scenario faction.
/// Faction selection is descriptive game data; it does not imply endorsement.
/// </summary>
public class TeamIdentity : MonoBehaviour
{
    [SerializeField] private GameTeam team = GameTeam.Aparat;
    [SerializeField] private FactionType faction = FactionType.TNI;

    public GameTeam Team => team;
    public FactionType Faction => faction;

    public void SetTeam(GameTeam value)
    {
        team = value;
        // Keep the faction compatible with the selected side.
        if (team == GameTeam.Aparat &&
            faction != FactionType.TNI && faction != FactionType.POLRI)
            faction = FactionType.TNI;
        else if (team == GameTeam.KelompokLawan &&
                 (faction == FactionType.TNI || faction == FactionType.POLRI))
            faction = FactionType.PemberontakFiktif;
    }

    public void SetFaction(FactionType value)
    {
        faction = value;
        team = (value == FactionType.TNI || value == FactionType.POLRI)
            ? GameTeam.Aparat
            : GameTeam.KelompokLawan;
    }
}
