using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.UI;

public class SpeedChangeScript : MonoBehaviour
{
	public SnapchatAlternate snpcht;

	public Button ControlButton;

	public SVGImage ControlButtonSprite;

	public Button speedButton;

	public Text speedButtonText;

	public int SpeedSetting = 5;

	private void Start()
	{
		if (Application.platform == RuntimePlatform.Android)
		{
			ControlButton.enabled = false;
			ControlButtonSprite.enabled = false;
		}
		else
		{
			speedButton.gameObject.SetActive(value: false);
		}
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
	}

	public void SpeedButtonClicked()
	{
		SpeedSetting--;
		if (SpeedSetting == 0)
		{
			SpeedSetting = 5;
		}
		speedButtonText.text = SpeedSetting.ToString();
		snpcht.sendSpeedBase = 0.5f + 0.5f * (float)SpeedSetting;
		if (SpeedSetting == 5)
		{
			snpcht.sendSpeedBase = 3f;
		}
	}
}
