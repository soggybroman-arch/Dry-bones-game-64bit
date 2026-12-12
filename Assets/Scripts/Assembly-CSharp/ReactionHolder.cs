using UnityEngine;
using UnityEngine.UI;

public class ReactionHolder : MonoBehaviour
{
	public Button[] buttons;

	private void Start()
	{
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
	}

	public void SendReaction()
	{
		Button[] array = buttons;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].interactable = false;
		}
	}

	public void RefreshButtons()
	{
		Button[] array = buttons;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].interactable = true;
		}
	}
}
