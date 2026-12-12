using UnityEngine;

public class TwitterDatabase : MonoBehaviour
{
	public string[] enemynames;

	public string[] enemytweets;

	public string[] toadnames;

	public string[] toadtweets;

	public string[] bowsertweets;

	public string[] luigitweets;

	public string[] wariotweets;

	public string[] peachtweets;

	public Sprite[] pfps;

	public Sprite[] toadpfps;

	public Sprite[] peachpfps;

	public Sprite Bowserpfp;

	public Sprite Peachpfp;

	public Sprite Luigipfp;

	public Sprite Wariopfp;

	public Sprite[] pics;

	public string scenario;

	public int hotness;

	public string body;

	public bool dtbs;

	public Sprite sprite;

	public string Name;

	public bool attachment;

	public int original;

	public int who;

	public int who2;

	public Sprite pic;

	public bool liked;

	public Twitter twtr;

	public string reply1Body;

	public string reply2Body;

	public string reply3Body;

	public string reply4Body;

	public string reply1who;

	public string reply2who;

	public string reply3who;

	public string reply4who;

	public string reply1Name;

	public string reply2Name;

	public string reply3Name;

	public string reply4Name;

	private void Start()
	{
		twtr = base.gameObject.GetComponent<Twitter>();
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
	}
}
