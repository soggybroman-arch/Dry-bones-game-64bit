using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using UnityEngine.UI;

public class PlayAnimAlternate : MonoBehaviour
{
	public SnapchatAlternate snpcht;

	public Sprite unopened;

	public Sprite opened;

	public Clock clk;

	public Image img;

	public TextMeshProUGUI timeTextBox;

	public TextMeshProUGUI timeTextBoxSelf;

	public TextMeshProUGUI senderTextBox;

	public TextMeshProUGUI senderTextBox2;

	public TextMeshProUGUI textBox;

	public ReactionHolder react;

	public Image minireact;

	public Sprite[] reacts;

	public bool clickedyet;

	public bool canreply;

	public int elapsed;

	public string uniqueText;

	public bool receivedEarlier;

	public int whichmessage;

	public string AnimationName = "";

	public bool SentByYou;

	public string MessageText = "";

	public string VideoText = "";

	public string SenderText = "You";

	public bool SendNextMessage = true;

	public string MessageTime = "";

	public Text VideoTextHolder;

	public GameObject VideoTextObject;

	public TextMeshProUGUI VideoSenderHolder;

	public TextMeshProUGUI VideoTimeHolder;

	public bool ShowingNameAndTime;

	public Vector3 IncrementTransform = new Vector3(0f, 0f, 0f);

	public bool isTimeLineAnim;

	public PlayableDirector playableDirector;

	public TimelineAsset PlayableAsset;

	private void Start()
	{
		ResetValues();
	}

	[ContextMenu("ResetValues")]
	public void ResetValues()
	{
		MonoBehaviour.print(MessageText + VideoText);
		InvokeRepeating("AddTime", 1f, 1f);
		if (AnimationName == "" && MessageText == "" && VideoText == "" && !isTimeLineAnim)
		{
			snpcht.MessageButtonsPeach.Remove(base.gameObject);
			snpcht.MessageButtonsBowser.Remove(base.gameObject);
			snpcht.MessageButtonsLakitu.Remove(base.gameObject);
			MonoBehaviour.print("removed");
			Object.Destroy(base.gameObject);
		}
		if (AnimationName == "" && !isTimeLineAnim)
		{
			SetMsgTime();
			base.gameObject.GetComponent<Button>().interactable = false;
		}
		else
		{
			SetVidTime();
		}
		if (SendNextMessage)
		{
			StartCoroutine(snpcht.NewMessageTimer());
		}
		base.transform.localScale = new Vector3(0.8275698f, 1.309999f, 0.82757f);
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
		if (isTimeLineAnim)
		{
			snpcht.anim.Play("Defaults");
			playableDirector.time = 0.0;
			playableDirector.Stop();
			playableDirector.Evaluate();
			playableDirector.playableAsset = PlayableAsset;
			playableDirector.extrapolationMode = DirectorWrapMode.Loop;
			playableDirector.Play();
		}
		else
		{
			snpcht.anim.Play(AnimationName);
		}
		if (!clickedyet)
		{
			CoinBank.Add(CoinBank.NewMessageReward, "new message");
			SetVidTime();
		}
		img.sprite = opened;
		snpcht.notifcount--;
		VideoTextHolder.text = VideoText;
		VideoSenderHolder.text = SenderText;
		if (elapsed < 25)
		{
			VideoTimeHolder.text = "10 Seconds ago";
		}
		if (elapsed > 35 && elapsed < 55)
		{
			VideoTimeHolder.text = "30 Seconds ago";
		}
		if (elapsed > 55)
		{
			VideoTimeHolder.text = "1 minute ago";
		}
		if (elapsed > 110)
		{
			VideoTimeHolder.text = elapsed / 60 + " minutes ago";
		}
		if (elapsed > 3500)
		{
			VideoTimeHolder.text = 1 + " hour ago";
		}
		if (elapsed > 7200)
		{
			VideoTimeHolder.text = elapsed / 3600 + " hours ago";
		}
		snpcht.previewwindow.Play("preview off");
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
		textBox.text = VideoText;
	}

	public void SetMsgTime()
	{
		if (MessageTime != "")
		{
			timeTextBox.text = MessageTime;
		}
		else
		{
			timeTextBox.text = clk.bgclock;
		}
		textBox.text = MessageText;
		snpcht.minireacts.Add(minireact);
		senderTextBox.text = SenderText;
		IncrementTransform = new Vector3(0f, -0.08f, 0f);
		if (!ShowingNameAndTime)
		{
			timeTextBox.enabled = false;
			senderTextBox.enabled = false;
			IncrementTransform = new Vector3(0f, -0.03f, 0f);
		}
		if (ShowingNameAndTime)
		{
			IncrementTransform = new Vector3(0f, -0.07f, 0f);
		}
		if (MessageText.Length < 40)
		{
			IncrementTransform += new Vector3(0f, -0.05f, 0f);
		}
		if (MessageText.Length >= 40 && MessageText.Length < 100)
		{
			IncrementTransform += new Vector3(0f, -0.08f, 0f);
		}
		if (MessageText.Length >= 99)
		{
			IncrementTransform += new Vector3(0f, -0.11f, 0f);
		}
		if (MessageText.Length >= 200)
		{
			IncrementTransform += new Vector3(0f, -0.1f, 0f);
		}
		if (SentByYou)
		{
			senderTextBox.alignment = TextAlignmentOptions.MidlineRight;
			textBox.alignment = TextAlignmentOptions.MidlineRight;
			timeTextBox.enabled = false;
			IncrementTransform += new Vector3(0f, -0.07f, 0f);
		}
		base.gameObject.transform.position += IncrementTransform;
		GetComponent<Image>().enabled = false;
	}

	public void MsgDeleteName()
	{
		senderTextBox.enabled = false;
		timeTextBox.enabled = false;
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
		uniqueText = VideoText;
		if (MessageTime != "")
		{
			timeTextBoxSelf.text = MessageTime;
		}
		else
		{
			timeTextBoxSelf.text = clk.bgclock;
		}
		senderTextBox2.text = SenderText;
		IncrementTransform = new Vector3(0f, -0.122f, 0f);
		base.gameObject.transform.position += IncrementTransform;
	}

	public void SetReplyTime1()
	{
		timeTextBox.text = clk.textClock;
		snpcht.minireacts.Add(minireact);
		senderTextBox.text = "You";
		snpcht.replybar.HideReplies();
	}

	public void SetReplyTime2()
	{
		timeTextBoxSelf.text = clk.textClock;
		snpcht.minireacts.Add(minireact);
		senderTextBox.text = "You";
		snpcht.replybar.HideReplies();
	}

	public void CanReply()
	{
		snpcht.replybar.canreply = true;
		MonoBehaviour.print("chaaa");
	}
}
