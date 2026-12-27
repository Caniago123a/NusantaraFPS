using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Displays the live local TDM scoreboard and a match-end result overlay.
/// Online results must be supplied by a trusted server.
/// </summary>
public class MatchHUD : MonoBehaviour
{
    [SerializeField] private TeamDeathmatchManager matchManager;
    [SerializeField] private Text blueScoreText;
    [SerializeField] private Text redScoreText;
    [SerializeField] private Text timerText;
    [SerializeField] private Text resultText;
    [SerializeField] private Text finalScoreText;
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private TeamIdentity localPlayerIdentity;
    [SerializeField] private Text localStatsText;
    [SerializeField] private Text resultStatsText;

    public void Configure(TeamDeathmatchManager manager, Text blue, Text red, Text timer,
        Text result, Text finalScore, GameObject panel, TeamIdentity localIdentity,
        Text stats, Text resultStats)
    {
        matchManager = manager;
        blueScoreText = blue;
        redScoreText = red;
        timerText = timer;
        resultText = result;
        finalScoreText = finalScore;
        resultPanel = panel;
        localPlayerIdentity = localIdentity;
        localStatsText = stats;
        resultStatsText = resultStats;
        if (resultPanel != null) resultPanel.SetActive(false);
    }

    private void Start()
    {
        if (matchManager == null)
            matchManager = FindObjectOfType<TeamDeathmatchManager>();
        if (matchManager != null)
        {
            matchManager.OnMatchEnded.AddListener(ShowResult);
            if (matchManager.IsFinished)
                ShowResult(GetWinnerFromCurrentScore());
        }
        Refresh();
    }

    private void Update()
    {
        Refresh();
    }

    private void Refresh()
    {
        if (matchManager == null) return;
        if (blueScoreText != null) blueScoreText.text = "GARUDA  " + matchManager.GarudaScore;
        if (redScoreText != null) redScoreText.text = "RAJAWALI  " + matchManager.RajawaliScore;
        if (timerText != null) timerText.text = matchManager.GetFormattedTime();
        if (localStatsText != null)
        {
            TeamDeathmatchManager.PlayerMatchStats stats = matchManager.GetPlayerStats(localPlayerIdentity);
            localStatsText.text = "K  " + stats.kills + "    D  " + stats.deaths + "    A  " + stats.assists;
        }
    }

    private void ShowResult(GameTeam winner)
    {
        if (resultPanel != null) resultPanel.SetActive(true);
        if (resultText != null)
        {
            if ((int)winner < 0)
                resultText.text = "PERTANDINGAN SERI";
            else
                resultText.text = winner == GameTeam.Garuda ? "GARUDA MENANG" : "RAJAWALI MENANG";
        }
        if (finalScoreText != null && matchManager != null)
            finalScoreText.text = "GARUDA  " + matchManager.GarudaScore +
                "     -     " + matchManager.RajawaliScore + "  RAJAWALI";

        if (resultStatsText != null && matchManager != null)
        {
            TeamDeathmatchManager.PlayerMatchStats stats = matchManager.GetPlayerStats(localPlayerIdentity);
            resultStatsText.text = "STATISTIKMU   KILL " + stats.kills +
                "   DEATH " + stats.deaths + "   ASSIST " + stats.assists;
        }
    }

    private GameTeam GetWinnerFromCurrentScore()
    {
        if (matchManager == null || matchManager.GarudaScore == matchManager.RajawaliScore)
            return (GameTeam)(-1);
        return matchManager.GarudaScore > matchManager.RajawaliScore
            ? GameTeam.Garuda : GameTeam.Rajawali;
    }

    private void OnDestroy()
    {
        if (matchManager != null)
            matchManager.OnMatchEnded.RemoveListener(ShowResult);
    }
}
