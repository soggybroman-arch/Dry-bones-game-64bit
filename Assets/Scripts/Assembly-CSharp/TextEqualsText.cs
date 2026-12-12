using UnityEngine;
using UnityEngine.UI;

public class TextEqualsText : MonoBehaviour
{
	public Text txt;

	public Text txt2;

	private void Start()
	{
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
		txt2.text = txt.text;
	}
}
