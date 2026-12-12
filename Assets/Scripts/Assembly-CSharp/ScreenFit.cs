using System.Collections.Generic;
using UnityEngine;

// Keeps the game's picture undistorted on phones.
// The game was laid out for fixed window sizes (510x960, 640x960, 1280x720). On a phone, asking for one of
// those sizes stretches the picture to whatever shape the screen is. Instead, on phones we keep the screen's
// own resolution (sharp, and it follows folding/unfolding) and draw the game inside a centred box that has
// the shape the game asked for, with black bars around it.
[DefaultExecutionOrder(10000)]
public class ScreenFit : MonoBehaviour
{
	private class CamState
	{
		public Rect design;

		public Rect applied;
	}

	private static ScreenFit instance;

	private static float designAspect = 510f / 960f;

	private readonly Dictionary<Camera, CamState> cams = new Dictionary<Camera, CamState>();

	private Camera barCamera;

	public static void Set(int width, int height, bool fullscreen)
	{
		if (!Application.isMobilePlatform)
		{
			Screen.SetResolution(width, height, fullscreen);
			return;
		}
		if (width > 0 && height > 0)
		{
			designAspect = (float)width / (float)height;
		}
		Ensure();
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Init()
	{
		if (Application.isMobilePlatform)
		{
			Ensure();
		}
	}

	private static void Ensure()
	{
		if (instance != null)
		{
			return;
		}
		GameObject go = new GameObject("ScreenFit");
		Object.DontDestroyOnLoad(go);
		instance = go.AddComponent<ScreenFit>();
		GameObject camGo = new GameObject("ScreenFit Bars");
		camGo.transform.SetParent(go.transform, worldPositionStays: false);
		Camera c = camGo.AddComponent<Camera>();
		c.clearFlags = CameraClearFlags.SolidColor;
		c.backgroundColor = Color.black;
		c.cullingMask = 0;
		c.depth = -1000f;
		c.orthographic = true;
		c.useOcclusionCulling = false;
		c.allowHDR = false;
		c.allowMSAA = false;
		instance.barCamera = c;
	}

	private static Rect Box()
	{
		float screenAspect = (float)Screen.width / Mathf.Max(1f, (float)Screen.height);
		if (screenAspect > designAspect)
		{
			float w = designAspect / screenAspect;
			return new Rect((1f - w) * 0.5f, 0f, w, 1f);
		}
		float h = screenAspect / designAspect;
		return new Rect(0f, (1f - h) * 0.5f, 1f, h);
	}

	private static bool Same(Rect a, Rect b)
	{
		return Mathf.Abs(a.x - b.x) < 0.0005f && Mathf.Abs(a.y - b.y) < 0.0005f && Mathf.Abs(a.width - b.width) < 0.0005f && Mathf.Abs(a.height - b.height) < 0.0005f;
	}

	private void LateUpdate()
	{
		Rect box = Box();
		Camera[] all = Camera.allCameras;
		for (int i = 0; i < all.Length; i++)
		{
			Camera cam = all[i];
			if (cam == null || cam == barCamera || cam.targetTexture != null)
			{
				continue;
			}
			CamState st;
			if (!cams.TryGetValue(cam, out st))
			{
				st = new CamState();
				st.design = cam.rect;
				cams[cam] = st;
			}
			else if (!Same(cam.rect, st.applied))
			{
				// The game itself moved this camera's viewport: treat that as the new layout.
				st.design = cam.rect;
			}
			Rect d = st.design;
			cam.rect = new Rect(box.x + d.x * box.width, box.y + d.y * box.height, d.width * box.width, d.height * box.height);
			st.applied = cam.rect;
		}
		if (cams.Count > 64)
		{
			List<Camera> dead = new List<Camera>();
			foreach (KeyValuePair<Camera, CamState> kv in cams)
			{
				if (kv.Key == null)
				{
					dead.Add(kv.Key);
				}
			}
			foreach (Camera c in dead)
			{
				cams.Remove(c);
			}
		}
	}
}
