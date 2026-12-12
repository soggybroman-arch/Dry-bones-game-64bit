using UnityEngine;

public class duckSensor : MonoBehaviour
{
	public bool pressed;

	public PScript ps;

	public int no;

	private void Start()
	{
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
		if (no == 1)
		{
			ps.pressed = pressed;
		}
		if (no > 0)
		{
			no--;
		}
		if (no == 0)
		{
			no = 8;
		}
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (!collision.isTrigger)
		{
			pressed = true;
		}
	}

	private void OnTriggerExit2D(Collider2D collision)
	{
		pressed = false;
	}
}
