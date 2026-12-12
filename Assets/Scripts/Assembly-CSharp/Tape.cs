using UnityEngine;

public class Tape : MonoBehaviour
{
	public GameObject Base;

	public GameObject tape;

	public GameObject camfocus;

	public float no;

	private void Start()
	{
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
		no = Vector3.Distance(Base.transform.position, tape.transform.position);
	}
}
