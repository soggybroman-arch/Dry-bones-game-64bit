using UnityEngine;
using UnityEngine.UI;

public class AnimatorModCommunications : MonoBehaviour
{
	public GameObject ModCommunicator;

	public GameObject[] sextObjects;

	public GameObject[] gameplayObjects;

	public GameObject[] povObjects;

	public Animator peachAnim;

	public RuntimeAnimatorController sextController;

	public RuntimeAnimatorController povController;

	public Camera sextCam;

	public RectTransform sextCanvas;

	public Camera povCam;

	public RectTransform povCanvas;

	public Camera rendertexturecam;

	public RectTransform msgTxt;

	public GameObject renderQuad2;

	public CanvasScaler rendertexcanvas;

	private bool windowed;

	public int Mode;

	public GameObject BackButton;

	public SnapchatAlternate snap;

	public AutoFace auto;

	public string herMood;

	public int mood;

	public float arousal;

	public float pleasure;

	public float anger;

	public string RecievedMessage;

	public string[] RecieveMessageParts;

	public GameObject twitterHolder;

	public Twitter twitter;

	public string PrincessName;

	public string HeroName;

	public string BullyName;

	public string MobName;

	public string OtherName;

	private void Start()
	{
		ModCommunicator = GameObject.FindWithTag("GrandMasterObject");
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
		switch (ModCommunicator.name)
		{
		case "GameMode: 1":
			ModCommunicator.name = "done";
			SextMode();
			return;
		case "GameMode: 2":
			ModCommunicator.name = "done";
			if (Application.platform == RuntimePlatform.Android)
			{
				SextMode();
			}
			else
			{
				GameplayMode();
			}
			return;
		case "GameMode: 3":
			ModCommunicator.name = "done";
			povMode();
			return;
		case "GameMode: 4":
			ModCommunicator.name = "done";
			if (Application.platform == RuntimePlatform.Android)
			{
				SextMode();
			}
			else
			{
				GameAndSextMode();
			}
			return;
		case "ScrollDown":
			ModCommunicator.name = "done";
			snap.ScrollDown();
			twitter.ScrollDown();
			return;
		case "ScrollUp":
			ModCommunicator.name = "done";
			snap.ScrollUp();
			twitter.ScrollUp();
			return;
		}
		if (ModCommunicator.name.StartsWith("POV Update:"))
		{
			MonoBehaviour.print("CheckName Char Completed");
			RecievedMessage = ModCommunicator.name;
			RecieveMessageParts = ModCommunicator.name.Split(","[0]);
			RecieveMessageParts[0] = RecieveMessageParts[0].Split(":"[0])[1];
			auto.mood = int.Parse(RecieveMessageParts[0]);
			mood = int.Parse(RecieveMessageParts[0]);
			auto.herMood = RecieveMessageParts[1];
			herMood = RecieveMessageParts[1];
			arousal = int.Parse(RecieveMessageParts[2]);
			pleasure = int.Parse(RecieveMessageParts[3]);
			anger = int.Parse(RecieveMessageParts[4]);
		}
	}

	[ContextMenu("Sext Mode")]
	public void SextMode()
	{
		Mode = 1;
		PlayerPrefs.SetInt("Mode", 1);
		peachAnim.Play("DefaultPositions");
		BackButton.SetActive(value: true);
		peachAnim.Rebind();
		peachAnim.enabled = true;
		peachAnim.runtimeAnimatorController = sextController;
		ScreenFit.Set(510, 960, windowed);
		MonoBehaviour.print("slim rez");
		GameObject[] array = povObjects;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(value: false);
		}
		array = sextObjects;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(value: true);
		}
		sextCam.rect = new Rect(-0.04f, 0f, 1f, 1f);
		sextCanvas.transform.position = new Vector3(43.93f, 3.65f, -6.7487f);
		rendertexturecam.rect = new Rect(0f, 0f, 1.24f, 1f);
		msgTxt.transform.position = new Vector3(34.348f, 8.8f, 0f);
		twitterHolder.SetActive(value: true);
		rendertexcanvas.scaleFactor = 2f;
		peachAnim.runtimeAnimatorController = sextController;
	}

	[ContextMenu("Gameplay Mode")]
	public void GameplayMode()
	{
		Mode = 2;
		PlayerPrefs.SetInt("Mode", 2);
		ScreenFit.Set(1280, 720, windowed);
		peachAnim.Play("DefaultPositions");
		BackButton.SetActive(value: true);
		peachAnim.Rebind();
		peachAnim.enabled = true;
		peachAnim.runtimeAnimatorController = sextController;
		MonoBehaviour.print("wide rez");
		GameObject[] array = povObjects;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(value: false);
		}
		array = sextObjects;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(value: true);
		}
		sextCam.rect = new Rect(-0.04f, 0f, 1f, 1f);
		sextCanvas.position = new Vector3(43.93f, 3.62f, 0f);
		rendertexturecam.rect = new Rect(0f, 0f, 0.32f, 1f);
		msgTxt.transform.position = new Vector3(34.348f, 8.8f, 0f);
		twitterHolder.SetActive(value: true);
		rendertexcanvas.scaleFactor = 1.05f;
	}

	[ContextMenu("Pov Mode")]
	public void povMode()
	{
		Mode = 3;
		PlayerPrefs.SetInt("Mode", 3);
		peachAnim.Play("DefaultPositions");
		BackButton.SetActive(value: true);
		peachAnim.Rebind();
		peachAnim.enabled = true;
		peachAnim.runtimeAnimatorController = povController;
		ScreenFit.Set(510, 960, windowed);
		MonoBehaviour.print("slim rez");
		GameObject[] array = sextObjects;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(value: false);
		}
		array = povObjects;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(value: true);
		}
		msgTxt.transform.position = new Vector3(0f, 0f, 0f);
		sextCam.rect = new Rect(-0.04f, 0f, 1f, 1f);
		sextCam.transform.position = new Vector3(-0.13f, 3.85f, -34.9f);
		sextCanvas.transform.position = new Vector3(43.93f, 3.65f, -6.7487f);
		rendertexturecam.rect = new Rect(0f, 0f, 1.24f, 1f);
		msgTxt.transform.position = new Vector3(34.348f, 8.8f, 0f);
		twitterHolder.SetActive(value: false);
		rendertexcanvas.scaleFactor = 2f;
		povObjects[1].GetComponent<PovPeachManager>().ResetValues();
	}

	[ContextMenu("Gameplay and Sext")]
	public void GameAndSextMode()
	{
		MonoBehaviour.print("wide rez");
		peachAnim.Play("DefaultPositions");
		BackButton.SetActive(value: true);
		peachAnim.Rebind();
		peachAnim.enabled = true;
		Mode = 4;
		PlayerPrefs.SetInt("Mode", 4);
		GameObject[] array = povObjects;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(value: false);
		}
		array = sextObjects;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(value: true);
		}
		ScreenFit.Set(1280, 720, windowed);
		peachAnim.runtimeAnimatorController = sextController;
		sextCam.rect = new Rect(-0.04f, 0f, 1f, 1f);
		sextCanvas.position = new Vector3(43.93f, 3.62f, 0f);
		rendertexturecam.rect = new Rect(0f, 0f, 0.32f, 1f);
		msgTxt.transform.position = new Vector3(34.348f, 8.8f, 0f);
		twitterHolder.SetActive(value: true);
		rendertexcanvas.scaleFactor = 1.05f;
	}

	[ContextMenu("All On Mode")]
	public void AllOnMode()
	{
		GameObject[] array = sextObjects;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(value: true);
		}
		array = povObjects;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(value: true);
		}
	}
}
