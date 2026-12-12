using UnityEngine;

public class CumMeter : MonoBehaviour
{
	public GameObject meter;

	public float lvl;

	public bool kegel;

	public bool canKegel;

	public Transform t;

	public float x;

	public float y;

	public float rate;

	public float rate2;

	public float intensity;

	public GlowLevel lvls;

	public CumShooter shooter;

	public bool came;

	private AudioSource asource;

	public int pulses;

	public bool cumming;

	public SoundBank bank;

	private int timer;

	public Animator anim;

	public PovPeachManager mngr;

	public GameObject resetbutton;

	public bool ButtonKegel;

	public bool ButtonKegelJustReleased;

	public void KegelDown()
	{
		ButtonKegel = true;
	}

	public void KegelUp()
	{
		ButtonKegelJustReleased = ButtonKegel;
		ButtonKegel = false;
	}

	private void Start()
	{
		ResetValues();
		asource = base.gameObject.GetComponent<AudioSource>();
	}

	public void ResetValues()
	{
		kegel = false;
		canKegel = true;
		resetbutton.SetActive(value: false);
		came = false;
		cumming = false;
		lvl = 0f;
		intensity = 0.001f;
		rate = 0f;
		rate2 = 0f;
		pulses = 0;
		lvls.intensity = 0f;
		timer = 0;
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
		t.localScale = new Vector3(x, y, 1f);
		if ((Input.GetKey(KeyCode.Z) || ButtonKegel) && canKegel)
		{
			kegel = true;
			if (rate2 < 0.1f)
			{
				rate2 += 0.01f;
			}
			if ((double)y > 0.83)
			{
				x += rate2;
				y -= rate2;
				if (!cumming && lvl > 0.01f)
				{
					lvl -= rate * (rate2 * 35f * 3f);
				}
				if (cumming && lvl > 0.01f)
				{
					lvl -= rate * (rate2 * 100f * 3f);
				}
			}
		}
		if (lvl < 0f)
		{
			lvl = 0f;
		}
		if (Input.GetKeyUp(KeyCode.Z) || ButtonKegelJustReleased)
		{
			rate2 = 0f;
			kegel = false;
			canKegel = false;
			ButtonKegelJustReleased = false;
		}
		if (!kegel)
		{
			if (!cumming)
			{
				if (y < 1f)
				{
					y += 0.06f;
				}
				if (x > 1f)
				{
					x -= 0.06f;
				}
			}
			if (cumming)
			{
				if (y < 1f)
				{
					y += 0.06f + (float)pulses * 0.01f;
				}
				if (x > 1f)
				{
					x -= 0.06f + (float)pulses * 0.01f;
				}
			}
		}
		if (x < 1f)
		{
			x = 1f;
		}
		if (y > 1f)
		{
			canKegel = true;
			y = 1f;
		}
		if (y == 1f)
		{
			canKegel = true;
		}
		if (lvl <= 1f + rate)
		{
			meter.transform.localScale = new Vector3(1f, lvl, 1f);
		}
		if (!cumming)
		{
			lvl += rate / 4f;
			if (rate < intensity)
			{
				rate += 0.0007f;
			}
			if (rate > intensity)
			{
				rate -= 0.004f;
			}
		}
		if (cumming)
		{
			lvl += rate;
			if (rate < intensity + 0.02f)
			{
				rate += 0.001f + (float)pulses * 0.002f;
			}
			if (rate > intensity + 0.02f)
			{
				rate -= 0.0004f;
			}
		}
		if (!cumming)
		{
			intensity = lvls.intensity;
		}
		if ((Input.GetKeyDown(KeyCode.Z) || ButtonKegel) && canKegel)
		{
			if (pulses > 1)
			{
				pulses--;
			}
			if (pulses > 0 && (double)rate < 0.16)
			{
				intensity -= 0.001f * (2f - rate * 10f);
			}
		}
		if (lvl >= 1f && !came && rate < 0.2f)
		{
			if (!cumming)
			{
				intensity = 0.04f;
			}
			if (cumming)
			{
				if (intensity < lvls.intensity + 0.02f)
				{
					intensity = lvls.intensity + 0.02f;
				}
				intensity += 0.01f;
			}
			cumming = true;
			if (!asource.isPlaying)
			{
				asource.Play();
			}
			rate += 0.005f * (float)pulses;
			lvl = 0f;
			pulses++;
		}
		if (cumming && intensity < 0.03f)
		{
			pulses = 0;
			cumming = false;
		}
		if (rate >= 0.2f && !came)
		{
			timer++;
		}
		if (timer == 8)
		{
			asource.Play();
		}
		if (timer == 13)
		{
			asource.Play();
			if (mngr.pose == "blowjob")
			{
				anim.Play("pov bj cum 1 shock");
			}
			if (mngr.pose == "titjob")
			{
				anim.Play("pov titjob Cum");
			}
		}
		if (timer == 25 && !came)
		{
			bank.audiosource.clip = bank.bustNut;
			bank.audiosource.Play();
			Cum();
		}
		if (timer == 100 && !came)
		{
			AfterCum();
		}
	}

	public void Kegel()
	{
		if (lvl > 0.01f)
		{
			lvl -= 0.01f;
		}
	}

	public void Kegel2()
	{
		if (lvl > 0.02f)
		{
			lvl -= 0.02f;
		}
	}

	public void Cum()
	{
		shooter.ShootCum1();
	}

	public void AfterCum()
	{
		mngr.situation = "came";
		mngr.Dialog();
		came = true;
		resetbutton.SetActive(value: true);
	}
}
