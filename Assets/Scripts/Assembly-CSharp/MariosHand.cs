using UnityEngine;

public class MariosHand : MonoBehaviour
{
	private void Start()
	{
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
	}
}
