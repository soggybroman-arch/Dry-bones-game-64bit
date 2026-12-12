using UnityEngine;

public class CannonScript : MonoBehaviour
{
	public Animator anim;

	public int CoinCost = 30;

	public bool Fired;

	public GameObject p;

	public PScript pScript;

	public GameObject GiftCommunicator;

	public AudioSource a1;

	private void Start()
	{
		p = GameObject.Find("playeranim");
		pScript = GameObject.Find("playeranim").GetComponent<PScript>();
		GiftCommunicator = GameObject.FindWithTag("Gift Communicator");
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
	}

	public void Bump()
	{
		if (pScript.coins >= CoinCost && !Fired && GiftCommunicator.name == "sent")
		{
			Fired = true;
			pScript.coins -= CoinCost;
			GiftCommunicator.name = "Distraction";
			anim.Play("Fire Cannon");
			a1.Play();
		}
	}

	private void OnCollisionEnter2D(Collision2D collision)
	{
		MonoBehaviour.print(collision.gameObject.name + "," + (collision.gameObject.transform.position.y - base.transform.position.y));
		if (collision.gameObject == p && collision.gameObject.transform.position.y - base.transform.position.y < 0f && collision.gameObject.transform.position.y - base.transform.position.y > -2f)
		{
			Bump();
		}
	}
}
