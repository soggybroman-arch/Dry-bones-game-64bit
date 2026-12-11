using UnityEngine;

public class fireball : MonoBehaviour
{
	private Rigidbody2D rb;

	public bool left;

	public GameObject player;

	public PScript pscript;

	public float time;

	public float timeMax;

	private bool touching;

	public LayerMask TerrainMask;

	public LayerMask DownTerrainMask;

	public float HorSpeed;

	public float CurrentVerSpeed;

	public float BounceVerSpeed;

	public float Gravity;

	public GameObject DownRayHolder;

	public bool DownRayHit;

	public GameObject UpRayHolder;

	public bool UpRayHit;

	public GameObject LeftRayHolder;

	public bool LeftRayHit;

	public GameObject RightRayHolder;

	public bool RightRayHit;

	public RaycastHit2D DownRayCastHit;

	public RaycastHit2D LeftRayCastHit;

	public RaycastHit2D UpRayCastHit;

	public RaycastHit2D RightRayCastHit;

	private void Start()
	{
		rb = GetComponent<Rigidbody2D>();
		if (!pscript.flipped)
		{
			left = true;
			base.gameObject.transform.localScale = new Vector3(0f - base.transform.localScale.x, base.transform.localScale.y, base.transform.localScale.z);
		}
		if (pscript.flipped)
		{
			left = false;
		}
	}

	private void FixedUpdate()
	{
		DownRayCastHit = Physics2D.Raycast(DownRayHolder.transform.position, -Vector2.up, 1f, DownTerrainMask);
		DownRayHit = DownRayCastHit.distance < (0f - CurrentVerSpeed) * Time.deltaTime + 0.05f && (bool)DownRayCastHit.collider;
		if (DownRayHit)
		{
			CurrentVerSpeed = BounceVerSpeed;
		}
		else
		{
			CurrentVerSpeed += Gravity * Time.deltaTime;
		}
		UpRayCastHit = Physics2D.Raycast(UpRayHolder.transform.position, Vector2.up, 1f, TerrainMask);
		UpRayHit = UpRayCastHit.distance < (0f - CurrentVerSpeed) * Time.deltaTime + 0.05f && (bool)UpRayCastHit.collider;
		LeftRayCastHit = Physics2D.Raycast(LeftRayHolder.transform.position, Vector2.left, 1f, TerrainMask);
		LeftRayHit = LeftRayCastHit.distance < (0f - CurrentVerSpeed) * Time.deltaTime + 0.05f && (bool)LeftRayCastHit.collider;
		if (UpRayHit || LeftRayHit || time > timeMax)
		{
			Object.Destroy(base.gameObject);
		}
		base.transform.position = new Vector3(base.transform.position.x + HorSpeed * Time.deltaTime * (0f - Mathf.Sign(base.transform.localScale.x)), base.transform.position.y + CurrentVerSpeed * Time.deltaTime, base.transform.position.z);
	}

	private void OnTriggerStay2D(Collider2D collision)
	{
		if (collision.tag != "Player")
		{
			_ = collision.isTrigger;
		}
		touching = true;
	}

	private void OnTriggerExit2D(Collider2D collision)
	{
		touching = false;
	}
}
