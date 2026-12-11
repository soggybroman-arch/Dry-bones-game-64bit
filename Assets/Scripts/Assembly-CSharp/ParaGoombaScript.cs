using System.Collections.Generic;
using UnityEngine;

public class ParaGoombaScript : MonoBehaviour
{
	public enum DryBoneMode
	{
		walk = 0,
		jump = 1,
		crush = 2,
		idle = 3
	}

	public GameObject p;

	public Rigidbody2D rb;

	public GameObject enemy;

	private Animator anim;

	public Animator WingAnim;

	public SoundBank sfx;

	public List<GameObject> DownRayHolders;

	public List<bool> DownRayHits;

	public List<GameObject> FrontRayHolders;

	public List<bool> FrontRayHits;

	public List<GameObject> TopRayHolders;

	public List<bool> TopRayHits;

	public LayerMask TerrainMask;

	public LayerMask DownTerrainMask;

	public RaycastHit2D DownRayHit;

	public RaycastHit2D FrontRayHit;

	public RaycastHit2D TopRayHit;

	private int Flips;

	public GameObject BaseGoomba;

	public GameObject MadeBaseGoomba;

	public float PlayerDistance;

	public float PlayerDistanceMax;

	public float Speed;

	public float ImmuneTime;

	public float TopDistance = 1f;

	public float JumpSpeedLow;

	public float JumpSpeedHigh;

	public float WalkTimer;

	public float WalkTimeMax;

	public int JumpCounter;

	public float FallSpeed;

	public float Gravity;

	public float CrushTimer;

	public GameObject Coin;

	public DryBoneMode CurrentMode = DryBoneMode.idle;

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
		PlayerDistance = Vector3.Distance(base.transform.position, p.transform.position);
		if (PlayerDistance > PlayerDistanceMax)
		{
			CurrentMode = DryBoneMode.idle;
		}
		for (int i = 0; i < 5; i++)
		{
			DownRayHit = Physics2D.Raycast(DownRayHolders[i].transform.position, -Vector2.up, 1f, DownTerrainMask);
			DownRayHits[i] = DownRayHit.distance < 0.05f && (bool)DownRayHit.collider;
		}
		for (int j = 0; j < 3; j++)
		{
			FrontRayHit = Physics2D.Raycast(FrontRayHolders[j].transform.position, -Vector2.up, 1f, TerrainMask);
			FrontRayHits[j] = FrontRayHit.distance < 0.05f && (bool)FrontRayHit.collider;
		}
		for (int k = 0; k < 3; k++)
		{
			TopRayHit = Physics2D.Raycast(TopRayHolders[k].transform.position, Vector2.up, 1f, TerrainMask);
			TopRayHits[k] = TopRayHit.distance < 0.05f && (bool)TopRayHit.collider;
		}
		switch (CurrentMode)
		{
		case DryBoneMode.idle:
			if (PlayerDistance < PlayerDistanceMax)
			{
				CurrentMode = DryBoneMode.walk;
			}
			break;
		case DryBoneMode.crush:
			if (CrushTimer == 0f)
			{
				anim.Play("goomba die");
			}
			CrushTimer += Time.deltaTime;
			if ((double)CrushTimer > 0.5)
			{
				Object.Destroy(base.gameObject);
			}
			break;
		case DryBoneMode.walk:
			FallSpeed += Gravity * Time.deltaTime;
			WalkTimer += Time.deltaTime;
			if (WalkTimer > WalkTimeMax)
			{
				JumpCounter = 0;
				CurrentMode = DryBoneMode.jump;
			}
			if (DownRayHits[0] || DownRayHits[1] || DownRayHits[2] || DownRayHits[3] || DownRayHits[4])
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
			base.transform.position = new Vector3(base.transform.position.x + Speed * Time.deltaTime * Mathf.Sign(base.transform.localScale.x), base.transform.position.y + FallSpeed * Time.deltaTime, base.transform.position.z);
			break;
		case DryBoneMode.jump:
			if (!DownRayHits[0] && !DownRayHits[1] && !DownRayHits[2] && !DownRayHits[3] && !DownRayHits[4])
			{
				FallSpeed += Gravity * Time.deltaTime;
			}
			else
			{
				JumpCounter++;
				if (JumpCounter == 4)
				{
					WalkTimer = 0f;
					FallSpeed = 0f;
					CurrentMode = DryBoneMode.walk;
				}
				else if (JumpCounter == 3)
				{
					WingAnim.Play("Wing Flap");
					FallSpeed = JumpSpeedHigh;
				}
				else
				{
					FallSpeed = JumpSpeedLow;
					WingAnim.Play("Wing Flap");
				}
			}
			if ((TopRayHits[0] || TopRayHits[1] || TopRayHits[2]) && FallSpeed > 0f)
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
			base.transform.position = new Vector3(base.transform.position.x + Speed * Time.deltaTime * Mathf.Sign(base.transform.localScale.x), base.transform.position.y + FallSpeed * Time.deltaTime, base.transform.position.z);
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
				MadeBaseGoomba = Object.Instantiate(BaseGoomba, new Vector3(base.transform.position.x, base.transform.position.y + 0.2f, base.transform.position.z), base.transform.rotation, base.transform.parent);
				MadeBaseGoomba.GetComponent<NewGoombaScript>().ImmuneTime = 2.5f;
				MadeBaseGoomba.GetComponent<NewGoombaScript>().SelfImmuneTime = 2.5f;
				collision.GetComponent<PScript>().playerJumped = true;
				collision.GetComponent<PScript>().playerJumping = true;
				Object.Destroy(base.gameObject);
			}
			else if (ImmuneTime < 0f && CurrentMode != DryBoneMode.crush)
			{
				collision.GetComponent<PScript>().Die();
				ImmuneTime = 1f;
			}
		}
	}
}
