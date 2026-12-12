using UnityEngine;
using UnityEngine.UI;

public class SetImage : MonoBehaviour
{
	public Image twitterImage;

	public Image thisimg;

	public Image blk;

	private void Start()
	{
		thisimg = base.gameObject.GetComponent<Image>();
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
	}

	public void SetBigImage()
	{
		twitterImage.sprite = thisimg.sprite;
		twitterImage.enabled = true;
		blk.enabled = true;
	}

	public void CloseBigImage()
	{
		thisimg.sprite = null;
		thisimg.enabled = false;
		blk.enabled = false;
	}
}
