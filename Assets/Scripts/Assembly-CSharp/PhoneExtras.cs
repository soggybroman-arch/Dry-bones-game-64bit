using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Phone-only extras that sit on top of the game without touching its scenes:
// a small Menu button with volume, mute, video pause/restart, gallery unlock and reset,
// and sensible behaviour for the phone's back button.
public class PhoneExtras : MonoBehaviour
{
	private static PhoneExtras instance;

	private bool open;

	private bool confirmReset;

	private bool paused;

	private float volume = 1f;

	private bool muted;

	private GalleryScript gallery;

	private SnapchatAlternate snap;

	private GameObject blocker;

	private static int backFrame = -1;

	private static float shopBarTopPx;

	private static string lastError = "";

	private float playTime;

	private bool vibrate = true;

	private bool wasBuzzing;

	private const float ShopBarHeight = 52f;

	private static bool backResult;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Init()
	{
		if (!Application.isMobilePlatform || instance != null)
		{
			return;
		}
		GameObject go = new GameObject("PhoneExtras");
		Object.DontDestroyOnLoad(go);
		instance = go.AddComponent<PhoneExtras>();
	}

	private void Awake()
	{
		volume = PlayerPrefs.GetFloat("pe_volume", 1f);
		muted = PlayerPrefs.GetInt("pe_mute", 0) == 1;
		vibrate = PlayerPrefs.GetInt("pe_vibrate", 1) == 1;
		Screen.sleepTimeout = SleepTimeout.NeverSleep;
		ApplyVolume();
		CoinBank.CheckTopUp();
		CoinBank.CheckDailyBonus();
		Application.logMessageReceived += OnLog;
		GameObject canvasGo = new GameObject("PhoneExtras Blocker");
		canvasGo.transform.SetParent(base.transform, worldPositionStays: false);
		Canvas canvas = canvasGo.AddComponent<Canvas>();
		canvas.renderMode = RenderMode.ScreenSpaceOverlay;
		canvas.sortingOrder = 32000;
		canvasGo.AddComponent<GraphicRaycaster>();
		GameObject imgGo = new GameObject("Dim");
		imgGo.transform.SetParent(canvasGo.transform, worldPositionStays: false);
		Image img = imgGo.AddComponent<Image>();
		img.color = new Color(0f, 0f, 0f, 0.6f);
		img.raycastTarget = true;
		RectTransform rt = img.rectTransform;
		rt.anchorMin = Vector2.zero;
		rt.anchorMax = Vector2.one;
		rt.offsetMin = Vector2.zero;
		rt.offsetMax = Vector2.zero;
		blocker = canvasGo;
		blocker.SetActive(value: false);
	}

	private static void OnLog(string condition, string stackTrace, LogType type)
	{
		if (type == LogType.Exception)
		{
			string first = stackTrace ?? "";
			int nl = first.IndexOf('\n');
			if (nl > 0)
			{
				first = first.Substring(0, nl);
			}
			lastError = condition + "\n" + first;
		}
	}

	// True when a screen position (pixels, origin bottom-left) is on the shop's Back / Buy bar.
	public static bool OverShopBar(Vector2 screenPos)
	{
		return instance != null && shopBarTopPx > 0f && screenPos.y <= shopBarTopPx;
	}

	private static bool ShopOpen()
	{
		return Shop.Current != null && Shop.Current.isActiveAndEnabled;
	}

	private void CloseShop()
	{
		Find();
		if (snap != null)
		{
			snap.HomeScreen();
		}
	}

	private void ApplyVolume()
	{
		AudioListener.volume = muted ? 0f : volume;
	}

	private void Find()
	{
		if (gallery == null)
		{
			gallery = Object.FindObjectOfType<GalleryScript>();
		}
		if (snap == null)
		{
			snap = Object.FindObjectOfType<SnapchatAlternate>();
		}
	}

	private bool VideoOpen()
	{
		return gallery != null && gallery.ClipOpen;
	}

	private void SetPaused(bool value)
	{
		paused = value;
		if (gallery != null)
		{
			if (gallery.Anim != null)
			{
				gallery.Anim.speed = paused ? 0f : 1f;
			}
			if (gallery.playableDirector != null && gallery.isTimeline)
			{
				if (paused)
				{
					gallery.playableDirector.Pause();
				}
				else
				{
					gallery.playableDirector.Resume();
				}
			}
		}
		AudioListener.pause = paused;
	}

