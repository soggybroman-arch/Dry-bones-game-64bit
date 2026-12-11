using UnityEngine;

public class BulletBillCannon : MonoBehaviour
{
	public GameObject p;

	public Rigidbody2D rb;

	public GameObject enemy;

	private Animator anim;

	public SoundBank sfx;

	public GameObject BulletBillLocation;

	public GameObject BulletBillPrefab;

	public GameObject MadeBulletBill;

	public float CloseRange;

	public float FarRangeLeft;

	public float FarRangeRight;

	public float FireTimer;

	public float FireTimerMax;

	public float PlayerDistance;

	private void Start()
	{
		rb = base.gameObject.GetComponent<Rigidbody2D>();
		anim = GetComponent<Animator>();
		sfx = GameObject.Find("Audio SFX").GetComponent<SoundBank>();
		p = GameObject.Find("playeranim");
	}

	private void FixedUpdate()
	{
		PlayerDistance = Mathf.Abs(base.transform.position.x - p.transform.position.x);
		if (PlayerDistance > CloseRange && ((PlayerDistance < FarRangeLeft && p.transform.position.x < base.transform.position.x) || (PlayerDistance < FarRangeRight && p.transform.position.x > base.transform.position.x)))
		{
			FireTimer += Time.deltaTime;
		}
		else
		{
			FireTimer = Mathf.Max(FireTimer - Time.deltaTime, 0f);
		}
		if (FireTimer > FireTimerMax)
		{
			FireTimer = 0f;
			MadeBulletBill = Object.Instantiate(BulletBillPrefab, BulletBillLocation.transform.position, base.transform.rotation);
			MadeBulletBill.transform.localScale = base.transform.localScale;
		}
		if (base.transform.position.x > p.transform.position.x)
		{
			base.transform.localScale = new Vector3(-0.7f, 0.7f, 1f);
		}
		if (base.transform.position.x < p.transform.position.x)
		{
			base.transform.localScale = new Vector3(0.7f, 0.7f, 1f);
		}
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
	}
}
