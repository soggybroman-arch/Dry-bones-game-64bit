using UnityEngine;

public class BossFireDetectorScript : MonoBehaviour
{
	public BossHandler BossScript;

	private void Start()
	{
	}

	private void FixedUpdate()
	{
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		MonoBehaviour.print(collision.name);
		if (collision.gameObject.layer == LayerMask.NameToLayer("fireBall") && (BossScript.CurrentMode == BossHandler.BossMode.BigFireHor || BossScript.CurrentMode == BossHandler.BossMode.SmallFireHor || BossScript.CurrentMode == BossHandler.BossMode.SmallFireVerUp))
		{
			Object.Destroy(collision);
			BossScript.PreviousMode = BossScript.CurrentMode;
			BossScript.CurrentMode = BossHandler.BossMode.FireHit;
			BossScript.BlockStateTime = 0.75f;
		}
	}
}
