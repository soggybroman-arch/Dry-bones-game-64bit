using UnityEngine;
using UnityEngine.UI;

public class TextBubble : MonoBehaviour
{
	public GameObject trgt;

	public int timer;

	public int firstimer;

	public bool canreduce = true;

	public Text msg;

	public PovPeachManager mngr;

	public float intensity;

	private void Start()
	{
		canreduce = true;
		mngr = GameObject.Find("POV Canvas").GetComponent<PovPeachManager>();
		firstimer = 40;
		timer = 140 + msg.text.Length * 3;
		msg.text = mngr.dialog;
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
		if (canreduce)
		{
			timer--;
		}
		if (timer < 2)
		{
			base.transform.position = Vector3.MoveTowards(base.transform.position, trgt.transform.position, 4f);
		}
		if (timer < -100)
		{
			Object.Destroy(base.gameObject);
		}
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		canreduce = false;
	}

	private void OnTriggerExit2D(Collider2D collision)
	{
		canreduce = true;
	}
}
