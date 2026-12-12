using UnityEngine;

public class CanScroll : MonoBehaviour
{
	public bool canScrollUp;

	public bool canScrollDown;

	private BoxCollider2D box;

	private void Start()
	{
		box = base.gameObject.GetComponent<BoxCollider2D>();
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (collision.name == "scrollendtop")
		{
			canScrollUp = false;
		}
		if (collision.name == "scrollend")
		{
			canScrollDown = false;
		}
	}

	private void OnTriggerExit2D(Collider2D collision)
	{
		if (collision.name == "scrollendtop")
		{
			canScrollUp = true;
		}
		if (collision.name == "scrollend")
		{
			canScrollDown = true;
		}
	}
}
