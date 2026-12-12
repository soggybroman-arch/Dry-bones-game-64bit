using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayAnim : MonoBehaviour
{
	public int Number;

	public SnapchatAlternate snpcht;

	public SnapInbox inbox;

	public Sprite unopened;

	public Sprite opened;

	public Clock clk;

	public Image img;

	public TextMeshProUGUI time;

	public TextMeshProUGUI time2;

	public TextMeshProUGUI senderName;

	public TextMeshProUGUI senderName2;

	public TextMeshProUGUI text;

	public Snapchat otherphone;

	public ReactionHolder react;

	public Image minireact;

	public Sprite[] reacts;

	public bool clickedyet;

	public char int1;

	public char int2;

	public char int3;

	public int digit1;

	public int digit2;

	public int digit3;

	public int digits = 1;

	public float space;

	public TextMeshProUGUI sendername3;

	public TextMeshProUGUI ago;

	public bool canreply;

	public int elapsed;

	public Text snapMsg;

	public string uniqueText;

	public bool nonPeach;

	public bool receivedEarlier;

	public int whichmessage;

	private void Start()
	{
		if (elapsed != 0)
		{
			receivedEarlier = true;
		}
		digits = 1;
		if (base.gameObject.name.Length == 11)
		{
			digits = 2;
		}
		if (base.gameObject.name.Length == 12)
		{
			digits = 3;
		}
		int1 = base.gameObject.name[8];
		if (digits > 1)
		{
			int2 = base.gameObject.name[9];
		}
		if (digits > 2)
		{
			int3 = base.gameObject.name[10];
		}
		digit1 = (int)char.GetNumericValue(int1);
		if (digits > 1)
		{
			digit2 = (int)char.GetNumericValue(int2);
		}
		if (digits > 2)
		{
			digit3 = (int)char.GetNumericValue(int3);
		}
		ago = GameObject.Find("Ago").GetComponent<TextMeshProUGUI>();
		if (digits == 1)
		{
			Number = digit1;
		}
		if (digits == 2)
		{
			Number = digit1 * 10 + digit2;
		}
		if (digits == 3)
		{
			Number = digit1 * 100 + digit2 * 10 + digit3;
		}
		otherphone.sender = "Peach";
		whichmessage = Number - 1;
		if (!nonPeach && snpcht.messageCount != Number)
		{
			canreply = false;
		}
		if (nonPeach && inbox.messageCount != Number)
		{
			canreply = false;
		}
		if (clk.state == 0)
		{
			receivedEarlier = true;
		}
		if (whichmessage == 1)
		{
			elapsed += 25200;
			receivedEarlier = true;
		}
		if (whichmessage == 2)
		{
			elapsed += 23600;
			receivedEarlier = true;
		}
		if (whichmessage == 3)
		{
			elapsed += 23400;
			receivedEarlier = true;
		}
		if (whichmessage == 4)
		{
			elapsed += 7200 + clk.minutes * 60;
			receivedEarlier = true;
		}
		if (whichmessage == 5)
		{
			elapsed += 6300 + clk.minutes * 60;
			receivedEarlier = true;
		}
		if (whichmessage == 6)
		{
			elapsed += 5400 + clk.minutes * 60;
			receivedEarlier = true;
		}
		if (whichmessage == 7)
		{
			elapsed += 5400 + clk.minutes * 60;
			receivedEarlier = true;
		}
		if (whichmessage == 8)
		{
			elapsed += 5400 + clk.minutes * 60;
			receivedEarlier = true;
		}
		if (whichmessage == 9)
		{
			elapsed += 5400 + clk.minutes * 60;
			receivedEarlier = true;
		}
		if (whichmessage == 10)
		{
			elapsed += 5400 + clk.minutes * 60;
			receivedEarlier = true;
		}
		if (whichmessage == 11)
		{
			elapsed += 3600 + clk.minutes * 60;
			receivedEarlier = true;
		}
		if (whichmessage == 12)
		{
			elapsed += 1200 + clk.minutes * 60;
			receivedEarlier = true;
		}
		InvokeRepeating("AddTime", 1f, 1f);
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
	}

	private void AddTime()
	{
		elapsed++;
	}

	public void PlayClip()
	{
		sendername3.text = senderName2.text;
		snpcht.anim.Play(snpcht.inbox[Number]);
		if (img.sprite != opened)
		{
			react.RefreshButtons();
		}
		snpcht.currentmessage = Number;
		img.sprite = opened;
		snpcht.notifcount--;
		if (!clickedyet)
		{
			SetVidTime();
		}
		snapMsg.text = uniqueText;
		if (elapsed < 25)
		{
			ago.text = "10 Seconds ago";
		}
		if (elapsed > 35 && elapsed < 55)
		{
			ago.text = "30 Seconds ago";
		}
		if (elapsed > 55)
		{
			ago.text = "1 minute ago";
		}
		if (elapsed > 110)
		{
			ago.text = elapsed / 60 + " minutes ago";
		}
		if (elapsed > 3500)
		{
			ago.text = 1 + " hour ago";
		}
		if (elapsed > 7200)
		{
			ago.text = elapsed / 3600 + " hours ago";
		}
		ago.text = "30 Seconds ago";
		ago.text = "30 Seconds ago";
		if (canreply)
		{
			snpcht.replybar.canreply = true;
		}
		snpcht.ClipOpen = true;
	}

	public void SetThumbUp()
	{
		minireact.sprite = reacts[0];
	}

	public void SetLove()
	{
		minireact.sprite = reacts[1];
	}

	public void SetSad()
	{
		minireact.sprite = reacts[2];
	}

	public void SetThumbDown()
	{
		minireact.sprite = reacts[3];
	}

	public void ViewText()
	{
		text.text = otherphone.vidContent;
	}

	public void SetMsgTime()
	{
		time.text = clk.textClock;
		text.text = otherphone.msgContent;
		snpcht.minireacts.Add(minireact);
		senderName.text = otherphone.sender;
		if (otherphone.sender == "You")
		{
			senderName.alignment = TextAlignmentOptions.MidlineRight;
			text.alignment = TextAlignmentOptions.MidlineRight;
			time.enabled = false;
		}
		GetComponent<Image>().enabled = false;
	}

	public void MsgDeleteName()
	{
		senderName.enabled = false;
		time.enabled = false;
	}

	public void WaitMode()
	{
		StartCoroutine(WaitMode2());
	}

	public IEnumerator WaitMode2()
	{
		if (snpcht.Mode == 1)
		{
			snpcht.breakautosend = true;
			snpcht.waitmode = 1;
			yield return new WaitForSeconds(1f);
			snpcht.breakautosend = false;
			snpcht.StartCoroutine(snpcht.AutoSend());
			MonoBehaviour.print("waitmode");
		}
	}

	public void SetVidTime()
	{
		clickedyet = true;
		img.enabled = true;
		uniqueText = otherphone.vidContent;
		time2.text = clk.textClock;
		senderName2.text = otherphone.sender;
	}

	public void SetReplyTime1()
	{
		time.text = clk.textClock;
		text.text = otherphone.reply1;
		snpcht.minireacts.Add(minireact);
		senderName.text = "You";
		snpcht.replybar.HideReplies();
	}

	public void SetReplyTime2()
	{
		time.text = clk.textClock;
		text.text = otherphone.reply2;
		snpcht.minireacts.Add(minireact);
		senderName.text = "You";
		snpcht.replybar.HideReplies();
	}

	public void CanReply()
	{
		snpcht.replybar.canreply = true;
		MonoBehaviour.print("chaaa");
	}
}
