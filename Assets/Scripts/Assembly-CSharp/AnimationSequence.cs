using UnityEngine;

public class AnimationSequence : MonoBehaviour
{
	public Animator otherphone;

	public Animator clone;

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

	public void Yes()
	{
		otherphone.SetTrigger("yes");
		clone.SetTrigger("yes");
		clone.ResetTrigger("yes");
	}

	public void No()
	{
		otherphone.SetTrigger("no");
		clone.SetTrigger("no");
		clone.ResetTrigger("no");
	}
}
