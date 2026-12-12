using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadingScreen : MonoBehaviour
{
	public ModLoadingScript ModLoader;

	public PovPeachManager POVManager;

	public float CheckTime;

	public float EndTime = 10f;

	public SnapchatAlternate Snap;

	private void Awake()
	{
		Debug.Log("OnEnable called");
		SceneManager.sceneLoaded += OnSceneLoaded;
	}

	private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
	{
		CheckTime = 0f;
		Debug.Log("OnSceneLoaded: " + scene.name);
		Debug.Log(mode);
		MonoBehaviour.print("Loading Screen OnSceneLoaded");
		ModLoader.ModStart();
	}

	private void Start()
	{
		MonoBehaviour.print("Loading Screen Start");
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
		CheckTime += Time.deltaTime;
		if ((CheckTime > EndTime && !ModLoader.FoundAMod) || ModLoader.FinishedLoading)
		{
			CloseMenu();
		}
	}

	public void CloseMenu()
	{
		POVManager.Refind();
		Snap.enabled = true;
		base.gameObject.SetActive(value: false);
	}

	private void OnDisable()
	{
		Debug.Log("OnDisable");
		SceneManager.sceneLoaded -= OnSceneLoaded;
	}
}
