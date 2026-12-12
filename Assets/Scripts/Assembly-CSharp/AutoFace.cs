using UnityEngine;

public class AutoFace : MonoBehaviour
{
	public int herEyes;

	public int herEyebrows;

	public int oldeyebrows;

	public int mood;

	public string herMood;

	public GameObject[] facemug;

	public SpriteRenderer mouth;

	public int herMouth;

	public Sprite[] mouthsclosed;

	public Sprite[] mouthsopen;

	public GameObject eyesNormal;

	public GameObject eyesHappy;

	public GameObject eyesHappy2;

	public GameObject eyesHalfLid;

	public GameObject[] eyebrows;

	public GlowLevel lvls;

	public SoundPicker sound;

	private void Start()
	{
		MonoBehaviour.print(base.gameObject.name.ToString());
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
		if (!sound.automouthclosed && sound.peach.isPlaying)
		{
			mouth.sprite = mouthsopen[herMouth];
		}
		if (!sound.peach.isPlaying)
		{
			mouth.sprite = mouthsclosed[herMouth];
		}
		switch (herMood)
		{
		case "angry1":
			herEyebrows = 3;
			herEyes = 3;
			herMouth = 0;
			break;
		case "angry2":
			herEyebrows = 3;
			herEyes = 0;
			herMouth = 3;
			break;
		case "bored1":
			herEyebrows = 1;
			herEyes = 3;
			herMouth = 0;
			break;
		case "bored2":
			herEyebrows = 2;
			herEyes = 3;
			herMouth = 3;
			break;
		case "flirty1":
			herEyebrows = 3;
			herEyes = 3;
			herMouth = 1;
			break;
		case "flirty2":
			herEyebrows = 3;
			herEyes = 2;
			herMouth = 2;
			break;
		case "happy1":
			herEyebrows = 1;
			herEyes = 1;
			herMouth = 1;
			break;
		case "happy2":
			herEyebrows = 1;
			herEyes = 2;
			herMouth = 2;
			break;
		case "normal":
			herEyebrows = 0;
			herEyes = 0;
			herMouth = 0;
			break;
		case "pleasure1":
			herEyebrows = 2;
			herEyes = 3;
			herMouth = 1;
			break;
		case "pleasure2":
			herEyebrows = 2;
			herEyes = 2;
			herMouth = 2;
			break;
		case "sad1":
			herEyebrows = 2;
			herEyes = 0;
			herMouth = 0;
			break;
		case "sad2":
			herEyebrows = 2;
			herEyes = 3;
			herMouth = 3;
			break;
		}
		switch (herEyes)
		{
		case 0:
			eyesNormal.SetActive(value: true);
			eyesHappy.SetActive(value: false);
			eyesHappy2.SetActive(value: false);
			eyesHalfLid.SetActive(value: false);
			break;
		case 1:
			eyesNormal.SetActive(value: false);
			eyesHappy.SetActive(value: true);
			eyesHappy2.SetActive(value: false);
			eyesHalfLid.SetActive(value: false);
			break;
		case 2:
			eyesNormal.SetActive(value: false);
			eyesHappy.SetActive(value: false);
			eyesHappy2.SetActive(value: true);
			eyesHalfLid.SetActive(value: false);
			break;
		case 3:
			eyesNormal.SetActive(value: false);
			eyesHappy.SetActive(value: false);
			eyesHappy2.SetActive(value: false);
			eyesHalfLid.SetActive(value: true);
			break;
		}
		if (oldeyebrows != herEyebrows)
		{
			GameObject[] array = eyebrows;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetActive(value: false);
			}
			eyebrows[herEyebrows].SetActive(value: true);
			oldeyebrows = herEyebrows;
		}
	}
}
