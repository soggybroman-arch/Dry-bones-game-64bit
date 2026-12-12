using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TitleScreenScript : MonoBehaviour
{
	public Animator anim;

	public GameObject SettingsHolder;

	public GameObject DifficultyHolder;

	public int StartLove;

	public TMP_InputField SlideLove;

	public int StartPurity;

	public TMP_InputField SlidePurity;

	public int StartPath;

	public TMP_InputField SlidePath;

	public int StartMessage;

	public TMP_InputField SlideMessage;

	public TMP_Text DifficultyButtonText;

	public TextMesh Story;

	public Image BackgroundImage;

	public bool IsHard;

	public GameObject GraphicsHolder;

	public GameObject StoryHolder;

	public GameObject GalleryHolder;

	public GameObject DifficultyButtonHolder;

	private void Start()
	{
		anim.Play("Disclaimer");
		ScreenFit.Set(640, 960, fullscreen: false);
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
		DifficultyButtonHolder.SetActive(value: false);
		StartLove = int.Parse(SlideLove.text);
		StartPath = int.Parse(SlidePath.text);
		StartPurity = int.Parse(SlidePurity.text);
		StartMessage = int.Parse(SlideMessage.text);
		SettingsHolder.name = "StartValues," + StartPath + "," + StartMessage + "," + StartLove + "," + StartPurity;
		DifficultyHolder.name = "Difficulty," + IsHard;
	}

	public void Exit()
	{
		Application.Quit();
	}

	public void Accept()
	{
		anim.Play("MainMenu");
	}

	public void ShowStory()
	{
		anim.Play("Story");
	}

	public void StartGame()
	{
		SceneManager.LoadScene("Game and phone moddable");
	}

	public void ToggleGraphicsOptions()
	{
		GraphicsHolder.SetActive(!GraphicsHolder.activeInHierarchy);
		StoryHolder.SetActive(value: false);
		GalleryHolder.SetActive(!GraphicsHolder.activeInHierarchy);
	}

	public void ToggleStoryOptions()
	{
		StoryHolder.SetActive(!StoryHolder.activeInHierarchy);
		GraphicsHolder.SetActive(value: false);
		GalleryHolder.SetActive(!StoryHolder.activeInHierarchy);
	}

	public void ToggleDifficulty()
	{
		IsHard = !IsHard;
		if (!IsHard)
		{
			DifficultyButtonText.text = "Difficulty: Normal";
		}
		else
		{
			DifficultyButtonText.text = "Difficulty: Hard";
		}
	}

	public void UnlockGallery()
	{
		PlayerPrefs.SetString("Unlock", "A111111111111111111111");
	}
}
