using UnityEngine;

public class Coin : MonoBehaviour
{
	public PScript p;

	public AudioSource a;

	public bool NotACoin;

	private void Start()
	{
		p = GameObject.Find("playeranim").GetComponent<PScript>();
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (collision.name.Contains("player"))
		{
			if (!NotACoin)
			{
				p.CoinGet(1);
			}
			a.Play();
			Object.Destroy(base.gameObject);
		}
		if (collision.name.Contains("Koopa") && collision.GetComponent<KoopaEnemy>().rolling)
		{
			if (!NotACoin)
			{
				p.CoinGet(1);
			}
			a.Play();
			if (!NotACoin)
			{
				Object.Destroy(base.gameObject);
			}
		}
	}
}