	private void Update()
	{
		FrameGate.Refresh();
		if (Time.frameCount % 30 == 0)
		{
			Find();
		}
		// A little pocket money for time spent playing.
		playTime += Time.unscaledDeltaTime;
		if (playTime >= 120f)
		{
			playTime = 0f;
			if (snap != null)
			{
				CoinBank.Add(CoinBank.PlayTimeReward, "play time");
			}
		}
		if (!ShopOpen() || open)
		{
			shopBarTopPx = 0f;
		}
		// Real buzz in the hand whenever the in-game phone buzzes for a new message.
		bool buzzing = false;
		if (snap != null && snap.phoneBuzz != null)
		{
			buzzing = (snap.a7 != null && snap.a7.isPlaying && snap.a7.clip == snap.phoneBuzz) || (snap.a2 != null && snap.a2.isPlaying && snap.a2.clip == snap.phoneBuzz);
		}
		if (buzzing && !wasBuzzing && vibrate)
		{
			Handheld.Vibrate();
		}
		wasBuzzing = buzzing;
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			ConsumeBack();
		}
		if (paused && !VideoOpen())
		{
			SetPaused(value: false);
		}
		if (blocker != null && blocker.activeSelf != open)
		{
			blocker.SetActive(open);
		}
	}

	// Called by the game's own Escape handling. Returns true when the back press was used up here,
	// so the game does not also open its quit page.
	public static bool ConsumeBack()
	{
		if (instance == null)
		{
			return false;
		}
		if (backFrame == Time.frameCount)
		{
			return backResult;
		}
		backFrame = Time.frameCount;
		backResult = instance.HandleBack();
		return backResult;
	}

	private bool HandleBack()
	{
		Find();
		if (open)
		{
			open = false;
			confirmReset = false;
			return true;
		}
		if (VideoOpen())
		{
			if (paused)
			{
				SetPaused(value: false);
			}
			gallery.ReturnFromAnimName();
			return true;
		}
		if (ShopOpen())
		{
			CloseShop();
			return true;
		}
		if (snap != null && snap.isActiveAndEnabled && snap.ClipOpen)
		{
			snap.ClipOpen = false;
			snap.BacktoMenu();
			return true;
		}
		return false;
	}

	private void OnGUI()
	{
		float unit = Mathf.Min(Screen.width, Screen.height) / 400f;
		Matrix4x4 old = GUI.matrix;
		GUI.matrix = Matrix4x4.Scale(new Vector3(unit, unit, 1f));
		float w = (float)Screen.width / unit;
		float h = (float)Screen.height / unit;
		Rect safe = Screen.safeArea;
		float top = ((float)Screen.height - safe.yMax) / unit;
		float right = ((float)Screen.width - safe.xMax) / unit;
		if (!open)
		{
			Color c = GUI.color;
			GUI.color = new Color(1f, 1f, 1f, 0.55f);
			if (GUI.Button(new Rect(w - 62f - right, 4f + top, 58f, 30f), "Menu"))
			{
				open = true;
				confirmReset = false;
				Find();
			}
			GUI.color = new Color(1f, 1f, 1f, 0.8f);
			GUI.Label(new Rect(w - 150f - right, 9f + top, 86f, 22f), "Coins: " + CoinBank.Coins);
			if (Time.unscaledTime - CoinBank.LastGainTime < 3f)
			{
				GUI.color = Color.white;
				GUI.Box(new Rect((w - 220f) * 0.5f, 40f + top, 220f, 26f), CoinBank.LastGain);
			}
			GUI.color = Color.white;
			if (ShopOpen())
			{
				float bottom = safe.yMin / unit;
				float by = h - bottom - ShopBarHeight;
				shopBarTopPx = (ShopBarHeight + 6f) * unit + safe.yMin;
				GUI.Box(new Rect(0f, by - 6f, w, ShopBarHeight + 6f + bottom), "");
				if (GUI.Button(new Rect(8f, by, w * 0.35f, ShopBarHeight - 8f), "< Back"))
				{
					CloseShop();
				}
				Shop shop = Shop.Current;
				string label = shop.SelectedSoldOut ? "Sold out" : ("Buy for " + shop.SelectedPrice + " coins");
				GUI.enabled = !shop.SelectedSoldOut;
				if (GUI.Button(new Rect(w * 0.35f + 16f, by, w - w * 0.35f - 24f, ShopBarHeight - 8f), label))
				{
					shop.TryBuy();
				}
				GUI.enabled = true;
			}
			GUI.color = c;
			GUI.matrix = old;
			return;
		}
		float pw = 300f;
		float ph = (VideoOpen() ? 448f : 378f) + (lastError != "" ? 60f : 0f);
		Rect panel = new Rect((w - pw) * 0.5f, (h - ph) * 0.5f, pw, ph);
		GUI.Box(panel, "Menu");
		float x = panel.x + 20f;
		float y = panel.y + 34f;
		float bw = pw - 40f;
		GUI.Label(new Rect(x, y, bw, 22f), "Volume: " + Mathf.RoundToInt(volume * 100f) + "%");
		y += 24f;
		float nv = GUI.HorizontalSlider(new Rect(x, y, bw, 24f), volume, 0f, 1f);
		if (!Mathf.Approximately(nv, volume))
		{
			volume = nv;
			PlayerPrefs.SetFloat("pe_volume", volume);
			ApplyVolume();
		}
		y += 30f;
		if (GUI.Button(new Rect(x, y, bw, 40f), muted ? "Sound: OFF (tap to turn on)" : "Sound: ON (tap to mute)"))
		{
			muted = !muted;
			PlayerPrefs.SetInt("pe_mute", muted ? 1 : 0);
			ApplyVolume();
		}
		y += 48f;
		if (GUI.Button(new Rect(x, y, bw, 40f), vibrate ? "Vibration: ON (tap to turn off)" : "Vibration: OFF (tap to turn on)"))
		{
			vibrate = !vibrate;
			PlayerPrefs.SetInt("pe_vibrate", vibrate ? 1 : 0);
			if (vibrate)
			{
				Handheld.Vibrate();
			}
		}
		y += 48f;
		if (VideoOpen())
		{
			if (GUI.Button(new Rect(x, y, bw * 0.5f - 4f, 40f), paused ? "Resume video" : "Pause video"))
			{
				SetPaused(!paused);
			}
			if (GUI.Button(new Rect(x + bw * 0.5f + 4f, y, bw * 0.5f - 4f, 40f), "Restart video"))
			{
				RestartVideo();
			}
			y += 48f;
		}
		if (GUI.Button(new Rect(x, y, bw, 40f), "Unlock whole gallery"))
		{
			PlayerPrefs.SetString("Unlock", "A111111111111111111111");
			PlayerPrefs.Save();
		}
		y += 48f;
		if (!confirmReset)
		{
			if (GUI.Button(new Rect(x, y, bw, 40f), "Reset all progress"))
			{
				confirmReset = true;
			}
		}
		else
		{
			GUI.Label(new Rect(x, y - 4f, bw, 22f), "Erase everything and start over?");
			if (GUI.Button(new Rect(x, y + 16f, bw * 0.5f - 4f, 34f), "Yes, erase"))
			{
				float keepVolume = volume;
				bool keepMute = muted;
				PlayerPrefs.DeleteAll();
				PlayerPrefs.SetFloat("pe_volume", keepVolume);
				PlayerPrefs.SetInt("pe_mute", keepMute ? 1 : 0);
				PlayerPrefs.Save();
				open = false;
				confirmReset = false;
				SetPaused(value: false);
				Time.timeScale = 1f;
				SceneManager.LoadScene(0);
			}
			if (GUI.Button(new Rect(x + bw * 0.5f + 4f, y + 16f, bw * 0.5f - 4f, 34f), "No"))
			{
				confirmReset = false;
			}
			y += 12f;
		}
		y += 48f;
		if (lastError != "")
		{
			GUI.Label(new Rect(x, panel.yMax - 112f, bw, 60f), "Last error: " + lastError);
		}
		if (GUI.Button(new Rect(x, panel.yMax - 50f, bw, 40f), "Close"))
		{
			open = false;
			confirmReset = false;
		}
		GUI.matrix = old;
	}

	private void RestartVideo()
	{
		if (gallery == null)
		{
			return;
		}
		if (gallery.isTimeline && gallery.playableDirector != null)
		{
			gallery.playableDirector.time = 0.0;
			gallery.playableDirector.Evaluate();
		}
		else if (gallery.Anim != null)
		{
			AnimatorStateInfo st = gallery.Anim.GetCurrentAnimatorStateInfo(0);
			gallery.Anim.Play(st.fullPathHash, 0, 0f);
		}
		if (paused)
		{
			SetPaused(value: false);
		}
	}
}
