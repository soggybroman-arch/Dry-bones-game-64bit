using System.Collections.Generic;
using UnityEngine;

public class DryBoneScript : MonoBehaviour
{
	public enum DryBoneMode
	{
		walk = 0,
		crumble = 1,
		warn = 2,
		rise = 3,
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

	public float FloorPosition;

	public float BaseFloorPosition = -200f;

	public float PlayerDistance;

	public float PlayerDistanceMax;

	private int Flips;

	public float Speed;

	public float ImmuneTime;

	public float TopDistance = 1f;

	public float FallSpeed;

	public float Gravity;

	public DryBoneMode CurrentMode = DryBoneMode.idle;

	public float StateTime;

	public Animator DryBoneAnim;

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
		if (!(PlayerDistance < PlayerDistanceMax))
		{
			return;
		}
		FallSpeed += Gravity * Time.deltaTime;
		FloorPosition = BaseFloorPosition;
		for (int i = 0; i < 5; i++)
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
		case DryBoneMode.idle:
			StateTime += Time.deltaTime;
			if (StateTime > 5f)
			{
				StateTime = 0f;
				CurrentMode = DryBoneMode.warn;
				DryBoneAnim.Play("DryBoneWalk");
			}
			break;
		case DryBoneMode.crumble:
			if (StateTime == 0f)
			{
				DryBoneAnim.Play("DryBoneCrumble");
			}
			StateTime += Time.deltaTime;
			if (StateTime > 1f)
			{
				StateTime = 0f;
				CurrentMode = DryBoneMode.idle;
			}
			break;
		case DryBoneMode.warn:
			if (StateTime == 0f)
			{
				DryBoneAnim.Play("DryBoneWarn");
			}
			StateTime += Time.deltaTime;
			if (StateTime > 1f)
			{
				StateTime = 0f;
				CurrentMode = DryBoneMode.rise;
			}
			break;
		case DryBoneMode.rise:
			if (StateTime == 0f)
			{
				DryBoneAnim.Play("DryBoneRise");
			}
			StateTime += Time.deltaTime;
			if (StateTime > 1f)
			{
				StateTime = 0f;
				CurrentMode = DryBoneMode.walk;
			}
			break;
		case DryBoneMode.walk:
			if (DownRayHits[0] || DownRayHits[1] || DownRayHits[2] || DownRayHits[3] || DownRayHits[4])
			{
				FallSpeed = 0f;
			}
			if (!DownRayHits[0] && !DownRayHits[1] && DownRayHits[2] && DownRayHits[3] && DownRayHits[4])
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
			base.transform.position = new Vector3(base.transform.position.x + Speed * Time.deltaTime * Mathf.Sign(base.transform.localScale.x), base.transform.position.y + FallSpeed * Time.deltaTime, base.transform.position.z);
			break;
		}
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (collision.name.Contains("player"))
		{
			MonoBehaviour.print(collision.transform.position.y - base.transform.position.y);
		}
		if (collision.name.Contains("player"))
		{
			if (collision.GetComponent<PScript>().down && (CurrentMode == DryBoneMode.walk || CurrentMode == DryBoneMode.rise) && collision.transform.position.y - base.transform.position.y > TopDistance)
			{
				MonoBehaviour.print("DryBineStomp");
				collision.GetComponent<PScript>().playerJumped = true;
				collision.GetComponent<PScript>().playerJumping = true;
				CurrentMode = DryBoneMode.crumble;
				ImmuneTime = 2.5f;
			}
			else if (ImmuneTime < 0f && CurrentMode == DryBoneMode.walk)
			{
				MonoBehaviour.print("DryBoneHit");
				collision.GetComponent<PScript>().Die();
				ImmuneTime = 2.5f;
			}
		}
	}
}
