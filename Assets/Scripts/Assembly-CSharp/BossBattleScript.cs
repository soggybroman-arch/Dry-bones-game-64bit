using UnityEngine;

public class BossBattleScript : MonoBehaviour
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
