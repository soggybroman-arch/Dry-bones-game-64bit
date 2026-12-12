using UnityEngine;

public class GlowLevel : MonoBehaviour
{
	public SpriteRenderer[] Glow;

	public SpriteRenderer[] Blush;

	public GameObject[] cum1;

	public GameObject[] cum2;

	public GameObject[] cum3;

	public GameObject[] cum4;

	public GameObject[] cum5;

	public GameObject[] mascara;

	public float glowIntensity = 0.5f;

	public float blushIntensity;

	public Animator cumshooter;

	public Twitter twitter;

	public float intensity;

	public float herArousal;

	public float herPleasure;

	public GameObject[] facemug;

	public int mood;

	public int breath;

	public PovPeachManager mngr;

	private void Start()
	{
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
		blushIntensity = herPleasure * 0.026f;
	}

	[ContextMenu("Apply Opacity")]
	public void Apply()
	{
		SpriteRenderer[] glow = Glow;
		foreach (SpriteRenderer spriteRenderer in glow)
		{
			if (spriteRenderer.enabled)
			{
				spriteRenderer.color = new Color(1f, 1f, 1f, glowIntensity);
			}
		}
		glow = Blush;
		foreach (SpriteRenderer spriteRenderer2 in glow)
		{
			if (spriteRenderer2.enabled && !spriteRenderer2.name.Contains("chest"))
			{
				spriteRenderer2.color = new Color(1f, 1f, 1f, blushIntensity);
			}
			if (spriteRenderer2.enabled && spriteRenderer2.name.Contains("chest"))
			{
				spriteRenderer2.color = new Color(1f, 1f, 1f, blushIntensity - 0.15f);
			}
		}
	}

	[ContextMenu("FaceOff")]
	public void TurnOffFace()
	{
		GameObject[] array = facemug;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(value: false);
		}
	}

	[ContextMenu("FaceOn")]
	public void TurnOnFace()
	{
		GameObject[] array = facemug;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(value: true);
		}
	}

	public void blush20()
	{
		blushIntensity = 0.2f;
		Apply();
	}

	public void blushLevel(AnimationEvent animationEvent)
	{
		float floatParameter = animationEvent.floatParameter;
		blushIntensity = floatParameter;
		Apply();
	}

	public void CumShoot1()
	{
		cumshooter.Play("shoot cum");
	}

	public void ShowCum1()
	{
		GameObject[] array = cum1;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(value: true);
		}
	}

	public void ShowCum2()
	{
		GameObject[] array = cum2;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(value: true);
		}
	}

	public void ShowCum3()
	{
		GameObject[] array = cum3;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(value: true);
		}
	}

	public void ShowCum4()
	{
		GameObject[] array = cum4;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(value: true);
		}
	}

	public void ShowCum5()
	{
		GameObject[] array = cum5;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(value: true);
		}
	}

	public void MascaraRun()
	{
		GameObject[] array = mascara;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(value: true);
		}
	}

	public void CleanFace()
	{
		GameObject[] array = cum1;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(value: false);
		}
		array = cum2;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(value: false);
		}
		array = mascara;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(value: false);
		}
	}

	public void Breath()
	{
		breath--;
		if (breath < 1)
		{
			GetComponent<Animator>().SetTrigger("pop");
		}
	}

	public void Intensity(AnimationEvent animationEvent)
	{
		float floatParameter = animationEvent.floatParameter;
		int intParameter = animationEvent.intParameter;
		if (intParameter == 0)
		{
			intensity = floatParameter;
		}
		if (intParameter != 0)
		{
			intensity += (float)intParameter * 0.01f;
		}
	}

	public void PovDialog(AnimationEvent animationEvent)
	{
		string stringParameter = animationEvent.stringParameter;
		mngr.situation = stringParameter;
	}
}
