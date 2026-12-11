using UnityEngine;

public class PiranhaPlantScript : MonoBehaviour
{
	public enum PlantMode
	{
		warn = 0,
		strike = 1,
		idle = 2
	}

	public GameObject p;

	public Rigidbody2D rb;

	public GameObject enemy;

	private Animator anim;

	public SoundBank sfx;

	public float CloseRange;

	public float FarRange;

	public float BiteTimer;

	public float BiteTimeWarn = 2f;

	public float BiteTimeStrike = 2.5f;

	public float BiteTimeRetreat = 4.5f;

	public float PlayerDistance;

	public GameObject Coin;

	public float ImmuneTime;

	public PlantMode CurrentMode = PlantMode.idle;

	private void Start()
	{
		rb = base.gameObject.GetComponent<Rigidbody2D>();
		anim = GetComponent<Animator>();
		sfx = GameObject.Find("Audio SFX").GetComponent<SoundBank>();
		p = GameObject.Find("playeranim");
	}

	private void FixedUpdate()
	{
		ImmuneTime -= Time.deltaTime;
		PlayerDistance = Vector3.Distance(base.transform.position, p.transform.position);
		if ((PlayerDistance > CloseRange && PlayerDistance < FarRange) || CurrentMode == PlantMode.strike)
		{
			BiteTimer += Time.deltaTime;
		}
		else
		{
			BiteTimer = Mathf.Max(BiteTimer - Time.deltaTime, 0f);
		}
		if (BiteTimer < BiteTimeWarn && CurrentMode == PlantMode.warn)
		{
			anim.Play("Plant Idle");
			CurrentMode = PlantMode.idle;
		}
		if (BiteTimer > BiteTimeWarn && CurrentMode == PlantMode.idle)
		{
			CurrentMode = PlantMode.warn;
			anim.Play("Plant Warn");
		}
		if (BiteTimer > BiteTimeStrike && CurrentMode == PlantMode.warn)
		{
			CurrentMode = PlantMode.strike;
			anim.Play("Plant Strike");
		}
		if (BiteTimer > BiteTimeRetreat && CurrentMode == PlantMode.strike)
		{
			BiteTimer = 0f;
			anim.Play("Plant Retreat");
			CurrentMode = PlantMode.idle;
		}
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (collision.gameObject.layer == LayerMask.NameToLayer("fireBall") && CurrentMode == PlantMode.strike)
		{
			Object.Instantiate(Coin, base.transform.position, base.transform.rotation, base.transform.parent);
			Object.Destroy(collision.gameObject);
			Object.Destroy(base.gameObject);
		}
		if (collision.name.Contains("player") && ImmuneTime < 0f && CurrentMode == PlantMode.strike)
		{
			collision.GetComponent<PScript>().Die();
			ImmuneTime = 2.5f;
		}
	}
}
