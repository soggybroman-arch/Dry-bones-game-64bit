using UnityEngine;

public class EnemyWalk : MonoBehaviour
{
	public Rigidbody2D rb;

	public bool flip;

	public GameObject enemy;

	public float timer;

	private Animator anim;

	public bool koopa;

	private int stage;

	private bool canwalk = true;

	public bool spinshell;

	public float shelltimer;

	private bool spinleft;

	public float speed;

	private bool ground;

	public GameObject coin;

	public bool down;

	private void Start()
	{
		rb = base.gameObject.GetComponent<Rigidbody2D>();
		anim = GetComponent<Animator>();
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
		if (spinshell)
		{
			if (spinleft)
			{
				base.transform.position = new Vector2(base.transform.position.x + 8f * Time.deltaTime, base.transform.position.y);
				base.transform.localScale = new Vector3(-1f, 1f, 1f);
			}
			if (spinleft)
			{
				base.transform.position = new Vector2(base.transform.position.x - 8f * Time.deltaTime, base.transform.position.y);
				base.transform.localScale = new Vector3(1f, 1f, 1f);
			}
		}
		if (shelltimer > 0f)
		{
			shelltimer -= 0.3f;
		}
		if (timer >= 0f)
		{
			if (!koopa)
			{
				timer--;
			}
			if (koopa)
			{
				timer -= 0.06f;
			}
		}
		if (timer == 1f && !koopa)
		{
			Object.Destroy(base.gameObject);
		}
		if (timer < 1f && timer > 0f && koopa)
		{
			anim.Play("koopa emerge");
			canwalk = true;
		}
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (collision.tag != "Player" && !down)
		{
			if (ground)
			{
				flip = !flip;
			}
			if (spinshell)
			{
				spinleft = !spinleft;
			}
		}
		if ((collision.tag == "Player" || collision.name.Contains("killAll")) && collision.isTrigger)
		{
			if (canwalk)
			{
				if (!koopa)
				{
					anim.Play("die");
				}
				if (koopa)
				{
					anim.Play("koopa go in shell");
				}
				canwalk = false;
				timer = 24f;
			}
			if (shelltimer < 0.4f && koopa && spinshell && !canwalk && timer < 23f)
			{
				spinshell = false;
				shelltimer = 1.2f;
			}
			if (shelltimer < 0.4f && koopa && !spinshell && !canwalk && timer < 23f)
			{
				spinshell = true;
				if (collision.transform.position.x > base.transform.position.x)
				{
					spinleft = true;
				}
				if (collision.transform.position.x < base.transform.position.x)
				{
					spinleft = false;
				}
				anim.Play("koopa rolling");
				shelltimer = 1.2f;
			}
		}
		if (collision.name.Contains("fireball"))
		{
			Object.Instantiate(coin, new Vector3(base.gameObject.transform.position.x, base.gameObject.transform.position.y, 0f), Quaternion.identity);
			Object.Destroy(base.gameObject);
		}
	}
}
