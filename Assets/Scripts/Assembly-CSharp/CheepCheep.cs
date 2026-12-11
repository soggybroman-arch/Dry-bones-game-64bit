using System;
using UnityEngine;

public class CheepCheep : MonoBehaviour
{
	public float JumpTime;

	public float JumpTimeMax = 4f;

	public float JumpHeight = 8f;

	public float JumpHorizontal;

	public bool JumpLeft;

	public bool JumpOneWay;

	public float JumpPause;

	public float JumpPauseMax = 1f;

	public bool JumpPaused;

	public Vector3 StartPosition;

	public float CurrentDistance;

	public float MaxDistance = 20f;

	public GameObject p;

	public GameObject pParent;

	public Rigidbody2D rb;

	public GameObject enemy;

	private Animator anim;

	public SoundBank sfx;

	public bool Stompable;

	public float TopDistance = 1f;

	public GameObject Coin;

	private void Start()
	{
		rb = base.gameObject.GetComponent<Rigidbody2D>();
		anim = GetComponent<Animator>();
		sfx = GameObject.Find("Audio SFX").GetComponent<SoundBank>();
		p = GameObject.Find("playeranim");
		pParent = p.transform.parent.gameObject;
		StartPosition = base.transform.position;
	}

	private void FixedUpdate()
	{
		if (JumpPaused)
		{
			JumpPause -= Time.deltaTime;
			if (JumpPause < 0f)
			{
				JumpPaused = false;
				JumpTime = 0f;
			}
			return;
		}
		JumpTime += Time.deltaTime;
		if (JumpTime > JumpTimeMax)
		{
			JumpPaused = true;
			if (!JumpOneWay)
			{
				JumpLeft = !JumpLeft;
			}
			JumpPause = JumpPauseMax;
		}
		else if (JumpLeft)
		{
			base.transform.localScale = new Vector3(1f, 1f, 1f);
			rb.MovePosition(new Vector3(Mathf.Lerp(StartPosition.x + JumpHorizontal, StartPosition.x - JumpHorizontal, JumpTime / JumpTimeMax), StartPosition.y + Mathf.Sin(JumpTime / JumpTimeMax * (float)Math.PI) * JumpHeight, StartPosition.z));
		}
		else
		{
			base.transform.localScale = new Vector3(-1f, 1f, 1f);
			rb.MovePosition(new Vector3(Mathf.Lerp(StartPosition.x - JumpHorizontal, StartPosition.x + JumpHorizontal, JumpTime / JumpTimeMax), StartPosition.y + Mathf.Sin(JumpTime / JumpTimeMax * (float)Math.PI) * JumpHeight, StartPosition.z));
		}
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (Stompable && collision.gameObject.layer == LayerMask.NameToLayer("fireBall"))
		{
			UnityEngine.Object.Instantiate(Coin, base.transform.position, base.transform.rotation, base.transform.parent);
			UnityEngine.Object.Destroy(collision.gameObject);
			UnityEngine.Object.Destroy(base.gameObject);
		}
		if (collision.name.Contains("player"))
		{
			if (Stompable && collision.GetComponent<PScript>().falling)
			{
				collision.GetComponent<PScript>().playerJumped = true;
				collision.GetComponent<PScript>().playerJumping = true;
				UnityEngine.Object.Destroy(base.gameObject);
			}
			else
			{
				collision.GetComponent<PScript>().Die();
			}
		}
	}
}
