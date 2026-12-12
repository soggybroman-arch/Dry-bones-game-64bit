using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManage : MonoBehaviour
{
	public TextMeshProUGUI txt;

	public static float SendSpeed;

	public static int currentmsg;

	private bool RealGame;

	private bool quitting;

	public GameObject quitPage;

	public bool StartScreen;

	public bool Windowed;

	public GameObject Story;

	public bool JustChanged;

	private void Start()
	{
		if (StartScreen)
		{
			MonoBehaviour.print("AAAFA");
			ScreenFit.Set(515, 960, fullscreen: false);
			RealGame = true;
			if (RealGame)
			{
				currentmsg = 0;
			}
		}
	}

	private void Update()
	{
		// On phones the back button first closes an open video or the extras menu.
		bool escape = Input.GetKeyDown(KeyCode.Escape) && (quitting || !PhoneExtras.ConsumeBack());
		if (escape)
		{
			MonoBehaviour.print(quitting);
		}
		if (escape && quitting)
		{
			quitPage.SetActive(value: false);
			quitting = false;
			JustChanged = true;
		}
		if (escape && !quitting && !JustChanged)
		{
			quitting = true;
			quitPage.SetActive(value: true);
		}
		if (quitting)
		{
			Time.timeScale = 0f;
		}
		else
		{
			Time.timeScale = 1f;
		}
		JustChanged = false;
	}

	public void CheckWindowMode()
	{
		if (PlayerPrefs.GetInt("windowed") == 0)
		{
			ScreenFit.Set(515, 960, fullscreen: true);
			Windowed = true;
		}
		if (PlayerPrefs.GetInt("windowed") == 1)
		{
			ScreenFit.Set(515, 960, fullscreen: false);
			Windowed = false;
			Data.window = 0;
		}
	}

	public void WindowMode()
	{
		if (PlayerPrefs.GetInt("windowed") == 0)
		{
			ScreenFit.Set(515, 960, fullscreen: true);
			PlayerPrefs.SetInt("windowed", 1);
			Windowed = true;
		}
		if (PlayerPrefs.GetInt("windowed") == 1)
		{
			ScreenFit.Set(515, 960, fullscreen: false);
			PlayerPrefs.SetInt("windowed", 0);
			Windowed = false;
		}
	}

	public void Speed3()
	{
		SendSpeed = 0.5f;
		GetComponent<AudioSource>().Play();
		Story.SetActive(value: true);
	}

	public void CancelQuit()
	{
		quitting = false;
		quitPage.SetActive(value: false);
	}

	public void Quit()
	{
		Application.Quit();
	}

	public void Speed2()
	{
		SendSpeed = 1.2f;
		GetComponent<AudioSource>().Play();
		Story.SetActive(value: true);
	}

	public void Speed1()
	{
		SendSpeed = 3f;
		GetComponent<AudioSource>().Play();
		Story.SetActive(value: true);
	}

	public void MainGame()
	{
		SendSpeed = 3f;
		GetComponent<AudioSource>().Play();
		Story.SetActive(value: true);
	}

	public void FastMode()
	{
		GetComponent<AudioSource>().Play();
		GetComponent<Animator>().Play("SpeedChoose");
	}

	public void FastText()
	{
		txt.text = "BETA: Mario wakes up to 20 unread messages. Receive personal messages from Bowser and Peach.";
	}

	public void MXP()
	{
		txt.text = "BETA: All modes in one! Press the esc key during gameplay to switch to a different mode.";
	}

	public void RealText()
	{
		txt.text = "Beta gameplay mode";
	}

	public void RealMode()
	{
		GetComponent<AudioSource>().Play();
		SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 2);
	}

	public void StartGame()
	{
		GetComponent<AudioSource>().Play();
		PlayerPrefs.SetInt("mode", 4);
		SceneManager.LoadScene("game and phone moddable");
	}
}
