using UnityEngine;

public class POVNewScript : MonoBehaviour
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
