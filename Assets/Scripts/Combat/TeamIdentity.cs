using System;
using UnityEngine;

/// <summary>
/// Identifies a combatant's official match team and scenario character category.
/// Garuda and Rajawali are the only public team names.
/// Team changes received from multiplayer must still be authorized by the
/// trusted match host/server; these local guards are not an authority boundary.
/// </summary>
public class TeamIdentity : MonoBehaviour
{
    [SerializeField] private GameTeam team = GameTeam.Garuda;
    [SerializeField] private FactionType faction = FactionType.TNI;

    public GameTeam Team => team;
    public FactionType Faction => faction;

    public void SetTeam(GameTeam value)
    {
        if (value != GameTeam.Garuda && value != GameTeam.Rajawali)
            throw new ArgumentOutOfRangeException(nameof(value), "Tim pertandingan tidak dikenal.");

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
        if (!Enum.IsDefined(typeof(FactionType), value))
            throw new ArgumentOutOfRangeException(nameof(value), "Kategori faksi tidak dikenal.");

        faction = value;
        team = (value == FactionType.TNI || value == FactionType.POLRI)
            ? GameTeam.Garuda
            : GameTeam.Rajawali;
    }
}
