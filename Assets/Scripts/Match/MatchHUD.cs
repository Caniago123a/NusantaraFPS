using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Optional lightweight scoreboard display for a TeamDeathmatchManager.
/// Assign the three legacy UGUI Text fields in the Inspector.
/// </summary>
public class MatchHUD : MonoBehaviour
{
    [SerializeField] private TeamDeathmatchManager matchManager;
    [SerializeField] private Text blueScoreText;
    [SerializeField] private Text redScoreText;
    [SerializeField] private Text timerText;
    [SerializeField] private Text resultText;

    public void Configure(TeamDeathmatchManager manager, Text blue, Text red, Text timer, Text result)
    {
        matchManager = manager;
        blueScoreText = blue;
        redScoreText = red;
        timerText = timer;
        resultText = result;
    }

    private void Start()
    {
        if (matchManager == null)
            matchManager = FindObjectOfType<TeamDeathmatchManager>();
        if (matchManager != null)
            matchManager.OnMatchEnded.AddListener(ShowResult);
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
    }

    private void ShowResult(GameTeam winner)
    {
        if (resultText == null) return;
        resultText.text = (int)winner < 0 ? "DRAW" : winner.ToString().ToUpper() + " TEAM WINS";
    }

    private void OnDestroy()
    {
        if (matchManager != null)
            matchManager.OnMatchEnded.RemoveListener(ShowResult);
    }
}
