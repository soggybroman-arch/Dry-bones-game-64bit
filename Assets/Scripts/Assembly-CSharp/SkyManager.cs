using UnityEngine;

public class SkyManager : MonoBehaviour
{
	public enum SkyTime
	{
		day = 0,
		evening = 1,
		night = 2
	}

	public GameObject SkyHolder;

	public Animator SkyAnimator;

	public SkyTime CurrentSkyTime;

	private void Start()
	{
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
		if (CurrentSkyTime == SkyTime.day && SkyHolder.name == "Evening")
		{
			SkyAnimator.SetTrigger("evening");
			CurrentSkyTime = SkyTime.evening;
		}
		if ((CurrentSkyTime == SkyTime.day || CurrentSkyTime == SkyTime.evening) && SkyHolder.name == "Night")
		{
			SkyAnimator.SetTrigger("night");
			CurrentSkyTime = SkyTime.night;
		}
	}
}
