using UnityEngine;

public class BooEnemyScript : MonoBehaviour
{
	public GameObject p;

	public PScript pScript;

	public Rigidbody2D rb;

	public GameObject enemy;

	public Animator anim;

	public SoundBank sfx;

	public float PlayerDistance;

	public float PlayerDistanceMax;

	public bool LookedAt;

	public Vector2 Direction;

	public float Speed;

	public float ImmuneTime;

	public bool Hiding = true;

	public float PeekTime = 12f;

	public bool Peeked;

	public bool PlayerDistracted;

	public Vector3 StartingPosition;

	private void Start()
	{
		rb = base.gameObject.GetComponent<Rigidbody2D>();
		anim = GetComponent<Animator>();
		sfx = GameObject.Find("Audio SFX").GetComponent<SoundBank>();
		p = GameObject.Find("playeranim");
		StartingPosition = base.gameObject.transform.position;
		pScript = p.GetComponent<PScript>();
	}

	private void FixedUpdate()
	{
		ImmuneTime -= Time.deltaTime;
		PlayerDistance = Vector3.Distance(base.transform.position, p.transform.position);
		if (pScript.dead || pScript.LevelOver)
		{
			base.gameObject.transform.position = StartingPosition;
		}
		if (PlayerDistance < PlayerDistanceMax)
		{
			if (base.transform.position.x > p.transform.position.x)
			{
				LookedAt = Mathf.Sign(p.transform.localScale.x) == 1f;
				base.transform.localScale = new Vector3(1f, 1f, 1f);
			}
			if (base.transform.position.x < p.transform.position.x)
			{
				LookedAt = Mathf.Sign(p.transform.localScale.x) == -1f;
				base.transform.localScale = new Vector3(-1f, 1f, 1f);
			}
		}
		if ((!LookedAt || PlayerDistracted) && PlayerDistance < PlayerDistanceMax && ImmuneTime < 0f)
		{
			base.transform.position = Vector3.MoveTowards(base.transform.position, p.transform.position, Speed * Time.deltaTime);
			if (Hiding)
			{
				Hiding = false;
				Peeked = false;
				PeekTime = 12f;
				anim.Play("Boo Reveal");
			}
			if (!p.GetComponent<Animator>().GetCurrentAnimatorClipInfo(0)[0].clip.name.Contains("onPhone"))
			{
				PlayerDistracted = false;
			}
			return;
		}
		if (!Hiding)
		{
			Hiding = true;
			anim.Play("Boo Hide");
		}
		PeekTime -= Time.deltaTime;
		if (PeekTime < 0f && !Peeked)
		{
			Peeked = true;
			anim.Play("Boo Peek");
		}
		if (PeekTime < -1f && p.GetComponent<Animator>().GetCurrentAnimatorClipInfo(0)[0].clip.name.Contains("onPhone"))
		{
			PlayerDistracted = true;
		}
		if (PeekTime < -1f && !p.GetComponent<Animator>().GetCurrentAnimatorClipInfo(0)[0].clip.name.Contains("onPhone"))
		{
			PlayerDistracted = false;
			Peeked = false;
			PeekTime = 12f;
		}
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (collision.name.Contains("player") && ImmuneTime < 0f)
		{
			collision.GetComponent<PScript>().Die();
			ImmuneTime = 2.5f;
		}
	}
}
