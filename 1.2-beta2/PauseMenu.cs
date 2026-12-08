using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
	private GameObject pauseMenuObj;

	private void Start()
	{
		pauseMenuObj = GameObject.Find("Canvas/PauseMenu");
		GameObject gameObject = GameObject.Find("Canvas/PauseMenu/ReturnToMenu");
		GameObject gameObject2 = GameObject.Find("Canvas/PauseMenu/ReturnToMenu");
		GameObject gameObject3 = GameObject.Find("Canvas/PauseMenu/ReturnToMenu");
		Button component = gameObject.GetComponent<Button>();
		Button component2 = gameObject2.GetComponent<Button>();
		Button component3 = gameObject3.GetComponent<Button>();
		component.onClick.AddListener(MenuClick);
		component2.onClick.AddListener(TogglePauseMenu);
		component3.onClick.AddListener(SettingsClick);
	}

	public void TogglePauseMenu()
	{
		pauseMenuObj.SetActive(value: false);
	}

	private void MenuClick()
	{
		SceneManager.LoadScene("Game");
	}

	private void SettingsClick()
	{
		pauseMenuObj.SetActive(!pauseMenuObj.activeSelf);
	}
}
