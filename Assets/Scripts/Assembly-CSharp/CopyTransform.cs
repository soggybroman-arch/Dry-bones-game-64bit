using UnityEngine;

[ExecuteInEditMode]
public class CopyTransform : MonoBehaviour
{
	public GameObject TargetObject;

	public SpriteRenderer TargetRenderer;

	public SpriteRenderer MyRenderer;

	public Vector3 AdjustmentPos;

	public Vector3 AdjustmentRot;

	public Vector3 AdjustmentScale;

	public bool CopyTranslate;

	public bool CopyRotation;

	public bool CopyScale;

	public bool IsSpriteRenderer;

	public bool CopyColour;

	public bool ConsiderEnabled;

	public bool CopySprite;

	public Transform newTransform;

	private void Start()
	{
		if (IsSpriteRenderer)
		{
			TargetRenderer = TargetObject.GetComponent<SpriteRenderer>();
			MyRenderer = base.gameObject.GetComponent<SpriteRenderer>();
		}
	}

	private void Update()
	{
		if (CopyTranslate)
		{
			base.gameObject.transform.position = TargetObject.transform.position + AdjustmentPos;
		}
		if (CopyRotation)
		{
			base.gameObject.transform.rotation = TargetObject.transform.rotation * Quaternion.Euler(AdjustmentRot);
		}
		if (CopyScale)
		{
			SetGlobalScale(TargetObject.transform.lossyScale, AdjustmentScale);
		}
		if (CopySprite)
		{
			MyRenderer.sprite = TargetRenderer.sprite;
			if (ConsiderEnabled)
			{
				MyRenderer.enabled = TargetRenderer.enabled && TargetObject.activeInHierarchy;
			}
			else
			{
				MyRenderer.enabled = TargetRenderer.enabled;
			}
		}
		if (CopyColour)
		{
			MyRenderer.color = TargetRenderer.color;
		}
	}

	private void SetGlobalScale(Vector3 globalScale, Vector3 AdjustmentScale)
	{
		newTransform = base.gameObject.transform;
		base.gameObject.transform.localScale = Vector3.one;
		base.gameObject.transform.localScale = new Vector3(globalScale.x / newTransform.lossyScale.x + AdjustmentScale.x, globalScale.y / newTransform.lossyScale.y + AdjustmentScale.y, globalScale.z / newTransform.lossyScale.z + AdjustmentScale.z);
	}
}
