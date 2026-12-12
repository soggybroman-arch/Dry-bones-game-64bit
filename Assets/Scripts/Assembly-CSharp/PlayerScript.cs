using UnityEngine;

public class PlayerScript : MonoBehaviour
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
}
