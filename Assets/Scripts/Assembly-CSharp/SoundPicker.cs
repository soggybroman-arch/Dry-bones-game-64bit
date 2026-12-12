using UnityEngine;

public class SoundPicker : MonoBehaviour
{
	public AudioSource peach;

	public AudioSource bowser;

	public AudioSource bwow;

	public AudioSource SFX1;

	public AudioSource SFX2;

	public AudioSource SFX3;

	public AudioSource SFXbwow;

	public int whichSFX;

	public SoundBank b;

	public Animator anim;

	public int number;

	private AudioClip pclip;

	private AudioClip bclip;

	private AudioClip fx1;

	private AudioClip fx2;

	private AudioClip fx3;

	public int randomP;

	public int randomB;

	public int randomS1;

	public int randomS2;

	public int rangeP;

	public int rangeB;

	public int rangeS1;

	public int rangeS2;

	public AudioClip[] Parray;

	public AudioClip[] Barray;

	public AudioClip[] Sarray1;

	public AudioClip[] Sarray2;

	public AudioClip[] Sarray3;

	public string stringParm;

	public AutoFace autoface;

	public bool automouthclosed;

	private void Start()
	{
		whichSFX = 1;
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
	}

	public void ChooseASound(AnimationEvent animationEvent)
	{
		stringParm = animationEvent.stringParameter;
		float floatParameter = animationEvent.floatParameter;
		int intParameter = animationEvent.intParameter;
		automouthclosed = animationEvent.objectReferenceParameter == null;
		if (floatParameter >= -1f && floatParameter < 0f)
		{
			MonoBehaviour.print(stringParm);
			MonoBehaviour.print(b.GetType());
			MonoBehaviour.print(b.GetType().GetField(stringParm));
			MonoBehaviour.print((AudioClip[])b.GetType().GetField(stringParm).GetValue(b));
			Barray = (AudioClip[])b.GetType().GetField(stringParm).GetValue(b);
			if (intParameter == 0)
			{
				bclip = Barray[Random.Range(0, Barray.Length - 1)];
			}
			if (intParameter < 0)
			{
				bclip = Barray[-intParameter];
			}
			if (intParameter > 0)
			{
				bclip = Barray[Random.Range(0, intParameter)];
			}
			if (floatParameter != -1f && (float)Random.Range(0, 10) <= (floatParameter + 1f) * 10f)
			{
				PlayAudioBowser();
			}
			if (floatParameter == -1f)
			{
				PlayAudioBowser();
			}
		}
		if (floatParameter >= 0f && floatParameter < 1f)
		{
			MonoBehaviour.print(stringParm);
			MonoBehaviour.print(b.GetType());
			MonoBehaviour.print(b.GetType().GetField(stringParm));
			MonoBehaviour.print((AudioClip[])b.GetType().GetField(stringParm).GetValue(b));
			Parray = (AudioClip[])b.GetType().GetField(stringParm).GetValue(b);
			if (intParameter == 0)
			{
				pclip = Parray[Random.Range(0, Parray.Length - 1)];
			}
			if (intParameter < 0)
			{
				MonoBehaviour.print(intParameter);
				pclip = Parray[-intParameter];
			}
			if (intParameter > 0)
			{
				MonoBehaviour.print(intParameter);
				pclip = Parray[Random.Range(0, intParameter)];
			}
			if (floatParameter != 0f && (float)Random.Range(0, 10) <= floatParameter * 10f)
			{
				PlayAudioPeach();
			}
			if (floatParameter == 0f)
			{
				PlayAudioPeach();
			}
		}
		if (!(floatParameter >= 1f) || !(floatParameter < 2f))
		{
			return;
		}
		if (SFX1.isPlaying)
		{
			whichSFX = 2;
		}
		if (SFX2.isPlaying)
		{
			whichSFX = 3;
		}
		if (SFX3.isPlaying)
		{
			whichSFX = 1;
		}
		if (whichSFX == 1)
		{
			Sarray1 = (AudioClip[])b.GetType().GetField(stringParm).GetValue(b);
			if (intParameter == 0)
			{
				fx1 = Sarray1[Random.Range(0, Sarray1.Length - 1)];
			}
			if (intParameter != 0)
			{
				fx1 = Sarray1[intParameter];
			}
		}
		if (whichSFX == 2)
		{
			Sarray2 = (AudioClip[])b.GetType().GetField(stringParm).GetValue(b);
			if (intParameter == 0)
			{
				fx2 = Sarray2[Random.Range(0, Sarray2.Length - 1)];
			}
			if (intParameter != 0)
			{
				fx2 = Sarray2[intParameter];
			}
		}
		if (whichSFX == 3)
		{
			Sarray3 = (AudioClip[])b.GetType().GetField(stringParm).GetValue(b);
			if (intParameter == 0)
			{
				fx3 = Sarray3[Random.Range(0, Sarray3.Length - 1)];
			}
			if (intParameter != 0)
			{
				fx3 = Sarray3[intParameter];
			}
		}
		if (floatParameter != 1f && (float)Random.Range(0, 10) <= (floatParameter - 1f) * 10f)
		{
			PlayAudioSFX1();
		}
		if (floatParameter == 1f)
		{
			PlayAudioSFX1();
		}
	}

	private void PlayAudioPeach()
	{
		if (!peach.isPlaying)
		{
			peach.clip = pclip;
			peach.Play();
		}
	}

	private void PlayAudioBowser()
	{
		if (!bowser.isPlaying)
		{
			bowser.clip = bclip;
			bowser.Play();
		}
	}

	private void PlayAudioSFX1()
	{
		if (SFX1.isPlaying)
		{
			whichSFX = 2;
		}
		if (SFX2.isPlaying)
		{
			whichSFX = 3;
		}
		if (SFX3.isPlaying)
		{
			whichSFX = 1;
		}
		if (whichSFX == 1)
		{
			SFX1.clip = fx1;
			SFX1.Play();
		}
		if (whichSFX == 2)
		{
			SFX2.clip = fx2;
			SFX2.Play();
		}
		if (whichSFX == 3)
		{
			SFX3.clip = fx3;
			SFX3.Play();
		}
	}

	private void Bwow()
	{
		SFXbwow.Play();
	}

	private void RandomNextNew(AnimationEvent animationEvent)
	{
		float floatParameter = animationEvent.floatParameter;
		_ = animationEvent.intParameter;
		string stringParameter = animationEvent.stringParameter;
		if ((float)Random.Range(0, 10) * 0.05f < floatParameter)
		{
			if (stringParameter != "")
			{
				anim.SetTrigger(stringParameter.ToString());
			}
			if (stringParameter == "")
			{
				anim.SetTrigger("next");
			}
		}
	}
}
