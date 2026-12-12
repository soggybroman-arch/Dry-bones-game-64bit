using UnityEngine;

public class POVControls : MonoBehaviour
{
	public Animator anim;

	public AudioSource asource;

	public int mood = 10;

	public GlowLevel glowlvl;

	private void Start()
	{
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
		if (Input.GetKeyDown(KeyCode.LeftControl))
		{
			anim.SetBool("pow", value: true);
			mood--;
			anim.SetInteger("mood", mood);
			glowlvl.breath = 33;
		}
		if (Input.GetKeyDown(KeyCode.LeftShift))
		{
			anim.SetBool("pow2", value: true);
			mood--;
			anim.SetInteger("mood", mood);
			glowlvl.breath = 33;
		}
		if (Input.GetKeyUp(KeyCode.LeftControl))
		{
			anim.SetBool("pow", value: false);
		}
		if (Input.GetKeyUp(KeyCode.LeftShift))
		{
			anim.SetBool("pow2", value: false);
		}
	}
}
