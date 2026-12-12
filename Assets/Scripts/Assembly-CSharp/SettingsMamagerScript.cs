using UnityEngine;

public class SettingsMamagerScript : MonoBehaviour
{
	public int StartLove;

	public int StartPurity;

	public int StartPath;

	public int StartMessage;

	private void Start()
	{
		Object.DontDestroyOnLoad(base.gameObject);
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
	}
}
