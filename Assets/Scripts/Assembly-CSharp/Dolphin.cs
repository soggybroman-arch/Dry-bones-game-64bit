using System;
using UnityEngine;

public class Dolphin : MonoBehaviour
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

	public GameObject Holder;

	public GameObject p;

	public GameObject pParent;

	public Rigidbody2D rb;

	public GameObject enemy;

	private Animator anim;

	public SoundBank sfx;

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
			Holder.transform.localScale = new Vector3(-1f * Mathf.Abs(Holder.transform.localScale.x), Holder.transform.localScale.y, 1f);
			rb.MovePosition(new Vector3(Mathf.Lerp(StartPosition.x + JumpHorizontal, StartPosition.x - JumpHorizontal, JumpTime / JumpTimeMax), StartPosition.y + Mathf.Sin(JumpTime / JumpTimeMax * (float)Math.PI) * JumpHeight, StartPosition.z));
		}
		else
		{
			Holder.transform.localScale = new Vector3(1f * Mathf.Abs(Holder.transform.localScale.x), Holder.transform.localScale.y, 1f);
			rb.MovePosition(new Vector3(Mathf.Lerp(StartPosition.x - JumpHorizontal, StartPosition.x + JumpHorizontal, JumpTime / JumpTimeMax), StartPosition.y + Mathf.Sin(JumpTime / JumpTimeMax * (float)Math.PI) * JumpHeight, StartPosition.z));
		}
	}

	private void OnTriggerEnter2D(Collider2D col)
	{
		MonoBehaviour.print(col.name);
		if (col.name.Contains("player"))
		{
			MonoBehaviour.print("Entered");
		}
	}

	private void OnTriggerExit2D(Collider2D col)
	{
		MonoBehaviour.print(col.name);
		if (col.name.Contains("player"))
		{
			MonoBehaviour.print("Exited");
		}
	}
}
