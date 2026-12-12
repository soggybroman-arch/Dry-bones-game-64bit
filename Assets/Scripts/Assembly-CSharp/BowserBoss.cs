using UnityEngine;

public class BowserBoss : MonoBehaviour
{
	public OverallManager overall;

	public HurtBox hurtbox;

	private AudioSource a;

	public AudioClip[] grunt;

	public AudioClip roar;

	public AudioClip coin;

	public AudioClip slam;

	public AudioClip die;

	public AudioClip die2;

	public AudioClip fightMusic;

	public AudioClip winmusic;

	public AudioClip pain;

	public AudioClip fire;

	public AudioSource a2;

	public AudioSource music;

	private bool died;

	private GameObject Player;

	private int timer;

	private int hittimer;

	private void Start()
	{
		a = GetComponent<AudioSource>();
		Player = GameObject.Find("playeranim");
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
		if (!died)
		{
			if (Vector2.Distance(Player.transform.position, base.transform.position) < 3f && timer < 1)
			{
				GetComponent<Animator>().Play("bowser smal");
				timer = 80;
			}
			if (timer > 0)
			{
				timer--;
			}
			if (hittimer > 0)
			{
				hittimer--;
			}
		}
	}

	public void Swipe()
	{
		GetComponent<Animator>().Play("swip1");
	}

	public void HurtboxHeal()
	{
		hurtbox.health = 3;
		music.clip = fightMusic;
		music.Play();
		Player.GetComponent<PScript>().canmove = false;
	}

	public void GoToPov()
	{
		overall.povMode();
	}

	public void Grunt()
	{
		a.clip = grunt[Random.Range(0, grunt.Length)];
		a.Play();
	}

	public void Roar()
	{
		a.clip = roar;
		a.Play();
	}

	public void Slam()
	{
		a.clip = slam;
		a.Play();
	}

	public void Die()
	{
		a2.clip = coin;
		a2.Play();
		a.clip = die;
		a.Play();
		Time.timeScale = 0.1f;
		music.clip = die2;
		music.Play();
		died = true;
	}

	public void Die2()
	{
		Time.timeScale = 1f;
		music.clip = winmusic;
		music.Play();
	}

	public void Fire()
	{
		a.clip = fire;
		a.Play();
	}

	public void CoinSound()
	{
		a2.clip = coin;
		a2.Play();
		a.clip = pain;
		a.Play();
		hittimer = 40;
	}

	public void CanMove()
	{
		Player.GetComponent<PScript>().canmove = true;
	}

	public void Begin()
	{
		GetComponent<Animator>().SetTrigger("start");
	}

	public void Respawn()
	{
		GetComponent<Animator>().Play("bowser boss nothing");
		died = false;
	}
}
