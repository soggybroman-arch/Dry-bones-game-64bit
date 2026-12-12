using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SnapInbox : MonoBehaviour
{
	public Animator anim;

	private Animation currentanim;

	public Text txt;

	public int w;

	public Camera cam;

	public GetAnimName otherPhone;

	public bool addingtext;

	private Vector2 screenPoint;

	private Vector2 clickPoint;

	private bool clicking;

	private float difference;

	private float clickspot;

	private int currrentMessage;

	public int inboxNo;

	private GameObject scrolltop;

	public List<GameObject> messages;

	public List<string> inbox;

	public GameObject notif;

	public Image scrollersprite;

	public int notifcount;

	public int messageCount;

	public int currentmessage;

	private AudioSource UIAudio;

	public Clock clock;

	public ReplyBar replybar;

	public Twitter twitter;

	public AudioSource a1;

	public AudioSource a2;

	public AudioSource a3;

	public bool PreTexted;

	public string[] presets;

	public int nextmsg;

	public float messageSendSpeed;

	public float sendSpeedBase;

	private bool thumbup;

	private bool thumbdown;

	private bool sadreact;

	private bool lovereact;

	private bool lastMsgText;

	public Vector2 lastmsg;

	private string previousText;

	private string currentsender;

	private string currentMsg;

	private bool donePreLoading;

	public bool replies;

	public string reply1;

	public string reply2;

	private int waitmode;

	private int replyis;

	private Animator effectanim;

	public bool pause;

	public AudioClip takePointSound;

	public AudioClip addPointSound;

	public string inboxName;

	public TextMesh msh;

	private bool bowser1;

	private void Start()
	{
		inboxNo = -1;
		nextmsg = SceneManage.currentmsg;
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
	}

	public void AddVideo()
	{
		if (!otherPhone.TextMessage)
		{
			if (inboxNo > -1)
			{
				lastmsg = messages[inboxNo].transform.position;
			}
			MonoBehaviour.print(lastmsg);
			inboxNo++;
			messages[inboxNo].tag = "Finish";
			messages[inboxNo].GetComponent<Button>().enabled = true;
			messages[inboxNo].GetComponent<Image>().enabled = true;
			messages[inboxNo].GetComponent<PlayAnim>().SetVidTime();
			if (inboxNo > 0)
			{
				messages[inboxNo].transform.position = new Vector2(lastmsg.x, lastmsg.y - 0.23f);
			}
			notifcount++;
			if (messages.Count == 7)
			{
				scrollersprite.enabled = true;
			}
			lastMsgText = false;
		}
	}

	public void AddText()
	{
		lastmsg = messages[inboxNo].transform.position;
		MonoBehaviour.print(lastmsg);
		currentMsg = otherPhone.msgContent;
		inboxNo++;
		addingtext = true;
		scrolltop.transform.position = new Vector3(scrolltop.transform.position.x, scrolltop.transform.position.y + 70f, 0f);
		messages.Add(GameObject.FindGameObjectWithTag("msgbttn"));
		messages[inboxNo].tag = "Finish";
		messages[inboxNo].GetComponent<Image>().enabled = true;
		messages[inboxNo].GetComponent<PlayAnim>().SetMsgTime();
		otherPhone.TextMessage = false;
		otherPhone.msgContent = "";
		if (messages.Count == 7)
		{
			scrollersprite.enabled = true;
		}
		if (otherPhone.sender != currentsender)
		{
			lastMsgText = false;
		}
		if (otherPhone.sender == currentsender && lastMsgText)
		{
			if (previousText.Length < 50)
			{
				messages[inboxNo].transform.position = new Vector2(lastmsg.x, lastmsg.y - 0.1f);
			}
			if (previousText.Length > 50 && previousText.Length < 100)
			{
				messages[inboxNo].transform.position = new Vector2(lastmsg.x, lastmsg.y - 0.28f);
			}
			if (previousText.Length > 99)
			{
				messages[inboxNo].transform.position = new Vector2(lastmsg.x, lastmsg.y - 0.29f);
			}
			messages[inboxNo].GetComponent<PlayAnim>().MsgDeleteName();
		}
		if (!lastMsgText)
		{
			messages[inboxNo].transform.position = new Vector2(lastmsg.x, lastmsg.y - 0.27f);
		}
		currentsender = otherPhone.sender;
		lastmsg = new Vector2(messages[inboxNo].transform.position.x, messages[inboxNo].transform.position.y - 0.01f);
		previousText = currentMsg;
		lastMsgText = true;
	}

	public void AddVideoToInbox()
	{
		inbox.Add(otherPhone.NowPlaying);
		AddVideo();
	}

	public void AddTextToInbox()
	{
		thumbup = false;
		lovereact = false;
		thumbdown = false;
		sadreact = false;
		if (otherPhone.msgContent != currentMsg)
		{
			inbox.Add(otherPhone.NowPlaying);
			AddText();
		}
	}

	private void OnMouseDown()
	{
	}

	private void AddVid()
	{
		inboxNo++;
		thumbup = false;
		lovereact = false;
		thumbdown = false;
		sadreact = false;
		PlayAnim component = messages[inboxNo].GetComponent<PlayAnim>();
		scrolltop.transform.position = new Vector3(scrolltop.transform.position.x, scrolltop.transform.position.y + 70f, 0f);
		messages[inboxNo].tag = "Finish";
		messages[inboxNo].GetComponent<Button>().enabled = true;
		messages[inboxNo].GetComponent<Image>().enabled = true;
		component.clickedyet = true;
		component.img.enabled = true;
		component.senderName2.text = "Peach";
		component.elapsed = 7200;
		notifcount++;
		if (messages.Count == 7)
		{
			scrollersprite.enabled = true;
		}
		otherPhone.GetComponent<Animator>().Play("cum photo");
	}

	public IEnumerator AutoSend()
	{
		if (waitmode == 0)
		{
			yield return new WaitForSeconds(0.2f);
		}
		if (waitmode == 1)
		{
			yield return new WaitForSeconds(messageSendSpeed / 10f * 7f);
			replybar.Typing();
			yield return new WaitForSeconds(messageSendSpeed / 10f * 3f);
			replybar.EndTyping();
		}
		MonoBehaviour.print("auto");
		if (waitmode == 2)
		{
			yield return new WaitForSeconds(999999f);
		}
		nextmsg++;
		StartCoroutine(AutoSend());
	}
}
