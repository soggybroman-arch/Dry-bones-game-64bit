using UnityEngine;

public class QuadPos : MonoBehaviour
{
	public OverallManager overl;

	public GameObject target;

	public GameObject OtherQuad;

	private void Start()
	{
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
		if (Input.GetKeyDown(KeyCode.V))
		{
			OtherQuad.SetActive(!OtherQuad.activeSelf);
		}
		if ((bool)overl)
		{
			if (overl.Mode != 4 && overl.Mode == 2)
			{
				base.transform.position = new Vector2(target.transform.position.x + 0.27f, target.transform.position.y + 0.05f);
			}
			if (overl.Mode == 4 || overl.Mode == 2)
			{
				base.transform.position = new Vector2(target.transform.position.x + 2.59f, target.transform.position.y - 0.03f);
			}
		}
	}
}
