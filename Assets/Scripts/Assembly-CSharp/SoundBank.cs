using UnityEngine;

public class SoundBank : MonoBehaviour
{
	public AudioSource audiosource;

	public AudioClip[] SetSounds1;

	public AudioClip[] SetSounds2;

	public AudioClip[] Premade;

	public AudioClip[] Grunt1;

	public AudioClip[] Grunt2;

	public AudioClip[] Giggle;

	public AudioClip[] Smiling;

	public AudioClip[] Asking;

	public AudioClip[] Gasp;

	public AudioClip[] Gulp;

	public AudioClip[] GruntJoy;

	public AudioClip[] Hup;

	public AudioClip[] SuckLovingly;

	public AudioClip[] InSlow;

	public AudioClip[] InFast;

	public AudioClip[] InDeep;

	public AudioClip[] Joy;

	public AudioClip[] TongueGrunt;

	public AudioClip[] TongueOut;

	public AudioClip[] TongueOutJoy;

	public AudioClip[] PleasureMoan;

	public AudioClip[] HeadPat;

	public AudioClip[] Sigh;

	public AudioClip[] Ew;

	public AudioClip[] Scream;

	public AudioClip[] Suck1;

	public AudioClip[] Suck2;

	public AudioClip[] OhSad;

	public AudioClip[] OhGlad;

	public AudioClip[] Ow2;

	public AudioClip[] Ow;

	public AudioClip[] Sensitive;

	public AudioClip[] Whoop;

	public AudioClip[] Woo;

	public AudioClip[] Yay;

	public AudioClip[] Yeah;

	public AudioClip[] Aww;

	public AudioClip[] Kiss;

	public AudioClip[] Cim1;

	public AudioClip[] Cim2;

	public AudioClip[] Lick;

	public AudioClip[] Cough;

	public AudioClip[] Prepare;

	public AudioClip[] Tease;

	public AudioClip[] Teasing;

	public AudioClip[] Squelch;

	public AudioClip[] Splat;

	public AudioClip[] Cum;

	public AudioClip[] Thrust1;

	public AudioClip[] Thrust2;

	public AudioClip[] ThrustNew;

	public AudioClip[] WetSlide;

	public AudioClip[] WetSlapSmall;

	public AudioClip[] WetSlapMid;

	public AudioClip[] Splatter;

	public AudioClip[] Throat;

	public AudioClip[] ThroatBig;

	public AudioClip[] ThroatSlurp;

	public AudioClip[] Clap;

	public AudioClip[] Bob;

	public AudioClip Pop;

	public AudioClip Squeeze;

	public AudioClip powerupAppears;

	public AudioClip Coin;

	public AudioClip BowserAlmost;

	public AudioClip bustNut;

	public AudioClip bwow;

	public AudioClip[] BowserGrunt;

	public AudioClip[] BowserGrowl;

	public AudioClip BowserRoar;

	private void Start()
	{
		audiosource = GetComponent<AudioSource>();
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
	}

	public void PlayGrunt1()
	{
		AudioSource component = base.gameObject.GetComponent<AudioSource>();
		component.clip = Grunt1[1];
		component.Play();
	}
}
