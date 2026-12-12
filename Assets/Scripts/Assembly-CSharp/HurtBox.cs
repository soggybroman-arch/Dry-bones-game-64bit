using UnityEngine;

public class HurtBox : MonoBehaviour
{
	public int health;

	public Animator anim;

	public SpriteRenderer healthmeter;

	public Sprite[] meters;

	public PScript pscript;

	private int timer;

	public SpriteRenderer[] parts;

	private void Start()
	{
		health = 3;
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
		healthmeter.sprite = meters[health];
		if (timer > 0)
		{
			timer--;
			if (timer % 2 == 0)
			{
				SpriteRenderer[] array = parts;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].enabled = false;
				}
			}
			if (timer % 2 == 1)
			{
				SpriteRenderer[] array = parts;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].enabled = true;
				}
			}
		}
		if (timer == 0)
		{
			SpriteRenderer[] array = parts;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].enabled = true;
			}
		}
	}

	public void OnTriggerEnter2D(Collider2D collision)
	{
		if (collision.name.Contains("Attack") && !pscript.dead && timer < 1)
		{
			health--;
			pscript.invincibility = 10f;
			timer = 40;
			if (health > 0)
			{
				anim.Play("bowserHurt");
			}
			if (health == 0)
			{
				anim.Play("bowserdie");
			}
		}
	}

	public void Heal()
	{
		health = 3;
	}
}
