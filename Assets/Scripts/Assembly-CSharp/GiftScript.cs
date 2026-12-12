using UnityEngine;

public class GiftScript : MonoBehaviour
{
	public PScript p;

	public SpriteRenderer Sprite;

	public AudioSource a;

	public string GiftName = "Vibrator";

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
			GiftCommunicator.name = GiftName;
			GiftAccepted = true;
			Object.Destroy(base.gameObject);
		}
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (collision.name.Contains("player"))
		{
			p.GiftGet();
			GiftWaiting = true;
			Sprite.enabled = false;
		}
	}
}
