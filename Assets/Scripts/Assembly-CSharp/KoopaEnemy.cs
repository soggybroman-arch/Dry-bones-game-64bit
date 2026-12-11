using UnityEngine;

public class KoopaEnemy : MonoBehaviour
{
	public Rigidbody2D rb;

	public bool flip;

	public GameObject enemy;

	public float timer;

	private Animator anim;

	private int stage;

	public bool canwalk;

	private bool spinleft;

	public float speed;

	public float setspeed;

	public bool shellIdle;

	public bool rolling;

	private bool ground;

	public GameObject coin;

	private GameObject player;

	public SoundBank sfx;

	public AudioClip bump;

	public AudioClip pop;

	public AudioClip pop2;

	public int timer2;

	public AudioSource shellSFX;

	public GameObject p;

	public bool down;

	private void Start()
	{
		rb = base.gameObject.GetComponent<Rigidbody2D>();
		anim = GetComponent<Animator>();
		player = GameObject.Find("playeranim");
		sfx = GameObject.Find("Audio SFX").GetComponent<SoundBank>();
		shellSFX = GetComponentInChildren<AudioSource>();
		p = GameObject.Find("playeranim");
		speed = 0f;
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
		if (rolling)
		{
			if (flip)
			{
				base.transform.position = new Vector2(base.transform.position.x + speed * 8f * Time.deltaTime, base.transform.position.y);
				base.transform.localScale = new Vector3(-1f, 1f, 1f);
			}
			if (!flip)
			{
				base.transform.position = new Vector2(base.transform.position.x - speed * 8f * Time.deltaTime, base.transform.position.y);
				base.transform.localScale = new Vector3(1f, 1f, 1f);
			}
			if (Vector3.Distance(player.transform.position, base.transform.position) > 40f)
			{
				anim.Play("koopa emerge");
				canwalk = true;
				rolling = false;
				sfx.audiosource.clip = pop2;
				sfx.audiosource.Play();
			}
		}
		if (timer2 > 0)
		{
			timer2--;
		}
		if (timer > 0f && !rolling)
		{
			timer--;
		}
		if (timer < 1f && !rolling && !canwalk)
		{
			canwalk = true;
			shellIdle = false;
			anim.Play("koopa emerge");
		}
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if ((collision.name.Contains("killAll") || collision.name.Contains("killEnemy")) && collision.isTrigger && canwalk)
		{
			anim.Play("die");
			canwalk = false;
		}
		if (collision.name.Contains("player"))
		{
			if (collision.GetComponent<PScript>().down && canwalk)
			{
				timer2 = 4;
				anim.Play("koopa go in shell");
				canwalk = false;
				timer = 200f;
				shellIdle = true;
				shellSFX.clip = pop;
				shellSFX.Play();
			}
			if (!sfx.audiosource.isPlaying)
			{
				if (rolling && !collision.GetComponent<PScript>().down && timer < 195f && (!collision.GetComponent<PScript>().right || !flip) && (!collision.GetComponent<PScript>().left || flip))
				{
					collision.GetComponent<PScript>().Die();
				}
				if (rolling && collision.GetComponent<PScript>().down && timer2 < 8)
				{
					timer2 = 11;
					rolling = false;
					anim.Play("koopa shell");
					canwalk = false;
					timer = 200f;
					shellIdle = true;
					shellSFX.clip = pop2;
					shellSFX.Play();
				}
			}
		}
		if (collision.name.Contains("fireball"))
		{
			Object.Instantiate(coin, new Vector3(base.gameObject.transform.position.x, base.gameObject.transform.position.y, 0f), Quaternion.identity);
			Object.Destroy(base.gameObject);
			shellSFX.clip = pop;
			shellSFX.Play();
		}
		if (!collision.name.Contains("fireball") && !collision.name.Contains("checkpoint") && !collision.name.Contains("confiner") && !collision.name.Contains("coin") && collision.tag != "player" && !collision.name.Contains("killAll") && collision.tag != "powerup" && timer2 < 3 && !down)
		{
			flip = !flip;
			sfx.audiosource.clip = bump;
			if (Vector3.Distance(player.transform.position, base.transform.position) < 20f && rolling)
			{
				sfx.audiosource.Play();
			}
			timer2 = 3;
		}
		if (collision.name.Contains("instakill"))
		{
			Object.Destroy(base.gameObject);
		}
	}

	public void OnTriggerStay2D(Collider2D collision)
	{
		if (collision.tag == "Player" && !rolling && shellIdle && timer < 198f)
		{
			anim.Play("koopa rolling");
			timer2 = 11;
			canwalk = false;
			shellSFX.clip = pop;
			shellSFX.Play();
			if (collision.GetComponent<PScript>().right)
			{
				flip = true;
			}
			if (collision.GetComponent<PScript>().left)
			{
				flip = false;
			}
			rolling = true;
		}
	}
}
