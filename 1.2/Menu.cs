using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Menu : MonoBehaviour
{
	public GameObject exitObj;

	public Button playBtn;

	public Button settingsBtn;

	public Button accountBtn;

	public Button leaderboardBtn;

	private void Awake()
	{
		Button component = GameObject.Find("Canvas/ExitButton").GetComponent<Button>();
		if (!Application.isMobilePlatform)
		{
			component.onClick.AddListener(ExitClick);
		}
		else
		{
			Object.Destroy(exitObj);
		}
		GameObject.Find("Canvas/PlayButton").GetComponent<Button>().onClick.AddListener(PlayClick);
		GameObject.Find("Canvas/SettingsButton").GetComponent<Button>().onClick.AddListener(SettingsClick);
		GameObject.Find("Canvas/AccountButton").GetComponent<Button>().onClick.AddListener(AccountClick);
		GameObject.Find("Canvas/LeaderboardButton").GetComponent<Button>().onClick.AddListener(LeaderboardClick);
	}

	private void PlayClick()
	{
		SceneManager.LoadScene("Game");
	}

	private void SettingsClick()
	{
		SceneManager.LoadScene("Settings");
	}

	private void AccountClick()
	{
		SceneManager.LoadScene("Account");
	}

	private void LeaderboardClick()
	{
		SceneManager.LoadScene("Leaderboard");
	}

	private void ExitClick()
	{
		Application.Quit();
	}
}
