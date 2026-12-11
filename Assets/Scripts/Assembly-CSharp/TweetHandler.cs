using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TweetHandler : MonoBehaviour
{
	public Twitter twitter;

	public TwitterDatabase dtbs;

	public TextMeshProUGUI time;

	public TextMeshProUGUI Name;

	public TextMeshProUGUI body;

	public string reply1Body;

	public string reply2Body;

	public string reply3Body;

	public string reply4Body;

	public Clock clok;

	public Image dp;

	public Sprite pic;

	public TextMeshProUGUI likes;

	public int likesNo;

	public int addlikes;

	public int sharesNo;

	public int addshares;

	public TextMeshProUGUI shares;

	public int hotness;

	public int who;

	public int who2;

	public string scenario;

	public GameObject holder;

	public GameObject picture;

	public GameObject ReplyObject;

	public GameObject blocker;

	private int timer;

	public int original;

	public SnapchatAlternate snpcht;

	public bool attachment;

	public bool liked;

	public bool hasReplies;

	public GameObject likedByPeach;

	public GameObject contentHolder;

	public GameObject verified;

	public GameObject verified2;

	public GameObject verified3;

	public string reply1Name;

	public string reply2Name;

	public string reply3Name;

	public string reply4Name;

	private void Start()
	{
	}

	private void FixedUpdate()
	{
		addlikes = Random.Range(0, hotness * 2);
		addshares = Random.Range(0, hotness * 10);
		if (hotness < 60)
		{
			if (addlikes == 1 || addshares == 2)
			{
				likesNo++;
			}
			if (addshares == 1 || addshares == 2)
			{
				sharesNo++;
			}
		}
		if (hotness > 60)
		{
			if (addlikes == 1)
			{
				likesNo++;
			}
			if (addshares == 1)
			{
				sharesNo++;
			}
		}
		scenario = dtbs.scenario;
		if (timer < 20000)
		{
			timer++;
		}
		if (timer < 3)
		{
			hotness += 10;
		}
		if (timer > 80 && timer < 90)
		{
			hotness = original;
		}
		if (timer == 2500)
		{
			hotness += 3;
		}
		if (timer == 7700)
		{
			hotness += 12;
		}
		if (timer == 10000)
		{
			hotness += 24;
		}
		if (timer == 20000)
		{
			hotness += 24;
		}
		if (twitter.refreshing)
		{
			likes.text = likesNo.ToString();
			shares.text = sharesNo.ToString();
		}
	}

	public void Custom()
	{
		MonoBehaviour.print("custom");
		likesNo = 0;
		sharesNo = 0;
		twitter = GameObject.Find("TwitterFeed").GetComponent<Twitter>();
		dtbs = GameObject.Find("TwitterFeed").GetComponent<TwitterDatabase>();
		clok = GameObject.Find("Clock").GetComponent<Clock>();
		time.text = clok.text.text;
	}

	public void AttemptReplies()
	{
		if (hasReplies)
		{
			ReplyObject.SetActive(value: true);
			ReplyObject.GetComponent<TweetReplyHandler>().UpdateReplies(base.gameObject);
		}
	}

	public void FillInData()
	{
		twitter = GameObject.Find("TwitterFeed").GetComponent<Twitter>();
		dtbs = GameObject.Find("TwitterFeed").GetComponent<TwitterDatabase>();
		time.text = clok.text.text;
		hotness = dtbs.hotness;
		original = hotness;
		who = dtbs.who;
		who2 = dtbs.who2;
		Name.text = dtbs.Name;
		liked = dtbs.liked;
		dp.sprite = dtbs.sprite;
		body.text = dtbs.body;
		MonoBehaviour.print(dtbs.body);
		if (dtbs.attachment)
		{
			picture.SetActive(value: true);
		}
		attachment = dtbs.attachment;
		if (Name.text == "@PrincessPeachToadstool")
		{
			verified.SetActive(value: true);
		}
		if (Name.text == "@KingBowser")
		{
			verified2.SetActive(value: true);
		}
		if (Name.text == "@WaRiO")
		{
			verified3.SetActive(value: true);
		}
		scenario = dtbs.scenario;
		pic = dtbs.pic;
		picture.GetComponent<Image>().sprite = pic;
		if (dtbs.reply1Body != "")
		{
			hasReplies = true;
			reply1Body = dtbs.reply1Body;
			reply2Body = dtbs.reply2Body;
			reply3Body = dtbs.reply3Body;
			reply4Body = dtbs.reply4Body;
			reply1Name = dtbs.reply1Name;
			reply2Name = dtbs.reply2Name;
			reply3Name = dtbs.reply3Name;
			reply4Name = dtbs.reply4Name;
		}
	}
}
