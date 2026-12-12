using UnityEngine;

public class CameraControl : MonoBehaviour
{
	public GameObject handheld;

	public GameObject handheld2;

	public GameObject face34;

	public GameObject faceMug;

	public GameObject cock;

	public GameObject ass;

	public GameObject target;

	public Vector2 trnsfrm;

	public bool follow;

	private void Start()
	{
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
		if (handheld.transform.position.x != trnsfrm.x || handheld.transform.position.y != trnsfrm.y)
		{
			float num = Vector3.Distance(handheld.transform.position, trnsfrm);
			float num2 = 0f - num;
			float maxDistanceDelta = num - num2;
			handheld.transform.position = Vector3.MoveTowards(base.transform.position, trnsfrm, maxDistanceDelta);
		}
		if (follow)
		{
			base.gameObject.transform.position = handheld2.transform.position;
		}
	}

	public void Face34()
	{
		trnsfrm = face34.transform.position;
	}

	public void FaceMug()
	{
		trnsfrm = faceMug.transform.position;
	}

	public void Ass()
	{
		trnsfrm = ass.transform.position;
	}

	public void FollowOn()
	{
		follow = true;
	}

	public void FollowOff()
	{
		follow = false;
	}
}
