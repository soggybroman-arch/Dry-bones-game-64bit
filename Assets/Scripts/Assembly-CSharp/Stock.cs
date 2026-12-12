using UnityEngine;
using UnityEngine.UI;

public class Stock : MonoBehaviour
{
	public string itemName;

	public Sprite image;

	public string desc;

	public int price;

	public bool available;

	public GameObject giftGiven;

	private void Start()
	{
		ChangeItem();
		available = true;
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
	}

	public void ChangeItem()
	{
		base.gameObject.GetComponent<Image>().sprite = image;
	}
}
