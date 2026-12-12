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

	public bool DisableOther;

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

	private void LateUpdate()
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
		if (DisableOther)
		{
			TargetRenderer.color = new Color(TargetRenderer.color.r, TargetRenderer.color.g, TargetRenderer.color.b, 0f);
		}
		if (CopyColour)
		{
			MyRenderer.color = new Color(TargetRenderer.color.r, TargetRenderer.color.g, TargetRenderer.color.b, 1f);
		}
	}

	private void SetGlobalScale(Vector3 globalScale, Vector3 AdjustmentScale)
	{
		newTransform = base.gameObject.transform;
		base.gameObject.transform.localScale = Vector3.one;
		base.gameObject.transform.localScale = new Vector3(globalScale.x / newTransform.lossyScale.x + Mathf.Sign(newTransform.lossyScale.x) * Mathf.Sign(globalScale.x) * AdjustmentScale.x, globalScale.y / newTransform.lossyScale.y + Mathf.Sign(newTransform.lossyScale.y) * Mathf.Sign(globalScale.y) * AdjustmentScale.y, globalScale.z / newTransform.lossyScale.z + Mathf.Sign(newTransform.lossyScale.z) * Mathf.Sign(globalScale.z) * AdjustmentScale.z);
	}
}
