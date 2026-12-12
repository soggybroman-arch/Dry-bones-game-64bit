using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class ModLoadingScript : MonoBehaviour
{
	public bool FoundAMod;

	public bool FinishedLoading;

	[SerializeField]
	private GameObject NewAnimator;

	public GameObject DefaultAnimator;

	[SerializeField]
	private AnimationCache[] animationCaches;

	[SerializeField]
	private AnimationCache singleAnimationCache;

	public OverallManager SceneManagerScript;

	private bool AppliedData;

	public List<string> DataList;

	public GameObject AnimatorPrefab;

	public bool FirstLoad = true;

	public bool created;

	private void Start()
	{
		if (GameObject.FindGameObjectsWithTag("ModLoader").Length == 1)
		{
			created = true;
			Object.DontDestroyOnLoad(base.gameObject);
		}
		else if (!created)
		{
			Object.Destroy(base.gameObject);
		}
	}

	public void ModStart()
	{
		if (FirstLoad)
		{
			MonoBehaviour.print("FirstLoad");
			FoundAMod = false;
			FinishedLoading = false;
			NewAnimator = null;
			AppliedData = false;
		}
		else
		{
			MonoBehaviour.print("OtherLoad");
			NewAnimator = Object.Instantiate(AnimatorPrefab);
			DefaultAnimator.SetActive(value: false);
			FinishedLoading = true;
		}
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
		if ((bool)DefaultAnimator)
		{
			if (DefaultAnimator.activeInHierarchy)
			{
				_ = FoundAMod;
			}
			else if (!AppliedData && GetComponent<Text>() != null)
			{
				DataList.Add(GetComponent<Text>().text);
				DataList = DataList[0].Split(',').ToList();
			}
		}
		else
		{
			DefaultAnimator = GameObject.Find("Animator");
		}
	}
}
