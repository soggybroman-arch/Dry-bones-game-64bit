using UnityEngine;

public class AnimationCache : MonoBehaviour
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
