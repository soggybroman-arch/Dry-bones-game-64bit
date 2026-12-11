using UnityEngine;

public class BowserFireBall : MonoBehaviour
{
	public float HorizontalSpeed;

	public float VerticalChange;

	public float CurrentVerticalChange;

	public float VerticalSpeed;

	public float MaxTime;

	public float CurrentTime;

	public bool IsSmall = true;

	public float ImmuneTime;

	private void Start()
	{
	}

	private void FixedUpdate()
	{
		ImmuneTime -= Time.deltaTime;
		if ((CurrentVerticalChange > VerticalChange && Mathf.Sign(VerticalChange) == 1f) || (CurrentVerticalChange < VerticalChange && Mathf.Sign(VerticalChange) == -1f))
		{
			VerticalSpeed = 0f;
		}
		else
		{
			CurrentVerticalChange += VerticalSpeed * Time.deltaTime;
		}
		if (MaxTime < CurrentTime)
		{
			Object.Destroy(base.gameObject);
		}
		else
		{
			CurrentTime += Time.deltaTime;
		}
		base.gameObject.transform.Translate(HorizontalSpeed * Time.deltaTime, VerticalSpeed * Time.deltaTime, 0f);
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (collision.name.Contains("player") && ImmuneTime < 0f)
		{
			MonoBehaviour.print("FireHit");
			collision.GetComponent<PScript>().Die();
			if (IsSmall)
			{
				Object.Destroy(base.gameObject);
			}
			else
			{
				ImmuneTime = 2f;
			}
		}
	}
}
