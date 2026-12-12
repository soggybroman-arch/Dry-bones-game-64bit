using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Snapchat : MonoBehaviour
{
	private bool Canscroll;

	private bool controlsopen;

	public bool canScrollUp;

	public bool canScrollDown;

	private GameObject scrolltop;

	public bool ClipOpen;

	public GameObject scrollend;

	public GameObject scroller;

	public GameObject scrollerBowser;

	public GameObject scrollerPeach;

	public Image scrollersprite;

	public float scrollerpos;

	public float scrollLevel;

	public Animator anim;

	private Animation currentanim;

	public GameObject publicController;

	public List<string> publics;

	public List<string> bpublics;

	public bool TextMessage;

	public string sender;

	public string vidContent;

	public string msgContent;

	public string vidUsed;

	private int pSeen;

	private int pCurrent;

	private int bSeen;

	private int bCurrent;

	public Sprite icon0;

	public Sprite icon1;

	public Text txt;

	public int w;

	public Camera cam;

	private string whoseStory;

	public bool addingtext;

	private Vector2 screenPoint;

	private Vector2 clickPoint;

	private bool clicking;

	private float difference;

	private float clickspot;

	private int currrentMessage;

	private int BcurrrentMessage;

	public int inboxNo;

	public int BinboxNo;

	public ReplyBar replybar;

	public AudioPicker audiopick;

	public List<GameObject> messages;

	public List<GameObject> Bmessages;

	public List<Image> minireacts;

	public List<string> inbox;

	public List<string> Binbox;

	public GameObject notif;

	public int notifcount;

	public int messageCount;

	public int BmessageCount;

	public int currentmessage;

	public int Bcurrentmessage;

	private AudioSource UIAudio;

	public Clock clock;

	public Twitter twitter;

	public AudioSource a1;

	public AudioSource a2;

	public AudioSource a3;

	public bool PreTexted;

	public string[] presets;

	[Header("change start msg")]
	public int nextmsg;

	public float love = 3f;

	public float innocence = 5f;

	public GameObject loveMeter;

	public GameObject innocenceMeter;

	public float messageSendSpeed;

	public float sendSpeedBase;

	private bool thumbup;

	private bool thumbdown;

	private bool sadreact;

	private bool lovereact;

	private bool lastMsgText;

	private bool BlastMsgText;

	public Vector2 lastmsg;

	public Vector2 Blastmsg;

	private string previousText;

	private string BpreviousText;

	private string currentsender;

	private string currentMsg;

	private string Bcurrentmsg;

	private bool donePreLoading;

	public bool replies;

	public string reply1;

	public string reply2;

	public int waitmode;

	private int replyis;

	private Animator effectanim;

	public bool pause;

	public AudioClip takePointSound;

	public AudioClip addPointSound;

	public AudioClip pickSound;

	public AudioClip phoneSound;

	public string inboxName;

	public TextMesh msh;

	public bool LoveandInnocence;

	public bool InEditor;

	public int timer;

	private int timer2;

	private bool distraction;

	public int selected;

	public int NextButton;

	public GraphicRaycaster selectorRay;

	public int Mode;

	public bool breakautosend;

	public TextMeshProUGUI speeddisplay;

	private bool Drank;

	private bool bowser1;

	private void Start()
	{
		Canscroll = true;
		UIAudio = base.gameObject.GetComponent<AudioSource>();
		scrolltop = GameObject.Find("scrollendtop");
		scrollend = GameObject.Find("scrollendbottom");
		effectanim = GameObject.Find("effects").GetComponent<Animator>();
		inboxNo = -1;
		StartCoroutine(AutoSend());
		selectorRay = GameObject.Find("RAY").GetComponent<GraphicRaycaster>();
		QualitySettings.vSyncCount = 0;
		FrameGate.SetRate(30);
		if (!InEditor)
		{
			sendSpeedBase = SceneManage.SendSpeed;
			if (sendSpeedBase == 0f)
			{
				sendSpeedBase = 2.5f;
			}
			nextmsg = SceneManage.currentmsg;
		}
		timer2 = 1;
		Conversation();
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
		if (msgContent == "" && vidUsed == "" && !replies)
		{
			MonoBehaviour.print("NothingFound");
			Conversation();
		}
		else
		{
			MonoBehaviour.print(msgContent + vidContent + vidUsed + replies);
		}
		if (Input.GetKeyDown(KeyCode.Alpha1))
		{
			sendSpeedBase = 2f;
			speeddisplay.text = "1";
		}
		if (Input.GetKeyDown(KeyCode.Alpha2))
		{
			sendSpeedBase = 3f;
			speeddisplay.text = "2";
		}
		if (Input.GetKeyDown(KeyCode.Alpha3))
		{
			sendSpeedBase = 4f;
			speeddisplay.text = "3";
		}
		if (Input.GetKeyDown(KeyCode.Alpha4))
		{
			sendSpeedBase = 5f;
			speeddisplay.text = "4";
		}
		if (Input.GetKeyDown(KeyCode.Alpha5))
		{
			sendSpeedBase = 6f;
			speeddisplay.text = "5";
		}
		if (timer > 0)
		{
			timer--;
		}
		if (timer < 1)
		{
			timer = 60;
		}
		if (love > 5f)
		{
			love = 5f;
		}
		if (love < -5f)
		{
			love = -5f;
		}
		if (innocence > 5f)
		{
			innocence = 5f;
		}
		if (innocence < -5f)
		{
			innocence = -5f;
		}
		if (whoseStory == "")
		{
			publicController.SetActive(value: false);
		}
		difference = screenPoint.y - clickPoint.y;
		screenPoint = Input.mousePosition;
		if (notifcount == 1)
		{
			notif.SetActive(value: true);
		}
		if (notifcount == 0)
		{
			notif.SetActive(value: false);
		}
		loveMeter.transform.localPosition = new Vector2(love, loveMeter.transform.position.y);
		innocenceMeter.transform.localPosition = new Vector2(innocence, innocenceMeter.transform.position.y);
		GameObject.Find("innocence indicator").GetComponent<TextMeshProUGUI>().text = innocence.ToString();
		GameObject.Find("love indicator").GetComponent<TextMeshProUGUI>().text = love.ToString();
		if (clicking)
		{
			scroller.transform.position = new Vector3(scroller.transform.position.x, clickspot + difference / 200f, scroller.transform.position.z);
		}
		if (!clicking)
		{
			clickPoint = screenPoint;
		}
		if (FrameGate.MouseDown(0))
		{
			clickspot = scroller.transform.position.y;
			clicking = true;
		}
		if (FrameGate.MouseUp(0))
		{
			clicking = false;
		}
		if (Input.GetKeyDown(KeyCode.Z) || Input.GetKeyDown(KeyCode.Q))
		{
			if (!ClipOpen && selected > 0)
			{
				NextButton = -1;
			}
			if (ClipOpen)
			{
				ClipOpen = false;
				BacktoMenu();
			}
		}
		if (NextButton < 0)
		{
			if (selected > 0)
			{
				selected--;
				a1.clip = pickSound;
				a1.Play();
				ScrollDownShort();
			}
			if (messages[selected].GetComponent<Image>().enabled)
			{
				messages[selected].GetComponent<Button>().Select();
				NextButton = 0;
			}
		}
		if (Input.GetKeyDown(KeyCode.X) || Input.GetKeyDown(KeyCode.E))
		{
			if (!ClipOpen)
			{
				NextButton = 1;
			}
			if (ClipOpen)
			{
				ClipOpen = false;
				BacktoMenu();
			}
		}
		if (Input.GetKeyDown(KeyCode.Tab))
		{
			if (ClipOpen)
			{
				BacktoMenu();
			}
			if (!ClipOpen)
			{
				ClipOpen = true;
				messages[selected].GetComponent<Button>().onClick.Invoke();
			}
		}
		if (ClipOpen)
		{
			GameObject.Find("playeranim").GetComponent<Animator>().SetTrigger("phone");
		}
		if (!ClipOpen)
		{
			GameObject.Find("playeranim").GetComponent<Animator>().ResetTrigger("phone");
		}
		if (Input.GetKeyDown(KeyCode.R))
		{
			ScrollDown();
		}
		if (Input.GetKeyDown(KeyCode.F))
		{
			ScrollUp();
		}
		if (NextButton > 0)
		{
			if (selected <= inbox.Count)
			{
				selected++;
				ScrollUpShort();
				a1.clip = pickSound;
				a1.Play();
			}
			if (messages[selected].GetComponent<Image>().enabled)
			{
				messages[selected].GetComponent<Button>().Select();
				NextButton = 0;
			}
		}
		w = anim.GetCurrentAnimatorClipInfo(0).Length;
		_ = new string[w];
		for (int i = 0; i < w; i++)
		{
			if (Canscroll)
			{
				if ((double)Input.mouseScrollDelta.y > 0.01 && canScrollDown)
				{
					ScrollDown();
				}
				if (Input.GetKeyDown(KeyCode.UpArrow) && canScrollDown)
				{
					ScrollDown();
				}
				if ((double)Input.mouseScrollDelta.y < -0.01 && canScrollUp)
				{
					ScrollUp();
				}
				if (Input.GetKeyDown(KeyCode.DownArrow) && canScrollUp)
				{
					ScrollUp();
				}
			}
		}
	}

	public void ScrollDown()
	{
		Canscroll = false;
		canScrollDown = false;
		scroller.transform.position = new Vector3(scroller.transform.position.x, scroller.transform.position.y - 0.5f, scroller.transform.position.z);
		scrollerpos++;
		if (scrollerpos < 0f)
		{
			canScrollDown = true;
		}
		Canscroll = true;
	}

	public void ScrollDownShort()
	{
		Canscroll = false;
		canScrollDown = false;
		scroller.transform.position = new Vector3(scroller.transform.position.x, scroller.transform.position.y - 0.1f, scroller.transform.position.z);
		scrollerpos += 0.2f;
		if (scrollerpos < 0f)
		{
			canScrollDown = true;
		}
		Canscroll = true;
	}

	public void ScrollUp()
	{
		Canscroll = false;
		canScrollUp = false;
		scroller.transform.position = new Vector3(scroller.transform.position.x, scroller.transform.position.y + 0.5f, scroller.transform.position.z);
		scrollerpos--;
		canScrollUp = true;
		canScrollDown = true;
		Canscroll = true;
	}

	public void ScrollUpShort()
	{
		Canscroll = false;
		canScrollUp = false;
		scroller.transform.position = new Vector3(scroller.transform.position.x, scroller.transform.position.y + 0.1f, scroller.transform.position.z);
		scrollerpos -= 0.2f;
		canScrollUp = true;
		canScrollDown = true;
		Canscroll = true;
	}

	public void ViewMessage()
	{
	}

	public void SenderEqualsPeach()
	{
		inboxName = "Peach";
		msh.text = inboxName;
		scrollerPeach.transform.localPosition = new Vector2(0f, 0f);
		scrollerBowser.transform.localPosition = new Vector2(900f, 0f);
	}

	public void SenderEqualsBowser()
	{
		inboxName = "Bowser";
		scrollerPeach.transform.localPosition = new Vector2(900f, 0f);
		scrollerBowser.transform.localPosition = new Vector2(0f, 0f);
		msh.text = inboxName;
	}

	public void AddThumbReact()
	{
		messages[currentmessage].GetComponent<PlayAnim>().SetThumbUp();
		thumbup = true;
	}

	public void AddLoveReact()
	{
		messages[currentmessage].GetComponent<PlayAnim>().SetLove();
		lovereact = true;
	}

	public void AddSadReact()
	{
		messages[currentmessage].GetComponent<PlayAnim>().SetSad();
		sadreact = true;
	}

	public void AddThumbDownReact()
	{
		messages[currentmessage].GetComponent<PlayAnim>().SetThumbDown();
		thumbdown = true;
	}

	public void AddVideo()
	{
		MonoBehaviour.print("add Video");
		if (TextMessage)
		{
			return;
		}
		if (inboxNo > -1)
		{
			lastmsg = messages[inboxNo].transform.position;
			MonoBehaviour.print(lastmsg);
			MonoBehaviour.print(nextmsg);
		}
		inboxNo++;
		messages[inboxNo].tag = "Finish";
		messages[inboxNo].GetComponent<Button>().enabled = true;
		messages[inboxNo].GetComponent<Image>().enabled = true;
		messages[inboxNo].GetComponent<PlayAnim>().SetVidTime();
		if (inboxNo > 0)
		{
			if (lastMsgText)
			{
				messages[inboxNo].transform.position = new Vector2(lastmsg.x, lastmsg.y - 0.24f);
			}
			if (!lastMsgText)
			{
				messages[inboxNo].transform.position = new Vector2(lastmsg.x, lastmsg.y - 0.27f);
			}
		}
		notifcount++;
		if (messages.Count == 7)
		{
			scrollersprite.enabled = true;
		}
		lastMsgText = false;
	}

	public void AddText()
	{
		MonoBehaviour.print("add Text");
		inbox.Add("");
		LoveandInnocence = true;
		lastmsg = messages[inboxNo].transform.position;
		MonoBehaviour.print(lastmsg);
		MonoBehaviour.print(nextmsg);
		currentMsg = msgContent;
		inboxNo++;
		addingtext = true;
		scrolltop.transform.position = new Vector3(scrolltop.transform.position.x, scrolltop.transform.position.y + 70f, 0f);
		messages[inboxNo].tag = "Finish";
		messages[inboxNo].GetComponent<Image>().enabled = true;
		messages[inboxNo].GetComponent<PlayAnim>().SetMsgTime();
		TextMessage = false;
		msgContent = "";
		if (messages.Count == 7)
		{
			scrollersprite.enabled = true;
		}
		if (sender != currentsender)
		{
			lastMsgText = false;
		}
		if (sender == currentsender && lastMsgText)
		{
			if (previousText.Length < 50)
			{
				messages[inboxNo].transform.position = new Vector2(lastmsg.x, lastmsg.y - 0.11f);
			}
			if (previousText.Length > 50 && previousText.Length < 100)
			{
				messages[inboxNo].transform.position = new Vector2(lastmsg.x, lastmsg.y - 0.21f);
			}
			if (previousText.Length > 99)
			{
				messages[inboxNo].transform.position = new Vector2(lastmsg.x, lastmsg.y - 0.27f);
			}
			messages[inboxNo].GetComponent<PlayAnim>().MsgDeleteName();
			MonoBehaviour.print("check");
		}
		if (!lastMsgText)
		{
			messages[inboxNo].transform.position = new Vector2(lastmsg.x, lastmsg.y - 0.3f);
		}
		currentsender = sender;
		lastmsg = new Vector2(messages[inboxNo].transform.position.x, messages[inboxNo].transform.position.y - 0.01f);
		previousText = currentMsg;
		lastMsgText = true;
	}

	public void AddReply1()
	{
		MonoBehaviour.print("addreply");
		breakautosend = true;
		msgContent = reply1;
		sender = "You";
		nextmsg++;
		waitmode = 1;
		replyis = 1;
		breakautosend = false;
		StartCoroutine(AutoSend());
		replybar.canreply = false;
		replybar.HideReplies();
	}

	public void AddReply2()
	{
		MonoBehaviour.print("addreply2");
		breakautosend = true;
		msgContent = reply2;
		sender = "You";
		nextmsg++;
		waitmode = 1;
		replyis = 2;
		breakautosend = false;
		StartCoroutine(AutoSend());
		replybar.canreply = false;
		replybar.HideReplies();
	}

	public void BacktoMenu()
	{
		ClipOpen = false;
		anim.Play("snapchat home");
		a1.Stop();
		a2.Stop();
		a3.Stop();
		audiopick.DildoOff();
		publicController.SetActive(value: false);
		whoseStory = "";
	}

	public void BacktoPublics()
	{
		ClipOpen = false;
		anim.Play("snapchat public");
		a1.Stop();
		a2.Stop();
		a3.Stop();
		audiopick.DildoOff();
		publicController.SetActive(value: false);
		whoseStory = "";
	}

	public void HomeScreen()
	{
		anim.Play("HomeScren");
		a1.Stop();
		a2.Stop();
		a3.Stop();
	}

	public void Meters()
	{
		anim.Play("meters");
		a1.Stop();
		a2.Stop();
		a3.Stop();
	}

	public void Controls()
	{
		if (!controlsopen)
		{
			anim.Play("controls");
			a1.Stop();
			a2.Stop();
			a3.Stop();
		}
		if (controlsopen)
		{
			anim.Play("snapchat home");
		}
		controlsopen = !controlsopen;
	}

	public void AddToInbox()
	{
		MonoBehaviour.print("addtoinbox");
		if (msgContent != "")
		{
			MonoBehaviour.print("textFound");
			MonoBehaviour.print(msgContent);
			AddText();
		}
		if (vidContent != "")
		{
			MonoBehaviour.print("VidFound");
			MonoBehaviour.print(vidContent);
			AddVideoToInbox();
		}
	}

	public void AddVideoToInbox()
	{
		MonoBehaviour.print("sendvideo in snapchat");
		AddVideo();
		msgContent = "";
	}

	private void OnMouseDown()
	{
	}

	public void Conversation()
	{
		msgContent = "";
		vidContent = "";
		vidUsed = "";
		if (Mode == 0)
		{
			switch (nextmsg)
			{
			case 0:
				vidUsed = "1 ily";
				inbox.Add("1 ily");
				vidContent = "I had a wonderful valentines day... youre the best";
				if (thumbup || lovereact)
				{
					thumbup = false;
					lovereact = false;
					msgContent = "Mario?? Why did you like that?";
					sender = "Peach";
				}
				break;
			case 1:
				msgContent = "Thanks for walking me home. Safe inside now :)";
				sender = "Peach";
				break;
			case 2:
				msgContent = "you were really sweet today... cant stop thinking about it <3";
				sender = "Peach";
				break;
			case 3:
				vidUsed = "date1";
				inbox.Add("date1");
				vidContent = "Look how cute you looked today :3";
				break;
			case 4:
				vidUsed = "date2";
				inbox.Add("date2");
				vidContent = "don't we look great together? ^^";
				break;
			case 5:
				msgContent = "Sorry I'll stop sending so many photos, haha. you seem busy";
				sender = "Peach";
				break;
			case 6:
				msgContent = "i hope you're ok";
				sender = "Peach";
				break;
			case 7:
				msgContent = "Hey, I know i should've invited you in after the date. I just didn't want us moving too fast...";
				sender = "Peach ";
				break;
			case 9:
				msgContent = "I hope youre not mad... we'll get there eventually. pinky promise";
				sender = "Peach ";
				break;
			case 10:
				vidUsed = "sext1";
				inbox.Add("sext1");
				vidContent = "i guess i can take one special photo just for you...";
				break;
			case 11:
				msgContent = "omg don't judge me for that ok!";
				sender = "Peach";
				break;
			case 12:
				vidUsed = "sext2";
				inbox.Add("sext2");
				vidContent = "one more... don't show anyone!";
				break;
			case 13:
				msgContent = "I can't believe i just did that! omg just don't tell anyone please :P";
				sender = "Peach";
				break;
			case 14:
				msgContent = "umm hey are you there?";
				sender = "Peach";
				break;
			case 15:
				msgContent = "If youre not replying i think im gonna go to bed";
				sender = "Peach";
				break;
			case 16:
				msgContent = "Bye";
				sender = "Peach";
				clock.state = 2;
				break;
			case 17:
				msgContent = "umm heyy";
				sender = "Peach ";
				break;
			case 18:
				msgContent = "I'm hearing noises, are you there?";
				sender = "Peach ";
				break;
			case 19:
				vidUsed = "window";
				inbox.Add("window");
				vidContent = "SOMEONES OUTSIDE";
				replies = true;
				reply1 = "Im so sorry, I fell asleep";
				reply2 = "I'm coming to help you";
				break;
			case 20:
				msgContent = "help I NEED HELP";
				sender = "Peach ";
				waitmode = 2;
				break;
			case 21:
				messageSendSpeed = sendSpeedBase;
				clock.state = 3;
				break;
			case 22:
				if (replyis == 1)
				{
					msgContent = "OMG you're online!";
				}
				if (replyis == 2)
				{
					msgContent = "OMG you're online!!";
				}
				sender = "Peach ";
				messageSendSpeed = sendSpeedBase;
				break;
			case 23:
				nextmsg = 24;
				break;
			case 24:
				if (replyis == 1)
				{
					msgContent = "Bowser kidnapped me! Please get out of bed!";
				}
				if (replyis == 2)
				{
					msgContent = "Bowser kidnapped me! I need you my hero";
				}
				replyis = 0;
				sender = "Peach ";
				break;
			case 25:
				vidUsed = "3 in jail";
				inbox.Add("3 in jail");
				vidContent = "I'm locked here in his castle :(";
				if (thumbup || lovereact)
				{
					thumbup = false;
					lovereact = false;
					thumbdown = false;
					sadreact = false;
					msgContent = "?? Why did you like that";
					sender = "Peach";
				}
				sender = "Peach ";
				break;
			case 26:
				msgContent = "I know you're mad at me but i really need help right now...";
				sender = "Peach ";
				break;
			case 27:
				msgContent = "Please, this is so weird. bowser keeps taking pictures of me";
				sender = "Peach ";
				messageSendSpeed = sendSpeedBase * 4.5f;
				break;
			case 28:
				vidUsed = "sly picture";
				inbox.Add("sly picture");
				vidContent = "Valentines day didn't pan out for you? Don't feel bad! Me and Peach will cheer you up!";
				sender = "Bowser";
				messageSendSpeed = sendSpeedBase * 4f;
				if (thumbdown || sadreact)
				{
					thumbup = false;
					lovereact = false;
					thumbdown = false;
					sadreact = false;
					msgContent = "Don't be sad. It's gonna be fun!";
					sender = "Bowser";
				}
				break;
			case 29:
				msgContent = "this is so creepy! whats he doing with the photos? if you dont get here quick i dont know what might happen";
				sender = "Peach ";
				break;
			case 30:
				msgContent = "omg he just took out handcuffs HURRY";
				sender = "Peach ";
				break;
			case 31:
				vidUsed = "steal phone";
				inbox.Add("steal phone");
				vidContent = "She wouldn't behave, so I had to take her phone";
				if (thumbup || (lovereact && !bowser1))
				{
					thumbup = false;
					lovereact = false;
					thumbdown = false;
					sadreact = false;
					msgContent = "You're glad? So you wanted her to shut up?";
					sender = "Bowser";
				}
				if (thumbdown || (sadreact && !bowser1))
				{
					thumbup = false;
					lovereact = false;
					thumbdown = false;
					sadreact = false;
					msgContent = "Poor baby";
					sender = "Bowser";
				}
				messageSendSpeed = sendSpeedBase * 6f;
				sender = "Bowser";
				break;
			case 32:
				vidUsed = "4 in chains";
				inbox.Add("4 in chains");
				vidContent = "Don't worry though, I'll keep you updated!";
				if (thumbdown || (sadreact && !bowser1))
				{
					bowser1 = true;
					thumbup = false;
					lovereact = false;
					thumbdown = false;
					sadreact = false;
					msgContent = "Don't cry! You'll get over it.";
					sender = "Bowser";
				}
				messageSendSpeed = sendSpeedBase * 5f;
				sender = "Bowser";
				break;
			case 33:
				vidUsed = "in chanins nude";
				inbox.Add("in chanins nude");
				vidContent = "She begged me not to send you this. but I thought you'd like to see her panties! Right bud? ";
				if (thumbdown || (sadreact && !bowser1))
				{
					bowser1 = true;
					thumbup = false;
					lovereact = false;
					msgContent = "Don't cry! You'll get over it.";
					sender = "Bowser";
				}
				sender = "Bowser";
				break;
			case 34:
				vidUsed = "in chanins 3";
				inbox.Add("in chains 3");
				vidContent = "She's so sweet and innocent. It's time someone fixed that!";
				if (thumbdown || (sadreact && !bowser1))
				{
					bowser1 = true;
					thumbup = false;
					lovereact = false;
					thumbdown = false;
					sadreact = false;
					msgContent = "Don't cry! You'll get over it.";
					sender = "Bowser";
				}
				break;
			case 35:
				vidUsed = "first cock";
				inbox.Add("first cock");
				vidContent = "Her first time seeing cock! Soon we'll all cherish this photo...";
				if (thumbdown || (sadreact && !bowser1))
				{
					bowser1 = true;
					thumbup = false;
					lovereact = false;
					thumbdown = false;
					sadreact = false;
					msgContent = "Don't cry! You'll get over it.";
					sender = "Bowser";
				}
				sender = "Bowser";
				break;
			case 36:
				vidUsed = "bj side";
				inbox.Add("bj side");
				vidContent = "Things aren't looking good! But Mario always saves the day, right pal?";
				sender = "Bowser";
				break;
			case 37:
				vidUsed = "bj side 1";
				inbox.Add("bj side 1");
				vidContent = "She's holding on for you. Don't let this sweet girl down...";
				sender = "Bowser";
				break;
			case 38:
				vidUsed = "bj side 3";
				inbox.Add("bj side 3");
				vidContent = "She's tough... no wonder nobody's popped her yet";
				sender = "Bowser";
				break;
			case 39:
				msgContent = "I'm giving her a rest. But I'll be back...";
				sender = "Bowser";
				break;
			case 40:
				msgContent = "HEY are you still there?";
				sender = "Peach";
				break;
			case 41:
				msgContent = "Bowser said I could have my phone back, but only if I wear a collar";
				sender = "Peach";
				break;
			case 42:
				msgContent = "That seems fair to me...";
				sender = "Peach";
				break;
			case 43:
				msgContent = "but please come soon :( he's making me do some WEIRD things.";
				sender = "Peach";
				break;
			case 44:
				msgContent = "he didnt send you any photos did he?";
				sender = "Peach";
				replies = true;
				reply1 = "Yes he did";
				reply2 = "Nope, he didn't";
				ViewReplies();
				waitmode = 2;
				break;
			case 45:
				waitmode = 1;
				messageSendSpeed = sendSpeedBase * 5f;
				break;
			case 46:
				if (replyis == 0)
				{
					msgContent = "why won't you respond to me?";
					replies = false;
					LoveMinus();
					replybar.canreply = false;
				}
				if (replyis == 1)
				{
					msgContent = "omg NOO IM SORRY!! He's making me do this :( pls don't hate me";
					PurityMinus();
				}
				if (replyis == 2)
				{
					msgContent = "oh okie! if he texts you dont open it! just ignore him he's not worth it :)";
				}
				sender = "Peach";
				replies = false;
				break;
			case 47:
				if (replyis == 1)
				{
					msgContent = "im supposed to be your sweet little princess...";
				}
				if (replyis == 2)
				{
					msgContent = "and remember im still your sweet little princess ok? just come quick";
				}
				sender = "Peach";
				break;
			case 48:
				if (innocence == 5f)
				{
					msgContent = "oh bowser's back. he's taking me to his room now";
				}
				if (innocence < 5f)
				{
					msgContent = "sorry bowser's back! i think i have to go to his room now";
				}
				break;
			case 49:
				vidUsed = "nearly titfucking";
				inbox.Add("nearly titfucking");
				vidContent = "She wanted to talk to you, so I gave back her phone. But it won't come cheap";
				sender = "Bowser";
				break;
			case 50:
				if (innocence == 5f)
				{
					vidUsed = "tit fuck on ground";
					inbox.Add("tit fuck on ground");
					vidContent = "She said the dungeon was too cold, so I brought her inside to warm up.";
				}
				if (innocence < 5f)
				{
					vidUsed = "tit fuck on ground toungue";
					inbox.Add("tit fuck on ground tongue");
					vidContent = "She's starting to learn to co-operate!";
				}
				sender = "Bowser";
				break;
			case 51:
				sender = "Peach";
				if (innocence < 5f)
				{
					msgContent = "Is he still spamming you with pictures? we're not even doing anything... maybe block him.";
				}
				if (innocence == 5f)
				{
					msgContent = "he says hes just getting me to help relieve his stress, dont worry too much";
				}
				break;
			case 52:
				if (innocence == 5f)
				{
					vidUsed = "blowjob photo 2";
					inbox.Add("blowjob photo 2");
					vidContent = "She's getting used to it, but a little camera shy.";
				}
				if (innocence < 5f)
				{
					vidUsed = "blowjob photo";
					inbox.Add("blowjob photo");
					vidContent = "I got her kneeling for me";
				}
				sender = "Bowser";
				break;
			case 53:
				if (innocence == 5f)
				{
					vidUsed = "blowjob photo 2";
					inbox.Add("blowjob photo 2");
					vidContent = "She's getting used to it, but a little camera shy.";
				}
				if (innocence < 5f)
				{
					vidUsed = "blowjob photo";
					inbox.Add("blowjob photo");
					vidContent = "I got her kneeling for me";
				}
				sender = "Bowser";
				break;
			case 55:
				vidUsed = "blowjob start";
				inbox.Add("blowjob start");
				vidContent = "You were too slow!";
				sender = "Bowser";
				break;
			case 56:
				if (innocence == 5f)
				{
					vidUsed = "blowjob long pump";
					inbox.Add("blowjob long pump");
					vidContent = "Poor girl still won't suck without me forcing her.";
				}
				if (innocence < 5f)
				{
					vidUsed = "blowjob long quick";
					inbox.Add("blowjob long quick");
					vidContent = "She's a fast learner";
				}
				sender = "Bowser";
				break;
			case 57:
				vidUsed = "blcs1";
				inbox.Add("blcs1");
				vidContent = "Next time you see her face, think of me!";
				sender = "Bowser";
				PurityMinus();
				messageSendSpeed = sendSpeedBase * 4.5f;
				nextmsg++;
				break;
			case 58:
				pause = true;
				break;
			case 59:
				pause = false;
				msgContent = "Thanks for letting me use her, I needed that!";
				sender = "Bowser";
				break;
			case 60:
				msgContent = "I'll let you two chat while I go prepare for round 2. You're welcome!";
				sender = "Bowser";
				break;
			case 61:
				if (innocence >= 4f)
				{
					msgContent = "Hey mario... Bowser just made me do something really gross";
				}
				if (innocence < 4f)
				{
					msgContent = "Hey so... I'm guessing you saw the video bowser made...";
				}
				messageSendSpeed = sendSpeedBase * 4f;
				sender = "Peach";
				break;
			case 62:
				if (innocence >= 4f)
				{
					msgContent = "He kept sticking that big thing in my mouth, and made me suck it and suck it. i feel really dirty :(";
				}
				if (innocence < 4f)
				{
					msgContent = "I know it looked really weird and gross, but he said everybody does it. its called a blowjob.";
				}
				sender = "Peach";
				break;
			case 63:
				vidUsed = "cum photo";
				inbox.Add("cum photo");
				if (innocence >= 4f)
				{
					vidContent = "I'm covered in this weird gunk now... is it dangerous?";
				}
				if (innocence < 4f)
				{
					vidContent = "Look at all the gunk he squirted on me... it smells really strong";
					replyis = 0;
				}
				sender = "Peach";
				break;
			case 64:
				msgContent = "But Bowser said you would probably like seeing that... is that true... do you really like watching me suck that thing?";
				replies = true;
				replybar.canreply = true;
				reply1 = "Yes I do";
				reply2 = "No, I don't";
				ViewReplies();
				waitmode = 2;
				sender = "Peach";
				break;
			case 65:
				waitmode = 1;
				if (replyis == 0)
				{
					replybar.canreply = false;
					if (innocence >= 4f)
					{
						msgContent = "I really hope not... ";
					}
					if (innocence < 4f)
					{
						msgContent = "Wellll, hopefully you're ok with it...";
					}
					sender = "Peach";
					AutoSend();
				}
				if (replyis != 0)
				{
					AutoSend();
				}
				replies = false;
				break;
			case 66:
				replybar.canreply = false;
				if (replyis == 0)
				{
					if (innocence >= 4f)
					{
						msgContent = "the thought of that made me feel kind of weird about you :/";
						LoveMinus();
					}
					if (innocence < 4f)
					{
						msgContent = "I think he's going to make me do a lot more when he gets back.";
					}
				}
				if (replyis == 1)
				{
					if (innocence >= 4f)
					{
						msgContent = "What";
					}
					if (innocence < 4f)
					{
						msgContent = "Oh. So... you actually don't mind it?";
					}
				}
				if (replyis == 2)
				{
					if (innocence >= 4f)
					{
						msgContent = "He tricked me! I feel so stupid. sorry... i only did it cause he said you wouldnt mind :(";
					}
					if (innocence < 4f)
					{
						msgContent = "I'm sorry you have to see this, but I don't think you have much choice... He said it's only going to get worse when he comes back";
					}
				}
				sender = "Peach";
				break;
			case 67:
				if (replyis == 0)
				{
					messageSendSpeed = sendSpeedBase / 3f;
				}
				if (replyis == 1)
				{
					msgContent = "I can't believe you actually enjoy seeing me being degraded like that. I thought you loved me";
					LoveMinus();
					if (innocence < 4f)
					{
						msgContent = "I'm so glad! Bowser wants me to do more stuff to him when he gets back. Maybe I'll do it, just for you!";
					}
				}
				if (replyis == 2)
				{
					msgContent = "Please don't hate me :( I really need you right now";
					if (innocence < 4f)
					{
						msgContent = "I think it might be better to just try enjoy it... that's what I do.";
						PurityMinus();
					}
				}
				sender = "Peach";
				break;
			case 68:
				messageSendSpeed = sendSpeedBase * 6f;
				if (innocence < 4f || replyis == 1 || replyis == 0)
				{
					msgContent = "wait brb";
				}
				else
				{
					msgContent = "omg wait brb";
				}
				sender = "Peach";
				break;
			case 69:
				replyis = 0;
				vidContent = "She might not be able to reply for a while. Sorry!";
				vidUsed = "peach and bowser1";
				inbox.Add("peach and bowser1");
				sender = "Bowser";
				break;
			case 70:
				vidUsed = "Fucking nearly version2";
				inbox.Add("Fucking nearly version2");
				vidContent = "Guess what we're doing next...";
				sender = "Bowser";
				break;
			case 71:
				vidUsed = "fucking 1";
				inbox.Add("fucking 1");
				vidContent = "Man she's tight. That's how you know she's a virgin.";
				sender = "Bowser";
				break;
			case 72:
				vidUsed = "front pop cherry";
				inbox.Add("front pop cherry");
				vidContent = "I win. Thanks for playing!";
				PurityMinus();
				sender = "Bowser";
				break;
			case 73:
				sender = "Peach";
				msgContent = "im so sorry... he put it in. please don't watch his next message";
				break;
			case 74:
				vidUsed = "fuck on bed side";
				sender = "Bowser";
				inbox.Add("fuck on bed side");
				vidContent = "";
				break;
			case 75:
				msgContent = "don't hate me... he's forcing me to do this";
				sender = "Peach";
				break;
			case 76:
				vidUsed = "leaning sex";
				sender = "Bowser";
				inbox.Add("leaning sex");
				break;
			case 77:
				msgContent = "Bowser squirted gunk inside me. am I gonna get pregnant now..?";
				sender = "Peach";
				break;
			case 78:
				vidUsed = "doggy face bowser";
				PurityMinus();
				sender = "Peach";
				vidContent = "Sorryy... thats what happens when you let me get kidnapped";
				inbox.Add("doggy face bowser");
				break;
			case 79:
				msgContent = "Oh, good news. Bowser said I can't get pregnant from koopas :)";
				sender = "Peach";
				break;
			case 80:
				msgContent = "and he's stretched me out so it doesn't hurt as much anymore! yay";
				sender = "Peach";
				break;
			case 81:
				vidUsed = "lariat2";
				inbox.Add("lariat2");
				sender = "Bowser";
				break;
			case 82:
				sender = "Bowser";
				msgContent = "I can and will get her pregnant. But she doesn't need to know that!";
				break;
			case 83:
				vidUsed = "choking bj";
				inbox.Add("choking bj");
				sender = "Bowser";
				break;
			case 84:
				msgContent = "i know that last one looked scary, but don't worry. its kinda fun in an intense way!";
				sender = "Peach";
				break;
			case 85:
				vidUsed = "footjob 1";
				inbox.Add("footjob1");
				sender = "Bowser";
				break;
			case 86:
				if (love == 2f)
				{
					msgContent = "don't feel too bad for me :( im kind of getting used to it";
				}
				if (love < 2f)
				{
					if (innocence == 3f)
					{
						msgContent = "its actually really fun... we should try it once you save me!";
					}
					if (innocence < 3f)
					{
						msgContent = "this is really intense! you should try it with somebody!!";
					}
				}
				sender = "Peach";
				break;
			case 88:
				sender = "Bowser";
				break;
			case 89:
				msgContent = "it's honestly good bowser made me try this haha. i was a bit stuck up before";
				sender = "Peach";
				break;
			case 90:
				msgContent = "but never again! from now on i'll be more open-minded :)";
				sender = "Peach";
				break;
			case 91:
				vidUsed = "reverse cowgirl";
				inbox.Add("reverse cowgirl");
				LoveMinus();
				sender = "Bowser";
				break;
			case 92:
				vidUsed = "peach riding grinding";
				inbox.Add("peach riding grinding");
				LoveMinus();
				sender = "Bowser";
				break;
			case 93:
				if (love == 1f)
				{
					msgContent = "Hey, I've gotten kind of used to it here, so there's no hurry to save me. I'll talk to you another day!";
				}
				if (love < 1f)
				{
					msgContent = "srry i think im gonna turn my phone off. he wants to go again... byee";
				}
				sender = "Peach";
				break;
			case 94:
				pause = false;
				msgContent = "That's it for now. Consider supporting me for more like this.";
				waitmode = 2;
				sender = "DryboneX";
				break;
			}
		}
		if (Mode != 1)
		{
			return;
		}
		switch (nextmsg)
		{
		case 0:
			vidUsed = "1 ily";
			inbox.Add("1 ily");
			vidContent = "HAPPY VALENTINES!!! I can't wait to see you!";
			clock.state = -1;
			clock.textClock = "10:22";
			break;
		case 1:
			msgContent = "I've been looking forward to this for so long. I'll meet you at our picnic spot at 3:00 <3";
			sender = "Peach";
			clock.textClock = "10:55";
			break;
		case 2:
			clock.state = 0;
			vidUsed = "2 maybe";
			inbox.Add("2 maybe");
			vidContent = "wanna know  a secret? you're gonna get a LOT of kisses today";
			sender = "Peach";
			clock.textClock = "10:40";
			break;
		case 3:
			vidUsed = "im here";
			inbox.Add("im here");
			vidContent = "I'm here! Such a beautiful day!";
			sender = "Peach";
			clock.textClock = "02:57";
			break;
		case 4:
			vidUsed = "cake 1";
			inbox.Add("cake1");
			clock.textClock = "02:59";
			vidContent = "And I made a special cake just for you <3";
			sender = "Peach";
			break;
		case 5:
			msgContent = "hurry over here ok? I MISS YOU!";
			sender = "Peach";
			clock.textClock = "03:14";
			break;
		case 6:
			msgContent = "ah i was just going through my photos of you... omg look at these :')";
			sender = "Peach";
			clock.textClock = "03:31";
			break;
		case 7:
			vidUsed = "date 1";
			inbox.Add("date1");
			vidContent = "this was the first time you rescued me, it still makes my heart race";
			sender = "Peach";
			clock.textClock = "03:31";
			break;
		case 8:
			vidUsed = "date2";
			inbox.Add("date2");
			vidContent = "we barely knew each other here... but I think i liked you even then...";
			sender = "Peach";
			clock.textClock = "03:32";
			break;
		case 9:
			msgContent = "aw the rest wont send... it messes up when i try share old photos";
			sender = "Peach ";
			clock.textClock = "03:35";
			break;
		case 10:
			clock.textClock = "03:39";
			msgContent = "those are such perfect memories though... it makes me wanna tear up";
			break;
		case 11:
			msgContent = "hey get here soon ok?? I've got something i wanna say in person =)";
			sender = "Peach";
			clock.textClock = "03:47";
			break;
		case 12:
			vidUsed = "sad in field";
			vidContent = "Hey... i've been waiting over an hour. I hope youre okay";
			sender = "Peach";
			clock.textClock = "04:32";
			inbox.Add("sad in field");
			_ = replies;
			replies = true;
			messages[14].GetComponent<PlayAnim>().canreply = true;
			reply1 = "I'm almost there, my princess!";
			break;
		case 13:
			replies = false;
			messageSendSpeed = sendSpeedBase * 5f;
			waitmode = 1;
			clock.state = 1;
			if (replyis == 0)
			{
				clock.textClock = GameObject.Find("Clock").GetComponent<Text>().text;
				msgContent = "Mario? Why are you leaving me on seen? Is everything ok?";
				sender = "Peach";
				replies = true;
				replybar.canreply = true;
				reply1 = "I'm almost there, my princess!";
				reply2 = "So sorry my princess, I'm running late";
			}
			break;
		case 14:
			replies = false;
			MonoBehaviour.print("FirstMissingText");
			messageSendSpeed = sendSpeedBase * 2.5f;
			clock.state = 1;
			if (replyis == 0)
			{
				replybar.canreply = false;
				msgContent = "I thought you were excited to see me... It feels like you're not even interested.";
			}
			if (replyis == 1)
			{
				msgContent = "omg you're online! yay I cant wait to see you!!";
			}
			if (replyis == 2)
			{
				msgContent = "Yay youre online!! That's ok, I'm not going anywhere <3";
			}
			sender = "Peach";
			break;
		case 15:
			if (replyis == 0)
			{
				msgContent = "nvm its fine. talk when you get here";
				messageSendSpeed = sendSpeedBase * 4f;
				LoveMinus();
			}
			if (replyis == 1)
			{
				msgContent = "happy valentines day my hero";
				messageSendSpeed = sendSpeedBase * 2f;
			}
			if (replyis == 2)
			{
				msgContent = "if you need motivation, just think of my cake waiting here for you... hehe";
				messageSendSpeed = sendSpeedBase * 2f;
			}
			sender = "Peach";
			break;
		case 16:
			if (replyis == 0)
			{
				msgContent = "lol guess what.";
			}
			if (replyis != 0)
			{
				msgContent = "lol guess what. some koopas kept staring at me.   i told them marios coming and they ran off";
			}
			sender = "Peach ";
			messageSendSpeed = sendSpeedBase * 2f;
			break;
		case 17:
			if (replyis == 0)
			{
				msgContent = "these koopas here keep staring at me. idk why";
			}
			if (replyis != 0)
			{
				msgContent = "they must be scared of you :)";
				sender = "Peach ";
				messageSendSpeed = sendSpeedBase * 8f;
			}
			break;
		case 18:
			if (love < 2f)
			{
				msgContent = "actually, koopas always stare at me when youre not around. hmm...";
			}
			if (love >= 2f)
			{
				msgContent = "um, hey mario";
			}
			sender = "Peach";
			clock.state = 2;
			replyis = 0;
			messageSendSpeed = sendSpeedBase * 6f;
			break;
		case 19:
			if (love < 2f)
			{
				sender = "Peach ";
				msgContent = "umm hey mario? Bowser just texted me asking what i'm doing tonight o_o ... what should i say?";
			}
			if (love >= 2f)
			{
				msgContent = "bowser just texted me asking what i'm doing tonight o_o ... what should i say?";
				sender = "Peach";
			}
			replies = true;
			replybar.canreply = true;
			reply1 = "Just dont respond to him";
			reply2 = "Tell him you're spending Valentine's with me";
			messageSendSpeed = sendSpeedBase;
			waitmode = 2;
			break;
		case 20:
			replies = false;
			waitmode = 1;
			if (replyis == 0)
			{
				replybar.canreply = false;
				msgContent = "omg he keeps messaging me. hurry what do i do?";
				sender = "Peach";
				AutoSend();
			}
			messageSendSpeed = sendSpeedBase * 2.4f;
			if (replyis != 0)
			{
				AutoSend();
			}
			break;
		case 21:
			replybar.canreply = false;
			if (replyis == 0)
			{
				msgContent = "the poor guy probably has no one to spend valentines with";
				messageSendSpeed = sendSpeedBase * 4f;
			}
			if (replyis == 2)
			{
				if (love >= 2f)
				{
					msgContent = "ok i will! thanks";
				}
				if (love < 2f)
				{
					msgContent = "Oh hey you're replying now? sure, whatever you want";
				}
				messageSendSpeed = sendSpeedBase * 3f;
			}
			if (replyis == 1)
			{
				if (love >= 2f)
				{
					msgContent = "aww... lol poor guy, he probably has no one to spend valentines with";
				}
				messageSendSpeed = sendSpeedBase * 10f;
				if (love < 2f)
				{
					msgContent = "Oh now you reply. sure, whatever you want";
				}
			}
			sender = "Peach";
			break;
		case 22:
			if (replyis == 0)
			{
				msgContent = "umm heyy... soo he really wanted to meet with me, so i told him he could come join our picnic.";
			}
			if (replyis == 2)
			{
				if (love >= 2f)
				{
					msgContent = "omg that scared mee... i never know what to do in those situations... ";
				}
				if (love < 2f)
				{
					msgContent = "omg isn't that creepy? that bowser wants to see me?";
				}
			}
			if (replyis == 1)
			{
				msgContent = "umm heyy... he really wanted to meet with me, so i kinda told him he could come join our picnic. sorry...";
			}
			sender = "Peach";
			messageSendSpeed = sendSpeedBase * 5f;
			break;
		case 23:
			if (replyis == 0)
			{
				msgContent = "i felt really bad for him and you werent replying so i didnt know what to do";
			}
			if (replyis == 2)
			{
				if (love >= 2f)
				{
					msgContent = "im so glad I've got you to protect me... just get here soon ok";
				}
				if (love < 2f)
				{
					msgContent = "how'd he get my phone number...";
				}
			}
			if (replyis == 1)
			{
				msgContent = "I just felt really bad for him! also he kinda pressured me...";
			}
			sender = "Peach";
			messageSendSpeed = sendSpeedBase * 7f;
			break;
		case 24:
			if (replyis == 0)
			{
				msgContent = "hope thats okay :) i guess our kissing will just have to wait for next time";
				messageSendSpeed = sendSpeedBase * 3f;
			}
			if (replyis == 1)
			{
				messageSendSpeed = sendSpeedBase * 3f;
				if (love >= 2f)
				{
					msgContent = "anyway itll be okay... i guess we'll have to kiss another time :(";
				}
				if (love < 2f)
				{
					msgContent = "well i guess you'll have to kiss me some other time";
				}
			}
			if (replyis == 2)
			{
				messageSendSpeed = sendSpeedBase * 3f;
				if (love >= 2f)
				{
					msgContent = "oops ummm mario it didnt work D:  he just said he wants to come join us";
				}
				if (love < 2f)
				{
					msgContent = "oops marioo it didnt work! he just said he wants to come join our picnic";
				}
			}
			sender = "Peach";
			break;
		case 25:
			if (replyis == 0)
			{
				msgContent = "omg but this is gonna be soo awkward";
			}
			if (replyis == 1)
			{
				if (love >= 2f)
				{
					msgContent = "oh my god im kind of nervous, please hurry";
				}
				if (love < 2f)
				{
					msgContent = "maybe if you really hurry over here you can tell him to go away.";
				}
			}
			if (replyis == 2)
			{
				if (love >= 2f)
				{
					msgContent = "Ahh I'm kind of freaked out, please hurry";
				}
				if (love < 2f)
				{
					msgContent = "maybe if you get here really soon you can tell him to go away";
				}
			}
			sender = "Peach";
			waitmode = 2;
			messageSendSpeed = sendSpeedBase * 5f;
			break;
		case 26:
			replyis = 0;
			if (love >= 2f)
			{
				vidUsed = "bowser arrives unhappy";
				vidContent = "heyy um hes here!! wow that was super fast...";
				inbox.Add("bowser arrives unhappy");
			}
			if (love < 2f)
			{
				vidUsed = "bowser arrives happy";
				vidContent = "hey Mariooo he's here! He got here really quick!";
				inbox.Add("bowser arrives happy");
			}
			sender = "Peach";
			replies = true;
			replybar.canreply = true;
			reply1 = "I think he was stalking you";
			reply2 = "Peach how exactly did he get there so fast?";
			waitmode = 2;
			messageSendSpeed = sendSpeedBase * 2f;
			GameObject.Find("sky").GetComponent<Animator>().SetTrigger("evening");
			break;
		case 27:
			waitmode = 1;
			break;
		case 28:
			replies = false;
			if (replyis == 0 && love >= 2f)
			{
				msgContent = "aww mario this is SO awkward with just me and him";
			}
			if (replyis == 1)
			{
				msgContent = "what do you mean? he just got here fast";
			}
			if (replyis == 2)
			{
				msgContent = "I know right!! he must have been nearby?";
			}
			messageSendSpeed = sendSpeedBase * 5f;
			sender = "Peach";
			break;
		case 29:
			if (love >= 2f)
			{
				msgContent = "we're just sitting in silence... theres nothing to talk about...";
			}
			if (love < 2f)
			{
				msgContent = "Bowser's telling me the funniest stories, you should hear them";
			}
			sender = "Peach";
			break;
		case 30:
			if (love >= 2f)
			{
				vidUsed = "cake3";
				inbox.Add("cake3");
				vidContent = "i think i found something for us to do";
			}
			if (love < 2f)
			{
				vidUsed = "cake4";
				inbox.Add("cake4");
				vidContent = "we found something fun to do";
			}
			sender = "Peach";
			messageSendSpeed = sendSpeedBase * 6f;
			break;
		case 31:
			if (love >= 2f)
			{
				msgContent = "i offered him the cake i made for you :( im so sorry i just needed to do something";
			}
			if (love < 2f)
			{
				msgContent = "We started eating the cake! Get here quick before there's nothing left :)";
			}
			messageSendSpeed = sendSpeedBase * 3f;
			sender = "Peach";
			break;
		case 32:
			if (love >= 2f)
			{
				msgContent = "you would've loved it tho. loads of cream...";
			}
			if (love < 2f)
			{
				msgContent = "so creamy, you would love it. its all over my face hehe";
			}
			sender = "Peach";
			break;
		case 33:
			vidContent = "and dont worry I made him save a piece for you. i want to see you to taste it :)";
			if (love >= 2f)
			{
				vidUsed = "cake2";
				inbox.Add("cake2");
			}
			if (love < 2f)
			{
				vidUsed = "cake barefeet";
				inbox.Add("cake barefeet");
			}
			messageSendSpeed = sendSpeedBase * 4f;
			sender = "Peach";
			sender = "Peach";
			break;
		case 34:
			msgContent = "oh bowser brought champagne. can we start drinking??";
			sender = "Peach";
			replies = true;
			replybar.canreply = true;
			replyis = 0;
			reply1 = "Wait for me first";
			reply2 = "Don't even touch it";
			messageSendSpeed = sendSpeedBase * 2f;
			waitmode = 2;
			break;
		case 35:
			replies = false;
			if (replyis == 0)
			{
				msgContent = "are you there?";
				messageSendSpeed = sendSpeedBase;
				replybar.canreply = false;
			}
			messageSendSpeed = sendSpeedBase;
			waitmode = 1;
			break;
		case 36:
			if (replyis == 0)
			{
				messageSendSpeed = sendSpeedBase;
			}
			if (replyis == 1)
			{
				msgContent = "oh true. we want it to be special after all";
				messageSendSpeed = sendSpeedBase * 3f;
			}
			if (replyis == 2)
			{
				if (love >= 2f)
				{
					msgContent = "aw but i feel so bad for him... he brought it specially for us";
				}
				if (love < 2f)
				{
					msgContent = "Hey! Don't boss me around like that";
				}
				messageSendSpeed = sendSpeedBase * 3f;
			}
			waitmode = 1;
			sender = "Peach";
			break;
		case 37:
			if (replyis == 0)
			{
				msgContent = "ok i let him pour me a glass. it's pretty good!";
			}
			if (replyis == 1)
			{
				msgContent = "umm he poured a glass for me anyway?? but i'll wait for you before i drink it";
			}
			if (replyis == 2)
			{
				if (love >= 2f)
				{
					msgContent = "ok i just let him pour me a glass. but i won't drink it til you're here";
				}
				if (love < 2f)
				{
					msgContent = "anyway i had a little bit. it's pretty good!";
				}
			}
			messageSendSpeed = sendSpeedBase * 4f;
			sender = "Peach";
			break;
		case 38:
			if (love < 2f || replyis == 0)
			{
				vidUsed = "champagne 3";
				inbox.Add("champagne 3");
				vidContent = "bowsers my personal photographer for the day :P";
				Drank = true;
			}
			if (replyis == 1 && love >= 2f)
			{
				vidUsed = "champagne1";
				inbox.Add("champagne1");
				vidContent = "(bowser says we need to take a photo of this? idk why)";
			}
			if (replyis == 2 && love >= 2f)
			{
				Drank = true;
				vidUsed = "champagne2";
				inbox.Add("champagne2");
				vidContent = "(bowser says you need to see this? lol dont know why)";
			}
			messageSendSpeed = sendSpeedBase * 5f;
			sender = "Peach";
			break;
		case 39:
			if (love >= 2f)
			{
				msgContent = "mario please get here quick. its gonna be dark soon...";
			}
			if (love <= 1f)
			{
				msgContent = "Are you gonna make it tonight? It's getting dark Mario";
			}
			sender = "Peach";
			break;
		case 40:
			if (love >= 2f)
			{
				vidUsed = "chocolate bananas";
				vidContent = "hey I packed chocolate bananas like you suggested :P great idea";
				inbox.Add("chocolate bananas");
			}
			if (love < 2f)
			{
				vidUsed = "chocolate bananas";
				vidContent = "at least i've got chocolate bananas to keep him busy :P theyre yummy";
				inbox.Add("chocolate bananas");
			}
			sender = "Peach";
			break;
		case 41:
			if (love >= 2f && !Drank)
			{
				vidContent = "the sunset is so romantic... if you were here i'd be kissing you so hard";
			}
			if (love < 2f || Drank)
			{
				vidContent = "the sunset is really romantic... you picked a great makeout spot hehe";
			}
			if (love >= 2f)
			{
				vidUsed = "sunset";
				inbox.Add("sunset");
			}
			if (love < 2f)
			{
				vidUsed = "sunset2";
				inbox.Add("sunset2");
			}
			sender = "Peach";
			break;
		case 42:
			if (!Drank && love >= 2f)
			{
				msgContent = "hey bowser is saying we should start drinking? are you nearly here?";
			}
			if (Drank || love < 2f)
			{
				if (love < 2f)
				{
					vidUsed = "chocolate bananas 4";
					vidContent = "Mario, Bowser says hes having a great time :) He's not that bad after all!";
					inbox.Add("chocolate bananas 4");
				}
				if (love >= 2f)
				{
					msgContent = "Mario, Bowser says hes having a great time!  seems i can handle him after all :)";
				}
			}
			sender = "Peach";
			break;
		case 43:
			if (!Drank && love >= 2f)
			{
				msgContent = "sorry im not texting much. hes sitting so close to me... i think he's reading my phone";
			}
			if (Drank || love < 2f)
			{
				PurityMinus();
				msgContent = "also sorryyy we had to finish the champagne. bowser wants to show me a game that uses the empty bottle";
			}
			sender = "Peach";
			break;
		case 44:
			if (!Drank && love >= 2f)
			{
				msgContent = "hey get here soon please this is really uncomfortable";
			}
			if (love < 2f)
			{
				msgContent = "hey its getting dark and im feeling kind of woozy? when are you getting here";
			}
			sender = "Peach";
			break;
		case 45:
			if (!Drank)
			{
				msgContent = "he keeps trying to make me drink?? idk why";
			}
			if (Drank)
			{
				msgContent = "i might have to head off soon. its really late";
			}
			sender = "Peach";
			GameObject.Find("sky").GetComponent<Animator>().SetTrigger("night");
			break;
		case 46:
			if (!Drank)
			{
				msgContent = "Why does he keep staring at me??";
				if (love >= 2f)
				{
					vidUsed = "chocolate bananas 3";
					inbox.Add("chocolate bananas 3");
				}
			}
			if (Drank)
			{
				msgContent = "haha bowser said this was a fun night even if you didnt show up :P";
			}
			sender = "Peach";
			break;
		case 47:
			if (love >= 2f && innocence == 5f)
			{
				msgContent = "omg theres a koopa clown car here for him and he's telling me to get in? what's happening?";
			}
			if (love < 2f || innocence < 5f)
			{
				msgContent = "hey its a bit dark to travel by myself, i think bowsers gonna take me home? is that ok?";
			}
			sender = "Peach";
			replies = true;
			replybar.canreply = true;
			replyis = 0;
			reply1 = "He's trying to kidnap you";
			reply2 = "Don't go, I'm almost there";
			messageSendSpeed = sendSpeedBase * 5f;
			waitmode = 2;
			break;
		case 48:
			replies = false;
			if (replyis == 0)
			{
				msgContent = "are you there?";
				messageSendSpeed = sendSpeedBase;
				replybar.canreply = false;
			}
			waitmode = 1;
			messageSendSpeed = sendSpeedBase * 6f;
			break;
		case 49:
			if (replyis == 0)
			{
				if (love >= 2f && innocence == 5f)
				{
					msgContent = "HELP! He's forcing me on!!";
				}
				if (innocence < 5f)
				{
					msgContent = "Hey he's just gonna take me home I think. Too sleepy to stay online. Bye, muffin.";
				}
				if (love < 2f)
				{
					msgContent = "Not replying? I'm just gonna go with him then. Byyee";
				}
			}
			if (replyis == 1)
			{
				if (love >= 2f && innocence == 5f)
				{
					msgContent = "Aw don't be silly Mario. He's been really nice to me today, it'll be fine";
				}
				if (innocence < 5f)
				{
					msgContent = "Haha don't worry its ok :) He's been nice to me today. I think I'll be fine";
				}
				if (love < 2f)
				{
					msgContent = "mario, don't be paranoid. i know how to take care of myself";
				}
				if (love >= 2f && innocence == 5f)
				{
					msgContent = "HELP! He's forcing me on!!";
				}
			}
			if (replyis == 2)
			{
				if (love >= 2f)
				{
					msgContent = "Aw I already got in :( sorryyy i'll see you next time ok?";
				}
				if (love < 2f)
				{
					msgContent = "Aw I already got in :( sorryyy you should've got here quicker";
				}
				if (love >= 2f && innocence == 5f)
				{
					msgContent = "HELP! He's forcing me on!!";
				}
			}
			sender = "Peach";
			break;
		case 50:
			msgContent = "oh my god mario you were right. he kidnapped me Q_Q I'm so sorry";
			sender = "Peach";
			messageSendSpeed = sendSpeedBase * 6f;
			break;
		case 51:
			msgContent = "note: only the kidnapping path has been included in this build.";
			sender = "DryBoneX";
			MonoBehaviour.print("demoWarning");
			messageSendSpeed = sendSpeedBase * 6f;
			break;
		case 52:
			vidUsed = "3 in jail";
			inbox.Add("3 in jail");
			vidContent = "I really need help! this wasnt how our special night was supposed to go... please save me";
			sender = "Peach";
			MonoBehaviour.print("firstCastlePic");
			break;
		case 53:
			msgContent = "at least I've still got my phone, so I can message you. I'll send you lots of updates so you know I'm ok";
			sender = "Peach";
			MonoBehaviour.print("StillPhone");
			break;
		case 54:
			msgContent = "bowser's started acting really weird since the picnic. he keeps taking photos of me and sending them to my inbox";
			sender = "Peach";
			messageSendSpeed = sendSpeedBase * 8f;
			MonoBehaviour.print("actingUp");
			break;
		case 55:
			msgContent = "you dont have him as a contact do you? i'll just forward you them. it might help.";
			sender = "Peach";
			MonoBehaviour.print("Forwarding");
			break;
		case 56:
			vidContent = "got her. valentines is ON";
			vidUsed = "perv1";
			inbox.Add("perv1");
			sender = "Bowser >  Peach";
			MonoBehaviour.print("CreepPic1");
			break;
		case 57:
			vidContent = "prepare to screenshot";
			vidUsed = "perv 2";
			inbox.Add("perv 2");
			sender = "Bowser >  Peach";
			MonoBehaviour.print("CreepPic2");
			break;
		case 58:
			msgContent = "aren't they so weird? why is he sending me these?";
			sender = "Peach";
			MonoBehaviour.print("Weird");
			break;
		case 59:
			msgContent = "oh hes coming BRB";
			sender = "Peach";
			messageSendSpeed = sendSpeedBase * 7f;
			MonoBehaviour.print("He'sBack");
			break;
		case 60:
			msgContent = "ewww mario he keeps trying to kiss me!!";
			sender = "Peach";
			MonoBehaviour.print("KissWarn");
			break;
		case 61:
			vidUsed = "kidnapped 0";
			inbox.Add("kidnapped 0");
			vidContent = "?";
			sender = "Bowser >  Peach";
			MonoBehaviour.print("KissingPic1");
			break;
		case 62:
			msgContent = "please save me quick this is so weird";
			sender = "Peach";
			MonoBehaviour.print("Save Quick");
			break;
		case 63:
			msgContent = "ugh he's licking me everywhere :(";
			sender = "Peach";
			MonoBehaviour.print("Licking");
			break;
		case 64:
			msgContent = "oh my god i think he wants to do more than kiss...";
			sender = "Peach";
			MonoBehaviour.print("MoreThan");
			break;
		case 65:
			vidUsed = "kidnapped 2";
			inbox.Add("kidnapped 2");
			vidContent = "!";
			sender = "Bowser >  Peach";
			MonoBehaviour.print("KissingPic2");
			messageSendSpeed = sendSpeedBase * 2f;
			break;
		case 66:
			msgContent = "hey I need to show you something. please dont be mad";
			sender = "Peach";
			MonoBehaviour.print("FirstMessageJump");
			messageSendSpeed = sendSpeedBase * 2f;
			break;
		case 67:
			vidUsed = "b lick p";
			inbox.Add("b lick p");
			vidContent = "";
			sender = "Bowser >  Peach";
			MonoBehaviour.print("Cunningulus");
			messageSendSpeed = sendSpeedBase * 2f;
			break;
		case 68:
			msgContent = "this is what's happening :( i dont know how to stop him";
			sender = "Peach";
			messageSendSpeed = sendSpeedBase * 2f;
			break;
		case 69:
			msgContent = "oops he saw me texting you :( im so sorry";
			sender = "Peach";
			messageSendSpeed = sendSpeedBase * 2f;
			break;
		case 70:
			msgContent = "now he knows youre coming and hes gonna try to make you pay";
			sender = "Peach";
			break;
		case 71:
			vidUsed = "in chains 3";
			inbox.Add("in chains 3");
			sender = "Bowser";
			vidContent = "Your girl is sweet and innocent. It's time someone fixed that!";
			break;
		case 72:
			msgContent = "sorryy he made me give him your contact. please dont read his messages just ignore him!!";
			sender = "Peach";
			break;
		case 74:
			vidUsed = "first cock";
			sender = "Bowser";
			inbox.Add("first cock");
			vidContent = "Her first time seeing cock! Soon we'll all cherish this photo...";
			break;
		case 75:
			vidUsed = "bj side 1";
			inbox.Add("bj side 1");
			vidContent = "She's holding on for you. Don't let this sweet girl down...";
			sender = "Bowser";
			break;
		case 76:
			vidUsed = "bj side 3";
			inbox.Add("bj side 3");
			vidContent = "She's tough... no wonder nobody's popped her yet";
			sender = "Bowser";
			break;
		case 77:
			msgContent = "I'm giving her a rest. But I'll be back...";
			sender = "Bowser";
			break;
		case 79:
			msgContent = "HEY are you still there? sorry i was a bit busy with bowser ";
			sender = "Peach";
			break;
		case 80:
			msgContent = "but please come soon :( he's making me do some WEIRD things.";
			sender = "Peach";
			break;
		case 81:
			msgContent = "you didnt look at his photos did you?";
			messageSendSpeed = sendSpeedBase * 6f;
			sender = "Peach";
			replies = true;
			replybar.canreply = true;
			reply1 = "Yes I did";
			reply2 = "Nope, I didn't";
			ViewReplies();
			waitmode = 2;
			break;
		case 83:
			replies = false;
			waitmode = 1;
			if (replyis == 0)
			{
				msgContent = "why won't you respond to me?";
				replies = false;
				LoveMinus();
				replybar.canreply = false;
			}
			if (replyis == 1)
			{
				msgContent = "HEY! I trusted you not to look at them :(";
				PurityMinus();
			}
			if (replyis == 2)
			{
				msgContent = "oh okie! if he texts you dont open it! just ignore him he's not worth it :)";
			}
			messageSendSpeed = sendSpeedBase * 6f;
			sender = "Peach";
			break;
		case 84:
			if (replyis == 1)
			{
				msgContent = "i was supposed to be your sweet little princess...";
			}
			if (replyis == 2)
			{
				msgContent = "and remember im still your sweet little princess ok? just come quick";
			}
			sender = "Peach";
			messageSendSpeed = sendSpeedBase * 6f;
			break;
		case 85:
			messageSendSpeed = sendSpeedBase * 6f;
			if (innocence == 5f)
			{
				msgContent = "oh bowser's back. he's taking me to his room now";
			}
			if (innocence < 5f)
			{
				msgContent = "sorry bowser's back! i think i have to go to his room now";
			}
			break;
		case 86:
			messageSendSpeed = sendSpeedBase * 6f;
			break;
		case 87:
			if (innocence == 5f)
			{
				vidUsed = "tit fuck on ground";
				inbox.Add("tit fuck on ground");
				vidContent = "She said the dungeon was too cold, so I brought her inside to warm up.";
			}
			if (innocence < 5f)
			{
				vidUsed = "tit fuck on ground tounge";
				inbox.Add("tit fuck on ground tongue");
				vidContent = "She's starting to learn to co-operate!";
			}
			sender = "Bowser";
			break;
		case 88:
			sender = "Peach";
			if (innocence < 5f)
			{
				msgContent = "Is he still spamming you with pictures? we're not even doing anything... maybe block him.";
			}
			if (innocence == 5f)
			{
				msgContent = "he says hes just getting me to help relieve his stress, dont worry too much";
			}
			break;
		case 89:
			if (innocence == 5f)
			{
				vidUsed = "blowjob photo 2";
				inbox.Add("blowjob photo 2");
				vidContent = "She's getting used to it, but a little camera shy.";
			}
			if (innocence < 5f)
			{
				vidUsed = "blowjob photo";
				inbox.Add("blowjob photo");
				vidContent = "I got her kneeling for me";
			}
			sender = "Bowser";
			break;
		case 90:
			if (innocence == 5f)
			{
				vidUsed = "blowjob photo 2";
				inbox.Add("blowjob photo 2");
				vidContent = "She's getting used to it, but a little camera shy.";
			}
			if (innocence < 5f)
			{
				vidUsed = "blowjob photo";
				inbox.Add("blowjob photo");
				vidContent = "I got her kneeling for me";
			}
			sender = "Bowser";
			break;
		case 91:
			vidUsed = "blowjob start";
			inbox.Add("blowjob start");
			vidContent = "You were too slow!";
			sender = "Bowser";
			break;
		case 92:
			if (innocence == 5f)
			{
				vidUsed = "blowjob long pump";
				inbox.Add("blowjob long pump");
				vidContent = "Poor girl still won't suck without me forcing her.";
			}
			if (innocence < 5f)
			{
				vidUsed = "blowjob long quick";
				inbox.Add("blowjob long quick");
				vidContent = "She's a fast learner";
			}
			sender = "Bowser";
			break;
		case 93:
			vidUsed = "blcs1";
			inbox.Add("blcs1");
			vidContent = "Next time you see her face, think of me!";
			sender = "Bowser";
			PurityMinus();
			messageSendSpeed = sendSpeedBase * 4.5f;
			nextmsg++;
			break;
		case 94:
			pause = true;
			break;
		case 95:
			pause = false;
			msgContent = "Thanks for letting me use her, I needed that!";
			sender = "Bowser";
			break;
		case 96:
			msgContent = "I'll let you two chat while I go prepare for round 2. You're welcome!";
			sender = "Bowser";
			break;
		case 97:
			if (innocence >= 4f)
			{
				msgContent = "Hey mario... Bowser just made me do something really gross";
			}
			if (innocence < 4f)
			{
				msgContent = "Hey so... I'm guessing you saw the video bowser made...";
			}
			messageSendSpeed = sendSpeedBase * 4f;
			sender = "Peach";
			break;
		case 98:
			if (innocence >= 4f)
			{
				msgContent = "He kept sticking that big thing in my mouth, and made me suck it and suck it. i feel really dirty :(";
			}
			if (innocence < 4f)
			{
				msgContent = "I know it looked really weird and gross, but he said everybody does it. its called a blowjob.";
			}
			sender = "Peach";
			break;
		case 99:
			inbox.Add("cum photo");
			if (innocence >= 4f)
			{
				vidContent = "I'm covered in this weird gunk now... is it dangerous?";
			}
			if (innocence < 4f)
			{
				vidContent = "Look at all the gunk he squirted on me... it smells really strong";
				replyis = 0;
			}
			sender = "Peach";
			break;
		case 100:
			msgContent = "But Bowser said you would probably like seeing that... is that true... do you really like watching me suck that thing?";
			replies = true;
			replybar.canreply = true;
			reply1 = "Yes I do";
			reply2 = "No, I don't";
			ViewReplies();
			waitmode = 2;
			sender = "Peach";
			break;
		case 101:
			replies = false;
			waitmode = 1;
			if (replyis == 0)
			{
				replybar.canreply = false;
				if (innocence >= 4f)
				{
					msgContent = "I really hope not... ";
				}
				if (innocence < 4f)
				{
					msgContent = "Wellll, hopefully you're ok with it...";
				}
				sender = "Peach";
				AutoSend();
			}
			if (replyis != 0)
			{
				AutoSend();
			}
			break;
		case 102:
			replybar.canreply = false;
			if (replyis == 0)
			{
				if (innocence >= 4f)
				{
					msgContent = "the thought of that made me feel kind of weird about you :/";
					LoveMinus();
				}
				if (innocence < 4f)
				{
					msgContent = "I think he's going to make me do a lot more when he gets back.";
				}
			}
			if (replyis == 1)
			{
				if (innocence >= 4f)
				{
					msgContent = "What";
				}
				if (innocence < 4f)
				{
					msgContent = "Oh. So... you actually don't mind it?";
				}
			}
			if (replyis == 2)
			{
				if (innocence >= 4f)
				{
					msgContent = "He tricked me! I feel so stupid. sorry... i only did it cause he said you wouldnt mind :(";
				}
				if (innocence < 4f)
				{
					msgContent = "I'm sorry you have to see this, but I don't think you have much choice... He said it's only going to get worse when he comes back";
				}
			}
			sender = "Peach";
			messageSendSpeed = sendSpeedBase * 4f;
			break;
		case 103:
			if (replyis == 0)
			{
				messageSendSpeed = sendSpeedBase / 5f;
			}
			if (replyis == 1)
			{
				msgContent = "I can't believe you actually enjoy seeing me being degraded like that. I thought you loved me";
				LoveMinus();
				if (innocence < 4f)
				{
					msgContent = "I'm so glad! Bowser wants me to do more stuff to him when he gets back. Maybe I'll do it, just for you!";
				}
			}
			if (replyis == 2)
			{
				msgContent = "Please don't hate me :( I really need you right now";
				if (innocence < 4f)
				{
					msgContent = "I think it might be better to just try enjoy it... that's what I do.";
					PurityMinus();
				}
			}
			sender = "Peach";
			break;
		case 104:
			messageSendSpeed = sendSpeedBase * 4f;
			if (innocence < 4f || replyis == 1 || replyis == 0)
			{
				msgContent = "wait brb";
			}
			else
			{
				msgContent = "omg wait brb";
			}
			sender = "Peach";
			break;
		case 105:
			replyis = 0;
			vidContent = "She might not be able to reply for a while. Sorry!";
			vidUsed = "peach and bowser1";
			inbox.Add("peach and bowser1");
			sender = "Bowser";
			break;
		case 106:
			vidUsed = "Fucking nearly version2";
			inbox.Add("Fucking nearly version2");
			vidContent = "Guess what we're doing next...";
			sender = "Bowser";
			break;
		case 107:
			vidUsed = "dick in fg 1";
			inbox.Add("dick in fg 1");
			vidContent = "this is it mario. she's about to be mine";
			sender = "Bowser";
			break;
		case 108:
			sender = "Peach";
			msgContent = "im so sorry... he put it in. please don't watch his next message";
			break;
		case 109:
			vidUsed = "dick in fg2";
			inbox.Add("dick in fg2");
			vidContent = "I win. Thanks for playing!";
			PurityMinus();
			sender = "Bowser";
			break;
		case 111:
			vidUsed = "fuck on bed side";
			sender = "Bowser";
			inbox.Add("fuck on bed side");
			vidContent = "";
			break;
		case 112:
			msgContent = "don't hate me... he's forcing me to do this";
			sender = "Peach";
			messageSendSpeed = sendSpeedBase * 8f;
			break;
		case 113:
			vidUsed = "leaning sex";
			sender = "Bowser";
			inbox.Add("leaning sex");
			break;
		case 114:
			msgContent = "Bowser squirted gunk inside me. am I gonna get pregnant now..?";
			sender = "Peach";
			break;
		case 115:
			vidUsed = "doggy face bowser";
			PurityMinus();
			sender = "Peach";
			vidContent = "Sorryy... thats what happens when you let me get kidnapped";
			inbox.Add("doggy face bowser");
			break;
		case 116:
			msgContent = "Oh, good news. Bowser said I can't get pregnant from koopas :)";
			sender = "Peach";
			break;
		case 117:
			msgContent = "and he's stretched me out so it doesn't hurt as much anymore! yay";
			sender = "Peach";
			break;
		case 118:
			vidUsed = "lariat2";
			inbox.Add("lariat2");
			sender = "Bowser";
			break;
		case 119:
			sender = "Bowser";
			msgContent = "I can and will get her pregnant. But she doesn't need to know that!";
			break;
		case 120:
			vidUsed = "choking bj";
			inbox.Add("choking bj");
			sender = "Bowser";
			break;
		case 121:
			msgContent = "i know that last one looked scary, but don't worry. its kinda fun in an intense way!";
			sender = "Peach";
			break;
		case 122:
			vidUsed = "footjob1";
			inbox.Add("footjob1");
			sender = "Bowser";
			break;
		case 123:
			if (love == 2f)
			{
				msgContent = "don't feel too bad for me :( im kind of getting used to it";
			}
			if (love < 2f)
			{
				if (innocence == 3f)
				{
					msgContent = "its actually really fun... we should try it once you save me!";
				}
				if (innocence < 3f)
				{
					msgContent = "this is really intense! you should try it with somebody!!";
				}
			}
			sender = "Peach";
			break;
		case 124:
			vidUsed = "titfuck service";
			inbox.Add("titfuck service");
			sender = "Bowser";
			break;
		case 125:
			vidUsed = "titfuck service";
			inbox.Add("titfuck service");
			break;
		case 126:
			vidUsed = "peach riding grinding";
			inbox.Add("peach riding grinding");
			sender = "Bowser";
			break;
		case 127:
			msgContent = "it's so lucky bowser made me try this haha";
			sender = "Peach";
			break;
		case 128:
			vidUsed = "reverse cowgirl";
			inbox.Add("reverse cowgirl");
			LoveMinus();
			sender = "Bowser";
			break;
		case 129:
			vidUsed = "peach riding grinding";
			inbox.Add("peach riding grinding");
			LoveMinus();
			sender = "Bowser";
			break;
		case 130:
			vidUsed = "clap ass 1";
			inbox.Add("clap ass 1");
			LoveMinus();
			sender = "Bowser";
			break;
		case 131:
			if (love == 1f)
			{
				msgContent = "Hey, I've gotten kind of used to it here, so there's no hurry to save me. I'll talk to you another day!";
			}
			if (love < 1f)
			{
				msgContent = "srry i think im gonna turn my phone off. he wants to go again... byee";
			}
			sender = "Peach";
			break;
		case 132:
			pause = false;
			msgContent = "That's it for now. Consider supporting me for more like this.";
			waitmode = 2;
			sender = "DryboneX";
			break;
		case 73:
		case 78:
		case 82:
		case 110:
			break;
		}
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
		GetComponent<Animator>().Play("cum photo");
	}

	public IEnumerator AutoSend()
	{
		AddToInbox();
		if (!breakautosend)
		{
			MonoBehaviour.print("not breakauto");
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
			if (waitmode == 2)
			{
				yield return new WaitForSeconds(messageSendSpeed + 25f);
				replybar.canreply = false;
				replybar.HideReplies();
			}
			if (waitmode == 3)
			{
				yield return new WaitForSeconds(999999f);
			}
			nextmsg++;
			if (!distraction)
			{
				StartCoroutine(AutoSend());
			}
			if (distraction)
			{
				StartCoroutine(SendDistraction());
			}
		}
		if (breakautosend)
		{
			MonoBehaviour.print("BREAK AUTo");
		}
		else
		{
			Conversation();
		}
	}

	public void ViewReplies()
	{
		MonoBehaviour.print("cstep 2");
		replybar.ShowReplies();
	}

	private void PurityMinus()
	{
		if (LoveandInnocence)
		{
			if (innocence > -5f && !a1.isPlaying)
			{
				innocence--;
				a1.clip = takePointSound;
				a1.Play();
			}
			effectanim.Play("Purity -");
			LoveandInnocence = false;
		}
	}

	private void LoveMinus()
	{
		if (LoveandInnocence)
		{
			if (love > -5f && !a1.isPlaying)
			{
				love--;
				a1.clip = takePointSound;
				a1.Play();
			}
			effectanim.Play("love -");
			LoveandInnocence = false;
		}
	}

	private void LovePlus()
	{
		if (LoveandInnocence)
		{
			if (love < 5f && !a1.isPlaying)
			{
				love++;
				a1.clip = addPointSound;
				a1.Play();
			}
			effectanim.Play("love +");
			LoveandInnocence = false;
		}
	}

	[ContextMenu("Distraction")]
	public void Distract()
	{
		distraction = true;
	}

	public IEnumerator SendDistraction()
	{
		yield return new WaitForSeconds(10f);
		msgContent = "I just heard a loud noise!! Bowser went to check it out.";
		sender = "Peach";
		int reserv = waitmode;
		waitmode = 2;
		waitmode = 3;
		yield return new WaitForSeconds(20f);
		waitmode = reserv;
		msgContent = "He's coming back!";
		sender = "Peach";
		nextmsg++;
		distraction = false;
		yield return new WaitForSeconds(20f);
		StartCoroutine(AutoSend());
	}

	public IEnumerator SendGift()
	{
		yield return new WaitForSeconds(10f);
		msgContent = "I just got your present... you really care Q_Q";
		sender = "Peach";
		LovePlus();
		int reserv = waitmode;
		waitmode = 2;
		waitmode = 3;
		yield return new WaitForSeconds(4f);
		waitmode = reserv;
		nextmsg++;
		distraction = false;
		yield return new WaitForSeconds(1f);
		StartCoroutine(AutoSend());
	}

	public void PeachPublics()
	{
		a1.clip = phoneSound;
		a1.Play();
		whoseStory = "Peach";
		anim.Play(publics[pSeen]);
		pCurrent = pSeen;
		publicController.SetActive(value: true);
		GameObject.Find("peachPublicIcon").GetComponent<Image>().sprite = icon0;
	}

	public void BowserPublics()
	{
		a1.clip = phoneSound;
		a1.Play();
		whoseStory = "Bowser";
		anim.Play(publics[pSeen]);
		pCurrent = pSeen;
		publicController.SetActive(value: true);
		GameObject.Find("peachPublicIcon").GetComponent<Image>().sprite = icon0;
	}

	public void PublicBack()
	{
		a1.clip = pickSound;
		a1.Play();
		MonoBehaviour.print("back");
		if (whoseStory == "Peach")
		{
			pCurrent--;
			anim.Play(publics[pCurrent]);
		}
		if (whoseStory == "Bowser")
		{
			bCurrent--;
			anim.Play(publics[bCurrent]);
		}
	}

	public void PublicForward()
	{
		a1.clip = pickSound;
		a1.Play();
		if (whoseStory == "Peach")
		{
			pCurrent++;
			anim.Play(publics[pCurrent]);
		}
		if (whoseStory == "Bowser")
		{
			bCurrent++;
			anim.Play(publics[bCurrent]);
		}
	}
}
