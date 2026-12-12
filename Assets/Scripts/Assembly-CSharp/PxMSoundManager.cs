using System.Collections;
using TMPro;
using UnityEngine;

public class PxMSoundManager : MonoBehaviour
{
	public GameObject MainController;

	public float arousal;

	public float pleasure;

	public float addition;

	public int streak;

	public int hiscore;

	public Animator anim;

	public Animator pointspos;

	private GameObject pointsholderL;

	private Animator pointsL;

	private TextMeshProUGUI pointsLt;

	private GameObject pointsholderR;

	private Animator pointsR;

	public TextMeshProUGUI pointsRt;

	public AudioSource[] songs;

	public AudioSource Won;

	public AudioSource post;

	public float songlength;

	public float currenttime;

	public int currentsong;

	public bool orgasming;

	public AudioSource peachsfx1;

	public AudioSource soundfx1;

	public AudioSource bowsersfx1;

	public AudioSource mariosfx1;

	public AudioSource peachsfx2;

	public AudioSource soundfx2;

	public AudioSource bowsersfx2;

	public AudioSource mariosfx2;

	public AudioClip smallThrust;

	public AudioClip medThrust;

	public AudioClip bigThrust;

	public string[] animations;

	[Header("Mouth anim")]
	public AutoAnim mouthAnim;

	public float previoustime;

	public bool restart;

	private bool started;

	public AudioPicker soundmngr;

	public GameObject metronome;

	public GameObject leftPoint;

	public GameObject rightPoint;

	public bool metleft;

	public Animator CamAnim;

	public GlowLevel glow;

	public int beatTimer;

	private bool canThrust;

	private Vector3 midpoint;

	public bool after;

	public bool invincible;

	public AudioSource invinciblemusic;

	private int timeSinceThrust;

	public int bars;

	public bool RythmGame;

	public Outfit outfit;

