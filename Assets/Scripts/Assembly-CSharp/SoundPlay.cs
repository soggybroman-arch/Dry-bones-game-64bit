using UnityEngine;

public class SoundPlay : MonoBehaviour
{
	public AudioSource asource;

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

	public void PovCum()
	{
		asource.Play();
	}

	public void PlayAudio()
	{
		asource.Play();
	}
}
