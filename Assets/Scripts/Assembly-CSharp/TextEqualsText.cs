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
		txt2.text = txt.text;
	}
}
