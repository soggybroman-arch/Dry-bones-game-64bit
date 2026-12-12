using UnityEngine;

public class AutoAnim : MonoBehaviour
{
	public Animator anim;

	public Animator anim2;

	public AnimationClip[] allclips;

	public AnimationClip[] allclosed;

	public AnimationClip[] allopen;

	public GameObject[] originalFace;

	public GameObject autoFace;

	public int random;

	public bool cyclerandom;

	public bool close;

	public bool open;

	public float pleasure;

	public PovPeachManager povManager;

	public bool original;

	private string currentMsg;

	private void Start()
	{
		AutoFaceOff();
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
		if (cyclerandom)
		{
			random = Random.Range(0, 1200);
			anim.Play(allclips[random].name);
			if (anim2 != null)
			{
				anim2.Play(allclips[random].name);
			}
		}
		if (!cyclerandom)
		{
			pleasure = povManager.pleasure;
			_ = pleasure;
			if (pleasure > -2f && pleasure < 42f)
			{
				anim.Play(allclips[0].name);
			}
			if (pleasure > 42f && pleasure < 61f)
			{
				anim.Play(allclips[1].name);
				AutoFaceOn();
			}
			if (pleasure > 61f && pleasure < 90f)
			{
				anim.Play(allclips[2].name);
			}
			if (pleasure > 90f && pleasure < 144f)
			{
				anim.Play(allclips[2].name);
			}
			if (pleasure > 144f && pleasure < 191f)
			{
				anim.Play(allclips[3].name);
			}
			if (pleasure > 194f && pleasure < 224f)
			{
				anim.Play(allclips[5].name);
			}
			if (pleasure > 224f && pleasure < 290f)
			{
				anim.Play(allclips[5].name);
			}
			if (pleasure > 290f && pleasure < 330f)
			{
				anim.Play(allclips[6].name);
			}
			if (pleasure > 330f && pleasure < 400f)
			{
				anim.Play(allclips[7].name);
			}
			if (pleasure > 400f && pleasure < 470f)
			{
				anim.Play(allclips[7].name);
			}
			if (pleasure > 470f && pleasure < 500f)
			{
				anim.Play(allclips[8].name);
			}
			if (pleasure > 500f)
			{
				anim.Play(allclips[8].name);
			}
		}
	}

	public void Open()
	{
		random = Random.Range(0, allopen.Length);
		close = false;
		open = true;
		anim.Play(allopen[random].name);
	}

	public void Close()
	{
		random = Random.Range(0, allclosed.Length);
		anim.Play(allclosed[random].name);
		close = true;
		open = false;
	}

	[ContextMenu("faceSwitch")]
	public void FaceSwitch()
	{
		original = !original;
		GameObject[] array = originalFace;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(original);
		}
		autoFace.SetActive(!original);
	}

	public void AutoFaceOff()
	{
		original = !original;
		GameObject[] array = originalFace;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(value: true);
		}
		autoFace.SetActive(value: false);
	}

	public void AutoFaceOn()
	{
		GameObject[] array = originalFace;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(value: false);
		}
		autoFace.SetActive(value: true);
	}
}
