using TMPro;
using UnityEngine;

public class NumberAdder : MonoBehaviour
{
	public TextMeshProUGUI text;

	public bool like;

	public int number;

	private int no;

	private int who;

	public int hotness;

	private void Start()
	{
		text = GetComponent<TextMeshProUGUI>();
		hotness = Random.Range(12, 110);
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
		if (like)
		{
			no = Random.Range(0, hotness);
		}
		if (!like)
		{
			no = Random.Range(0, hotness * 4);
		}
		if (no == 1)
		{
			number++;
		}
		text.text = number.ToString();
	}
}
