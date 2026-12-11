using System.Collections.Generic;
using UnityEngine;

public class NewRedKoopa : MonoBehaviour
{
	public enum KoopaMode
	{
		walk = 0,
		shellHide = 1,
		shellSlide = 2,
		shellWarn = 3,
		idle = 4
	}

	public GameObject p;

	public Rigidbody2D rb;

	public GameObject enemy;

	private Animator anim;

	public SoundBank sfx;

	public List<GameObject> DownRayHolders;

	public List<bool> DownRayHits;

	public List<GameObject> FrontRayHolders;

	public List<bool> FrontRayHits;

	public List<GameObject> BackRayHolders;

	public List<bool> BackRayHits;

	public LayerMask TerrainMask;

	public LayerMask DownTerrainMask;

	public RaycastHit2D DownRayHit;

	public RaycastHit2D FrontRayHit;

	public float PlayerDistance;

	public float PlayerDistanceMax;

	private int Flips;

	public float WalkSpeed;

	public float ShellSpeed;

	public float ImmuneTime;

	public float TopDistance = 1f;

	public float SelfImmuneTime;

	public float StateTime;

	public float FallSpeed;

	public float Gravity;

	public float FloorPosition;

	public GameObject Coin;

	public KoopaMode CurrentMode = KoopaMode.idle;

	private void Start()
	{
		rb = base.gameObject.GetComponent<Rigidbody2D>();
		anim = GetComponent<Animator>();
		sfx = GameObject.Find("Audio SFX").GetComponent<SoundBank>();
		p = GameObject.Find("playeranim");
	}

