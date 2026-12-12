using TMPro;
using UnityEngine;

public class UpdateString : MonoBehaviour
{
	private SnapchatAlternate mngr;

	public bool girl;

	public bool hero;

	public bool bully;

	public bool mob;

	private void Start()
	{
		mngr = GameObject.Find("Canvas").GetComponent<SnapchatAlternate>();
		if (girl)
		{
			if (base.gameObject.GetComponent<TextMeshProUGUI>() != null)
			{
				base.gameObject.GetComponent<TextMeshProUGUI>().text += mngr.pname;
			}
			if (base.gameObject.GetComponent<TextMeshPro>() != null)
			{
				base.gameObject.GetComponent<TextMeshPro>().text += mngr.pname;
			}
		}
		if (hero)
		{
			if (base.gameObject.GetComponent<TextMeshPro>() != null)
			{
				base.gameObject.GetComponent<TextMeshPro>().text += mngr.mname;
			}
			if (base.gameObject.GetComponent<TextMeshProUGUI>() != null)
			{
				base.gameObject.GetComponent<TextMeshProUGUI>().text += mngr.mname;
			}
		}
		if (bully)
		{
			if (base.gameObject.GetComponent<TextMeshPro>() != null)
			{
				base.gameObject.GetComponent<TextMeshPro>().text += mngr.bname;
			}
			if (base.gameObject.GetComponent<TextMeshProUGUI>() != null)
			{
				base.gameObject.GetComponent<TextMeshProUGUI>().text += mngr.bname;
			}
		}
		if (mob)
		{
			if (base.gameObject.GetComponent<TextMeshPro>() != null)
			{
				base.gameObject.GetComponent<TextMeshPro>().text += mngr.mobname;
			}
			if (base.gameObject.GetComponent<TextMeshProUGUI>() != null)
			{
				base.gameObject.GetComponent<TextMeshProUGUI>().text += mngr.mobname;
			}
		}
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
	}
}
