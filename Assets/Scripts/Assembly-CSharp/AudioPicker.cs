using UnityEngine;

public class AudioPicker : MonoBehaviour
{
	public AudioSource audio1;

	public GameObject audioPeach;

	public GameObject audioBwow;

	public GameObject audioSFX;

	public AudioSource bwow;

	public AudioSource SFX;

	public AudioSource SFX2;

	public SoundBank bank;

	public Animator anim;

	public SoundBank SFXbank;

	public AudioSource dildoin;

	public AudioSource dildoout;

	public int number;

	private void Start()
	{
		if (audioBwow != null)
		{
			bwow = audioBwow.GetComponent<AudioSource>();
		}
		if (audioSFX != null)
		{
			SFX = audioSFX.GetComponent<AudioSource>();
		}
		if (audioSFX != null)
		{
			SFXbank = audioSFX.GetComponent<SoundBank>();
		}
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
	}

	private void RandomNext(AnimationEvent animationEvent)
	{
		_ = animationEvent.floatParameter;
		int intParameter = animationEvent.intParameter;
		int num = Random.Range(0, intParameter);
		string stringParameter = animationEvent.stringParameter;
		int num2 = Random.Range(0, intParameter);
		if (stringParameter == "")
		{
			if (num == intParameter - 1)
			{
				anim.SetTrigger("1");
			}
			if (num2 == intParameter - 1)
			{
				anim.SetTrigger("2");
			}
		}
		if (stringParameter != "" && num == intParameter - 1)
		{
			anim.SetTrigger("next");
		}
	}

	public void Dildo(AnimationEvent animationEvent)
	{
		string stringParameter = animationEvent.stringParameter;
		if (stringParameter == "in")
		{
			dildoin.mute = false;
			dildoout.mute = true;
			MonoBehaviour.print("check in");
		}
		if (stringParameter == "out")
		{
			dildoin.mute = true;
			dildoout.mute = false;
			MonoBehaviour.print("check out");
		}
	}

	public void DildoOff()
	{
		dildoout.mute = true;
		dildoin.mute = true;
	}

