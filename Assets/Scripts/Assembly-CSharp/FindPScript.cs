using UnityEngine;

public class FindPScript : MonoBehaviour
{
	public PScript p;

	private void Start()
	{
		p = GameObject.Find("playeranim").GetComponent<PScript>();
	}

	private void Update()
	{
		p = GameObject.Find("playeranim").GetComponent<PScript>();
	}

	public void ExitStageCall()
	{
		p.MapScreen();
	}
}
