using UnityEngine;

public class CumShooter : MonoBehaviour
{
	public Animator anim;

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
	}

	public void ShootCum1()
	{
		anim.Play("ejaculate 1");
	}

	public void TurnOnCum1()
	{
		glowlvl.ShowCum1();
	}

	public void TurnOnCum2()
	{
		glowlvl.ShowCum2();
	}

	public void TurnOnCum3()
	{
		glowlvl.ShowCum3();
	}

	public void TurnOnCum4()
	{
		glowlvl.ShowCum4();
	}

	public void TurnOnCum5()
	{
		glowlvl.ShowCum5();
	}
}