	private void PlayCustomSOUND(AnimationEvent animationEvent)
	{
		string stringParameter = animationEvent.stringParameter;
		float floatParameter = animationEvent.floatParameter;
		int num = animationEvent.intParameter;
		AudioClip clip = null;
		if (floatParameter == 1f)
		{
			number = 1;
		}
		if (floatParameter == 2f)
		{
			number = 2;
		}
		if (floatParameter == 3f)
		{
			number = 3;
		}
		if (floatParameter == 4f)
		{
			number = 4;
		}
		if (floatParameter == 5f)
		{
			number = 5;
		}
		if (floatParameter == 6f)
		{
			number = 6;
		}
		if (floatParameter == -1f)
		{
			SFX.clip = SFXbank.Suck1[Random.Range(0, SFXbank.Suck1.Length)];
			SFX.Play();
		}
		if (floatParameter == -2f)
		{
			SFX.clip = SFXbank.Suck2[Random.Range(0, SFXbank.Suck2.Length)];
			SFX.Play();
		}
		if (floatParameter == -3f)
		{
			bwow.Play();
		}
		if (floatParameter == -4f)
		{
			bwow.Play();
			SFX.clip = SFXbank.Suck1[Random.Range(0, SFXbank.Suck1.Length)];
			SFX.Play();
		}
		if (floatParameter == -5f)
		{
			bwow.Play();
			SFX.clip = SFXbank.Suck2[Random.Range(0, SFXbank.Suck2.Length)];
			SFX.Play();
		}
		int num2 = (int)floatParameter;
		switch (stringParameter)
		{
		case "Ow":
		case "ow":
		case "Ow1":
		case "ow1":
			if (num == 0)
			{
				num = Random.Range(0, bank.Ow.Length);
			}
			clip = bank.Ow[num];
			break;
		}
		if (stringParameter == "Ow2" || stringParameter == "ow2")
		{
			if (num == 0)
			{
				num = Random.Range(0, bank.Ow2.Length);
			}
			clip = bank.Ow2[num];
		}
		if (stringParameter == "Hup" || stringParameter == "hup")
		{
			if (num == 0)
			{
				num = Random.Range(0, bank.Hup.Length);
			}
			clip = bank.Hup[num];
			audio1.clip = clip;
		}
		switch (stringParameter)
		{
		case "premade":
		case "Premade":
		case "preset":
			clip = bank.Premade[num];
			audioPeach.GetComponent<AudioSource>().clip = clip;
			audioPeach.GetComponent<AudioSource>().Play();
			break;
		}
		if (stringParameter == "giggle")
		{
			if (num == 0)
			{
				num = Random.Range(0, bank.Giggle.Length);
			}
			clip = bank.Giggle[num];
		}
		switch (stringParameter)
		{
		case "Grunt1":
		case "Grunt":
		case "grunt":
		case "grunt1":
			if (num == 0)
			{
				num = Random.Range(0, bank.Grunt1.Length);
			}
			clip = bank.Grunt1[num];
			break;
		}
		if (stringParameter == "Grunt2")
		{
			if (num == 0)
			{
				num = Random.Range(0, bank.Grunt2.Length);
			}
			clip = bank.Grunt2[num];
		}
		if (stringParameter == "GruntJoy" && !audio1.isPlaying)
		{
			if (num == 0)
			{
				num = Random.Range(0, bank.GruntJoy.Length);
			}
			clip = bank.GruntJoy[num];
		}
		if (stringParameter == "TongueGrunt")
		{
			if (num == 0)
			{
				num = Random.Range(0, bank.TongueGrunt.Length);
			}
			clip = bank.TongueGrunt[num];
		}
		if (stringParameter == "scream")
		{
			if (num == 0)
			{
				num = Random.Range(0, bank.Scream.Length);
			}
			clip = bank.Scream[num];
		}
		if (stringParameter == "TongueOut")
		{
			if (num == 0)
			{
				num = Random.Range(0, bank.TongueOut.Length);
			}
			clip = bank.TongueOut[num];
		}
		if (stringParameter == "TongueOutJoy")
		{
			if (num == 0)
			{
				num = Random.Range(0, bank.TongueOutJoy.Length);
			}
			clip = bank.TongueOutJoy[num];
		}
		if (stringParameter == "PleasureMoan" || stringParameter == "moan")
		{
			if (num == 0)
			{
				num = Random.Range(0, bank.PleasureMoan.Length);
			}
			if (floatParameter > 5f)
			{
				num = Random.Range(0, num2);
			}
			clip = bank.PleasureMoan[num];
		}
		if (stringParameter == "InFast")
		{
			if (num == 0)
			{
				num = Random.Range(0, bank.InFast.Length);
			}
			clip = bank.InFast[num];
		}
		if (stringParameter == "InSlow")
		{
			if (num == 0)
			{
				num = Random.Range(0, bank.InSlow.Length);
			}
			clip = bank.InSlow[num];
		}
		if (stringParameter == "lovingly")
		{
			if (num == 0)
			{
				num = Random.Range(0, bank.SuckLovingly.Length);
			}
			if (floatParameter > 5f)
			{
				num = Random.Range(0, num2);
			}
			clip = bank.SuckLovingly[num];
		}
		if (stringParameter == "prepare")
		{
			if (num == 0)
			{
				num = Random.Range(0, bank.Prepare.Length);
			}
			clip = bank.Prepare[num];
		}
		if (stringParameter == "kiss")
		{
			if (num == 0)
			{
				num = Random.Range(0, bank.Kiss.Length);
			}
			clip = bank.Kiss[num];
		}
		if (stringParameter == "Gulp" || stringParameter == "Gulp")
		{
			if (num == 0)
			{
				num = Random.Range(0, bank.Gulp.Length);
			}
			clip = bank.Gulp[num];
		}
		if (stringParameter == "Sigh")
		{
			if (num == 0)
			{
				num = Random.Range(0, bank.Sigh.Length);
			}
			clip = bank.Sigh[num];
		}
		if (stringParameter == "Aww")
		{
			if (num == 0)
			{
				num = Random.Range(0, bank.Aww.Length);
			}
			clip = bank.Aww[num];
		}
		if (stringParameter == "Ew")
		{
			if (num == 0)
			{
				num = Random.Range(0, bank.Ew.Length);
			}
			clip = bank.Ew[num];
		}
		if (stringParameter == "Tease")
		{
			if (num == 0 && num2 < 1)
			{
				num = Random.Range(0, bank.Tease.Length);
			}
			if (num == 0 && num2 > 0)
			{
				num = Random.Range(0, num2);
			}
			clip = bank.Tease[num];
		}
		if (num2 > 1)
		{
			Random.Range(0, num2);
		}
		if (!audio1.isPlaying)
		{
			if (floatParameter != 0f && Random.Range(0f, floatParameter) > floatParameter - 1f)
			{
				audio1.clip = clip;
				audio1.Play();
			}
			if (floatParameter == 0f)
			{
				audio1.clip = clip;
				audio1.Play();
			}
		}
		if (stringParameter == "Bob" || stringParameter == "bob")
		{
			if (num == 0)
			{
				num = Random.Range(0, bank.Bob.Length);
			}
			clip = bank.Bob[num];
			SFX2.clip = clip;
			SFX2.Play();
		}
		if (stringParameter == "Splat" || stringParameter == "splat")
		{
			if (num == 0)
			{
				num = Random.Range(0, bank.Splat.Length);
			}
			clip = bank.Splat[num];
			if (!SFX.isPlaying)
			{
				SFX.clip = clip;
				SFX.Play();
			}
			if (SFX.isPlaying)
			{
				SFX2.clip = clip;
				SFX2.Play();
			}
		}
		if (stringParameter == "Squelch" || stringParameter == "squelch")
		{
			if (num == 0)
			{
				num = Random.Range(0, bank.Squelch.Length);
			}
			clip = bank.Squelch[num];
			if (!SFX.isPlaying)
			{
				SFX.clip = clip;
				SFX.Play();
			}
			if (SFX.isPlaying)
			{
				SFX2.clip = clip;
				SFX2.Play();
			}
		}
		if (stringParameter == "WetSlide" || stringParameter == "wetSlide")
		{
			if (num == 0)
			{
				num = Random.Range(0, bank.WetSlide.Length);
			}
			clip = bank.WetSlide[num];
			if (!SFX.isPlaying)
			{
				SFX.clip = clip;
				SFX.Play();
			}
			if (SFX.isPlaying)
			{
				SFX2.clip = clip;
				SFX2.Play();
			}
		}
		switch (stringParameter)
		{
		case "Thrust":
		case "thrust":
		case "Thrust1":
		case "thrust1":
			if (num == 0)
			{
				num = Random.Range(0, bank.Thrust1.Length);
			}
			clip = bank.Thrust1[num];
			if (!SFX.isPlaying)
			{
				SFX.clip = clip;
				SFX.Play();
			}
			if (SFX.isPlaying)
			{
				SFX2.clip = clip;
				SFX2.Play();
			}
			break;
		}
		if (stringParameter == "Thrust2" || stringParameter == "thrust2" || stringParameter == "Thrust2" || stringParameter == "thrust2")
		{
			if (num == 0)
			{
				num = Random.Range(0, bank.Thrust2.Length);
			}
			clip = bank.Thrust2[num];
			if (!SFX.isPlaying)
			{
				SFX.clip = clip;
				SFX.Play();
			}
			if (SFX.isPlaying)
			{
				SFX2.clip = clip;
				SFX2.Play();
			}
		}
		if (stringParameter == "Clap" || stringParameter == "clap")
		{
			if (num == 0)
			{
				num = Random.Range(0, bank.Clap.Length);
			}
			clip = bank.Clap[num];
			if (!SFX.isPlaying)
			{
				SFX.clip = clip;
				SFX.Play();
			}
			if (SFX.isPlaying)
			{
				SFX2.clip = clip;
				SFX2.Play();
			}
		}
		if (stringParameter == "Cim1")
		{
			if (num == 0)
			{
				num = Random.Range(0, bank.Cim1.Length);
			}
			clip = bank.Cim1[num];
			if (!SFX.isPlaying)
			{
				SFX.clip = clip;
				SFX.Play();
			}
			if (SFX.isPlaying)
			{
				SFX2.clip = clip;
				SFX2.Play();
			}
		}
		if (stringParameter == "lick")
		{
			if (num == 0)
			{
				num = Random.Range(0, bank.Lick.Length);
			}
			clip = bank.Lick[num];
			if (!SFX.isPlaying)
			{
				SFX.clip = clip;
				SFX.Play();
			}
			if (SFX.isPlaying)
			{
				SFX2.clip = clip;
				SFX2.Play();
			}
		}
		if (stringParameter == "Squeeze")
		{
			clip = bank.Squeeze;
			if (!SFX.isPlaying)
			{
				SFX.clip = clip;
				SFX.Play();
			}
			if (SFX.isPlaying)
			{
				SFX2.clip = clip;
				SFX2.Play();
			}
		}
		if (stringParameter == "Pop")
		{
			clip = bank.Pop;
			if (!SFX.isPlaying)
			{
				SFX.clip = clip;
				SFX.Play();
			}
			if (SFX.isPlaying)
			{
				SFX2.clip = clip;
				SFX2.Play();
			}
		}
		if (stringParameter == "BowserGrowl")
		{
			int maxExclusive = (int)floatParameter;
			if (floatParameter > 5f)
			{
				num = Random.Range(0, maxExclusive);
			}
			bwow.clip = bank.BowserGrowl[num];
			bwow.Play();
		}
		if (stringParameter == "BowserGrunt")
		{
			int maxExclusive2 = (int)floatParameter;
			if (floatParameter > 5f)
			{
				num = Random.Range(0, maxExclusive2);
			}
			if (!bwow.isPlaying)
			{
				bwow.clip = bank.BowserGrunt[num];
				bwow.Play();
			}
		}
		if (stringParameter == "BowserAlmost")
		{
			clip = bank.BowserAlmost;
			bwow.clip = clip;
			bwow.Play();
		}
		if (stringParameter == "BowserRoar")
		{
			clip = bank.BowserRoar;
			bwow.clip = clip;
			bwow.Play();
		}
		if (!audio1.isPlaying)
		{
			if (floatParameter != 0f && Random.Range(0f, floatParameter) > floatParameter - 1f)
			{
				bwow.clip = clip;
				bwow.Play();
			}
			if (floatParameter == 0f)
			{
				bwow.clip = clip;
				bwow.Play();
			}
		}
	}

	public void PlaySetSounds1(AnimationEvent animationEvent)
	{
		int intParameter = animationEvent.intParameter;
		AudioClip clip = bank.SetSounds1[intParameter];
		audio1.clip = clip;
		if (!audio1.isPlaying)
		{
			audio1.Play();
		}
	}

	public void PlaySetSounds2(AnimationEvent animationEvent)
	{
		int intParameter = animationEvent.intParameter;
		AudioClip clip = bank.SetSounds2[intParameter];
		audio1.clip = clip;
		if (!audio1.isPlaying)
		{
			audio1.Play();
		}
	}
}
