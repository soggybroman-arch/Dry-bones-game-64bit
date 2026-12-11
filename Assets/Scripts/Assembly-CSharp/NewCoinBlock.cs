using UnityEngine;

public class NewCoinBlock : MonoBehaviour
{
	private Animator anim;

	private AudioSource a1;

	public PScript p;

	public GameObject sfx;

	public bool TenCoin;

	public bool TenCoinStarted;

	public bool Finished;

	public float TenCoinTimer = 3f;

	private void Start()
	{
		anim = base.gameObject.GetComponent<Animator>();
		a1 = base.gameObject.GetComponent<AudioSource>();
		p = GameObject.Find("playeranim").GetComponent<PScript>();
		sfx = GameObject.Find("Audio SFX");
	}

	private void FixedUpdate()
	{
		if (TenCoinStarted)
		{
			TenCoinTimer -= Time.deltaTime;
		}
	}

	public void ShellHit()
	{
		MonoBehaviour.print("Shell hit Coin Block");
		Bump();
	}

	public void Bump()
	{
		if (TenCoin && !TenCoinStarted)
		{
			TenCoinStarted = true;
		}
		if ((TenCoinTimer < 0f || !TenCoin) && !Finished)
		{
			Finished = true;
			CoinGet();
			anim.Play("QBlockCoin");
		}
		else if (!Finished)
		{
			CoinGet();
			anim.Play("TENBlockCoin");
		}
	}

	public void CoinGet()
	{
		sfx.GetComponent<AudioSource>().clip = sfx.GetComponent<SoundBank>().Coin;
		sfx.GetComponent<AudioSource>().Play();
		p.coins++;
	}
}
