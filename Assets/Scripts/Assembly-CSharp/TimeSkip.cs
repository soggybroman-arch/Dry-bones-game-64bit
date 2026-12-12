using UnityEngine;

public class TimeSkip : MonoBehaviour
{
	public PScript p;

	public GameObject GiftCommunicator;

	public bool GiftWaiting;

	public bool GiftAccepted;

	private void Start()
	{
		p = GameObject.Find("playeranim").GetComponent<PScript>();
		GiftCommunicator = GameObject.FindWithTag("Gift Communicator");
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
		if (GiftCommunicator.name == "sent" && GiftWaiting && !GiftAccepted)
		{
			GiftCommunicator.name = "TimeSkip";
			GiftAccepted = true;
			Object.Destroy(base.gameObject);
		}
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (collision.name.Contains("player"))
		{
			GiftWaiting = true;
		}
	}
}
