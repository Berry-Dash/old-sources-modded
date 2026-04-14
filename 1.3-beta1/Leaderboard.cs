using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Leaderboard : MonoBehaviour
{
    public Button backButton;

    public Button leaderboardsButton;

    private void Awake()
    {
        leaderboardsButton.onClick.AddListener(LeaderboardsButton);
        backButton.onClick.AddListener(BackButton);
    }

    private void LeaderboardsButton()
    {
        Application.OpenURL("https://games.lncvrt.xyz/game/berry-dash/leaderboards");
    }

    private void BackButton()
    {
        SceneManager.LoadScene("Menu");
    }
}
