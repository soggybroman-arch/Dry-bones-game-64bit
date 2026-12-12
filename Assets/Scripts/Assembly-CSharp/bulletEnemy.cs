using UnityEngine;

public class bulletEnemy : MonoBehaviour
{
	public Animator parent;

	private AudioSource asource;

	private void Start()
	{
		asource = GetComponent<AudioSource>();
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
	}

	public void ParentReset()
	{
		asource.Play();
		parent.Play("bullet bill nothing 2");
	}
}
