using UnityEngine;

public class Block : MonoBehaviour
{
	public bool brick;

	public bool Q;

	public bool Powerup;

	public bool over;

	public bool iblock;

	public bool TENcoin;

	public GameObject sfx;

	public int timer;

	public Animator anim;

	public AudioSource a1;

	public PScript p;

	private void Start()
	{
		anim = base.gameObject.GetComponent<Animator>();
		a1 = base.gameObject.GetComponent<AudioSource>();
		p = GameObject.Find("playeranim").GetComponent<PScript>();
		sfx = GameObject.Find("Audio SFX");
		MonoBehaviour.print(anim);
		timer = 300;
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
		if (timer < 295 && timer > 0)
		{
			timer -= 2;
		}
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (collision.name.Contains("Attack") || collision.name.Contains("Kill"))
		{
			if (!TENcoin)
			{
				if (!Q && !brick)
				{
					anim.SetTrigger("1");
					if (!a1.isPlaying)
					{
						a1.Play();
					}
				}
				if (Q && !over)
				{
					anim.SetTrigger("1");
					if (!over)
					{
						a1.Play();
					}
					p.CoinGet(1);
					over = true;
				}
				if (brick)
				{
					if (p.powerup > 1)
					{
						anim.SetTrigger("1");
						if (!a1.isPlaying)
						{
							a1.Play();
						}
					}
					if (p.powerup == 1)
					{
						anim.SetTrigger("0");
					}
				}
			}
			if (TENcoin && !over)
			{
				if (timer > 295)
				{
					anim.Play("TENBlockCoin");
					a1.Play();
					CoinGet();
					timer = 290;
				}
				if (timer < 290 && !over)
				{
					anim.Play("TENBlockCoin");
					a1.Play();
					CoinGet();
				}
				if (timer < 1 && !over)
				{
					anim.Play("TENBlockCoin2");
					a1.Play();
					CoinGet();
					over = true;
				}
			}
		}
		if (!collision.name.Contains("Koopa"))
		{
			return;
		}
		if (collision.GetComponent<KoopaEnemy>().rolling && TENcoin && !over)
		{
			anim.Play("TENBlockCoin");
			a1.Play();
			CoinGet();
			if (timer > 295)
			{
				timer = 290;
			}
			if (timer < 290 && !over)
			{
				anim.Play("TENBlockCoin");
				a1.Play();
				CoinGet();
			}
			if (timer < 1 && !over)
			{
				anim.Play("TENBlockCoin2");
				a1.Play();
				CoinGet();
				over = true;
			}
		}
		if (!TENcoin)
		{
			return;
		}
		if (!over)
		{
			if (timer > 295)
			{
				timer = 290;
			}
			if (timer < 290 && !over)
			{
				anim.Play("TENBlockCoin");
				CoinGet();
			}
		}
		if (over)
		{
			anim.Play("TENBlockCoin2");
			CoinGet();
		}
	}

	public void PowerupAppears()
	{
		sfx.GetComponent<AudioSource>().clip = sfx.GetComponent<SoundBank>().powerupAppears;
		sfx.GetComponent<AudioSource>().Play();
	}

	public void CoinGet()
	{
		sfx.GetComponent<AudioSource>().clip = sfx.GetComponent<SoundBank>().Coin;
		sfx.GetComponent<AudioSource>().Play();
		p.coins++;
	}

	public void BlockHit()
	{
		if (!TENcoin)
		{
			if (!Q && !brick)
			{
				anim.SetTrigger("1");
				if (!a1.isPlaying)
				{
					a1.Play();
				}
			}
			if (Q && !over)
			{
				anim.SetTrigger("1");
				if (!over)
				{
					a1.Play();
				}
				p.CoinGet(1);
				over = true;
			}
			if (brick)
			{
				if (p.powerup > 1)
				{
					anim.SetTrigger("1");
					if (!a1.isPlaying)
					{
						a1.Play();
					}
				}
				if (p.powerup == 1)
				{
					anim.SetTrigger("0");
				}
			}
		}
		if (TENcoin && !over)
		{
			if (timer > 295)
			{
				anim.Play("TENBlockCoin");
				a1.Play();
				CoinGet();
				timer = 290;
			}
			if (timer < 290 && !over)
			{
				anim.Play("TENBlockCoin");
				a1.Play();
				CoinGet();
			}
			if (timer < 1 && !over)
			{
				anim.Play("TENBlockCoin2");
				a1.Play();
				CoinGet();
				over = true;
			}
		}
	}
}
