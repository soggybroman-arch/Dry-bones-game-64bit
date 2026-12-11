using UnityEngine;

public class Goomba : MonoBehaviour
{
	public Rigidbody2D rb;

	public bool flip;

	public GameObject enemy;

	public float timer;

	private Animator anim;

	public int stage;

	public bool canwalk = true;

	public bool spinleft;

	public float speed;

	public float setspeed;

	public bool ground;

	public GameObject coin;

	public SoundBank sfx;

	public AudioClip bump;

	public AudioClip pop;

	public GameObject p;

	public bool down;

	public int timer2;

	private void Start()
	{
		rb = base.gameObject.GetComponent<Rigidbody2D>();
		anim = GetComponent<Animator>();
		sfx = GameObject.Find("Audio SFX").GetComponent<SoundBank>();
		p = GameObject.Find("playeranim");
		speed = 0f;
		setspeed = 1.1f;
	}

	private void FixedUpdate()
	{
		if (rb.velocity.y == 0f)
		{
			ground = true;
		}
		if (rb.velocity.y != 0f)
		{
			ground = false;
		}
		Vector3 vector = base.transform.InverseTransformDirection(rb.velocity);
		if (vector.y < 0f)
		{
			down = true;
		}
		if (vector.y > -0.01f)
		{
			down = false;
		}
		if (timer2 > 0)
		{
			timer2--;
		}
		if (p.transform.position.x > base.gameObject.transform.position.x - 15f)
		{
			speed = setspeed;
		}
		if (canwalk)
		{
			if (flip)
			{
				base.transform.position = new Vector2(base.transform.position.x + speed * Time.deltaTime, base.transform.position.y);
				base.transform.localScale = new Vector3(-1f, 1f, 1f);
			}
			if (!flip)
			{
				base.transform.position = new Vector2(base.transform.position.x - speed * Time.deltaTime, base.transform.position.y);
				base.transform.localScale = new Vector3(1f, 1f, 1f);
			}
		}
		if (timer > 1f)
		{
			timer--;
		}
		if (timer < 5f && timer > 1f)
		{
			Object.Destroy(base.gameObject);
		}
		if (timer < 1f && timer > 0f)
		{
			anim.Play("koopa emerge");
			canwalk = true;
		}
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if ((collision.name.Contains("killAll") || collision.name.Contains("killEnemy") || collision.name.Contains("ShellKill")) && collision.isTrigger && canwalk)
		{
			anim.Play("die");
			sfx.audiosource.clip = bump;
			sfx.audiosource.Play();
			canwalk = false;
			timer = 30f;
		}
		if (collision.name.Contains("player") && collision.GetComponent<PScript>().down && canwalk)
		{
			anim.Play("die");
			sfx.audiosource.clip = pop;
			sfx.audiosource.Play();
			canwalk = false;
			timer = 30f;
		}
	}

	private void OnTriggerStay2D(Collider2D collision)
	{
		if (collision.name.Contains("fireball"))
		{
			Object.Instantiate(coin, new Vector3(base.gameObject.transform.position.x, base.gameObject.transform.position.y, 0f), Quaternion.identity);
			Object.Destroy(base.gameObject);
		}
		if (!down && !collision.name.Contains("fireball") && !collision.name.Contains("player") && !collision.name.Contains("killAll") && !collision.name.Contains("confiner") && timer2 < 1)
		{
			flip = !flip;
			timer2 = 20;
		}
		if (collision.name.Contains("instakill"))
		{
			Object.Destroy(base.gameObject);
		}
	}
}
