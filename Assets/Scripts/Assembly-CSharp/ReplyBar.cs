using UnityEngine;
using UnityEngine.UI;

public class ReplyBar : MonoBehaviour
{
	public GameObject reply1;

	public GameObject reply2;

	public Button replybar;

	public Text button1text;

	public Text button2text;

	public GetAnimName otherphone;

	public string ga;

	public Animator anim;

	private bool clicked;

	public SnapchatAlternate snpcht;

	public PlayAnimAlternate playanim;

	public bool canreply;

	private bool typing;

	private void Start()
	{
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
		if (snpcht != null && snpcht.MessageButtonsPeach.Count > 0 && snpcht.MessageButtonsPeach.Count - 1 >= -1)
		{
			playanim = snpcht.MessageButtonsPeach[snpcht.MessageButtonsPeach.Count - 1].GetComponent<PlayAnimAlternate>();
		}
		if (snpcht.reply1 == "")
		{
			replybar.interactable = false;
		}
		ga = snpcht.reply1;
		if (snpcht.reply1.Length > 1)
		{
			replybar.interactable = true;
		}
		if (canreply)
		{
			if (reply1.activeSelf)
			{
				anim.Play("normal");
			}
			if (!reply1.activeSelf)
			{
				anim.Play("flashing");
			}
		}
		if (!canreply && !typing)
		{
			anim.Play("normal");
			HideReplies();
		}
		if (playanim != null && snpcht.reply1 == "")
		{
			canreply = false;
		}
	}

	public void ShowReplies()
	{
		reply1.SetActive(value: true);
		reply2.SetActive(value: true);
		clicked = true;
		anim.Play("normal");
		button1text.text = snpcht.reply1;
		button2text.text = snpcht.reply2;
	}

	public void HideReplies()
	{
		snpcht.reply1 = "";
		snpcht.reply2 = "";
		replybar.interactable = false;
		reply1.SetActive(value: false);
		reply2.SetActive(value: false);
		button1text.text = "Positive";
		playanim.canreply = false;
		button2text.text = "Negative";
		clicked = false;
	}

	public void Typing()
	{
		typing = true;
		canreply = false;
		anim.Play("typing");
	}

	public void TypingReply()
	{
		typing = true;
		canreply = false;
		if (snpcht.replies)
		{
			anim.Play("typingreply");
		}
	}

	public void EndTyping()
	{
		typing = false;
		anim.Play("normal");
	}
}
