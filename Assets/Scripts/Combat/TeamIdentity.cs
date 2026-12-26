using UnityEngine;

public class TeamIdentity : MonoBehaviour
{
    [SerializeField] private GameTeam team = GameTeam.Blue;
    public GameTeam Team => team;

    public void SetTeam(GameTeam value)
    {
        team = value;
    }
}
