using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;

[System.Serializable]
public class MatchEndedEvent : UnityEvent<GameTeam> { }

/// <summary>
/// Small team-deathmatch rules core. Call RegisterElimination when a team
/// member is eliminated; the manager handles score limit and match timer.
/// </summary>
public class TeamDeathmatchManager : MonoBehaviour, ICombatMatchState
{
    [System.Serializable]
    public struct PlayerMatchStats
    {
        public int kills;
        public int deaths;
        public int assists;
    }

    private sealed class DamageContribution
    {
        public TeamIdentity attacker;
        public float lastDamageTime;
    }

    private readonly Dictionary<TeamIdentity, PlayerMatchStats> playerStats =
        new Dictionary<TeamIdentity, PlayerMatchStats>();
    private readonly Dictionary<TeamIdentity, List<DamageContribution>> damageByVictim =
        new Dictionary<TeamIdentity, List<DamageContribution>>();
    // One elimination per victim life; cleared only when that player respawns.
    private readonly HashSet<TeamIdentity> eliminatedThisLife = new HashSet<TeamIdentity>();
    [SerializeField, Min(1f)] private float assistWindowSeconds = 10f;
    [SerializeField, Min(30f)] private float matchDurationSeconds = 300f;
    [SerializeField, Min(1)] private int scoreLimit = 20;
    [SerializeField] private MatchEndedEvent onMatchEnded = new MatchEndedEvent();

    public int BlueScore { get; private set; }
    public int RedScore { get; private set; }
    public int GarudaScore => BlueScore;
    public int RajawaliScore => RedScore;
    public int AparatScore => BlueScore;
    public int KelompokLawanScore => RedScore;
    public float TimeRemaining { get; private set; }
    public bool IsRunning { get; private set; }
    public bool IsFinished { get; private set; }
    public MatchEndedEvent OnMatchEnded => onMatchEnded;

    /// <summary>Returns local match-only stats; persistent/online stats belong to the trusted backend.</summary>
    public PlayerMatchStats GetPlayerStats(TeamIdentity player)
    {
        if (player == null || !playerStats.TryGetValue(player, out PlayerMatchStats stats))
            return default;
        return stats;
    }

    /// <summary>Records valid opposing-team damage for local assist attribution.</summary>
    public void RegisterPlayerDamage(TeamIdentity attacker, TeamIdentity victim)
    {
        if (!IsRunning || IsFinished || attacker == null || victim == null ||
            attacker == victim || attacker.Team == victim.Team)
            return;

        if (!damageByVictim.TryGetValue(victim, out List<DamageContribution> contributions))
        {
            contributions = new List<DamageContribution>();
            damageByVictim.Add(victim, contributions);
        }

        for (int i = 0; i < contributions.Count; i++)
        {
            if (contributions[i].attacker == attacker)
            {
                contributions[i].lastDamageTime = Time.time;
                return;
            }
        }

        contributions.Add(new DamageContribution
        {
            attacker = attacker,
            lastDamageTime = Time.time
        });
    }

    /// <summary>
    /// Records one player elimination, including local kill/death/assist stats,
    /// then delegates team scoring to the existing TDM rule.
    /// </summary>
    public void RegisterPlayerElimination(TeamIdentity attacker, TeamIdentity victim)
    {
        if (!IsRunning || IsFinished || victim == null || !eliminatedThisLife.Add(victim))
            return;

        PlayerMatchStats victimStats = GetPlayerStats(victim);
        victimStats.deaths++;
        playerStats[victim] = victimStats;

        if (attacker != null && attacker != victim && attacker.Team != victim.Team)
        {
            PlayerMatchStats attackerStats = GetPlayerStats(attacker);
            attackerStats.kills++;
            playerStats[attacker] = attackerStats;

            if (damageByVictim.TryGetValue(victim, out List<DamageContribution> contributions))
            {
                for (int i = 0; i < contributions.Count; i++)
                {
                    DamageContribution contribution = contributions[i];
                    if (contribution.attacker == null || contribution.attacker == attacker ||
                        contribution.attacker.Team != attacker.Team ||
                        Time.time - contribution.lastDamageTime > Mathf.Max(1f, assistWindowSeconds))
                        continue;

                    PlayerMatchStats assistStats = GetPlayerStats(contribution.attacker);
                    assistStats.assists++;
                    playerStats[contribution.attacker] = assistStats;
                }
            }
        }

        damageByVictim.Remove(victim);
        AwardTeamScore(attacker, victim);
    }

    /// <summary>Re-arms elimination tracking for a player after a valid respawn.</summary>
    public void RegisterPlayerRespawned(TeamIdentity player)
    {
        if (player == null) return;
        eliminatedThisLife.Remove(player);
        damageByVictim.Remove(player);
    }

    private void Start()
    {
        BeginMatch();
    }

    private void Update()
    {
        if (!IsRunning || IsFinished) return;
        TimeRemaining = Mathf.Max(0f, TimeRemaining - Time.deltaTime);
        if (TimeRemaining <= 0f)
            FinishMatch();
    }

    public void BeginMatch()
    {
        BlueScore = 0;
        RedScore = 0;
        TimeRemaining = Mathf.Max(30f, matchDurationSeconds);
        IsFinished = false;
        IsRunning = true;
        playerStats.Clear();
        damageByVictim.Clear();
        eliminatedThisLife.Clear();
    }

    public void RegisterElimination(TeamIdentity attacker, TeamIdentity victim)
    {
        // Preserve the legacy entry point while keeping score and local K/D/A
        // on one idempotent elimination path.
        RegisterPlayerElimination(attacker, victim);
    }

    private void AwardTeamScore(TeamIdentity attacker, TeamIdentity victim)
    {
        if (!IsRunning || IsFinished || attacker == null || victim == null ||
            attacker.Team == victim.Team) return;

        if (attacker.Team == GameTeam.Garuda) BlueScore++;
        else if (attacker.Team == GameTeam.Rajawali) RedScore++;
        else return;

        if (BlueScore >= Mathf.Max(1, scoreLimit) || RedScore >= Mathf.Max(1, scoreLimit))
            FinishMatch();
    }

    public string GetFormattedTime()
    {
        int totalSeconds = Mathf.CeilToInt(TimeRemaining);
        return (totalSeconds / 60).ToString("00") + ":" + (totalSeconds % 60).ToString("00");
    }

    private void FinishMatch()
    {
        if (IsFinished) return;
        IsRunning = false;
        IsFinished = true;
        GameTeam winner = BlueScore == RedScore
            ? (GameTeam)(-1)
            : (BlueScore > RedScore ? GameTeam.Garuda : GameTeam.Rajawali);
        onMatchEnded?.Invoke(winner);
    }
}
