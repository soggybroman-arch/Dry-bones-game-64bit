using UnityEngine;

public class NewBrickBlock : MonoBehaviour
{
	private Animator anim;

	private AudioSource a1;

	public PScript p;

	public GameObject sfx;

	private void Start()
	{
		anim = base.gameObject.GetComponent<Animator>();
		a1 = base.gameObject.GetComponent<AudioSource>();
		p = GameObject.Find("playeranim").GetComponent<PScript>();
		sfx = GameObject.Find("Audio SFX");
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
	}

	public void ShellHit()
	{
		MonoBehaviour.print("Shell hit");
		Break();
	}

	public void Bump()
	{
		anim.Play("brickNudge");
	}

	public void Break()
	{
		MonoBehaviour.print("brick break");
		anim.Play("brick break");
	}
}
