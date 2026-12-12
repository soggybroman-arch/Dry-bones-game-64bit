using UnityEngine;

public class BossWeakPoint : MonoBehaviour
{
	public float ImmuneTime;

	public BossHandler BossScript;

	public BossHurtPlayerBox BossHurt;

	private void Start()
	{
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
		ImmuneTime -= Time.deltaTime;
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		MonoBehaviour.print(collision.name);
		if (collision.gameObject.layer == LayerMask.NameToLayer("player") && ImmuneTime < 0f && BossScript.CurrentMode == BossHandler.BossMode.Vulnerable)
		{
			ImmuneTime = 2.5f;
			BossHurt.ImmuneTime = 2.5f;
			BossScript.Health--;
			BossScript.IdleTime = 0f;
			BossScript.CurrentMode = BossHandler.BossMode.Hurt;
		}
	}
}
