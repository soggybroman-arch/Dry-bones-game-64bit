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
	}

	public void ParentReset()
	{
		asource.Play();
		parent.Play("bullet bill nothing 2");
	}
}
