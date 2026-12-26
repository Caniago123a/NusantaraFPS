using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class MatchEndedEvent : UnityEvent<GameTeam> { }

/// <summary>
/// Small team-deathmatch rules core. Call RegisterElimination when a team
/// member is eliminated; the manager handles score limit and match timer.
/// </summary>
public class TeamDeathmatchManager : MonoBehaviour
{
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
    }

    public void RegisterElimination(TeamIdentity attacker, TeamIdentity victim)
    {
        if (!IsRunning || IsFinished || attacker == null || victim == null) return;
        if (attacker.Team == victim.Team) return;

        if (attacker.Team == GameTeam.Garuda) BlueScore++;
        else if (attacker.Team == GameTeam.Rajawali) RedScore++;
        else return;

        if (BlueScore >= scoreLimit || RedScore >= scoreLimit)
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
