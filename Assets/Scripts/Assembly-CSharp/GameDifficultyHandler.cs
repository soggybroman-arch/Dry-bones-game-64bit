using System.Collections.Generic;
using UnityEngine;

public class GameDifficultyHandler : MonoBehaviour
{
	public GameObject DifficultyHandler;

	public bool isHardMode;

	public List<GameObject> HardModeObjects;

	public List<GameObject> NormalModeObjects;

	private void Start()
	{
		DifficultyHandler = GameObject.FindWithTag("DifficultyManager");
		if (DifficultyHandler != null)
		{
			isHardMode = false;
			if (DifficultyHandler.name.Contains("rue"))
			{
				isHardMode = false;
			}
		}
		foreach (GameObject hardModeObject in HardModeObjects)
		{
			hardModeObject.SetActive(isHardMode);
		}
		foreach (GameObject normalModeObject in NormalModeObjects)
		{
			normalModeObject.SetActive(!isHardMode);
		}
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
	}
}
