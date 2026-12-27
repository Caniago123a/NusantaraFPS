using UnityEngine;

/// <summary>
/// Minimal health contract consumed by combat code without depending on the
/// Player assembly. PlayerHealth implements this interface.
/// </summary>
public interface ICombatantHealth
{
    bool IsDead { get; }
    void TakeDamage(int amount, TeamIdentity attacker);
}

/// <summary>
/// Damageable non-player combat target contract.
/// </summary>
public interface ICombatDamageable
{
    void TakeDamage(int amount, TeamIdentity attacker);
}

/// <summary>
/// Local match-state/statistics contract. The Match assembly supplies the
/// implementation; combat code never references the Match assembly directly.
/// </summary>
public interface ICombatMatchState
{
    bool IsRunning { get; }
    bool IsFinished { get; }
    void RegisterPlayerDamage(TeamIdentity attacker, TeamIdentity victim);
    void RegisterPlayerElimination(TeamIdentity attacker, TeamIdentity victim);
    void RegisterPlayerRespawned(TeamIdentity player);
}

/// <summary>
/// Unity component lookup helpers for interface-based combat boundaries.
/// Match-state discovery fails closed when multiple active candidates exist;
/// choosing an arbitrary manager could route combat statistics to the wrong match.
/// </summary>
public static class CombatInterfaceLookup
{
    public static T FindInParents<T>(Component source) where T : class
    {
        if (source == null) return null;

        MonoBehaviour[] behaviours = source.GetComponentsInParent<MonoBehaviour>(true);
        for (int i = 0; i < behaviours.Length; i++)
        {
            if (behaviours[i] is T match)
                return match;
        }

        return null;
    }

    public static T FindFirst<T>() where T : class
    {
        return FindUnique<T>(Object.FindObjectsOfType<MonoBehaviour>());
    }

    /// <summary>
    /// Returns the only matching component in a supplied snapshot. Exposed
    /// separately so uniqueness behavior can be tested without scene-global state.
    /// </summary>
    public static T FindUnique<T>(MonoBehaviour[] behaviours) where T : class
    {
        if (behaviours == null)
            return null;

        T candidate = null;
        for (int i = 0; i < behaviours.Length; i++)
        {
            if (behaviours[i] == null || !behaviours[i].isActiveAndEnabled || !(behaviours[i] is T match))
                continue;

            if (candidate != null)
                return null;

            candidate = match;
        }

        return candidate;
    }
}
