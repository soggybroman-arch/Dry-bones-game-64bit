using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class OverallManager : MonoBehaviour
{
	public bool mod;

	public bool ModUpdated;

	public GameObject GameSextModeButton;

	public string girlname;

	public string heroname;

	public string bullyname;

	public string mobname;

	public Outfit outfit;

	public GameObject[] sextObjects;

	public GameObject[] gameplayObjects;

	public GameObject[] povObjects;

	public Animator peachAnim;

	public RuntimeAnimatorController sextController;

	public RuntimeAnimatorController povController;

	public int Mode;

	public GameObject loadScreen;

	public bool off;

	public Camera sextCam;

	public RectTransform sextCanvas;

	public Camera gameplayCam;

	public RectTransform gameCanvas;

	public Camera povCam;

	public RectTransform povCanvas;

	public Camera rendertexturecam;

	public RectTransform msgTxt;

	public GameObject msgTxtHolder;

	public GameObject renderQuad2;

	private float margin;

	public int timer;

	private bool windowed;

	public CanvasScaler rendertexcanvas;

	public Renderer rend;

	public GameObject ModCommunicator;

	[ContextMenu("FindObjects")]
	public void FindObjects()
	{
		gameplayObjects = GameObject.FindGameObjectsWithTag("Platformer Objects");
		Mode = PlayerPrefs.GetInt("Mode");
		MonoBehaviour.print(Mode);
		ModCommunicator = GameObject.FindWithTag("GrandMasterObject");
		if (!ModCommunicator)
		{
			ModCommunicator = GameObject.Find("ModController");
		}
		if (!ModCommunicator)
		{
			ModCommunicator = base.gameObject;
		}
	}

	[ContextMenu("StartModeSelect")]
	public void StartModeSelect()
	{
		FindObjects();
		if (PlayerPrefs.GetString("Unlock") == "")
		{
			PlayerPrefs.SetString("Unlock", "A00000000000000000000");
		}
		MonoBehaviour.print("StartModeSelect");
		if (PlayerPrefs.GetInt("Mode") < 1 || PlayerPrefs.GetInt("Mode") > 4 || PlayerPrefs.GetInt("Mode").Equals(null))
		{
			MonoBehaviour.print("invalid");
			Mode = 4;
			PlayerPrefs.SetInt("Mode", 4);
		}
		if (PlayerPrefs.GetInt("Mode") == 1 || (PlayerPrefs.GetInt("Mode") == 4 && Application.platform == RuntimePlatform.Android) || (PlayerPrefs.GetInt("Mode") == 2 && Application.platform == RuntimePlatform.Android))
		{
			MonoBehaviour.print(PlayerPrefs.GetInt("Mode") + "," + mod + "," + Application.platform);
			MonoBehaviour.print("Mode 1");
			ModCommunicator.name = "GameMode: 1";
			peachAnim.enabled = true;
			peachAnim.runtimeAnimatorController = sextController;
			Screen.SetResolution(510, 960, windowed);
			MonoBehaviour.print("slim rez");
			GameObject[] array = gameplayObjects;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetActive(value: false);
			}
			array = povObjects;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetActive(value: false);
			}
			array = sextObjects;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetActive(value: true);
			}
			gameCanvas.gameObject.SetActive(value: false);
			sextCanvas.transform.position = new Vector3(9.6f, 3.65f, -6.7487f);
			msgTxt.transform.position = new Vector3(0f, 0f, 0f);
			renderQuad2.SetActive(value: true);
			msgTxtHolder.SetActive(value: true);
			rendertexcanvas.scaleFactor = 2f;
			peachAnim.runtimeAnimatorController = sextController;
		}
		if (PlayerPrefs.GetInt("Mode") == 2 && Application.platform != RuntimePlatform.Android)
		{
			MonoBehaviour.print("Mode 2");
			ModCommunicator.name = "GameMode: 2";
			peachAnim.enabled = true;
			peachAnim.runtimeAnimatorController = sextController;
			Screen.SetResolution(1280, 720, windowed);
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
			array = gameplayObjects;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetActive(value: true);
			}
			sextCam.rect = new Rect(-0.7f, 0f, 1f, 1f);
			sextCanvas.position = new Vector3(5.25f, 3.62f, 0f);
			gameplayCam.rect = new Rect(0.32f, 0f, 1f, 1f);
			rendertexturecam.rect = new Rect(0f, 0f, 0.32f, 1f);
			msgTxt.transform.position = new Vector3(-0.255f, 0f, 0f);
			renderQuad2.SetActive(value: false);
			msgTxtHolder.SetActive(value: false);
			rendertexcanvas.scaleFactor = 1.05f;
			renderQuad2.SetActive(value: true);
		}
		loadScreen.SetActive(value: false);
		if (PlayerPrefs.GetInt("Mode") == 3)
		{
			MonoBehaviour.print("Mode 3");
			ModCommunicator.name = "GameMode: 3";
			loadScreen.SetActive(value: false);
			peachAnim.enabled = true;
			peachAnim.runtimeAnimatorController = povController;
			Screen.SetResolution(510, 960, windowed);
			MonoBehaviour.print("slim rez");
			GameObject[] array = sextObjects;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetActive(value: false);
			}
			array = gameplayObjects;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetActive(value: false);
			}
			array = povObjects;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetActive(value: true);
			}
			sextCam.rect = new Rect(-0.04f, 0f, 1f, 1f);
			sextCanvas.transform.position = new Vector3(9.6f, 3.65f, -6.7487f);
			msgTxt.transform.position = new Vector3(0f, 0f, 0f);
			renderQuad2.SetActive(value: false);
			sextCam.rect = new Rect(-0.04f, 0f, 1f, 1f);
			sextCanvas.transform.position = new Vector3(43.93f, 3.65f, -6.7487f);
			rendertexturecam.rect = new Rect(0f, 0f, 1.24f, 1f);
			msgTxt.transform.position = new Vector3(34.348f, 8.8f, 0f);
			rendertexcanvas.scaleFactor = 2f;
			renderQuad2.SetActive(value: true);
			povObjects[1].GetComponent<PovPeachManager>().ResetValues();
		}
		if (PlayerPrefs.GetInt("Mode") == 4 && Application.platform != RuntimePlatform.Android)
		{
			MonoBehaviour.print("Mode 4");
			ModCommunicator.name = "GameMode: 4";
			Screen.SetResolution(1280, 720, windowed);
			GameObject[] array = gameplayObjects;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetActive(value: true);
			}
			MonoBehaviour.print("wide rez");
			array = povObjects;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetActive(value: false);
			}
			array = sextObjects;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetActive(value: true);
			}
			peachAnim.enabled = true;
			peachAnim.runtimeAnimatorController = sextController;
			gameCanvas.gameObject.SetActive(value: true);
			sextCam.rect = new Rect(-0.7f, 0f, 1f, 1f);
			sextCanvas.position = new Vector3(5.25f, 3.62f, 0f);
			gameplayCam.rect = new Rect(0.32f, 0f, 1f, 1f);
			rendertexturecam.rect = new Rect(0f, 0f, 0.32f, 1f);
			msgTxt.transform.position = new Vector3(-0.255f, 0f, 0f);
			renderQuad2.SetActive(value: true);
			msgTxtHolder.SetActive(value: true);
			rendertexcanvas.scaleFactor = 1.05f;
			renderQuad2.SetActive(value: true);
		}
	}

	private void Start()
	{
		ModUpdated = false;
		gameplayObjects = GameObject.FindGameObjectsWithTag("Platformer Objects");
		Mode = PlayerPrefs.GetInt("Mode");
		MonoBehaviour.print(Mode);
		ModCommunicator = GameObject.FindWithTag("GrandMasterObject");
		if (!ModCommunicator)
		{
			ModCommunicator = GameObject.Find("ModController");
		}
		if (!ModCommunicator)
		{
			ModCommunicator = base.gameObject;
		}
		Application.runInBackground = true;
		if (PlayerPrefs.GetInt("windowed") == 0)
		{
			windowed = false;
		}
		if (PlayerPrefs.GetInt("windowed") == 1)
		{
			windowed = true;
		}
		Application.targetFrameRate = 60;
		if (!off)
		{
			loadScreen.SetActive(value: false);
		}
		StartModeSelect();
	}

	public void TimeStop()
	{
		Time.timeScale = 0f;
	}

	public void TimeStart()
	{
		Time.timeScale = 1f;
	}

	private void Update()
	{
		if (Mode == 4 && (bool)msgTxt)
		{
			msgTxt.transform.position = new Vector3(-0.255f, 0f, 0f);
		}
		if (!ModCommunicator)
		{
			FindObjects();
			StartModeSelect();
		}
	}

	[ContextMenu("Sext Mode")]
	public void SextMode()
	{
		ModUpdated = false;
		ModCommunicator = GameObject.FindWithTag("GrandMasterObject");
		ModCommunicator.name = "GameMode: 1";
		Mode = 1;
		PlayerPrefs.SetInt("Mode", 1);
		if (gameCanvas != null)
		{
			if ((bool)peachAnim)
			{
				GameObject[] array = povObjects;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].SetActive(value: false);
				}
				array = gameplayObjects;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].SetActive(value: false);
				}
				array = sextObjects;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].SetActive(value: true);
				}
				peachAnim.runtimeAnimatorController = sextController;
				Mode = 1;
				PlayerPrefs.SetInt("Mode", 1);
				renderQuad2.SetActive(value: true);
			}
			gameCanvas.gameObject.SetActive(value: false);
		}
		SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
		StartModeSelect();
	}

	[ContextMenu("Gameplay Mode")]
	public void gameplayMode()
	{
		ModUpdated = false;
		ModCommunicator = GameObject.FindWithTag("GrandMasterObject");
		ModCommunicator.name = "GameMode: 2";
		Mode = 2;
		PlayerPrefs.SetInt("Mode", 2);
		if (gameCanvas != null)
		{
			if ((bool)peachAnim)
			{
				GameObject[] array = sextObjects;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].SetActive(value: false);
				}
				array = povObjects;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].SetActive(value: false);
				}
				array = gameplayObjects;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].SetActive(value: true);
				}
			}
			PlayerPrefs.SetInt("Mode", 2);
		}
		SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
		StartModeSelect();
	}

	[ContextMenu("Pov Mode")]
	public void povMode()
	{
		ModUpdated = false;
		ModCommunicator = GameObject.FindWithTag("GrandMasterObject");
		ModCommunicator.name = "GameMode: 3";
		Mode = 3;
		PlayerPrefs.SetInt("Mode", 3);
		if (gameCanvas != null)
		{
			gameCanvas.gameObject.SetActive(value: false);
			if ((bool)peachAnim)
			{
				GameObject[] array = sextObjects;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].SetActive(value: false);
				}
				array = gameplayObjects;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].SetActive(value: false);
				}
				array = povObjects;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].SetActive(value: true);
				}
				PlayerPrefs.SetInt("Mode", 3);
				sextCam.rect = new Rect(-0.04f, 0f, 1f, 1f);
				sextCanvas.transform.position = new Vector3(9.6f, 3.65f, -6.7487f);
				msgTxt.transform.position = new Vector3(0f, 0f, 0f);
				sextCam.rect = new Rect(-0.04f, 0f, 1f, 1f);
				sextCanvas.transform.position = new Vector3(9.6f, 3.65f, -6.7487f);
				rendertexturecam.rect = new Rect(0f, 0f, 1.24f, 1f);
				msgTxt.transform.position = new Vector3(0f, 0f, 0f);
				msgTxtHolder.SetActive(value: false);
				rendertexcanvas.scaleFactor = 2f;
				renderQuad2.SetActive(value: true);
			}
		}
		SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
		StartModeSelect();
	}

	[ContextMenu("Gameplay and Sext")]
	public void gameAndSextMode()
	{
		ModUpdated = false;
		ModCommunicator = GameObject.FindWithTag("GrandMasterObject");
		ModCommunicator.name = "GameMode: 4";
		PlayerPrefs.SetInt("Mode", 4);
		Screen.SetResolution(1280, 720, fullscreen: true);
		if (gameCanvas != null)
		{
			if ((bool)peachAnim)
			{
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
				array = gameplayObjects;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].SetActive(value: true);
				}
				peachAnim.runtimeAnimatorController = sextController;
				renderQuad2.SetActive(value: true);
			}
			Mode = 4;
			gameCanvas.gameObject.SetActive(value: true);
		}
		PlayerPrefs.SetInt("Mode", 4);
		SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
		StartModeSelect();
	}

	[ContextMenu("All On Mode")]
	public void AllOnMode()
	{
		ModUpdated = false;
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
		array = gameplayObjects;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(value: true);
		}
		SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
		StartModeSelect();
	}
}
