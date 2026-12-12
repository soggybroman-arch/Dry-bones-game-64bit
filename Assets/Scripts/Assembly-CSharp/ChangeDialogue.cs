using UnityEngine;

public class ChangeDialogue : MonoBehaviour
{
	public bool ChangeOnBowserSnap;

	public GameObject DialogueCommunicator;

	public string NewOne;

	public string NewTwo;

	public string NewThree;

	public string NewFour;

	public bool Changed;

	public NPC ChangedNPC;

	private void Start()
	{
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
		if (ChangeOnBowserSnap && !Changed && DialogueCommunicator.name == "GiveBowserSnap")
		{
			ChangedNPC.one = NewOne;
			ChangedNPC.two = NewTwo;
			ChangedNPC.three = NewThree;
			ChangedNPC.four = NewFour;
			Changed = true;
		}
	}
}
