using UnityEngine;

public class NPC : MonoBehaviour
{
	public string one;

	public string two;

	public string three;

	public string four;

	public int pages;

	public int timer;

	public bool instant;

	private bool instant2;

	public bool toadWalk;

	public int dist;

	private int distance;

	public bool flip;

	private PScript p;

	public bool GiveOutSnap;

	private void Start()
	{
		if (four != "")
		{
			pages = 4;
		}
		if (four == "")
		{
			pages = 3;
		}
		if (three == "")
		{
			pages = 2;
		}
		if (two == "")
		{
			pages = 1;
		}
		if (instant)
		{
			instant2 = true;
		}
		if (toadWalk)
		{
			GetComponent<Animator>().Play("toad walk");
		}
		distance = dist;
		p = GameObject.Find("playeranim").GetComponent<PScript>();
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
		if (timer > 0)
		{
			instant = false;
			timer--;
		}
		if (timer < 2 && instant2)
		{
			instant = true;
		}
		if (toadWalk && p.canmove)
		{
			distance--;
			if (distance < 1)
			{
				flip = !flip;
				distance = dist;
			}
			if (flip)
			{
				base.transform.localScale = new Vector3(0.12f, 0.12f, 1f);
				base.transform.position = new Vector2(base.transform.position.x - 0.02f, base.transform.position.y);
			}
			if (!flip)
			{
				base.transform.localScale = new Vector3(-0.12f, 0.12f, 1f);
				base.transform.position = new Vector2(base.transform.position.x + 0.02f, base.transform.position.y);
			}
		}
	}
}
