using UnityEngine;

/// <summary>
/// Identifies a combatant's official match team and scenario character category.
/// Garuda and Rajawali are the only public team names.
/// </summary>
public class TeamIdentity : MonoBehaviour
{
    [SerializeField] private GameTeam team = GameTeam.Garuda;
    [SerializeField] private FactionType faction = FactionType.TNI;

    public GameTeam Team => team;
    public FactionType Faction => faction;

    public void SetTeam(GameTeam value)
    {
        team = value;
        // Keep the selected scenario character category compatible with its side.
        if (team == GameTeam.Garuda &&
            faction != FactionType.TNI && faction != FactionType.POLRI)
            faction = FactionType.TNI;
        else if (team == GameTeam.Rajawali &&
                 (faction == FactionType.TNI || faction == FactionType.POLRI))
            faction = FactionType.PemberontakFiktif;
    }

    public void SetFaction(FactionType value)
    {
        faction = value;
        team = (value == FactionType.TNI || value == FactionType.POLRI)
            ? GameTeam.Garuda
            : GameTeam.Rajawali;
    }
}
