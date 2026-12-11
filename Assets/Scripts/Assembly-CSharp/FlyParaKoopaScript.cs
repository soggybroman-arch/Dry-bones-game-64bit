using System;
using System.Collections.Generic;
using UnityEngine;

public class FlyParaKoopaScript : MonoBehaviour
{
	public enum DryBoneMode
	{
		fly = 0,
		idle = 1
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

	public RaycastHit2D DownRayHit;

	public RaycastHit2D FrontRayHit;

	public RaycastHit2D TopRayHit;

	public GameObject BaseKoopa;

	public GameObject MadeBaseKoopa;

	public float PlayerDistance;

	public float PlayerDistanceMax;

	public float xWaveAmplitude;

	public float xWaveDuration;

	public float xWaveCurrentTime;

	public float yWaveAmplitude;

	public float yWaveDuration;

	public float yWaveCurrentTime;

	public float StartingXpos;

	public float StartingYpos;

	public Vector3 StartingPos;

	public float ImmuneTime;

	public float TopDistance = 1f;

	public bool FacePlayer;

	public GameObject Coin;

	public GameObject MadeItem;

	public DryBoneMode CurrentMode = DryBoneMode.idle;

	private void Start()
	{
		rb = base.gameObject.GetComponent<Rigidbody2D>();
		anim = GetComponent<Animator>();
		sfx = GameObject.Find("Audio SFX").GetComponent<SoundBank>();
		p = GameObject.Find("playeranim");
		StartingXpos = base.transform.position.x;
		StartingYpos = base.transform.position.y;
		StartingPos = base.transform.position;
	}

	private void FixedUpdate()
	{
		ImmuneTime -= Time.deltaTime;
		PlayerDistance = Vector3.Distance(StartingPos, p.transform.position);
		if (FacePlayer)
		{
			if (base.transform.position.x > p.transform.position.x)
			{
				base.transform.localScale = new Vector3(1f, 1f, 1f);
			}
			if (base.transform.position.x < p.transform.position.x)
			{
				base.transform.localScale = new Vector3(-1f, 1f, 1f);
			}
		}
		if (PlayerDistance > PlayerDistanceMax)
		{
			CurrentMode = DryBoneMode.idle;
		}
		for (int i = 0; i < 4; i++)
		{
			DownRayHit = Physics2D.Raycast(DownRayHolders[i].transform.position, -Vector2.up, 1f, TerrainMask);
			DownRayHits[i] = DownRayHit.distance < 0.05f && (bool)DownRayHit.collider;
		}
		for (int j = 0; j < 3; j++)
		{
			FrontRayHit = Physics2D.Raycast(FrontRayHolders[j].transform.position, Vector2.left, 1f, TerrainMask);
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
			anim.Play("koopa stand");
			if (PlayerDistance < PlayerDistanceMax)
			{
				anim.Play("koopa walk");
				CurrentMode = DryBoneMode.fly;
			}
			break;
		case DryBoneMode.fly:
			xWaveCurrentTime = Mathf.Repeat(xWaveCurrentTime + Time.deltaTime, xWaveDuration);
			yWaveCurrentTime = Mathf.Repeat(yWaveCurrentTime + Time.deltaTime, yWaveDuration);
			base.transform.position = new Vector3(StartingXpos + xWaveAmplitude * Mathf.Sin((float)Math.PI * 2f * (xWaveCurrentTime / xWaveDuration)), StartingYpos + yWaveAmplitude * Mathf.Sin((float)Math.PI * 2f * (yWaveCurrentTime / yWaveDuration)), base.transform.position.z);
			if (!FacePlayer)
			{
				base.transform.localScale = new Vector3(Mathf.Sign(xWaveAmplitude * (0f - Mathf.Cos((float)Math.PI * 2f * (xWaveCurrentTime / xWaveDuration)))), 1f, 1f);
			}
			break;
		}
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (collision.gameObject.layer == LayerMask.NameToLayer("fireBall"))
		{
			UnityEngine.Object.Instantiate(Coin, base.transform.position, base.transform.rotation, base.transform.parent);
			UnityEngine.Object.Destroy(collision.gameObject);
			UnityEngine.Object.Destroy(base.gameObject);
		}
		if (!collision.name.Contains("player"))
		{
			return;
		}
		if (collision.GetComponent<PScript>().down && collision.transform.position.y - base.transform.position.y > TopDistance)
		{
			MadeBaseKoopa = UnityEngine.Object.Instantiate(BaseKoopa, new Vector3(base.transform.position.x, base.transform.position.y + 0.2f, base.transform.position.z), base.transform.rotation, base.transform.parent);
			if ((bool)MadeBaseKoopa.GetComponent<NewGreenKoopa>())
			{
				MadeBaseKoopa.GetComponent<NewGreenKoopa>().ImmuneTime = 1f;
				MadeBaseKoopa.GetComponent<NewGreenKoopa>().SelfImmuneTime = 1f;
			}
			if ((bool)MadeBaseKoopa.GetComponent<NewRedKoopa>())
			{
				MadeBaseKoopa.GetComponent<NewRedKoopa>().ImmuneTime = 1f;
				MadeBaseKoopa.GetComponent<NewRedKoopa>().SelfImmuneTime = 1f;
			}
			collision.GetComponent<PScript>().playerJumped = true;
			collision.GetComponent<PScript>().playerJumping = true;
			UnityEngine.Object.Destroy(base.gameObject);
		}
		else if (ImmuneTime < 0f)
		{
			collision.GetComponent<PScript>().Die();
			ImmuneTime = 1f;
		}
	}
}
