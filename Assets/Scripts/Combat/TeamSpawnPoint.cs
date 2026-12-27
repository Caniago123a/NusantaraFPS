using System;
using UnityEngine;

/// <summary>
/// Marks a transform as a respawn location for one official match team.
/// Place these markers in safe, walkable areas of the scene.
/// </summary>
public class TeamSpawnPoint : MonoBehaviour
{
    [SerializeField] private GameTeam team = GameTeam.Garuda;

    public GameTeam Team => team;

    public void SetTeam(GameTeam value)
    {
        if (value != GameTeam.Garuda && value != GameTeam.Rajawali)
            throw new ArgumentOutOfRangeException(nameof(value), value, "Tim spawn tidak dikenal.");

        team = value;
    }
}