	private void Start()
	{
		pointsholderL = GameObject.Find("pointsholderL");
		pointsholderR = GameObject.Find("pointsholderR");
		pointsL = pointsholderL.GetComponent<Animator>();
		pointsR = pointsholderR.GetComponent<Animator>();
		pointsLt = pointsholderL.GetComponent<TextMeshProUGUI>();
		pointsRt = pointsholderR.GetComponent<TextMeshProUGUI>();
		addition = 1f;
		QualitySettings.vSyncCount = 0;
		FrameGate.SetRate(30);
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
		if (!RythmGame && Input.GetKeyDown(KeyCode.Space))
		{
			anim.SetTrigger("next");
		}
		if (!RythmGame)
		{
			return;
		}
		if (peachsfx2.isPlaying && !mouthAnim.open)
		{
			mouthAnim.Open();
		}
		if (!peachsfx2.isPlaying && !mouthAnim.close)
		{
			mouthAnim.Close();
		}
		if (Input.GetKeyDown(KeyCode.RightShift))
		{
			Arousal();
		}
		if (Input.GetKeyDown(KeyCode.LeftShift))
		{
			arousal -= 0.1f;
		}
		if (Input.GetKeyDown(KeyCode.Space) && !started)
		{
			started = true;
			peachsfx1.volume = 0f;
			bowsersfx1.volume = 0f;
			mariosfx1.volume = 0f;
			soundfx1.volume = 0f;
			anim.SetTrigger("begin");
			StartAll();
		}
		songlength = songs[currentsong].clip.length;
		currenttime = songs[currentsong].time;
		if (arousal < 2f && arousal > 0f)
		{
			currentsong = 0;
			songs[0].volume = 1f;
			songs[1].volume = 0f;
			songs[2].volume = 0f;
			songs[3].volume = 0f;
			songs[4].volume = 0f;
			songs[5].volume = 0f;
			songs[6].volume = 0f;
			songs[7].volume = 0f;
		}
		if (arousal > 2f && arousal < 3f)
		{
			currentsong = 0;
			songs[0].volume = 1f - (arousal - 2f);
			songs[1].volume = 0f + (arousal - 2f);
			songs[2].volume = 0f;
			songs[3].volume = 0f;
			songs[4].volume = 0f;
			songs[5].volume = 0f;
			songs[6].volume = 0f;
			songs[7].volume = 0f;
			currentsong = 1;
		}
		if (arousal > 3f && arousal < 4f && currentsong == 1)
		{
			songs[currentsong].loop = false;
			if (!songs[currentsong].isPlaying)
			{
				NextSong();
			}
		}
		if (arousal > 4f && arousal < 5f && currentsong == 2)
		{
			songs[currentsong].loop = false;
			if (!songs[currentsong].isPlaying)
			{
				NextSong();
			}
		}
		if (arousal > 5f && arousal < 6f && currentsong == 3)
		{
			songs[currentsong].loop = false;
			if (!songs[currentsong].isPlaying)
			{
				NextSong();
			}
		}
		if (arousal > 6f && arousal < 7f && currentsong == 4)
		{
			songs[currentsong].loop = false;
			if (!songs[currentsong].isPlaying)
			{
				NextSong();
			}
		}
		if (arousal > 7f && arousal < 8f && currentsong == 5)
		{
			songs[currentsong].loop = false;
			if (!songs[currentsong].isPlaying)
			{
				NextSong();
			}
		}
		if (arousal >= 8f && currentsong == 6)
		{
			songs[currentsong].loop = false;
			if (!songs[currentsong].isPlaying)
			{
				NextSong();
			}
		}
		if (currentsong == 7 && currenttime > 6.4f && currenttime < 7f)
		{
			orgasming = true;
			anim.SetTrigger("cum");
		}
		if (orgasming && !songs[7].isPlaying)
		{
			arousal = 0f;
			orgasming = false;
			after = true;
			Won.Play();
			post.Play();
			currentsong = -1;
		}
		if (beatTimer > -1)
		{
			beatTimer--;
		}
		if (timeSinceThrust > -1)
		{
			timeSinceThrust--;
		}
		if (canThrust && Input.GetKeyDown(KeyCode.Space))
		{
			if (beatTimer > 13 && beatTimer < 19)
			{
				if (!invincible)
				{
					TimedThrust();
				}
				if (invincible)
				{
					TimedThrustPerfect();
				}
			}
			if (beatTimer >= 19)
			{
				TimedThrustPerfect();
			}
			if (beatTimer > 1 && beatTimer < 7)
			{
				if (!invincible)
				{
					TimedThrust();
				}
				if (invincible)
				{
					TimedThrustPerfect();
				}
			}
			if (beatTimer <= 1)
			{
				TimedThrustPerfect();
			}
			canThrust = false;
		}
		if (restart)
		{
			StartCoroutine(Beat());
		}
		if (beatTimer > 17)
		{
			metronome.transform.localScale = new Vector3(0.55f, 0.55f, 0.3f);
			metronome.GetComponent<SpriteRenderer>().color = new Color(0f, 1f, 0f);
			if (!metleft)
			{
				metronome.transform.position = rightPoint.transform.position;
			}
			if (metleft)
			{
				metronome.transform.position = leftPoint.transform.position;
			}
		}
		if (beatTimer < 17)
		{
			if (beatTimer > 11 && !metleft)
			{
				canThrust = true;
				midpoint = (metronome.transform.position + leftPoint.transform.position) / 2f;
				metronome.transform.position = midpoint;
				metronome.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f);
				metronome.transform.localScale = new Vector3(0.5f, 0.4f, 0.3f);
			}
			if (beatTimer > 11 && metleft)
			{
				canThrust = true;
				midpoint = (metronome.transform.position + rightPoint.transform.position) / 2f;
				metronome.transform.position = midpoint;
				metronome.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f);
				metronome.transform.localScale = new Vector3(0.5f, 0.4f, 0.3f);
			}
		}
		if (invinciblemusic.isPlaying)
		{
			invincible = true;
		}
		if (!invinciblemusic.isPlaying)
		{
			invincible = false;
		}
	}

	public IEnumerator RestartOff()
	{
		yield return new WaitForEndOfFrame();
		restart = false;
	}

	public IEnumerator Beat()
	{
		restart = false;
		while (!after)
		{
			beatTimer = 20;
			hiscore = streak;
			yield return new WaitForSeconds(0.4178f);
			MonoBehaviour.print("go on");
			bars++;
			Play();
			if (!orgasming && !after)
			{
				anim.Play(0, 0);
			}
			metleft = !metleft;
			if (streak == hiscore)
			{
				addition = 1f;
				streak = 1;
			}
			if (currenttime > songs[currentsong].clip.length - 1f)
			{
				MonoBehaviour.print("restarting");
				bars = 0;
				restart = true;
				break;
			}
		}
	}

	private void StartAll()
	{
		StartCoroutine(Beat());
		AudioSource[] array = songs;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Play();
		}
	}

	private void MuteAll()
	{
		AudioSource[] array = songs;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].enabled = false;
		}
	}

	private void Finish()
	{
		after = true;
		Won.Play();
		post.Play();
	}

	public void CamBounce()
	{
	}

	public void TimedThrust()
	{
		addition += 2f;
		pointsLt.color = new Color32(55, 135, byte.MaxValue, byte.MaxValue);
		pointsRt.color = new Color32(55, 135, byte.MaxValue, byte.MaxValue);
		if (Random.Range(0, 3) == 0 && peachsfx2.clip != null)
		{
			peachsfx2.Play();
		}
		soundfx2.clip = medThrust;
		soundfx2.Play();
		DisplayPointsBlue();
		streak = 0;
		CamAnim.Play("1");
		Arousal();
	}

	public void TimedThrustPerfect()
	{
		addition += streak * 2;
		pointsLt.color = new Color32(240, 180, 45, byte.MaxValue);
		pointsRt.color = new Color32(240, 180, 45, byte.MaxValue);
		peachsfx2.Play();
		soundfx2.clip = bigThrust;
		soundfx2.Play();
		DisplayPoints();
		streak++;
		CamAnim.Play("2");
		Arousal2();
	}

	private void DisplayPointsBlue()
	{
		pleasure += 2f;
		if (metleft)
		{
			pointsLt.text = "+" + 2;
			pointsholderL.GetComponent<Animator>().Play("points");
		}
		if (!metleft)
		{
			pointsRt.text = "+" + 2;
			pointsholderR.GetComponent<Animator>().Play("points");
		}
	}

	private void DisplayPoints()
	{
		pleasure += addition;
		if (metleft)
		{
			pointsLt.text = "+" + addition;
			pointsholderL.GetComponent<Animator>().Play("points");
		}
		if (!metleft)
		{
			pointsRt.text = "+" + addition;
			pointsholderR.GetComponent<Animator>().Play("points");
		}
		pointspos.SetTrigger("next");
	}

	public void Arousal()
	{
		if ((float)currentsong + 2.1f > arousal)
		{
			arousal += 0.1f;
		}
		glow.blushIntensity = arousal / 10f + 0.16f;
		glow.glowIntensity = arousal / 10f + 0.2f;
		glow.Apply();
	}

	public void Arousal2()
	{
		if ((float)currentsong + 2.1f > arousal)
		{
			arousal += 0.22f;
		}
		glow.blushIntensity = arousal / 10f + 0.16f;
		glow.glowIntensity = arousal / 10f + 0.2f;
		glow.Apply();
	}

	public void Play()
	{
		mariosfx2.Play();
		peachsfx2.clip = peachsfx1.clip;
		if (bowsersfx2.clip != null)
		{
			bowsersfx2.Play();
		}
	}

	private void NextSong()
	{
		songs[currentsong].volume = 0f;
		currentsong++;
		songs[currentsong].volume = 1f;
		if (currentsong == 7 && !songs[7].isPlaying)
		{
			songs[7].Play();
		}
	}

	public void PowerStar()
	{
		if (!invinciblemusic.isPlaying)
		{
			invinciblemusic.Play();
		}
		MuteAll();
	}

	public void StartRythmGame()
	{
		if (after)
		{
			MainController.GetComponent<OverallManager>().povMode();
			return;
		}
		anim.Play("pov missionary tease");
		RythmGame = true;
	}
}
