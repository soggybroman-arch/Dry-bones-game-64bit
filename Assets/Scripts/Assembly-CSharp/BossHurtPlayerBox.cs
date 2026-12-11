using UnityEngine;

public class BossHurtPlayerBox : MonoBehaviour
{
	public float ImmuneTime;

	public BossHandler BossScript;

	private void Start()
	{
	}

	private void FixedUpdate()
	{
		ImmuneTime -= Time.deltaTime;
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		MonoBehaviour.print(collision.name);
		if (collision.gameObject.layer == LayerMask.NameToLayer("player") && ImmuneTime < 0f && BossScript.CurrentMode != BossHandler.BossMode.Vulnerable && BossScript.CurrentMode != BossHandler.BossMode.Hurt)
		{
			MonoBehaviour.print("BossHit");
			collision.GetComponent<PScript>().Die();
			ImmuneTime = 2.5f;
		}
	}
}