	private void FixedUpdate()
	{
		ImmuneTime -= Time.deltaTime;
		SelfImmuneTime -= Time.deltaTime;
		PlayerDistance = Vector3.Distance(base.transform.position, p.transform.position);
		if (PlayerDistance > PlayerDistanceMax)
		{
			CurrentMode = KoopaMode.idle;
		}
		FloorPosition = 0f;
		for (int i = 0; i < 4; i++)
		{
			DownRayHit = Physics2D.Raycast(DownRayHolders[i].transform.position, -Vector2.up, 1f, DownTerrainMask);
			DownRayHits[i] = DownRayHit.distance < 0.05f && (bool)DownRayHit.collider;
			if (FloorPosition < DownRayHit.point.y && DownRayHits[i])
			{
				FloorPosition = DownRayHit.point.y;
			}
		}
		if (DownRayHits.Contains(item: true))
		{
			base.transform.position = new Vector3(base.transform.position.x, FloorPosition + (base.transform.position.y - DownRayHolders[0].transform.position.y), base.transform.position.z);
		}
		for (int j = 0; j < 3; j++)
		{
			FrontRayHit = Physics2D.Raycast(FrontRayHolders[j].transform.position, Vector2.left, 1f, TerrainMask);
			Debug.DrawRay(FrontRayHolders[j].transform.position, Vector2.left * Mathf.Sign(base.transform.localScale.x), Color.red);
			FrontRayHits[j] = FrontRayHit.distance < 0.05f && (bool)FrontRayHit.collider;
		}
		switch (CurrentMode)
		{
		case KoopaMode.idle:
			if (PlayerDistance < PlayerDistanceMax)
			{
				CurrentMode = KoopaMode.walk;
			}
			break;
		case KoopaMode.walk:
			if (!DownRayHits[0] && !DownRayHits[1] && !DownRayHits[2] && !DownRayHits[3])
			{
				FallSpeed += Gravity * Time.deltaTime;
			}
			else
			{
				FallSpeed = 0f;
			}
			if (!DownRayHits[0] && !DownRayHits[1] && DownRayHits[2] && DownRayHits[3])
			{
				base.gameObject.transform.localScale = new Vector3(0f - base.transform.localScale.x, base.transform.localScale.y, base.transform.localScale.z);
			}
			if (FrontRayHits[0] || FrontRayHits[1] || FrontRayHits[2])
			{
				base.gameObject.transform.localScale = new Vector3(0f - base.transform.localScale.x, base.transform.localScale.y, base.transform.localScale.z);
				Flips++;
				if (Flips == 2)
				{
					Flips = 0;
					FallSpeed = (0f - Gravity) * Time.deltaTime;
				}
			}
			else
			{
				Flips = 0;
			}
			base.transform.position = new Vector3(base.transform.position.x + WalkSpeed * Time.deltaTime * Mathf.Sign(base.transform.localScale.x), base.transform.position.y + FallSpeed * Time.deltaTime, base.transform.position.z);
			break;
		case KoopaMode.shellSlide:
			if (!DownRayHits[0] && !DownRayHits[1] && !DownRayHits[2] && !DownRayHits[3])
			{
				FallSpeed += Gravity * Time.deltaTime;
			}
			else
			{
				FallSpeed = 0f;
			}
			if (FrontRayHits[0] || FrontRayHits[1] || FrontRayHits[2])
			{
				base.gameObject.transform.localScale = new Vector3(0f - base.transform.localScale.x, base.transform.localScale.y, base.transform.localScale.z);
				Flips++;
				if (Flips == 2)
				{
					Flips = 0;
					FallSpeed = (0f - Gravity) * Time.deltaTime;
				}
			}
			else
			{
				Flips = 0;
			}
			base.transform.position = new Vector3(base.transform.position.x + ShellSpeed * Time.deltaTime * Mathf.Sign(base.transform.localScale.x), base.transform.position.y + FallSpeed * Time.deltaTime, base.transform.position.z);
			break;
		case KoopaMode.shellHide:
			StateTime += Time.deltaTime;
			if (StateTime > 7f)
			{
				CurrentMode = KoopaMode.shellWarn;
				anim.Play("koopa warn");
				StateTime = 0f;
			}
			if (!DownRayHits[0] && !DownRayHits[1] && !DownRayHits[2] && !DownRayHits[3])
			{
				FallSpeed += Gravity * Time.deltaTime;
			}
			else
			{
				FallSpeed = 0f;
			}
			if (base.transform.position.x > p.transform.position.x)
			{
				base.transform.localScale = new Vector3(-1f, 1f, 0.02f);
			}
			if (base.transform.position.x < p.transform.position.x)
			{
				base.transform.localScale = new Vector3(1f, 1f, 0.02f);
			}
			break;
		case KoopaMode.shellWarn:
			StateTime += Time.deltaTime;
			if (StateTime > 3f)
			{
				StateTime = 0f;
				CurrentMode = KoopaMode.walk;
				anim.Play("koopa emerge");
			}
			if (!DownRayHits[0] && !DownRayHits[1] && !DownRayHits[2] && !DownRayHits[3])
			{
				FallSpeed += Gravity * Time.deltaTime;
			}
			else
			{
				FallSpeed = 0f;
			}
			if (base.transform.position.x > p.transform.position.x)
			{
				base.transform.localScale = new Vector3(1f, 1f, 0.02f);
			}
			if (base.transform.position.x < p.transform.position.x)
			{
				base.transform.localScale = new Vector3(-1f, 1f, 0.02f);
			}
			break;
		}
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (collision.gameObject.layer == LayerMask.NameToLayer("fireBall"))
		{
			Object.Instantiate(Coin, base.transform.position, base.transform.rotation, base.transform.parent);
			Object.Destroy(collision.gameObject);
			Object.Destroy(base.gameObject);
		}
		if (collision.name.Contains("player"))
		{
			if (collision.GetComponent<PScript>().down && collision.transform.position.y - base.transform.position.y > TopDistance)
			{
				if (CurrentMode == KoopaMode.shellHide && ImmuneTime < 0f && SelfImmuneTime < 0f)
				{
					CurrentMode = KoopaMode.shellSlide;
					ImmuneTime = 0.5f;
					anim.Play("koopa rolling");
					collision.GetComponent<PScript>().playerJumped = true;
					collision.GetComponent<PScript>().playerJumping = true;
				}
				else if ((CurrentMode == KoopaMode.shellSlide || CurrentMode == KoopaMode.walk) && ImmuneTime < 0f && SelfImmuneTime < 0f)
				{
					CurrentMode = KoopaMode.shellHide;
					StateTime = 0f;
					ImmuneTime = 0.5f;
					anim.Play("koopa go in shell");
					collision.GetComponent<PScript>().playerJumped = true;
					collision.GetComponent<PScript>().playerJumping = true;
				}
			}
			else if (ImmuneTime < 0f && SelfImmuneTime < 0f)
			{
				if (CurrentMode == KoopaMode.shellHide)
				{
					CurrentMode = KoopaMode.shellSlide;
					ImmuneTime = 0.5f;
					anim.Play("koopa rolling");
				}
				else
				{
					collision.GetComponent<PScript>().Die();
					ImmuneTime = 1f;
				}
			}
		}
		MonoBehaviour.print(collision.name);
		MonoBehaviour.print(collision.gameObject.transform.position.y - base.transform.position.y);
		if (collision.name.Contains("rick") && CurrentMode == KoopaMode.shellSlide)
		{
			MonoBehaviour.print(collision.gameObject.transform.position.y - base.transform.position.y);
			if ((bool)collision.GetComponent<NewBrickBlock>() && (double)(collision.gameObject.transform.position.y - base.transform.position.y) < 1.85 && collision.gameObject.transform.position.y - base.transform.position.y > 0f)
			{
				MonoBehaviour.print("shell hit brick");
				collision.GetComponent<NewBrickBlock>().ShellHit();
			}
		}
		if (collision.name.Contains("lock") && CurrentMode == KoopaMode.shellSlide)
		{
			MonoBehaviour.print(collision.gameObject.transform.position.x - base.transform.position.x);
			if ((bool)collision.GetComponent<NewCoinBlock>() && (double)(collision.gameObject.transform.position.y - base.transform.position.y) < 1.85 && collision.gameObject.transform.position.y - base.transform.position.y > 0f)
			{
				MonoBehaviour.print("shell hit COIN BLOCK");
				collision.GetComponent<NewCoinBlock>().ShellHit();
			}
			else if ((bool)collision.GetComponent<NewPowerupBlock>() && (double)(collision.gameObject.transform.position.y - base.transform.position.y) < 1.85 && collision.gameObject.transform.position.y - base.transform.position.y > 0f)
			{
				MonoBehaviour.print("shell hit Power BLOCK");
				collision.GetComponent<NewPowerupBlock>().Bump();
			}
		}
	}
}
