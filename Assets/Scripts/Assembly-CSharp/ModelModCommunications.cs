using UnityEngine;

public class ModelModCommunications : MonoBehaviour
{
	public GameObject ModCommunicator;

	public AutoFace auto;

	public string herMood;

	public int mood;

	public float arousal;

	public float pleasure;

	public float anger;

	public string RecievedMessage;

	public string[] RecieveMessageParts;

	public string PrincessName;

	public string HeroName;

	public string BullyName;

	public string MobName;

	public string OtherName;

	private void Start()
	{
		ModCommunicator = GameObject.FindWithTag("GrandMasterObject");
		ModCommunicator.name = "Found By Character, Char Names are:" + PrincessName + "," + HeroName + "," + BullyName + "," + MobName + "," + OtherName;
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
		MonoBehaviour.print("CheckName Char");
		if (ModCommunicator.name.StartsWith("POV Update:"))
		{
			MonoBehaviour.print("CheckName Char Completed");
			RecievedMessage = ModCommunicator.name;
			RecieveMessageParts = ModCommunicator.name.Split(","[0]);
			RecieveMessageParts[0] = RecieveMessageParts[0].Split(":"[0])[1];
			auto.mood = int.Parse(RecieveMessageParts[0]);
			mood = int.Parse(RecieveMessageParts[0]);
			auto.herMood = RecieveMessageParts[1];
			herMood = RecieveMessageParts[1];
			arousal = int.Parse(RecieveMessageParts[2]);
			pleasure = int.Parse(RecieveMessageParts[3]);
			anger = int.Parse(RecieveMessageParts[4]);
		}
	}
}
