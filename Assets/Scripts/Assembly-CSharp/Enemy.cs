using UnityEngine;

public class Enemy : MonoBehaviour
{
	public bool bulletBill;

	public GameObject bullet;

	public GameObject player;

	public Animator anim;

	public GameObject origin;

	public bool canflip;

	public float dist;

	private AudioSource a;

	private void Start()
	{
		anim = base.gameObject.GetComponent<Animator>();
		a = GetComponent<AudioSource>();
		player = GameObject.Find("Player");
	}

	private void FixedUpdate()
	{
		dist = Vector2.Distance(player.transform.position, bullet.transform.position);
		if (dist < 10f)
		{
			anim.SetTrigger("1");
		}
		if (dist > 10f)
		{
			anim.Play("bullet bill nothing");
		}
		if (bulletBill && canflip)
		{
			if (player.transform.position.x < origin.transform.position.x)
			{
				base.gameObject.transform.localScale = new Vector3(-0.687f, 0.687f, 0.687f);
			}
			if (player.transform.position.x > origin.transform.position.x)
			{
				base.gameObject.transform.localScale = new Vector3(0.687f, 0.687f, 0.687f);
			}
		}
	}

	public void PlaySound()
	{
		a.Play();
	}

	public void Canflip()
	{
		canflip = true;
	}

	public void CannotFlip()
	{
		canflip = false;
	}
}
