using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class ScreenOptions : MonoBehaviour
{
	public DropdownField QualitySelect;

	private void Start()
	{
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
		if (Screen.fullScreen)
		{
			PlayerPrefs.SetInt("windowed", 0);
		}
		else
		{
			PlayerPrefs.SetInt("windowed", 1);
		}
	}

	public void ChangeGraphics()
	{
		QualitySettings.SetQualityLevel(QualitySelect.index, applyExpensiveChanges: true);
	}

	public void ToggleWindowed()
	{
		Screen.fullScreen = !Screen.fullScreen;
	}

	public void ResetScreenSize()
	{
		if (Screen.fullScreen)
		{
			return;
		}
		if (SceneManager.GetActiveScene().name == "TitleScreen 2")
		{
			ScreenFit.Set(640, 960, Screen.fullScreen);
			return;
		}
		if (PlayerPrefs.GetInt("Mode") == 1)
		{
			ScreenFit.Set(510, 960, Screen.fullScreen);
		}
		if (PlayerPrefs.GetInt("Mode") == 2)
		{
			ScreenFit.Set(1280, 720, Screen.fullScreen);
		}
		if (PlayerPrefs.GetInt("Mode") == 3)
		{
			ScreenFit.Set(510, 960, Screen.fullScreen);
		}
		if (PlayerPrefs.GetInt("Mode") == 4)
		{
			ScreenFit.Set(1280, 720, Screen.fullScreen);
		}
	}
}
