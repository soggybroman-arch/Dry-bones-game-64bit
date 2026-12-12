using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using UnityEngine.UI;

public class SnapchatAlternate : MonoBehaviour
{
	public enum senderInboxOptions
	{
		Peach = 0,
		Bowser = 1,
		Lakitu = 2
	}

	public bool Canscroll = true;

	private bool controlsopen;

	public bool canScrollUp;

	public bool canScrollDown;

	public GameObject scrolltop;

	public bool ClipOpen;

	public GameObject scrollend;

	public GameObject scroller;

	public Image mutesymbol;

	public GameObject CensorBar;

	public Image scrollersprite;

	public float scrollerpos;

	public float scrollLevel;

	public bool IgnoreScroll;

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

	public int pSeen;

	public int pCurrent;

	public int bSeen;

	public int bCurrent;

	private bool modifier;

	public Sprite icon0;

	public Sprite icon1;

	public Text txt;

	public int w;

	public Camera cam;

	private string whoseStory;

	public string whoseInbox;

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

	public AudioSource a0;

	public AudioSource a1;

	public AudioSource a2;

	public AudioSource a3;

	public AudioSource a4;

	public AudioSource a5;

	public AudioSource a6;

	public AudioSource a7;

	public bool PreTexted;

	public string[] presets;

	public Text VideoTextHolder;

	public SpriteRenderer VideoTextObject;

	public TextMeshProUGUI VideosenderHolder;

	public TextMeshProUGUI VideoTimeHolder;

	[Header("change start msg")]
	public int StoryPath;

	public int nextmsg;

	public string nextMsgName;

	public float love = 3f;

	public float innocence = 5f;

	public GameObject loveMeter;

	public GameObject innocenceMeter;

	public float messageSendSpeed;

	public float sendSpeedBase;

	public TextMeshProUGUI inboxname;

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

	public Animator effectanim;

	public bool pause;

	public AudioClip takePointSound;

	public AudioClip addPointSound;

	public AudioClip pickSound;

	public AudioClip phoneSound;

	public AudioClip phoneBuzz;

	public AudioClip askPhoneBuzz;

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

	public GameObject scrollerBowser;

	public GameObject scrollerPeach;

	public GameObject scrollerLakitu;

	public GameObject inboxSelector;

	public List<GameObject> MessageButtonsPeach;

	public List<GameObject> MessageButtonsBowser;

	public List<GameObject> MessageButtonsLakitu;

	public List<GameObject> DefaultButtonPeach;

	public List<GameObject> DefaultButtonBowser;

	public List<GameObject> DefaultButtonLakitu;

	public List<string> Peachstories;

	public List<string> Peachstorycontent;

	public List<string> PeachstoryTime;

	public List<string> Bowserstories;

	public List<string> Bowserstorycontent;

	public List<string> BowserstoryTime;

	public GameObject ButtonPrefab;

	public GameObject LatestButton;

	public PlayAnimAlternate LatestButtonScript;

	private bool MessageSendsNext = true;

	public bool replyReady = true;

	public bool ForceSendName;

	public string setMessageTime;

	public int setElapsed;

	public bool ShowNameAndTime;

	public GameObject ScrollHighlight;

	public bool FailSafeTriggered;

	public TwitterDatabase dtbs;

	public bool menuOpen;

	public GameObject menuPosition;

	public senderInboxOptions senderInbox;

	public Image Peachnotif;

	public Image Bowsernotif;

	public Image Lakitunotif;

	public GameObject BackButton;

	public string pname;

	public string mname;

	public string bname;

	public string spyname;

	public string mobname;

	public string mnamelastletter;

	private OverallManager mngr;

	public GameObject BowserContact;

	public GameObject BowserContactpublic;

	public GameObject LakituContact;

	public GameObject homePreview;

	public TextMeshProUGUI previewtext;

	public TextMeshProUGUI previewname;

	public Animator previewwindow;

	public TextMeshProUGUI previewtext2;

	public TextMeshProUGUI previewname2;

	public TextMeshProUGUI previewtext3;

	public TextMeshProUGUI previewname3;

	public TextMeshProUGUI publicSender;

	public bool SendPreview;

	public GameObject twitterHolder;

	public GameObject ShopApp;

	public TextMeshProUGUI summary;

	private string summ;

	public bool viewingSnapchatmenu;

	public float PeachScrollValue;

	public float BowserScrollValue;

	public float LakituScrollValue;

	public GameObject StartValuesCommunicator;

	public GameObject GiftCommunicator;

	public GameObject StatCommunicator;

	public GameObject BreakSendCommunicator;

	public GameObject SkyHolder;

	public List<TimelineAsset> PlayableAssetList;

	public bool isTimeLineAnim;

	public TimelineAsset PlayableAsset;

	public TimelineAsset DefaultPlayableAsset;

	public PlayableDirector playableDirector;

	public bool VibratorPathUnlocked;

	public bool VibratorPathStarted;

	public bool VibratorPathComplete;

	public GameObject VibratorGift;

	public List<SpriteRenderer> EarringSwitch;

	public bool EarringUnlocked;

	public Sprite NewEarring;

	public GameObject EarringGift;

	public bool LipstickUnlocked;

	public List<SpriteRenderer> LipstickObjects;

	public GameObject LipstickGift;

	public bool EyeLinerUnlocked;

	public List<SpriteRenderer> EyeLidObjects;

	public Color EyeLinerColour;

	public GameObject EyeLinerGift;

	public bool MushroomUnlocked;

	public GameObject MushroomGift;

	public List<GameObject> MushroomObjects;

	public List<GameObject> AntiMushroomObjects;

	public bool CherryPathUnlocked;

	public bool CherryPathStarted;

	public bool CherryPathComplete;

	public GameObject CherryGift;

	public GameObject SquirtParticleSystem;

	public GameObject SquirtGift;

	public GameObject Dialogue;

	public GalleryScript Gallery;

	private bool Bowser1;

	public GameObject FakeLatestButton;

	public PlayAnimAlternate FakeLatestButtonScript;

	public bool DontChangeLatest;

	public TextMeshProUGUI PublicTimeHolder;

	public GameObject PeachPublic;

	public GameObject PeachPublicIcon;

	public GameObject BowserPublic;

	public GameObject BowserPublicIcon;

	private void Start()
	{
		ResetValues();
	}

	[ContextMenu("ResetValues")]
	public void ResetValues()
	{
		StopAllCoroutines();
		StartValuesCommunicator = GameObject.FindWithTag("StartingValues");
		GiftCommunicator = GameObject.FindWithTag("Gift Communicator");
		StatCommunicator = GameObject.FindWithTag("Stat Communicator");
		BreakSendCommunicator = GameObject.FindWithTag("Break Communicator");
		SkyHolder = GameObject.Find("SkyHolder");
		MonoBehaviour.print("reset");
		GiftCommunicator.name = "sent";
		mngr = GameObject.Find("SceneManager").GetComponent<OverallManager>();
		if (mngr != null)
		{
			pname = mngr.girlname;
			mname = mngr.heroname;
			bname = mngr.bullyname;
			mobname = mngr.mobname;
		}
		if (mname != "")
		{
			mnamelastletter = mname[mname.Length - 1].ToString();
		}
		replybar.HideReplies();
		if ((bool)StartValuesCommunicator)
		{
			StoryPath = int.Parse(StartValuesCommunicator.name.Split(char.Parse(","))[1]);
			StoryPath = Mathf.Clamp(StoryPath, 0, 3);
			nextmsg = int.Parse(StartValuesCommunicator.name.Split(char.Parse(","))[2]);
			nextMsgName = "";
			love = int.Parse(StartValuesCommunicator.name.Split(char.Parse(","))[3]);
			love = Mathf.Clamp(love, -5f, 5f);
			innocence = int.Parse(StartValuesCommunicator.name.Split(char.Parse(","))[4]);
			innocence = Mathf.Clamp(innocence, -5f, 5f);
		}
		_ = mngr.Mode;
		_ = 4;
		if (mngr.Mode != 4)
		{
			if ((StoryPath == 2 || StoryPath == 4) && nextmsg >= 21)
			{
				BowserContact.SetActive(value: true);
				BowserContactpublic.SetActive(value: true);
			}
			if (StoryPath == 1 || StoryPath == 3)
			{
				BowserContactpublic.SetActive(value: true);
				BowserContact.SetActive(value: true);
			}
		}
		if (StoryPath == 0 && nextmsg >= 28)
		{
			SkyHolder.name = "Evening";
		}
		if (StoryPath != 0 || (StoryPath == 0 && nextmsg >= 47))
		{
			SkyHolder.name = "Night";
		}
		foreach (GameObject item in MessageButtonsBowser)
		{
			if (item != DefaultButtonBowser[0])
			{
				MonoBehaviour.print(item);
				Object.Destroy(item);
			}
		}
		foreach (GameObject item2 in MessageButtonsPeach)
		{
			if (item2 != DefaultButtonPeach[0])
			{
				MonoBehaviour.print(item2);
				Object.Destroy(item2);
			}
		}
		foreach (GameObject item3 in MessageButtonsLakitu)
		{
			if (item3 != DefaultButtonLakitu[0])
			{
				MonoBehaviour.print(item3);
				Object.Destroy(item3);
			}
		}
		if (MessageButtonsBowser.Count > 1)
		{
			MessageButtonsBowser.RemoveRange(1, MessageButtonsBowser.Count - 1);
		}
		if (MessageButtonsPeach.Count > 1)
		{
			MessageButtonsPeach.RemoveRange(1, MessageButtonsPeach.Count - 1);
		}
		if (MessageButtonsLakitu.Count > 1)
		{
			MessageButtonsLakitu.RemoveRange(1, MessageButtonsLakitu.Count - 1);
		}
		Drank = false;
		currentmessage = 0;
		LatestButton = DefaultButtonPeach[0];
		LatestButtonScript = LatestButton.GetComponent<PlayAnimAlternate>();
		messageSendSpeed = sendSpeedBase;
		vidContent = "";
		msgContent = "";
		vidUsed = "";
		DefaultButtonBowser[0].GetComponent<PlayAnimAlternate>().ResetValues();
		DefaultButtonPeach[0].GetComponent<PlayAnimAlternate>().ResetValues();
		DefaultButtonLakitu[0].GetComponent<PlayAnimAlternate>().ResetValues();
		anim.SetBool("peach", value: false);
		anim.SetBool("bowser", value: false);
		anim.SetBool("lakitu", value: false);
		previewname.text = sender;
		anim.Rebind();
		Canscroll = true;
		UIAudio = base.gameObject.GetComponent<AudioSource>();
		inboxNo = -1;
		selectorRay = GameObject.Find("RAY").GetComponent<GraphicRaycaster>();
		QualitySettings.vSyncCount = 0;
		FrameGate.SetRate(30);
		if ((bool)GameObject.Find("TwitterFeed") && !InEditor)
		{
			sendSpeedBase = SceneManage.SendSpeed;
			if (sendSpeedBase == 0f)
			{
				sendSpeedBase = 2f;
			}
			nextmsg = SceneManage.currentmsg;
		}
		timer2 = 1;
		cam.rect = new Rect(-0.04f, 0f, 1f, 1f);
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
		StatCommunicator.name = love + "," + innocence;
		if (BreakSendCommunicator.name == "FightingBoss" || BreakSendCommunicator.name == "Distraction")
		{
			breakautosend = true;
		}
		else if (breakautosend)
		{
			breakautosend = false;
			LatestButtonScript.ResetValues();
		}
		if (((VibratorPathUnlocked && !VibratorPathStarted && (!CherryPathStarted || CherryPathComplete)) || (CherryPathUnlocked && !CherryPathStarted && (!VibratorPathStarted || VibratorPathComplete))) && timer == 3 && timer2 % 4 == 0 && !MessageSendsNext)
		{
			DefaultButtonLakitu[0].GetComponent<PlayAnimAlternate>().ResetValues();
			MonoBehaviour.print("StartingSidePath");
		}
		CensorBar.SetActive(!ClipOpen);
		BackButton.SetActive(ClipOpen && !publicController.activeInHierarchy);
		twitterHolder.SetActive(!publicController.activeSelf && !ClipOpen);
		if (previewname.text == "name" || previewname.text == "")
		{
			previewname.text = sender;
		}
		if ((anim.GetCurrentAnimatorStateInfo(0).IsName("snapchat Private Peach") && sender == pname) || (anim.GetCurrentAnimatorStateInfo(0).IsName("snapchat Private Bowser") && sender == bname) || (anim.GetCurrentAnimatorStateInfo(0).IsName("snapchat Private lakitu") && sender == spyname))
		{
			viewingSnapchatmenu = false;
		}
		else
		{
			viewingSnapchatmenu = true;
		}
		homePreview.SetActive(viewingSnapchatmenu);
		mutesymbol.enabled = !SendPreview;
		inboxname.text = whoseInbox;
		if (pSeen == Peachstories.Count - 1)
		{
			PeachPublicIcon.GetComponent<Image>().sprite = icon0;
		}
		if (pSeen < Peachstories.Count - 1)
		{
			PeachPublicIcon.GetComponent<Image>().sprite = icon1;
		}
		if (!IgnoreScroll)
		{
			if (whoseInbox == pname || whoseInbox == "Peach")
			{
				PeachScrollValue = scroller.transform.localPosition.y;
				if (MessageButtonsPeach[0].transform.position.y - menuPosition.transform.position.y < 0f)
				{
					ScrollUp();
				}
				if (MessageButtonsPeach[MessageButtonsPeach.Count - 1].transform.position.y - menuPosition.transform.position.y > 1.2f)
				{
					ScrollDown();
				}
			}
			if (whoseInbox == bname || whoseInbox == "Bowser")
			{
				BowserScrollValue = scroller.transform.localPosition.y;
				if (MessageButtonsBowser[0].transform.position.y - menuPosition.transform.position.y < 0f)
				{
					ScrollUp();
				}
				if (MessageButtonsBowser[MessageButtonsBowser.Count - 1].transform.position.y - menuPosition.transform.position.y > 1.2f)
				{
					ScrollDown();
				}
			}
			if (whoseInbox == "Lakitu" || whoseInbox == spyname)
			{
				LakituScrollValue = scroller.transform.localPosition.y;
				if (MessageButtonsLakitu[0].transform.position.y - menuPosition.transform.position.y < 0f)
				{
					ScrollUp();
				}
				if (MessageButtonsLakitu[MessageButtonsLakitu.Count - 1].transform.position.y - menuPosition.transform.position.y > 1.2f)
				{
					ScrollDown();
				}
			}
		}
		if (msgContent == "" && vidUsed == "" && !replies && !isTimeLineAnim)
		{
			FailSafeTriggered = true;
			Conversation();
		}
		else
		{
			if (FailSafeTriggered)
			{
				AddMessage();
				nextmsg++;
			}
			FailSafeTriggered = false;
		}
		if (Input.GetKeyDown(KeyCode.Alpha0))
		{
			sendSpeedBase = 0.4f;
			speeddisplay.text = "0";
		}
		if (Input.GetKeyDown(KeyCode.Alpha1))
		{
			sendSpeedBase = 1f;
			speeddisplay.text = "1";
		}
		if (Input.GetKeyDown(KeyCode.Alpha2))
		{
			sendSpeedBase = 1.5f;
			speeddisplay.text = "2";
		}
		if (Input.GetKeyDown(KeyCode.Alpha3))
		{
			sendSpeedBase = 2f;
			speeddisplay.text = "3";
		}
		if (Input.GetKeyDown(KeyCode.Alpha4))
		{
			sendSpeedBase = 2.5f;
			speeddisplay.text = "4";
		}
		if (Input.GetKeyDown(KeyCode.Alpha5))
		{
			sendSpeedBase = 3f;
			speeddisplay.text = "5";
		}
		if (Input.GetKeyDown(KeyCode.Alpha6))
		{
			sendSpeedBase = 4f;
			speeddisplay.text = "6";
		}
		if (timer > 0)
		{
			timer--;
		}
		if (timer < 1)
		{
			timer = 60;
			timer2++;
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
		_ = whoseStory == "";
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
		if (!IgnoreScroll)
		{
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
				a7.clip = pickSound;
				a7.Play();
				ScrollDownShort();
			}
			MessageButtonsPeach[selected].GetComponent<Button>().Select();
			if (MessageButtonsPeach[selected].GetComponent<PlayAnimAlternate>().MessageText.Length < 50 && MessageButtonsPeach[selected].GetComponent<PlayAnimAlternate>().AnimationName == "")
			{
				ScrollHighlight.transform.position = MessageButtonsPeach[selected].transform.position + new Vector3(0f, -0.1f, 0f);
			}
			else
			{
				ScrollHighlight.transform.position = MessageButtonsPeach[selected].transform.position;
			}
			NextButton = 0;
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
				MessageButtonsPeach[selected].GetComponent<Button>().onClick.Invoke();
			}
		}
		if (Input.GetKeyDown(KeyCode.Space))
		{
			anim.SetTrigger("1");
		}
		if (PlayerPrefs.GetInt("mode") == 2)
		{
			if (ClipOpen)
			{
				GameObject.Find("playeranim").GetComponent<Animator>().SetTrigger("phone");
			}
			if (!ClipOpen)
			{
				GameObject.Find("playeranim").GetComponent<Animator>().ResetTrigger("phone");
			}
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
			if (selected <= MessageButtonsPeach.Count)
			{
				selected++;
				ScrollUpShort();
				a7.clip = pickSound;
				a7.Play();
			}
			MessageButtonsPeach[selected].GetComponent<Button>().Select();
			ScrollHighlight.transform.position = MessageButtonsPeach[selected].transform.position;
			NextButton = 0;
		}
		w = anim.GetCurrentAnimatorClipInfo(0).Length;
		_ = new string[w];
		if (Canscroll && !IgnoreScroll)
		{
			if ((double)Input.mouseScrollDelta.y > 0.01)
			{
				MonoBehaviour.print("mouseScroll");
				ScrollDown();
			}
			if (Input.GetKeyDown(KeyCode.UpArrow))
			{
				ScrollDown();
			}
			if ((double)Input.mouseScrollDelta.y < -0.01)
			{
				MonoBehaviour.print("mouseScrollUp");
				ScrollUp();
			}
			if (Input.GetKeyDown(KeyCode.DownArrow))
			{
				ScrollUp();
			}
		}
		VideoTextObject.enabled = VideoTextHolder.text != "";
		if (GiftCommunicator.name == "shop")
		{
			GiftCommunicator.name = "sent";
			ShopApp.SetActive(value: true);
		}
		if (GiftCommunicator.name == "Distraction")
		{
			GiftCommunicator.name = "sent";
			StartCoroutine(SendDistraction());
		}
		if (GiftCommunicator.name == "Vibrator")
		{
			GiftCommunicator.name = "sent";
			StartCoroutine(SendGift());
			VibratorPathUnlocked = true;
			VibratorGift.SetActive(value: true);
			if (!MessageSendsNext)
			{
				MessageSendsNext = true;
				DefaultButtonLakitu[0].GetComponent<PlayAnimAlternate>().SendNextMessage = true;
				DefaultButtonLakitu[0].GetComponent<PlayAnimAlternate>().ResetValues();
				Conversation();
			}
		}
		if (GiftCommunicator.name == "Earring")
		{
			MonoBehaviour.print("Earring");
			GiftCommunicator.name = "sent";
			EarringUnlocked = true;
			StartCoroutine(SendGift());
			EarringGift.SetActive(value: true);
			foreach (SpriteRenderer item in EarringSwitch)
			{
				item.sprite = NewEarring;
			}
		}
		if (GiftCommunicator.name == "Lipstick")
		{
			MonoBehaviour.print("Lipstick");
			GiftCommunicator.name = "sent";
			LipstickUnlocked = true;
			StartCoroutine(SendGift());
			LipstickGift.SetActive(value: true);
			foreach (SpriteRenderer lipstickObject in LipstickObjects)
			{
				lipstickObject.enabled = true;
			}
		}
		if (GiftCommunicator.name == "Mushroom")
		{
			MonoBehaviour.print("Mushroom");
			GiftCommunicator.name = "sent";
			MushroomUnlocked = true;
			StartCoroutine(SendGift());
			MushroomGift.SetActive(value: true);
			foreach (GameObject mushroomObject in MushroomObjects)
			{
				mushroomObject.SetActive(value: true);
			}
			foreach (GameObject antiMushroomObject in AntiMushroomObjects)
			{
				antiMushroomObject.SetActive(value: false);
			}
		}
		_ = GiftCommunicator.name == "Cherri";
		if (GiftCommunicator.name == "EyeLiner")
		{
			GiftCommunicator.name = "sent";
			StartCoroutine(SendGift());
			foreach (SpriteRenderer eyeLidObject in EyeLidObjects)
			{
				eyeLidObject.color = EyeLinerColour;
			}
		}
		if (GiftCommunicator.name == "Cherry")
		{
			GiftCommunicator.name = "sent";
			StartCoroutine(SendGift());
			CherryPathUnlocked = true;
			CherryGift.SetActive(value: true);
			if (!MessageSendsNext)
			{
				MessageSendsNext = true;
				DefaultButtonLakitu[0].GetComponent<PlayAnimAlternate>().SendNextMessage = true;
				DefaultButtonLakitu[0].GetComponent<PlayAnimAlternate>().ResetValues();
				Conversation();
			}
		}
		if (GiftCommunicator.name == "Squirt")
		{
			GiftCommunicator.name = "sent";
			StartCoroutine(SendGift());
			SquirtGift.SetActive(value: true);
			SquirtParticleSystem.GetComponent<ParticleSystem>().GetComponent<Renderer>().enabled = true;
		}
		if (GiftCommunicator.name == "TimeSkip")
		{
			GiftCommunicator.name = "sent";
			if (StoryPath == 0 && nextMsgName != "45" && nextMsgName != "46" && nextMsgName != "47" && nextMsgName != "48" && nextMsgName != "49" && nextMsgName != "50" && nextMsgName != "51")
			{
				nextmsg = 45;
			}
		}
		if (Dialogue.name == "GiveBowserSnap")
		{
			BowserContactpublic.SetActive(value: true);
			BowserContact.SetActive(value: true);
		}
	}

	public void ScrollDown()
	{
		Canscroll = false;
		canScrollDown = false;
		scroller.transform.position = new Vector3(scroller.transform.position.x, scroller.transform.position.y - 0.5f, scroller.transform.position.z);
		scrollerpos++;
		canScrollDown = true;
		Canscroll = true;
	}

	public void ScrollDownShort()
	{
		Canscroll = false;
		canScrollDown = false;
		scroller.transform.position = new Vector3(scroller.transform.position.x, scroller.transform.position.y - 0.1f, scroller.transform.position.z);
		scrollerpos += 0.2f;
		canScrollDown = true;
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

	public void Setsender(string senda)
	{
		whoseInbox = senda;
		if (senda == pname)
		{
			Peachnotif.sprite = icon0;
		}
		if (senda == bname)
		{
			Bowsernotif.sprite = icon0;
		}
		if (senda == "Lakitu")
		{
			Lakitunotif.sprite = icon0;
		}
	}

	public void SetsenderPrincess()
	{
		whoseInbox = pname;
		Peachnotif.sprite = icon0;
	}

	public void SetsenderBully()
	{
		whoseInbox = bname;
		Bowsernotif.sprite = icon0;
	}

	public void SetsenderSpy()
	{
		whoseInbox = spyname;
		Lakitunotif.sprite = icon0;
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

	public void AddReply1()
	{
		breakautosend = true;
		msgContent = reply1;
		vidContent = "";
		vidUsed = "";
		sender = "You";
		MonoBehaviour.print("AddReply1");
		waitmode = 1;
		replyis = 1;
		breakautosend = false;
		ShowNameAndTime = true;
		MessageSendsNext = false;
		AddFakeMessage();
		replybar.canreply = false;
		replybar.HideReplies();
		MessageSendsNext = true;
		replies = false;
	}

	public void AddReply2()
	{
		breakautosend = true;
		msgContent = reply2;
		vidContent = "";
		vidUsed = "";
		sender = "You";
		MonoBehaviour.print("AddReply2");
		waitmode = 1;
		replyis = 2;
		breakautosend = false;
		ShowNameAndTime = true;
		MessageSendsNext = false;
		AddFakeMessage();
		replybar.canreply = false;
		replybar.HideReplies();
		MessageSendsNext = true;
		replies = false;
	}

	public void BacktoMenu()
	{
		playableDirector.playableAsset = DefaultPlayableAsset;
		playableDirector.time = 0.0;
		playableDirector.extrapolationMode = DirectorWrapMode.None;
		playableDirector.Play();
		if (whoseInbox == "Peach" || whoseInbox == pname)
		{
			MonoBehaviour.print("BackToPeach");
			anim.Play("snapchat Private Peach");
			ClipOpen = false;
		}
		else if (whoseInbox == "Bowser" || whoseInbox == bname)
		{
			MonoBehaviour.print("BackToBowser");
			anim.Play("snapchat Private Bowser");
			ClipOpen = false;
		}
		else if (whoseInbox == "Lakitu" || whoseInbox == spyname)
		{
			MonoBehaviour.print("BackToLakitu");
			anim.Play("snapchat Private Lakitu");
			ClipOpen = false;
		}
		else
		{
			MonoBehaviour.print("FailSafe: BackToHome");
			anim.Play("snapchat home");
			ClipOpen = false;
		}
		a1.Stop();
		a2.Stop();
		a3.Stop();
		a4.Stop();
		a5.Stop();
		a6.Stop();
		audiopick.DildoOff();
		whoseStory = "";
	}

	public void BacktoPublics()
	{
		playableDirector.playableAsset = DefaultPlayableAsset;
		playableDirector.time = 0.0;
		playableDirector.extrapolationMode = DirectorWrapMode.None;
		playableDirector.Play();
		ClipOpen = false;
		anim.Play("snapchat public");
		a1.Stop();
		a2.Stop();
		a3.Stop();
		a4.Stop();
		a5.Stop();
		a6.Stop();
		audiopick.DildoOff();
		whoseStory = "";
	}

	public void HomeScreen()
	{
		playableDirector.playableAsset = DefaultPlayableAsset;
		playableDirector.time = 0.0;
		playableDirector.extrapolationMode = DirectorWrapMode.None;
		playableDirector.Play();
		anim.Play("HomeScren");
		a1.Stop();
		a2.Stop();
		a3.Stop();
		a4.Stop();
		a5.Stop();
		a6.Stop();
	}

	public void Meters()
	{
		playableDirector.playableAsset = DefaultPlayableAsset;
		playableDirector.time = 0.0;
		playableDirector.extrapolationMode = DirectorWrapMode.None;
		playableDirector.Play();
		anim.Play("meters");
		a1.Stop();
		a2.Stop();
		a3.Stop();
		a4.Stop();
		a5.Stop();
		a6.Stop();
	}

	public void Controls()
	{
		playableDirector.playableAsset = DefaultPlayableAsset;
		playableDirector.time = 0.0;
		playableDirector.extrapolationMode = DirectorWrapMode.None;
		playableDirector.Play();
		controlsopen = !controlsopen;
		if (!controlsopen)
		{
			anim.Play("controls");
			a1.Stop();
			a2.Stop();
			a3.Stop();
			a4.Stop();
			a5.Stop();
			a6.Stop();
		}
		if (controlsopen)
		{
			BacktoMenu();
		}
	}

	public void MessagePreview()
	{
		previewname.text = sender;
		previewname2.text = sender;
		previewname3.text = sender;
		if (vidContent == "")
		{
			previewtext.text = msgContent;
			previewtext2.text = msgContent;
			previewtext3.text = msgContent;
		}
		if (msgContent == "")
		{
			previewtext.text = vidContent;
			previewtext2.text = vidContent;
			previewtext3.text = vidContent;
		}
		previewwindow.Play("view");
		if (viewingSnapchatmenu && !ClipOpen)
		{
			previewwindow.Play("preview off");
		}
	}

	public void ClickPreview()
	{
		if (anim.GetCurrentAnimatorClipInfo(0)[0].clip.name != "lockscreen")
		{
			previewwindow.Play("preview off");
			publicController.SetActive(value: false);
			playableDirector.playableAsset = DefaultPlayableAsset;
			playableDirector.time = 0.0;
			playableDirector.extrapolationMode = DirectorWrapMode.None;
			playableDirector.Play();
			Gallery.ClipOpen = false;
			if (previewname.text == "Bowser" || previewname.text == bname)
			{
				anim.Play("snapchat Private Bowser");
				PrivateBowser();
				SetsenderBully();
				ClipOpen = false;
			}
			else if (previewname.text == "Lakitu" || previewname.text == spyname)
			{
				anim.Play("snapchat Private Lakitu");
				PrivateLakitu();
				SetsenderSpy();
				ClipOpen = false;
			}
			else
			{
				anim.Play("snapchat Private Peach");
				PrivatePeach();
				SetsenderPrincess();
				ClipOpen = false;
			}
		}
	}

	private void OnMouseDown()
	{
	}

	public void Conversation()
	{
		msgContent = "";
		vidContent = "";
		vidUsed = "";
		setMessageTime = "";
		waitmode = 1;
		ShowNameAndTime = false;
		isTimeLineAnim = false;
		nextMsgName = nextmsg.ToString();
		if (StoryPath == 0)
		{
			PicnicConversation();
		}
		if (StoryPath == 1)
		{
			PathA();
		}
		if (StoryPath == 2)
		{
			PathB();
		}
		if (StoryPath == 3)
		{
			PathC();
		}
		if (StoryPath == 4)
		{
			PathD();
		}
		if (StoryPath == 5)
		{
			if (VibratorPathUnlocked && !VibratorPathComplete && (!CherryPathStarted || CherryPathComplete))
			{
				MessageSendsNext = true;
				MonoBehaviour.print("StartingSidePathVib");
				VibratorSidePath();
			}
			else if (CherryPathUnlocked && !CherryPathComplete && (!VibratorPathStarted || VibratorPathComplete))
			{
				MessageSendsNext = true;
				MonoBehaviour.print("StartingSidePathDuo");
				CherrySidePath();
			}
			else
			{
				MonoBehaviour.print("StartingSidePathFail");
				MessageSendsNext = false;
				msgContent = " ";
			}
		}
	}

	public void PicnicConversation()
	{
		string text = nextMsgName;
		if (text == null)
		{
			return;
		}
		switch (text)
		{
		case "0":
			senderInbox = senderInboxOptions.Peach;
			vidUsed = "1 ily";
			sender = pname;
			vidContent = "HAPPY VALENTINES!!! I can't wait to see you!";
			clock.state = -1;
			messageSendSpeed = 0.1f;
			setMessageTime = "10:22";
			setElapsed = 25200;
			break;
		case "1":
			msgContent = "I've been looking forward to this for so long. I'll meet you at our picnic spot at 3:00 <3";
			sender = pname;
			setMessageTime = "10:41";
			setElapsed = 23600;
			break;
		case "2":
			clock.state = 0;
			vidUsed = "2 maybe";
			vidContent = "wanna know  a secret? you're gonna get a LOT of kisses today";
			sender = pname;
			messageSendSpeed = 0.1f;
			setMessageTime = "10:52";
			setElapsed = 23400;
			break;
		case "3":
			vidUsed = "im here";
			vidContent = "I'm here! Such a beautiful day!";
			sender = pname;
			setMessageTime = "03:57";
			setElapsed = 7200;
			break;
		case "4":
			vidUsed = "cake1";
			setMessageTime = "03:59";
			vidContent = "And I made a special cake just for you <3";
			messageSendSpeed = 0.1f;
			sender = pname;
			Peachstories.Add("im here public");
			Peachstorycontent.Add("Picnic day!! <3");
			PeachstoryTime.Add("03:59");
			PeachPublic.SetActive(value: true);
			setElapsed = 6300;
			break;
		case "5":
			msgContent = "hurry over here ok? I MISS YOU!";
			sender = pname;
			messageSendSpeed = 0.1f;
			setMessageTime = "03:14";
			setElapsed = 5400;
			break;
		case "6":
			msgContent = "ah i was just going through my photos of you... omg look at these :')";
			sender = pname;
			messageSendSpeed = 0.1f;
			setMessageTime = "03:31";
			setElapsed = 5400;
			break;
		case "7":
			vidUsed = "date1";
			vidContent = "this was the first time you rescued me, it still makes my heart race";
			sender = pname;
			messageSendSpeed = 0.1f;
			setMessageTime = "03:31";
			setElapsed = 5400;
			break;
		case "8":
			vidUsed = "date2";
			vidContent = "we barely knew each other here... but I think i liked you even then...";
			sender = pname;
			messageSendSpeed = 0.1f;
			setMessageTime = "03:32";
			setElapsed = 5400;
			break;
		case "9":
			msgContent = "aw the rest wont send... it messes up when i try share old photos";
			sender = pname + " ";
			messageSendSpeed = 0.1f;
			setMessageTime = "03:35";
			setElapsed = 5400;
			break;
		case "10":
			setMessageTime = "03:39";
			messageSendSpeed = 0.1f;
			msgContent = "those are such perfect memories though... my whole heart feels electric :')";
			break;
		case "11":
			ShowNameAndTime = true;
			msgContent = "Hey, remember you said had something you wanted to tell me today person? :) Please get here quick, I cant wait to hear it!!";
			sender = pname;
			setMessageTime = "4:52";
			messageSendSpeed = sendSpeedBase * 1f;
			ShowNameAndTime = true;
			setElapsed = 3600;
			break;
		case "12":
			GiftCommunicator.name = "Held";
			senderInbox = senderInboxOptions.Peach;
			waitmode = 1;
			vidUsed = "sad in field";
			vidContent = "Hey... i've been waiting over an hour. I hope youre okay";
			sender = pname;
			messageSendSpeed = sendSpeedBase * 6f;
			waitmode = 2;
			replies = true;
			replybar.canreply = true;
			replyReady = true;
			reply1 = "I'm almost there, my princess!";
			reply2 = "So sorry my princess, I'm running late";
			setMessageTime = "";
			setElapsed = 0;
			break;
		case "13":
			ShowNameAndTime = true;
			replies = false;
			replybar.canreply = false;
			replyReady = false;
			messageSendSpeed = sendSpeedBase * 6f;
			waitmode = 1;
			clock.state = 1;
			if (replyis == 0)
			{
				waitmode = 2;
				msgContent = mname + "? Why are you leaving me on seen? Is everything ok?";
				sender = pname;
				replies = true;
				replyReady = true;
				replybar.canreply = true;
				reply1 = "I'm almost there, my princess!";
				reply2 = "So sorry my princess, I'm running late";
			}
			break;
		case "14":
			clock.state = 1;
			if (replyis == 0)
			{
				replybar.canreply = false;
				msgContent = "I thought you were excited to see me... is something wrong??";
				messageSendSpeed = sendSpeedBase * 3f;
				replies = true;
				replyReady = true;
				replybar.canreply = true;
				reply1 = "I'm almost there, my princess!";
				reply2 = "So sorry my princess, I'm running late";
			}
			if (replyis == 1)
			{
				ShowNameAndTime = true;
				msgContent = "omg you're online! yay I cant wait to see you!!";
				LovePlus();
				messageSendSpeed = sendSpeedBase * 2f;
			}
			if (replyis == 2)
			{
				ShowNameAndTime = true;
				msgContent = "Yay youre online!! That's ok, I'm not going anywhere <3";
				LovePlus();
				messageSendSpeed = sendSpeedBase * 2f;
			}
			sender = pname;
			break;
		case "15":
			ShowNameAndTime = true;
			replies = false;
			replybar.canreply = false;
			replyReady = false;
			if (replyis == 0)
			{
				msgContent = "ok... :( i guess I'll just wait til you get here";
				messageSendSpeed = sendSpeedBase * 4f;
				LoveMinus();
			}
			if (messageSendSpeed == sendSpeedBase * 2f)
			{
				if (replyis == 1)
				{
					msgContent = "happy valentines day my hero";
					messageSendSpeed = sendSpeedBase * 2f;
				}
				if (replyis == 2)
				{
					vidContent = "if you need motivation, just think of my cake waiting here for you... hehe";
					vidUsed = "think of cake";
					messageSendSpeed = sendSpeedBase * 2f;
				}
				PlayerPrefs.SetString("Unlock", PlayerPrefs.GetString("Unlock")[0] + "1" + PlayerPrefs.GetString("Unlock").Substring(2));
			}
			if (messageSendSpeed == sendSpeedBase * 3f)
			{
				if (replyis == 1)
				{
					ShowNameAndTime = true;
					msgContent = "omg you're online! yay I cant wait to see you!!";
					messageSendSpeed = sendSpeedBase * 2f;
				}
				if (replyis == 2)
				{
					ShowNameAndTime = true;
					msgContent = "Yay youre online!! That's ok, I'm not going anywhere <3";
					messageSendSpeed = sendSpeedBase * 2f;
				}
				messageSendSpeed = sendSpeedBase * 4f;
			}
			Peachstories.Add("cake1");
			PeachstoryTime.Add(clock.bgclock);
			Peachstorycontent.Add("Valentines cake for my hero");
			GiftCommunicator.name = "sent";
			sender = pname;
			break;
		case "16":
			ShowNameAndTime = true;
			waitmode = 1;
			if (replyis == 0)
			{
				msgContent = "tbh i don't know if I should be waiting here for you by myself. something kinda scary happened";
			}
			if (replyis != 0)
			{
				msgContent = "btw, there were these " + mobname + "s here that kept staring at me. i told them " + mname + "'s coming and they ran off";
			}
			sender = pname + " ";
			messageSendSpeed = sendSpeedBase * 2f;
			break;
		case "17":
			waitmode = 1;
			messageSendSpeed = sendSpeedBase * 4f;
			if (replyis == 0)
			{
				msgContent = "there was a bunch " + mobname + "s here that kept staring at me. idk why";
			}
			if (replyis != 0)
			{
				msgContent = "they must be scared of you :)";
				sender = pname + " ";
			}
			break;
		case "18":
			if (love < 2f)
			{
				msgContent = "actually, koopas always kinda stare at me when youre not around.";
			}
			if (love >= 2f)
			{
				msgContent = "um, hey " + mname + "?";
			}
			sender = pname;
			clock.state = 2;
			messageSendSpeed = sendSpeedBase * 4f;
			twitter.who = 2;
			twitter.who2 = 12;
			dtbs.scenario = "recon";
			break;
		case "19":
			GiftCommunicator.name = "Held";
			senderInbox = senderInboxOptions.Peach;
			replyis = 0;
			if (love < 2f)
			{
				sender = pname + " ";
				msgContent = "ohh my god " + mname + " help!!" + bname + " just texted me asking what i'm doing tonight o_o ... what should i say?";
			}
			if (love >= 2f)
			{
				msgContent = bname + " just texted me asking what i'm doing tonight o_o ... what should i say?";
				sender = pname;
			}
			replies = true;
			replyReady = true;
			replybar.canreply = true;
			reply1 = "Just dont respond to him";
			reply2 = "Tell him you're spending Valentine's with me";
			messageSendSpeed = sendSpeedBase * 6f;
			waitmode = 2;
			break;
		case "20":
			if (replyis == 0)
			{
				replies = true;
				replyReady = true;
				replybar.canreply = true;
				reply1 = "Just dont respond to him";
				reply2 = "Tell him you're spending Valentine's with me";
				messageSendSpeed = sendSpeedBase * 6f;
				waitmode = 1;
				MonoBehaviour.print("NoReply A");
				msgContent = "omg he keeps messaging me. hurry what do i do?";
				sender = pname;
			}
			messageSendSpeed = sendSpeedBase * 2f;
			if (replyis == 1)
			{
				replybar.canreply = false;
				replies = false;
				replyReady = false;
				waitmode = 1;
				MonoBehaviour.print("Reply1 A");
				ShowNameAndTime = true;
				if (love < 2f)
				{
					if (replyis == 1)
					{
						msgContent = "Oh...";
					}
					if (replyis == 2)
					{
						msgContent = "Oh hey you're replying now?";
					}
					sender = pname;
				}
			}
			if (replyis == 2)
			{
				replybar.canreply = false;
				replies = false;
				replyReady = false;
				waitmode = 1;
				MonoBehaviour.print("Reply1 A");
				ShowNameAndTime = true;
				if (love < 2f)
				{
					msgContent = "Omg you're replying finally";
				}
				sender = pname;
			}
			break;
		case "21":
			replybar.canreply = false;
			replies = false;
			replyReady = false;
			if (replyis == 0)
			{
				MonoBehaviour.print("NoReply B");
				if (love >= 2f)
				{
					msgContent = "he's being really creepy " + mname + ". help me!";
				}
				if (love < 2f)
				{
					msgContent = "tbh... i can't help feeling bad for him. he's probably all alone on valentines day.";
				}
				LoveMinus();
				messageSendSpeed = sendSpeedBase * 4f;
			}
			if (replyis == 1)
			{
				MonoBehaviour.print("Reply1 B");
				if (love >= 2f)
				{
					ShowNameAndTime = true;
					msgContent = "good idea <3 okay";
					messageSendSpeed = sendSpeedBase * 4f;
				}
				if (love < 2f)
				{
					msgContent = "I guess I can try that...";
					messageSendSpeed = sendSpeedBase * 6f;
				}
			}
			if (replyis == 2)
			{
				MonoBehaviour.print("Reply2 B");
				if (love >= 2f)
				{
					ShowNameAndTime = true;
					msgContent = "ok i will! thanks";
				}
				if (love < 2f)
				{
					msgContent = "Ok you're still coming right?? I'll tell him you're almost here.";
				}
				messageSendSpeed = sendSpeedBase * 4f;
			}
			GiftCommunicator.name = "sent";
			sender = pname;
			break;
		case "22":
			if (replyis == 0)
			{
				if (love >= 2f)
				{
					msgContent = "Omg HELP he wouldn't stop asking, so I told him i'm having a picnic with you, and he says he's COMING TO JOIN US";
				}
				if (love < 2f)
				{
					msgContent = "umm heyy... soo he really wanted to meet with me, so i told him he could come join our picnic. sorryy...";
				}
				messageSendSpeed = sendSpeedBase * 4f;
			}
			if (replyis == 1)
			{
				if (love >= 2f)
				{
					msgContent = "he's still messaging me... he probably sees that i'm online";
					messageSendSpeed = sendSpeedBase * 4f;
				}
				if (love == 1f)
				{
					msgContent = "ahh " + mname + " he kept asking, and he could see i'm online. so i kinda told him he could come join our picnic. sorry...";
				}
				if (love < 1f)
				{
					msgContent = "I don't like people ignoring me. :( I think if theres a problem it should be talked about";
					messageSendSpeed = sendSpeedBase * 8f;
				}
			}
			if (replyis == 2)
			{
				if (love >= 2f)
				{
					msgContent = "omg that scared mee... i never know what to say when guys do that... ";
				}
				if (love < 2f)
				{
					msgContent = "omg isn't that kinda weird? that " + bname + " wants to see me?";
				}
				messageSendSpeed = sendSpeedBase * 4f;
			}
			sender = pname;
			break;
		case "23":
			if (replyis == 0)
			{
				if (love >= 2f)
				{
					msgContent = "im so sorry i was freaking out and you werent replying and i didnt know what to do";
				}
				if (love < 2f)
				{
					msgContent = "i just felt really bad for him and he was so sweet, and you werent replying so i didnt know what to do.";
				}
			}
			if (replyis == 1)
			{
				if (love >= 2f)
				{
					msgContent = "i don't think this is working :( he's asking if he can join me tonight";
				}
				if (love == 1f)
				{
					msgContent = "I just felt really bad for him! also he kinda pressured me...";
				}
				if (love < 1f)
				{
					msgContent = "I'm sorry that our relationship hasn't advanced very much, I know you're still waiting to try a lot of things with me, but I just can't rush, I have my image to look after";
				}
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
			sender = pname;
			messageSendSpeed = sendSpeedBase * 4f;
			break;
		case "24":
			if (replyis == 0)
			{
				if (love >= 2f)
				{
					msgContent = "sorry... it's ok youll get here soon right? and you can tell him to go away. :)";
				}
				if (love < 2f)
				{
					msgContent = "hope thats okay :) i guess you'll have to wait a little before getting your kisses";
				}
				sender = pname;
			}
			if (replyis == 1)
			{
				if (love >= 2f)
				{
					msgContent = "ok just told I told him I'm here having a picnic with you. Sorryy I had to respond, he was blowing up my phone";
				}
				if (love == 1f)
				{
					msgContent = "anyway itll be okay... i guess i can just kiss you another time";
				}
				if (love < 1f)
				{
					msgContent = "This is why I never date. Cause I was always afraid of this happening eventually. But you were different, " + mname + ". You understood what dating a princess would be like, that's why I could trust you";
					sender = "";
					ShowNameAndTime = true;
				}
			}
			if (replyis == 2)
			{
				if (love >= 2f)
				{
					msgContent = "oops ummm " + mname + mnamelastletter + " it didnt work D:  he just said he wants to come join us";
				}
				if (love < 2f)
				{
					msgContent = "oops, " + mname + " it didnt work D:  he just said he wants to come join us";
				}
				sender = pname;
			}
			messageSendSpeed = sendSpeedBase * 6f;
			break;
		case "26":
			if (replyis == 0)
			{
				if (love >= 2f)
				{
					msgContent = "oh god i hope this isnt awkward";
				}
				if (love < 2f)
				{
					msgContent = "omg but this is gonna be soo awkward";
				}
				sender = pname;
			}
			if (replyis == 1)
			{
				if (love >= 2f)
				{
					msgContent = "OMG NO... he says hes gonna to stop by!! i'm SO SORRY i didn't think he'd say that!";
				}
				if (love == 1f)
				{
					msgContent = "and you're nearly here right? maybe if you get here in time you can tell him to go away";
				}
				if (love < 1f)
				{
					msgContent = "OK I can't do this anymore :( I'm gonna try to get my mind off it until you get here.";
					sender = "";
					ShowNameAndTime = true;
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
					msgContent = "its ok you're nearly here right? maybe if you get here in time you can tell him to go away";
				}
				sender = pname;
			}
			messageSendSpeed = sendSpeedBase * 7f;
			break;
		case "27":
			GiftCommunicator.name = "Held";
			senderInbox = senderInboxOptions.Peach;
			replyis = 0;
			if (love >= 2f)
			{
				vidUsed = "bowser arrives unhappy";
				vidContent = "heyy um hes here!! wow that was super fast...";
			}
			if (love < 2f)
			{
				vidUsed = "bowser arrives happy";
				vidContent = "hey " + mname + mnamelastletter + mnamelastletter + " he's here! He got here really quick!";
			}
			sender = pname;
			replies = true;
			replyReady = true;
			replybar.canreply = true;
			reply1 = "I think he was stalking you";
			reply2 = pname + " how exactly did he get there so fast?";
			waitmode = 2;
			messageSendSpeed = sendSpeedBase * 6f;
			if (GameObject.Find("sky") != null)
			{
				GameObject.Find("sky").GetComponent<Animator>().SetTrigger("evening");
			}
			SkyHolder.name = "Evening";
			break;
		case "28":
			GiftCommunicator.name = "sent";
			ShowNameAndTime = true;
			waitmode = 1;
			replybar.canreply = false;
			replies = false;
			replyReady = false;
			if (replyis == 0)
			{
				if (love >= 2f)
				{
					msgContent = "aww " + mname + " this is SO awkward with just me and him";
				}
				if (love < 2f)
				{
					msgContent = "wonder how far he had to travel?";
				}
			}
			if (replyis == 1)
			{
				if (love < 2f)
				{
					msgContent = "what do you mean? he just got here fast";
				}
				if (love >= 2f)
				{
					msgContent = "Really?? Omg PLEASE get here soon this is so weird!!!";
				}
			}
			if (replyis == 2)
			{
				if (love >= 2f)
				{
					msgContent = "He asked where we were having our picnic and I told him... im so dumb :(";
				}
				if (love < 2f)
				{
					msgContent = "I know right!! he must have been nearby?";
				}
			}
			messageSendSpeed = sendSpeedBase * 4f;
			sender = pname;
			break;
		case "29":
			if (love >= 2f)
			{
				msgContent = "omggg ;_; now we're just sitting in silence... theres nothing to talk about...";
			}
			if (love < 2f)
			{
				msgContent = bname + "'s telling me the funniest stories, you should hear them";
			}
			messageSendSpeed = sendSpeedBase * 6f;
			sender = pname;
			break;
		case "30":
			if (love >= 2f)
			{
				vidUsed = "cake3";
				vidContent = "i think i found something for us to do";
			}
			if (love < 2f)
			{
				vidUsed = "cake4";
				vidContent = "we found something fun to do";
			}
			sender = pname;
			messageSendSpeed = sendSpeedBase * 4f;
			break;
		case "31":
			ShowNameAndTime = true;
			if (love >= 2f)
			{
				msgContent = "i offered him the cake i made for you :( im so sorry i just needed to do something";
			}
			if (love < 2f)
			{
				msgContent = "We started eating the cake! Get here quick before there's nothing left :)";
			}
			messageSendSpeed = sendSpeedBase * 3f;
			sender = pname;
			break;
		case "32":
			if (love >= 2f)
			{
				msgContent = "you would've loved it tho. loads of cream...";
			}
			if (love < 2f)
			{
				msgContent = "so creamy, you would love it. its all over my face hehe";
			}
			sender = pname;
			break;
		case "33":
			dtbs.scenario = "b&p";
			vidContent = "and dont worry I made him save a piece for you. i want to see you to taste it :)";
			if (love >= 2f)
			{
				vidUsed = "cake2";
			}
			if (love < 2f)
			{
				vidUsed = "cake barefeet";
			}
			messageSendSpeed = sendSpeedBase * 4f;
			sender = pname;
			break;
		case "34":
			GiftCommunicator.name = "Held";
			senderInbox = senderInboxOptions.Peach;
			ShowNameAndTime = true;
			msgContent = "oh " + bname + " brought champagne. should we start drinking??";
			sender = pname;
			replies = true;
			replyReady = true;
			replybar.canreply = true;
			replyis = 0;
			reply1 = "Wait for me first";
			reply2 = "Don't even touch it";
			messageSendSpeed = sendSpeedBase * 6f;
			waitmode = 2;
			break;
		case "35":
			GiftCommunicator.name = "sent";
			replybar.canreply = false;
			replies = false;
			replyReady = false;
			if (replyis == 0)
			{
				msgContent = "are you there?";
				messageSendSpeed = sendSpeedBase;
			}
			if (replyis == 1)
			{
				ShowNameAndTime = true;
				ShowNameAndTime = true;
				if (love >= 2f)
				{
					msgContent = "oh true. we want it to be special after all";
				}
				if (love < 2f)
				{
					msgContent = "But you're taking foreverrrr";
				}
				messageSendSpeed = sendSpeedBase * 3f;
			}
			if (replyis == 2)
			{
				ShowNameAndTime = true;
				if (love >= 2f)
				{
					msgContent = "He's really insistent though...";
				}
				if (love < 2f)
				{
					msgContent = "ngaw but i feel so bad for him... he brought it specially for us";
				}
				messageSendSpeed = sendSpeedBase * 3f;
			}
			waitmode = 1;
			sender = pname;
			break;
		case "36":
			if (replyis == 0)
			{
				msgContent = "ok i let him pour me a glass. it's pretty good!";
			}
			if (replyis == 1)
			{
				if (love >= 2f)
				{
					msgContent = "umm he poured a glass for me anyway?? but i'll wait for you before i drink it";
				}
				if (love < 2f)
				{
					msgContent = "he poured a glass for me anyway. ill just have a little sip";
				}
			}
			if (replyis == 2)
			{
				if (love >= 2f)
				{
					msgContent = "ok sorry i just let him pour me a glass. but i won't drink it til you're here";
				}
				if (love < 2f)
				{
					msgContent = "anyway i just had a little bit. it's pretty good!";
				}
			}
			messageSendSpeed = sendSpeedBase * 4f;
			sender = pname;
			break;
		case "37":
			if (love < 2f || replyis == 0)
			{
				vidUsed = "champagne 3";
				vidContent = bname + "s my personal photographer for the day :P";
				Drank = true;
				PlayerPrefs.SetString("Unlock", PlayerPrefs.GetString("Unlock").Substring(0, 5) + "1" + PlayerPrefs.GetString("Unlock").Substring(6));
			}
			if (replyis == 1 && love >= 2f)
			{
				vidUsed = "champagne1";
				vidContent = "(" + bname + " says we need to take a photo of this? idk why)";
				PlayerPrefs.SetString("Unlock", PlayerPrefs.GetString("Unlock").Substring(0, 6) + "1" + PlayerPrefs.GetString("Unlock").Substring(7));
			}
			if (replyis == 2 && love >= 2f)
			{
				Drank = true;
				vidUsed = "champagne2";
				vidContent = "(" + bname + " says you need to see this? lol dont know why)";
				PlayerPrefs.SetString("Unlock", PlayerPrefs.GetString("Unlock").Substring(0, 7) + "1" + PlayerPrefs.GetString("Unlock").Substring(8));
			}
			messageSendSpeed = sendSpeedBase * 4f;
			sender = pname;
			break;
		case "38":
			GiftCommunicator.name = "Held";
			senderInbox = senderInboxOptions.Peach;
			dtbs.scenario = "sunset";
			ShowNameAndTime = true;
			if (love >= 2f)
			{
				msgContent = "I wonder what is under his shell?";
			}
			else
			{
				msgContent = "I wonder how he got his shell to look so muscular?";
			}
			sender = pname;
			replies = true;
			replyReady = true;
			replybar.canreply = true;
			replyis = 0;
			if (love < 2f)
			{
				reply1 = "it's part of his skeleton";
				reply2 = "he's trying to get close to you";
			}
			if (love >= 2f)
			{
				reply1 = "Those are his ribs";
				reply2 = "Why are you focusing on him?";
			}
			messageSendSpeed = sendSpeedBase * 9f;
			waitmode = 2;
			break;
		case "39":
			replybar.canreply = false;
			replies = false;
			replyReady = false;
			GiftCommunicator.name = "sent";
			messageSendSpeed = sendSpeedBase * 5f;
			if (replyis == 0)
			{
				if (love >= 2f)
				{
					msgContent = "Like, can he remove it?";
				}
				if (love < 2f)
				{
					msgContent = "I guess he's been working out a lot.";
				}
			}
			if (replyis == 1)
			{
				ShowNameAndTime = true;
				if (love >= 2f)
				{
					msgContent = "Wait, Really!";
				}
				if (love < 2f)
				{
					msgContent = "Wait, Really!";
				}
			}
			if (replyis == 2)
			{
				ShowNameAndTime = true;
				if (love >= 2f)
				{
					msgContent = "yeah, I should keep my guard up";
				}
				if (love < 2f)
				{
					msgContent = "I would be focusing on you, if you were here...";
				}
			}
			waitmode = 1;
			sender = pname;
			break;
		case "40":
			replybar.canreply = false;
			replies = false;
			replyReady = false;
			GiftCommunicator.name = "sent";
			messageSendSpeed = sendSpeedBase * 5f;
			if (replyis == 0)
			{
				if (love >= 2f)
				{
					msgContent = "Oh, he told me he can't take it off";
				}
				if (love < 2f)
				{
					msgContent = "Probably training to defeat you, haha";
				}
			}
			if (replyis == 1)
			{
				ShowNameAndTime = true;
				msgContent = "Forget I ever asked...";
			}
			if (replyis == 2)
			{
				ShowNameAndTime = true;
				if (love >= 2f)
				{
					msgContent = "You'll be here soon, right?";
				}
				if (love < 2f)
				{
					msgContent = "What's taking you so long, anyways? ";
					LoveMinus();
				}
			}
			waitmode = 1;
			sender = pname;
			break;
		case "41":
			if (love >= 2f)
			{
				vidUsed = "chocolate bananas";
				vidContent = "btw I packed chocolate bananas like you suggested :P great idea";
			}
			if (love < 2f)
			{
				vidUsed = "chocolate bananas";
				vidContent = "at least i've got chocolate bananas to keep him busy :P theyre yummy";
			}
			Peachstories.Add("chocolate bananas 5");
			Peachstorycontent.Add("yummy chocolate bananas!!");
			PeachstoryTime.Add(clock.bgclock);
			sender = pname;
			break;
		case "42":
			ShowNameAndTime = true;
			if (love >= 2f)
			{
				vidContent = "the sunset is so romantic... if you were here i'd be kissing you so hard";
			}
			if (love < 2f)
			{
				vidContent = "the sunset is really romantic... you picked a great makeout spot hehe";
			}
			if (love >= 2f)
			{
				vidUsed = "sunset";
				PlayerPrefs.SetString("Unlock", PlayerPrefs.GetString("Unlock").Substring(0, 3) + "1" + PlayerPrefs.GetString("Unlock").Substring(4));
			}
			if (love < 2f)
			{
				vidUsed = "sunset2";
				PlayerPrefs.SetString("Unlock", PlayerPrefs.GetString("Unlock").Substring(0, 4) + "1" + PlayerPrefs.GetString("Unlock").Substring(5));
			}
			sender = pname;
			break;
		case "43":
			if (Drank)
			{
				if (love < 2f)
				{
					vidUsed = "chocolate bananas 4";
					vidContent = mname + ", " + bname + " says hes having a great time :) He's not that bad after all!";
				}
				if (love >= 2f)
				{
					msgContent = bname + " actually says hes having a great time!  seems i can handle him after all :)";
				}
			}
			if (!Drank && love >= 2f)
			{
				msgContent = "hey " + bname + " is saying we should start drinking? are you nearly here?";
			}
			messageSendSpeed = sendSpeedBase * 9f;
			sender = pname;
			break;
		case "44":
			if (love < 2f)
			{
				vidUsed = "Handholding";
				vidContent = "I wasn't expecting " + bname + " to be so cuddly and affectionate on the inside";
			}
			if (love >= 2f)
			{
				msgContent = "We are close to running out of food though...";
			}
			messageSendSpeed = sendSpeedBase * 9f;
			sender = pname;
			break;
		case "45":
			GiftCommunicator.name = "Held";
			senderInbox = senderInboxOptions.Peach;
			dtbs.scenario = "sunset";
			ShowNameAndTime = true;
			if (love < 2f)
			{
				msgContent = "this is actually pretty fun! i wonderwhy i'm getting along with him today?";
			}
			if (love >= 2f)
			{
				msgContent = "its weird, but this isn't that bad. I wonder why he's being so nice to me? o.o";
			}
			sender = pname;
			replies = true;
			replyReady = true;
			replybar.canreply = true;
			replyis = 0;
			if (love < 2f)
			{
				reply1 = bname + "'s just lonely";
				reply2 = pname + ", he wants sex";
			}
			if (love >= 2f)
			{
				reply1 = "He's just lonely";
				reply2 = "I think he wants sex...";
			}
			messageSendSpeed = sendSpeedBase * 9f;
			waitmode = 2;
			break;
		case "46":
			replybar.canreply = false;
			replies = false;
			replyReady = false;
			GiftCommunicator.name = "sent";
			messageSendSpeed = sendSpeedBase * 5f;
			if (replyis == 0)
			{
				if (love >= 2f)
				{
					msgContent = "He's usually not like this.";
				}
				if (love < 2f)
				{
					msgContent = "He must just be lonely...";
				}
			}
			if (replyis == 1)
			{
				ShowNameAndTime = true;
				if (love >= 2f)
				{
					msgContent = "Yeahh, I guess maybe.";
				}
				if (love < 2f)
				{
					msgContent = "aww poor guy. I totally get that";
				}
			}
			if (replyis == 2)
			{
				ShowNameAndTime = true;
				ShowNameAndTime = true;
				if (Drank)
				{
					if (love >= 2f)
					{
						msgContent = "EWWWW OMG " + mname + "!! WHY WOULD YOU SAY THATTT";
					}
					if (love < 2f)
					{
						msgContent = "EWWW HAHAHA " + mname + "!! omg";
					}
				}
				if (!Drank)
				{
					ShowNameAndTime = true;
					ShowNameAndTime = true;
					if (love >= 2f)
					{
						msgContent = "What. o_o Oh my god, really?";
					}
					if (love < 2f)
					{
						msgContent = "What?? Wait are you being serious??";
					}
				}
			}
			waitmode = 1;
			sender = pname;
			break;
		case "47":
			if (replyis == 0)
			{
				if (love >= 2f)
				{
					msgContent = "Maybe he's turned over a new leaf :)";
				}
				if (love < 2f)
				{
					msgContent = "I could understand that.";
				}
				messageSendSpeed = sendSpeedBase * 9f;
			}
			if (replyis == 1)
			{
				ShowNameAndTime = true;
				if (love >= 2f)
				{
					msgContent = "He's normally kinda mean, but maybe he's trynna be good :)";
				}
				if (love < 2f)
				{
					msgContent = "no one deserves to be lonely";
				}
				messageSendSpeed = sendSpeedBase * 9f;
			}
			if (replyis != 2)
			{
				break;
			}
			if (Drank)
			{
				if (love >= 2f)
				{
					msgContent = "EWWW omg I'D NEVER EVEN THOUGHT ABOUT THAT!!";
				}
				if (love < 2f)
				{
					msgContent = "He's a giant " + mobname + "!! EW how would that even work o_o";
				}
				PurityMinus();
			}
			if (!Drank)
			{
				if (love >= 2f)
				{
					msgContent = "OHH MY GOD that is DISGUSTING!! WHY??";
				}
				if (love < 2f)
				{
					msgContent = "OMG He's a GIANT " + mobname + " tho are you sure???";
				}
				PurityMinus();
			}
			break;
		case "48":
			if (replyis == 0 || replyis == 1)
			{
				if (love >= 2f)
				{
					msgContent = "sorry for not texting much, he was sitting kinda close to me. i didn't want him reading our conversation";
				}
				if (love < 2f)
				{
					msgContent = "hey, sorryyy mario we had to finish the champagne. " + bname + " wants to show me a game that uses the empty bottle";
				}
				messageSendSpeed = sendSpeedBase * 6f;
			}
			if (replyis != 2)
			{
				break;
			}
			if (Drank)
			{
				if (love >= 2f)
				{
					msgContent = "That is so gross, why'd you say that " + mname + "!! This is SO awkward now";
				}
				if (love < 2f)
				{
					msgContent = "omg HAHAHA you are so gross " + mname + ". ew";
				}
			}
			if (!Drank)
			{
				if (love >= 2f)
				{
					msgContent = "Ughhh I can't do this, this is so creepy";
				}
				if (love < 2f)
				{
					msgContent = "AHHH that's so awkward... i wish you didnt say that...";
				}
			}
			messageSendSpeed = sendSpeedBase * 8f;
			break;
		case "49":
			if (innocence == 5f)
			{
				if (love < 2f)
				{
					msgContent = "Were you still coming btw? If you don't wanna see me I understand. I know things haven't been perfect lately... :(";
				}
				if (love >= 2f)
				{
					if (Drank)
					{
						vidContent = "ughh its getting dark and that drink made me kind of woozy? when are you getting here?";
						vidUsed = "C4";
					}
					if (!Drank)
					{
						vidContent = "btw its getting dark and I'm feeling kind of woozy? when are you getting here?";
						vidUsed = "C6";
					}
				}
			}
			if (innocence < 5f)
			{
				if (love >= 2f)
				{
					if (Drank)
					{
						vidContent = "btw its getting dark and that drink made me kind of woozy? when are you getting here?";
						vidUsed = "C4";
					}
					if (!Drank)
					{
						vidContent = "umm btw its getting dark and im kinda creeped out... when are you getting here?";
						vidUsed = "C6";
					}
				}
				if (love < 2f)
				{
					vidContent = "Btw are you nearly here? It's getting really dark already";
					vidUsed = "C6";
				}
			}
			PlayerPrefs.SetString("Unlock", PlayerPrefs.GetString("Unlock").Substring(0, 2) + "1" + PlayerPrefs.GetString("Unlock").Substring(3));
			sender = pname;
			break;
		case "05":
			if (innocence == 5f)
			{
				if (love < 2f)
				{
					msgContent = "I know you're making me wait because I've made you wait for so many things you've wanted. I'm sorry.";
				}
				if (love >= 2f)
				{
					msgContent = "I still really wanna see you tonight. Are you almost here?";
				}
			}
			if (innocence < 5f)
			{
				msgContent = "I don't wanna be stuck with " + bname + " anymore. Are you almost here? :(";
			}
			sender = pname;
			SkyHolder.name = "Night";
			if (GameObject.Find("sky") != null)
			{
				GameObject.Find("sky").GetComponent<Animator>().SetTrigger("night");
			}
			break;
		case "51":
			if (innocence == 5f)
			{
				if (love < 2f)
				{
					msgContent = "I guess things didnt work out tonight. maybe I'll just have dinner with " + bname + " to kinda cheer me up";
				}
				if (love >= 2f)
				{
					msgContent = "If you can't make it in time I might go inside with " + bname + "? You can meet us at his place!";
				}
			}
			if (innocence < 5f)
			{
				if (love >= 2f)
				{
					msgContent = "he keeps offering to take me home, I'm SO creeped out ;_; can you please come get me!!";
				}
				if (love < 2f)
				{
					msgContent = "he keeps offering to take me home, It's SO awkward ;_; I just wanted to spend Valentine's with you";
				}
			}
			sender = pname;
			break;
		case "52":
			senderInbox = senderInboxOptions.Peach;
			ShowNameAndTime = true;
			if (innocence == 5f)
			{
				if (love < 2f)
				{
					msgContent = "And I guess that's kind of my fault, so I won't hold it against you.";
				}
				if (love >= 2f)
				{
					msgContent = "We can celebrate valentine's in his big castle :D he says we're more than welcome";
				}
			}
			if (innocence < 5f)
			{
				if (love >= 2f)
				{
					msgContent = "Omg HELP he's got his " + mobname + " car here and wants me to get in";
				}
				if (love < 2f)
				{
					msgContent = "he's trying to take me back to his castle, saying youre not gonna show up";
				}
			}
			GiftCommunicator.name = "Held";
			reply1 = "He's trying to kidnap you";
			reply2 = "Don't go, I'm almost there";
			sender = pname;
			replies = true;
			replyReady = true;
			replybar.canreply = true;
			replyis = 0;
			messageSendSpeed = sendSpeedBase * 46f;
			waitmode = 2;
			break;
		case "53":
			GiftCommunicator.name = "sent";
			ShowNameAndTime = true;
			replies = false;
			replyReady = false;
			replybar.canreply = false;
			if (replyis == 0)
			{
				msgContent = "are you there?";
				messageSendSpeed = sendSpeedBase;
				replybar.canreply = false;
				sender = pname;
			}
			if (replyis == 1)
			{
				sender = pname;
				ShowNameAndTime = true;
				if (love >= 2f && innocence == 5f)
				{
					msgContent = "Aw don't be silly " + mname + ". He's just throwing a party. You're invited too!";
				}
				if (love < 2f && innocence == 5f)
				{
					msgContent = "Noo it's ok I think i can trust him after tonight. He knows im kinda sad so he's just being nice";
				}
				if (love >= 2f && innocence < 5f)
				{
					msgContent = "HELP! HE'S FORCING ME ON!";
				}
				if (love < 2f && innocence < 5f)
				{
					msgContent = "Omg he is! HELP!! He's taking me to his castle!!";
				}
			}
			if (replyis == 2)
			{
				sender = pname;
				ShowNameAndTime = true;
				if (love >= 2f && innocence == 5f)
				{
					msgContent = "Aw whoops we already left :( It's ok I'll see you soon!!";
				}
				if (love < 2f && innocence == 5f)
				{
					msgContent = "Oh whoops :( it's too late, we've already left. You could meet me there though??";
				}
				if (love >= 2f && innocence < 5f)
				{
					msgContent = "HELP! HE'S FORCING ME ON!";
				}
				if (love < 2f && innocence < 5f)
				{
					msgContent = "OMG I'm being kidnapped!!";
				}
			}
			waitmode = 1;
			break;
		case "54":
			messageSendSpeed = sendSpeedBase * 12f;
			if (replyis == 0)
			{
				if (love >= 2f && innocence == 5f)
				{
					if (mngr.Mode != 4)
					{
						msgContent = "Hey if you get this, just meet us at " + bname + "'s castle! I just sent him your contact. Show the doormen and they'll let you in. See you soon!!";
						BowserContactpublic.SetActive(value: true);
					}
					else
					{
						msgContent = "Hey if you get this, just meet us at " + bname + "'s castle!  The doormen will let you in when they see you. See you soon!!";
						BowserContactpublic.SetActive(value: true);
					}
				}
				if (love < 2f && innocence == 5f)
				{
					msgContent = "Don't worry about me :) I'm sure I'll be ok. and you're still welcome to message me whenever you want";
					BowserContactpublic.SetActive(value: true);
				}
				if (love >= 2f && innocence < 5f)
				{
					msgContent = "HELP! HE'S FORCING ME ON!";
				}
				if (love < 2f && innocence < 5f)
				{
					msgContent = "I think hes taking me to his castle for real now. You'll come get me though, right??";
				}
			}
			if (replyis == 1)
			{
				if (love >= 2f && innocence == 5f)
				{
					msgContent = "Anyway, I'll see you there ok?? Bye, hero~";
				}
				if (love < 2f && innocence == 5f)
				{
					msgContent = "Anyway... I'm sorry you couldn't make it today. But I'm sure we'll meet again. Bye...";
				}
				if (love >= 2f && innocence < 5f)
				{
					msgContent = "He's taking me to his castle! Please save me " + mname + "!! I'm counting on you <3";
				}
				if (love < 2f && innocence < 5f)
				{
					msgContent = "Come to his castle PLEASE! I need you!!";
				}
			}
			if (replyis == 2)
			{
				if (love >= 2f && innocence == 5f)
				{
					msgContent = "Byye hero <3";
				}
				if (love < 2f && innocence == 5f)
				{
					msgContent = "I'm sorry you didn't show up today. But I hope you decide to come see me at " + bname + "'s place.";
				}
				if (love >= 2f && innocence < 5f)
				{
					msgContent = "We're going to his castle! I know you'll save me like always, but please come quick!!";
				}
				if (love < 2f && innocence < 5f)
				{
					msgContent = "PLEASE save me " + mname + "! I'm counting on you :(";
				}
			}
			break;
		case "55":
			if (love >= 2f && innocence == 5f)
			{
				if (mngr.Mode != 4)
				{
					BowserContact.SetActive(value: true);
					BowserContactpublic.SetActive(value: true);
				}
				nextmsg = 0;
				nextMsgName = "0";
				StoryPath = 1;
			}
			if (love < 2f && innocence == 5f)
			{
				if (mngr.Mode != 4)
				{
					BowserContact.SetActive(value: true);
					BowserContactpublic.SetActive(value: true);
				}
				StoryPath = 3;
				nextMsgName = "0";
				nextmsg = 0;
			}
			if (love >= 2f && innocence < 5f)
			{
				StoryPath = 2;
				nextMsgName = "0";
				nextmsg = 0;
			}
			if (love < 2f && innocence < 5f)
			{
				StoryPath = 2;
				nextMsgName = "0";
				nextmsg = 0;
			}
			break;
		}
	}

	public void PathA()
	{
		msgContent = "";
		vidContent = "";
		vidUsed = "";
		string text = nextMsgName;
		if (text == null)
		{
			return;
		}
		switch (text)
		{
		case "0":
			senderInbox = senderInboxOptions.Peach;
			dtbs.scenario = "naive at castle";
			replyis = 0;
			ShowNameAndTime = true;
			msgContent = "Heyy " + mname + " we're here at his castle :) come join us before it gets late!";
			sender = pname;
			break;
		case "1":
			vidContent = "look how much great food there is!";
			sender = pname;
			vidUsed = "so much food";
			break;
		case "2":
			vidContent = "its a bit hot in here but " + bname + " got lots of popsicles :P";
			vidUsed = "popsicle";
			sender = pname;
			break;
		case "3":
			vidContent = "he's doing my hair while we wait for you xD";
			vidUsed = "hair play";
			sender = pname;
			break;
		case "4":
			senderInbox = senderInboxOptions.Peach;
			msgContent = "he's being so friendly tonight :') you're gonna get along so well";
			sender = pname;
			GiftCommunicator.name = "Held";
			reply1 = "Your dress..?";
			reply2 = "You're very close";
			sender = pname;
			replies = true;
			replyReady = true;
			replybar.canreply = true;
			replyis = 0;
			messageSendSpeed = sendSpeedBase * 4f;
			waitmode = 2;
			break;
		case "5":
			GiftCommunicator.name = "sent";
			if (replyis == 1)
			{
				msgContent = "yeahh it got a bit hot";
			}
			if (replyis == 2)
			{
				msgContent = "True, I guess we are!";
			}
			if (replyis == 0)
			{
				if (pname == "Pepper")
				{
					msgContent = "we're eating peppers filled with sour cream. How cute!";
				}
				else
				{
					msgContent = "we're eating peaches filled with cream. How cute!";
				}
			}
			sender = pname;
			messageSendSpeed = sendSpeedBase * 2f;
			ShowNameAndTime = true;
			replies = false;
			replyReady = false;
			replybar.canreply = false;
			break;
		case "6":
			if (replyis == 1)
			{
				msgContent = "so lucky he had one of my spare shirts handy x)";
			}
			if (replyis == 2)
			{
				msgContent = "I do spent a lot of time here while kidnapped lol!";
			}
			sender = pname;
			replyis = 0;
			break;
		case "7":
			vidContent = "do you like our matching hair? xD";
			vidUsed = "hair matching";
			Bowserstorycontent.Add("Think she's drunk yet?");
			BowserstoryTime.Add(clock.bgclock);
			Bowserstories.Add("hair matching 2");
			sender = pname;
			dtbs.scenario = "shared drunk";
			break;
		case "8":
			msgContent = "come quick we'll do your hair next <3";
			sender = pname;
			break;
		case "9":
			msgContent = "hey have you played the pocky game?";
			sender = pname;
			break;
		case "10":
			senderInbox = senderInboxOptions.Peach;
			vidContent = "i wanna play this with you x";
			vidUsed = "pocky1";
			sender = pname;
			messageSendSpeed = sendSpeedBase * 4f;
			GiftCommunicator.name = "Held";
			reply1 = "He's being creepy";
			reply2 = "Enough champagne.";
			sender = pname;
			replies = true;
			replyReady = true;
			replybar.canreply = true;
			replyis = 0;
			messageSendSpeed = sendSpeedBase * 6f;
			waitmode = 2;
			break;
		case "11":
			GiftCommunicator.name = "sent";
			ShowNameAndTime = true;
			if (replyis == 1)
			{
				msgContent = "nooo its ok he's always like this when im here :P";
			}
			if (replyis == 2)
			{
				msgContent = "sorry! hehe i've started liking it";
			}
			if (replyis == 0)
			{
				msgContent = "i lost that round :P but i usually win!";
			}
			sender = pname;
			replies = false;
			replyReady = false;
			replybar.canreply = false;
			replyis = 0;
			break;
		case "12":
			msgContent = "omg tonights put me in such a good mood...";
			sender = pname;
			break;
		case "13":
			msgContent = "get here soon babyy";
			sender = pname;
			break;
		case "14":
			msgContent = "I'm gonna have something special for you when you arrive...";
			sender = pname;
			break;
		case "15":
			msgContent = bname + "'s showing me some new stuff.";
			sender = pname;
			break;
		case "16":
			msgContent = "ok just so you know :) he's showing me some special ways to kiss you!!";
			sender = pname;
			messageSendSpeed = sendSpeedBase * 4f;
			reply1 = "Please stop kissing him :(";
			reply2 = "Don't kiss him.";
			GiftCommunicator.name = "Held";
			sender = pname;
			replies = true;
			replyReady = true;
			replybar.canreply = true;
			replyis = 0;
			messageSendSpeed = sendSpeedBase * 6f;
			waitmode = 2;
			break;
		case "17":
			ShowNameAndTime = true;
			GiftCommunicator.name = "sent";
			if (replyis == 0)
			{
				msgContent = "its nothing weird tho its just a little lesson :)";
			}
			if (replyis == 1)
			{
				msgContent = "aww baby noo don't feel bad! im doing it all for you";
			}
			if (replyis == 2)
			{
				msgContent = "Oh what? wait it's like not a big deal,! promise";
			}
			sender = pname;
			replies = false;
			replyReady = false;
			replybar.canreply = false;
			break;
		case "18":
			if (replyis == 0)
			{
				msgContent = "I'm learning some tricks for you ^^";
			}
			if (replyis == 1)
			{
				msgContent = "and " + bname + "'s like a brother to me, its it's literally nothing!";
			}
			if (replyis == 2)
			{
				msgContent = "i just  wanted to learn some new stuff to do with you on valentines day x";
			}
			sender = pname;
			break;
		case "19":
			if (replyis == 0)
			{
				msgContent = "and then we can use what i learn together on valentines night...";
			}
			if (replyis == 1)
			{
				msgContent = "he just wanted to show me some stuff to do with you on valentines day x";
			}
			if (replyis == 2)
			{
				msgContent = "and he didnt pressure me or anything, i agreed to it :P";
			}
			sender = pname;
			break;
		case "20":
			senderInbox = senderInboxOptions.Peach;
			vidContent = "here's what youre about to get babe :P";
			if (replyis == 1)
			{
				vidContent = "a little look at what I'm learning :P You're going to LOVE this";
			}
			if (replyis == 1 || replyis == 2)
			{
				vidContent = "dw, it's just little stuff like this :P its all for you babe!";
			}
			vidUsed = "kiss1";
			sender = pname;
			messageSendSpeed = sendSpeedBase * 3f;
			break;
		case "21":
			vidContent = "Your baby girl is getting educated!!";
			vidUsed = "kiss 2";
			sender = pname;
			Bowserstories.Add("kiss bowser");
			Bowserstorycontent.Add("This bitch thinks shes getting kissing lessons for her boyfriend");
			BowserstoryTime.Add(clock.bgclock);
			dtbs.scenario = "public kiss";
			break;
		case "22":
			ShowNameAndTime = true;
			msgContent = "How good did those videos look!! Itold they wret's called a ''french'' kiss <3";
			replyis = 0;
			sender = pname;
			messageSendSpeed = sendSpeedBase * 2f;
			break;
		case "23":
			msgContent = "By the way me and " + bname + " were talking, and I have something really big to tell you.";
			sender = pname;
			break;
		case "24":
			msgContent = "so um.. i think you were right about the whole blowjob thing. Basically " + bname + " talked to me, and he told me it's not as big a deal as I thought. Most girls actually do it all the time!!";
			PurityMinus();
			sender = pname;
			break;
		case "25":
			msgContent = "I'm sorry I kept saying no when you asked! i guess i was just always told that sexual things were really important, and that i shouldnt give it away lightly :( but you have a lot to look forward to now!!";
			sender = pname;
			break;
		case "26":
			senderInbox = senderInboxOptions.Peach;
			msgContent = "Soo " + mname + "... I want you to finally have your first blowjob tonight. <3<3<3";
			sender = pname;
			GiftCommunicator.name = "Held";
			reply1 = "Thank you so much ;_;";
			reply2 = "We're finally doing this!!";
			sender = pname;
			replies = true;
			replyReady = true;
			replybar.canreply = true;
			replyis = 0;
			messageSendSpeed = sendSpeedBase * 4f;
			break;
		case "27":
			GiftCommunicator.name = "sent";
			ShowNameAndTime = true;
			if (replyis == 1)
			{
				msgContent = "awww you're welcome babyy. you dont have to thank mee. apparently it's meant to be really pleasurable for me too <3";
			}
			if (replyis == 2)
			{
				msgContent = "YESS omg i know right!!";
			}
			if (replyis == 0)
			{
				msgContent = "i literally CANNOT wait to try it";
			}
			sender = pname;
			replies = false;
			replyReady = false;
			replybar.canreply = false;
			break;
		case "28":
			vidContent = "We can finally have the romantic sexual relationship I always wanted... <3";
			vidUsed = "finally sexual";
			sender = pname;
			replyis = 0;
			break;
		case "29":
			msgContent = "omg my heart is going so fast now.";
			sender = pname;
			break;
		case "30":
			msgContent = "and yes ,to be honest I've always thought about trying it with you. i just never felt like it was the right time before :P";
			sender = pname;
			break;
		case "31":
			msgContent = "Ahhh and to think we have " + bname + " to thank for this! lol!  He made me realize blowjobs aren't a big deal :P";
			sender = pname;
			break;
		case "32":
			senderInbox = senderInboxOptions.Peach;
			vidContent = "seee i told you hes not badd! You owe him a big thank you!! ";
			vidUsed = "finally sexual 2";
			sender = pname;
			PlayerPrefs.SetString("Unlock", PlayerPrefs.GetString("Unlock").Substring(0, 8) + "1" + PlayerPrefs.GetString("Unlock").Substring(9));
			break;
		case "33":
			msgContent = "heheehe im so excited now " + mname + " omg";
			sender = pname;
			break;
		case "34":
			ShowNameAndTime = true;
			msgContent = "oh yeah and I have one last surprise!!";
			sender = pname;
			break;
		case "35":
			msgContent = "AHH should I tell you now??? idk";
			messageSendSpeed = sendSpeedBase * 4f;
			sender = pname;
			break;
		case "36":
			msgContent = "OK... soo basically";
			sender = pname;
			break;
		case "37":
			msgContent = "Since it seems I'm already good at kissing, we've decided he's also gonna let me practice my blowjobs on him too, just for you :) :)";
			sender = pname;
			break;
		case "38":
			senderInbox = senderInboxOptions.Peach;
			msgContent = "YAYY!!! sorry i ruined the surprise im just so excited!!";
			GiftCommunicator.name = "Held";
			reply1 = "Don't do it!";
			reply2 = pname + " WHAT?!";
			sender = pname;
			replies = true;
			replyReady = true;
			replybar.canreply = true;
			replyis = 0;
			messageSendSpeed = sendSpeedBase * 6f;
			sender = pname;
			break;
		case "39":
			ShowNameAndTime = true;
			GiftCommunicator.name = "sent";
			if (replyis == 0)
			{
				msgContent = "we're about to have the best valentine's day EVER sweetie xx";
			}
			if (replyis == 1)
			{
				msgContent = "what? why not?";
				reply1 = "He's tricking you to hurt me";
				reply2 = "You'll ruin our relationship";
				sender = pname;
				replies = true;
				replyReady = true;
				replybar.canreply = true;
				modifier = true;
				replyis = 0;
				messageSendSpeed = sendSpeedBase * 6f;
			}
			if (replyis == 2)
			{
				msgContent = "HAHA yep it's true!! omg i knew youd be excited";
			}
			sender = pname;
			break;
		case "40":
			if (!modifier)
			{
				if (replyis == 0)
				{
					msgContent = "omg as fun as this is im actually so nervous rn HAHA " + bname + "s a bit scary";
				}
				if (replyis == 1)
				{
					msgContent = "whats wrong " + mname + " :( should I actually stop?? i really thought you'd want this";
				}
				if (replyis == 2)
				{
					msgContent = "i know you've wanted this for so long <3 now it's happening";
				}
			}
			if (modifier)
			{
				if (replyis == 1)
				{
					msgContent = "Wait are you serious?";
				}
				if (replyis == 2)
				{
					msgContent = "How am I ruining the relationship? I'm literally just trying to do something nice for you";
				}
				if (replyis == 0)
				{
					msgContent = "whats wrong " + mname + " :(";
					replyis = 1;
					modifier = false;
				}
			}
			sender = pname;
			break;
		case "41":
			if (!modifier)
			{
				if (replyis == 0)
				{
					msgContent = "but its all worth it for you <3";
				}
				if (replyis == 1)
				{
					msgContent = "ok I'm so sorry I really dont wanna make you upset :( but I already agreed to the lessons.";
				}
				if (replyis == 2)
				{
					msgContent = "i'm so glad youre excited babe! to be honest i was kind of nervous to tell you HAHA but i just think you deserve the best <3";
				}
			}
			if (modifier)
			{
				if (replyis == 1)
				{
					msgContent = "Ohh my god wait, i am SO stupid";
					PurityMinus();
				}
				if (replyis == 2)
				{
					msgContent = "like I honestly dont get it :( You've been talking for so long about how all you want is a blowjob, and now there's a perfect chance for me to learn right in front of us. Like dont you want it anymore?";
				}
			}
			sender = pname;
			break;
		case "42":
			if (!modifier)
			{
				if (replyis == 0)
				{
					msgContent = "and yes we're using a real penis and everything :) its gonna be a full proper lesson for you";
				}
				if (replyis == 1)
				{
					msgContent = "umm hello " + mname + "? I feel really bad but i can't like back out now, he's so excited to do thiss :(";
				}
				if (replyis == 2)
				{
					msgContent = "i know i've been kind of prudish in our relationship, but " + bname + "'s really opened my eyes, i promise. Just watch my next video and i'll prove it x";
				}
			}
			if (modifier)
			{
				if (replyis == 1)
				{
					msgContent = "That actually makes so much sense ;_; IM SO DUMB";
				}
				if (replyis == 2)
				{
					msgContent = "i'm sorry but ive been trying so hard with this whole sex thing and, and then you go and change your mind. its like we just never seem to see each other's perspective. And then its like literally like so easy with " + bname + ". he just talks to me and we understand each other?? why can't it just be like that";
					LoveMinus();
				}
			}
			break;
		case "43":
			if (!modifier)
			{
				if (replyis == 0)
				{
					msgContent = "oh he's calling me over! ok time to start :) HEEHEE wish me luck, i'll keep you posted baby!!";
				}
				if (replyis == 1)
				{
					msgContent = mname + "?? To be honest i might have to do this :( i dont wanna make him upset";
				}
				if (replyis == 2)
				{
					msgContent = "ok he's calling me over! time to start :) HEEHEE wish me luck, i'm off to make you proud";
				}
			}
			if (modifier)
			{
				if (replyis == 1)
				{
					msgContent = "That actually makes so much sense ;_; IM SO DUMB. I'm gonna say goodbye and get out of here right now";
				}
				if (replyis == 2)
				{
					msgContent = "Ok " + bname + " says i need to just do it and learn. seriously, it's gonna be so much easier once i get this out of the way. just don't be mad at me :( please";
				}
			}
			sender = pname;
			break;
		case "44":
			if (replyis == 0 || replyis == 2)
			{
				vidContent = "here we go!! my first time seeing a penis HAHA its so huge!!";
				vidUsed = "lesson 1 bj";
			}
			if (replyis == 1)
			{
				msgContent = "ok he's actually calling me to start now so i gotta go :( Sorry I'll just go quick and I'll keep you posted on how I go. Be strong baby!! ttys x";
			}
			if (modifier)
			{
				if (replyis == 1)
				{
					msgContent = "oh my god " + mname + " I tried to leave just then and he chained me up Q_Q I'm so sorry";
					StoryPath = 2;
					nextmsg = 0;
				}
				if (replyis == 2)
				{
					msgContent = "ok he's actually calling me to start now so i gotta go. I'll just go quick and I'll keep you posted on how I go.";
				}
			}
			messageSendSpeed = sendSpeedBase * 4f;
			sender = pname;
			break;
		case "45":
			senderInbox = senderInboxOptions.Peach;
			ShowNameAndTime = true;
			vidContent = "i have no idea what im doing rn HAHA";
			vidUsed = "new bj 0";
			messageSendSpeed = sendSpeedBase * 2f;
			sender = pname;
			break;
		case "46":
			msgContent = "also i hope youre not worried about this babe!! remember i'll be fine! its just training :)";
			sender = pname;
			break;
		case "47":
			vidContent = "LOL he has to guide me with his hand xD";
			vidUsed = "new bj 1";
			Bowserstories.Add("new BJ public");
			Bowserstorycontent.Add("She still thinks this is for " + mname);
			BowserstoryTime.Add(clock.bgclock);
			sender = pname;
			messageSendSpeed = sendSpeedBase * 2f;
			break;
		case "48":
			vidContent = "omg im starting to get it!! this is so fun";
			vidUsed = "new bj 5";
			dtbs.scenario = "blowjob";
			sender = pname;
			messageSendSpeed = sendSpeedBase * 2f;
			break;
		case "49":
			ShowNameAndTime = true;
			vidContent = "this is what youre getting soon baby!! <3";
			vidUsed = "facefuck side 1";
			messageSendSpeed = sendSpeedBase * 2f;
			sender = pname;
			break;
		case "50":
			msgContent = "he's the one doing everything now, ive literally just let go at this point lol";
			PurityMinus();
			sender = pname;
			break;
		case "51":
			vidContent = "literal throat-workout! XD";
			vidUsed = "facefuck side 4";
			messageSendSpeed = sendSpeedBase * 4f;
			sender = pname;
			break;
		case "52":
			PlayerPrefs.SetString("Unlock", PlayerPrefs.GetString("Unlock").Substring(0, 9) + "1" + PlayerPrefs.GetString("Unlock").Substring(10));
			senderInbox = senderInboxOptions.Peach;
			ShowNameAndTime = true;
			msgContent = "OK " + bname + " just went to wash up so i can chat for a while!!";
			replyis = 0;
			sender = pname;
			break;
		case "53":
			msgContent = "omg i feel SO crazy rn!! My jaw hurts and my face is a mess but i dont even care im just AHHH!!!";
			replyis = 0;
			sender = pname;
			break;
		case "54":
			msgContent = "what'd you think!!";
			messageSendSpeed = sendSpeedBase * 4f;
			sender = pname;
			break;
		case "55":
			senderInbox = senderInboxOptions.Bowser;
			vidUsed = "patting head";
			vidContent = "I think she's starting to fall in love with me...";
			sender = bname;
			break;
		case "56":
			senderInbox = senderInboxOptions.Peach;
			msgContent = "he was actually such a good teacher. he's like so patient with me while im just completely confused LOL";
			sender = pname;
			break;
		case "57":
			msgContent = "i hope you liked the videos baby <33 i feel so proud. Your blowjob queen!! x";
			sender = pname;
			break;
		case "58":
			msgContent = "also he says i made him ''cum''. are you into that as well?";
			sender = pname;
			break;
		case "59":
			senderInbox = senderInboxOptions.Peach;
			msgContent = "actually  the cum kinda made a huge mess on my face.";
			GiftCommunicator.name = "Held";
			reply1 = "How slutty";
			reply2 = "show me please";
			sender = pname;
			replies = true;
			replyReady = true;
			replybar.canreply = true;
			replyis = 0;
			messageSendSpeed = sendSpeedBase * 6f;
			sender = pname;
			break;
		case "60":
			replies = false;
			GiftCommunicator.name = "sent";
			if (replyis == 0)
			{
				msgContent = "idk, i might not let you cum when we do it";
			}
			if (replyis == 1)
			{
				msgContent = "What?? How could you say that?";
			}
			if (replyis == 2)
			{
				msgContent = "LOL ok. no judging pls :p";
			}
			sender = pname;
			break;
		case "61":
			if (replyis == 0)
			{
				msgContent = "sorry, hope thats ok";
			}
			if (replyis == 1)
			{
				msgContent = "I really hope youre joking. You do know i did all that for you right?? you didnt have to throw it back in my face";
			}
			if (replyis == 2)
			{
				PlayerPrefs.SetString("Unlock", PlayerPrefs.GetString("Unlock").Substring(0, 10) + "1" + PlayerPrefs.GetString("Unlock").Substring(11));
				vidUsed = "cum photo love";
				vidContent = "its a bit too messy for me... i might have to skip the cumming part when we do it";
			}
			sender = pname;
			break;
		case "62":
			msgContent = "anyway! i loved that!! now i wish i said yes when you asked for one last year";
			if (replyis == 1)
			{
				msgContent = "And how can i be a ''slut'' if I spent our entire relationship resisting temptation?? seriously";
			}
			sender = pname;
			break;
		case "63":
			msgContent = "i mean Bowser was kinda difficult cause it was a bit big for me. but i think you'll be much easier tho <3";
			if (replyis == 1)
			{
				msgContent = "beacause i gave literally ONE blowjob? and if you had your way I'd be giving them every night. ";
				LoveMinus();
			}
			sender = pname;
			break;
		case "64":
			msgContent = "i hope youre excited!! its actually really fun";
			if (replyis == 1)
			{
				msgContent = "Anyway let's just drop it, cause i honestly just want us to have a nice night";
			}
			sender = pname;
			break;
		case "65":
			BowserstoryTime.Add(clock.bgclock);
			if (replyis != 1)
			{
				vidContent = "it's kind of a look! haha";
				vidUsed = "cum photo love 2";
			}
			if (replyis == 1)
			{
				msgContent = "Anyway.";
			}
			sender = pname;
			messageSendSpeed = sendSpeedBase * 2f;
			break;
		case "66":
			msgContent = "i really hope " + bname + " liked the blowjob";
			if (replyis == 1)
			{
				msgContent = "i just hope " + bname + " liked the blowjob";
			}
			replyis = 0;
			sender = pname;
			break;
		case "67":
			msgContent = "do you think he did? tbh he kept on shivering and moaning and stuff. like? idk";
			sender = pname;
			break;
		case "68":
			msgContent = "he squirmed whenever i had it too deep in my throat, and he kept gripping my head with his claws. but in a cute way";
			sender = pname;
			break;
		case "69":
			msgContent = "i hope i wasnt hurting him D: although i squirmed and moaned a bit too";
			sender = pname;
			break;
		case "70":
			msgContent = "to be honest i always thought i wouldnt want this, but whenever " + bname + " talks about it...";
			modifier = false;
			sender = pname;
			break;
		case "71":
			senderInbox = senderInboxOptions.Peach;
			msgContent = "he always makes it sound fun?";
			GiftCommunicator.name = "Held";
			reply1 = "He talks about this?";
			reply2 = "What about when I talk about it?";
			sender = pname;
			replies = true;
			replyReady = true;
			replybar.canreply = true;
			messageSendSpeed = sendSpeedBase * 6f;
			sender = pname;
			break;
		case "72":
			GiftCommunicator.name = "sent";
			replies = false;
			if (replyis == 0)
			{
				msgContent = "that sounds weird LOL but im glad he helped me realize i liked it";
			}
			if (replyis == 1)
			{
				msgContent = "yeah he tells me about it when im kidnapped :P    i always say i dont wanna know, but yeah. I have learned some things";
			}
			if (replyis == 2)
			{
				msgContent = "yeah that was fun too xx it was nice seeing you get excited";
			}
			replyis = 0;
			sender = pname;
			replies = false;
			ShowNameAndTime = true;
			break;
		case "73":
			msgContent = "yay omg he's back! and GUESS WHAT!";
			messageSendSpeed = sendSpeedBase * 2f;
			replyis = 0;
			sender = pname;
			modifier = false;
			break;
		case "74":
			msgContent = "he said I WAS AMAZING! YAY!!";
			replyis = 0;
			sender = pname;
			modifier = false;
			break;
		case "75":
			msgContent = "your girlfriend is a natural at blowjobs :3 lucky you";
			replyis = 0;
			sender = pname;
			break;
		case "76":
			ShowNameAndTime = true;
			msgContent = "omg WAIT " + mname;
			messageSendSpeed = sendSpeedBase * 2f;
			replyis = 0;
			sender = pname;
			break;
		case "77":
			msgContent = "OMGGG said he liked it so much that he wants to teach me SEX TOO!!";
			replyis = 0;
			sender = pname;
			break;
		case "78":
			senderInbox = senderInboxOptions.Peach;
			if (love > 3f)
			{
				msgContent = "WE'RE SO LUCKYY ;_; this is gonna be SO great! I'm gonna be able to give you the greatest sex life EVER babe";
			}
			if (love <= 3f)
			{
				msgContent = "I'M SO LUCKYY ;_; this is gonna be SO great! we're about to have the greatest sex life babe";
			}
			reply1 = "This is breaking my heart";
			reply2 = "This is insane";
			sender = pname;
			replies = true;
			replyReady = true;
			replybar.canreply = true;
			replyis = 0;
			messageSendSpeed = sendSpeedBase * 6f;
			sender = pname;
			break;
		case "79":
			GiftCommunicator.name = "sent";
			replies = false;
			if (replyis == 0)
			{
				msgContent = "isn't this amazing?? i'm gonna be trained by a literal expert o_o";
			}
			if (replyis == 1)
			{
				msgContent = "oh what?? " + mname + " what's wrong?? i thought you'd love this";
				if (love <= 3f)
				{
					modifier = true;
				}
			}
			if (replyis == 2)
			{
				if (love > 3f)
				{
					msgContent = "I know!! How lucky are we!!";
				}
				if (love <= 3f)
				{
					msgContent = "I know!! How lucky is this!!";
					modifier = true;
				}
			}
			sender = pname;
			replies = false;
			break;
		case "80":
			msgContent = "Is this the best valentines day or what!!!";
			if (replyis == 1)
			{
				msgContent = "baby please dont feel bad!! Remember I'm doing this for you. Plus " + bname + " says I can't get pregnant from a " + mobname + ". its totally safe!";
			}
			if (replyis == 2)
			{
				if (love > 3f)
				{
					msgContent = "he's going to show me basically everything to do with sex!! im gonna be like a sex EXPERT by the time you get here :))";
				}
				if (love <= 3f)
				{
					msgContent = "he's going to show me basically everything to do with sex!! im gonna be like a sex EXPERT after this :))";
				}
			}
			break;
		case "81":
			if (replyis == 0)
			{
				msgContent = "Hello? Get excited babe!! this is good!!";
			}
			if (replyis == 1)
			{
				msgContent = "Besides, im here in his castle and everything, so i think now's the perfect time to learn. And then you and I can have proper sex while its still valentines day! yay!!";
			}
			if (replyis == 2)
			{
				if (love > 3f)
				{
					msgContent = "You are excited, arent you?";
				}
				if (love <= 3f)
				{
					msgContent = "You are excited, arent you?";
				}
			}
			break;
		case "82":
			senderInbox = senderInboxOptions.Peach;
			msgContent = "is everything ok?";
			if (replyis == 1)
			{
				msgContent = "So you'll be ok wont you? ";
				modifier = true;
			}
			if (replyis == 2)
			{
				if (love > 3f)
				{
					msgContent = "Hello?";
				}
				if (love <= 3f)
				{
					msgContent = "Isn't that what youve always wanted??";
				}
				modifier = true;
			}
			GiftCommunicator.name = "Held";
			reply1 = "I wanted to be your first";
			if (love > 3f)
			{
				reply2 = "He's tricking you to hurt me";
				modifier = true;
			}
			if (love < 4f)
			{
				reply2 = "He's obviously tricking you!";
			}
			replyis = 0;
			sender = pname;
			replies = true;
			replyReady = true;
			replybar.canreply = true;
			messageSendSpeed = sendSpeedBase * 6f;
			sender = pname;
			break;
		case "83":
			senderInbox = senderInboxOptions.Peach;
			GiftCommunicator.name = "sent";
			if (modifier && replyis == 0)
			{
				msgContent = "Listen I hope you're all right... I know this is a bit awkward but it's gonna be soo good for us. I promise. Like if you could hear the things he's telling me right now you'd understand. He truly wants to help our relationship. You just need to trust in this <3";
			}
			if (love > 3f)
			{
				if (replyis == 1)
				{
					msgContent = "aww " + mname + ". That's really sweet... <3 But " + bname + "'s being SO generous right now";
				}
				if (replyis == 2)
				{
					msgContent = "Wait really?";
				}
			}
			if (love <= 3f)
			{
				if (!modifier && replyis == 0)
				{
					msgContent = "Ok... just ignore me then.";
				}
				if (replyis == 1)
				{
					msgContent = "Hmm... Did you really...";
				}
				if (replyis == 2)
				{
					msgContent = mname.ToString();
				}
			}
			replies = false;
			sender = pname;
			break;
		case "84":
			replies = false;
			if (love > 3f && replyis == 2)
			{
				senderInbox = senderInboxOptions.Peach;
				PurityMinus();
				msgContent = "Omg you're right ;_; That makes so much sense";
				replies = false;
				sender = pname;
			}
			else
			{
				senderInbox = senderInboxOptions.Bowser;
				sender = bname;
				vidUsed = "front hj";
			}
			break;
		case "85":
			senderInbox = senderInboxOptions.Peach;
			replies = false;
			if (modifier && replyis == 0)
			{
				msgContent = "I know I've never been that excited about sex before, but since talking with him tonight, I'm feeling REALLY into it. He's told me about things I never even knew were possible. Like have you heard an ''orgasm''?? It sounds like falling in love all over again! Maybe better...";
			}
			if (replyis == 1)
			{
				msgContent = "I know this is a bit awkward but it's gonna be soo good for us. I promise. Like if you could hear the things he's telling me right now you'd understand. He truly wants to help our relationship. You just need to trust in this <3";
			}
			if (love > 3f)
			{
				if (replyis == 2)
				{
					PurityMinus();
					msgContent = "I'M SOO DUMB of course this whole thing was a trick!! I'm getting out of here right now!!";
				}
				replies = false;
			}
			if (love <= 3f)
			{
				if (replyis == 0 && !modifier)
				{
					msgContent = "I'm actually trying to do something GOOD for our relationship, something that you've ALWAYS wanted me to learn for you, and now you just dont even wanna respond?";
				}
				if (replyis == 1)
				{
					msgContent = "Cause me and " + bname + " feel like you just wanted to be the first to attain me. So you could feel like a winner. ";
				}
				if (replyis == 2)
				{
					msgContent = "Youre treating me like I'm so naive. ";
				}
			}
			break;
		case "86":
			senderInbox = senderInboxOptions.Peach;
			if (modifier && replyis == 0)
			{
				msgContent = "I learned girls can have orgasms too. And when we do, we feel this icy fire pulsing through our WHOLE bodies. Our mind goes NUMB and we feel nothing but pleasure... And you NEVER forget it. It's life changing <3 ";
			}
			if (love > 3f)
			{
				if (replyis == 1)
				{
					msgContent = "He's opened my eyes to how good sex can be, and I'm SO excited. I want to experience it all with you. But I know it's always awkward the first time. I just don't know enough about this stuff, and I don't want it to be awkward. ";
				}
				if (replyis == 2)
				{
					PurityMinus();
					msgContent = "oh my god " + mname + " I tried to leave just then and he chained me up Q_Q I'm so sorry";
					StoryPath = 2;
					nextmsg = 0;
					sender = pname;
				}
			}
			if (love <= 3f)
			{
				if (replyis == 0 && !modifier)
				{
					msgContent = "You know, I've always felt that the key to a good relationship is communication. especially a sexual relationship. So maybe that's why I've never felt comfortable having sex with you.";
				}
				if (replyis == 1)
				{
					msgContent = "But i'm not an object to be attained. I'm a full autonomous person.";
					LoveMinus();
				}
				if (replyis == 2)
				{
					msgContent = "I feel like this whole time you've been worrying about me and " + bname + ", like I don't know how to judge someone for myself. I don't need you to protect me from every little thing. It's like our whole relationship revolves around you saving me. It's too much.";
				}
			}
			sender = pname;
			break;
		case "87":
			senderInbox = senderInboxOptions.Bowser;
			vidUsed = "tit fuck";
			sender = bname;
			break;
		case "88":
			senderInbox = senderInboxOptions.Peach;
			dtbs.scenario = "about to fuck";
			if (modifier && replyis == 0)
			{
				msgContent = "It feels like a light has been turned on inside me, and I want to experience all of this with you. But this is the best thing for our future. I know it's always awkward the first time. just don't know enough about this stuff, and I don't want to ruin our night.";
			}
			if (love > 3f)
			{
				if (replyis == 1)
				{
					msgContent = "Besides... he's being really kind by offering this to us. I can't just turn someone down like that :( And I know it hurts now but imagine how sad " + bname + " would feel if we turned him down :(";
				}
				_ = replyis;
				_ = 2;
			}
			if (love <= 3f)
			{
				if (replyis == 0 && !modifier)
				{
					msgContent = "But that's fine. If you wanna just ignore me then be my guest. At least " + bname + " listens to me.";
					LoveMinus();
				}
				if (replyis == 1)
				{
					msgContent = "I can make my own decisions without a man choosing for me. And " + bname + " agrees.";
				}
				if (replyis == 2)
				{
					msgContent = "Just because you met me on a rescue, when I needed your help, doesn't mean I'm gonna always be a helpless damsel for you to defend.  And now that I'm actually getting along with " + bname + ", and I finally don't need a hero, you can't handle it?";
					LoveMinus();
				}
			}
			break;
		case "89":
			msgContent = "Anyway. I'm gonna do this really quick";
			if (modifier && replyis == 0)
			{
				msgContent = " I want our first time to be perfect " + mname + ", so I've got to learn this now.  I'm sure you of all people understand. So wish me luck ok! And please don't be mad. I'll be online with you the whole time, and then once you're here, I'll finally be able to do it with you, as a new woman <3";
			}
			if (love > 3f)
			{
				msgContent = "I need to do this. And I'm sure you of all people understand. So wish me luck ok! And please don't be mad. I'll be online with you the whole time. And after this, I'll be all yours, forever <3";
			}
			if (love <= 3f)
			{
				msgContent = "Anyway You'll be fine. It's not the end of the world. We're doing all this for you anyway, so please cheer up and try to see the positive babe";
			}
			sender = pname;
			break;
		case "90":
			senderInbox = senderInboxOptions.Peach;
			if (love >= 4f)
			{
				msgContent = "It's time to start now... I LOVE YOU... Bye <3";
			}
			if (love <= 3f)
			{
				msgContent = "Oh, time to start now. Wish me luck!!";
			}
			GiftCommunicator.name = "Held";
			reply1 = "I love you...";
			reply2 = "We were meant to do this together";
			sender = pname;
			replies = true;
			replyReady = true;
			replybar.canreply = true;
			replyis = 0;
			sender = pname;
			replyis = 0;
			sender = pname;
			messageSendSpeed = sendSpeedBase * 6f;
			break;
		case "92":
			GiftCommunicator.name = "sent";
			senderInbox = senderInboxOptions.Peach;
			msgContent = "the ''before'' photo. lol!";
			sender = pname;
			replies = false;
			break;
		case "91":
			vidContent = "your last pic of me as a virgin :3";
			vidUsed = "peach and bowser2";
			replies = false;
			sender = pname;
			messageSendSpeed = sendSpeedBase * 2f;
			break;
		case "93":
			vidUsed = "upside down";
			vidContent = "hey you finally get to see me naked! so theres no way you can complain now. OK?? ;P";
			sender = pname;
			replies = false;
			break;
		case "94":
			vidContent = "He's licking my ''pussy''. So cute! (=^w^=)";
			messageSendSpeed = sendSpeedBase * 2f;
			vidUsed = "b lick p joy";
			sender = pname;
			break;
		case "95":
			msgContent = "ahhh this is actually kinda nice! get excited!";
			sender = pname;
			break;
		case "96":
			vidContent = "yeahhh i toottallly see why you wanted this now x3";
			vidUsed = "Fucking nearly joy";
			sender = pname;
			break;
		case "97":
			senderInbox = senderInboxOptions.Peach;
			msgContent = "this is so funny! i cant believe im doing this with " + bname + " of all people";
			messageSendSpeed = sendSpeedBase * 2f;
			sender = pname;
			break;
		case "98":
			senderInbox = senderInboxOptions.Bowser;
			Bowserstories.Add("missionary 1");
			Bowserstorycontent.Add("She looks so cute like this... ");
			BowserstoryTime.Add(clock.bgclock);
			vidUsed = "missionary rub 1";
			sender = bname;
			break;
		case "99":
			senderInbox = senderInboxOptions.Peach;
			msgContent = mname + ". He put it in o_o";
			sender = pname;
			break;
		case "100":
			senderInbox = senderInboxOptions.Bowser;
			vidUsed = "front pop cherry";
			vidContent = "Thought you might like to see the moment";
			sender = bname;
			break;
		case "101":
			senderInbox = senderInboxOptions.Peach;
			vidContent = mname + " this feels amazing!! we have to try this!!";
			vidUsed = "leaning sex joy";
			messageSendSpeed = sendSpeedBase * 4f;
			sender = pname;
			break;
		case "102":
			Bowserstories.Add("peach riding grinding joy");
			Bowserstorycontent.Add("She still thinks this is for " + mname);
			messageSendSpeed = sendSpeedBase * 2f;
			BowserstoryTime.Add(clock.bgclock);
			dtbs.scenario = "fucking";
			vidContent = " he's making my whole mind just MELT";
			vidUsed = "fuck on bed side";
			vidUsed = "doggy face bowser";
			sender = pname;
			break;
		case "103":
			msgContent = "i feel like he actually really wanted this?? HAHA";
			sender = pname;
			break;
		case "104":
			msgContent = "like he doesnt just feel like a teacher yknow??";
			sender = pname;
			break;
		case "105":
			vidContent = "ughhh omg this position";
			vidUsed = "peach riding grinding joy";
			messageSendSpeed = sendSpeedBase * 4f;
			sender = pname;
			break;
		case "106":
			msgContent = "he's like a really good partner i guess? we're like in sync";
			sender = pname;
			break;
		case "107":
			senderInbox = senderInboxOptions.Peach;
			msgContent = "idk maybe its not always this good :P he's just excited";
			sender = pname;
			break;
		case "108":
			sender = pname;
			vidUsed = "crouched Penetrate Thrust";
			break;
		case "109":
			msgContent = "btw thats one of his minions helping us film. But dw, it's just a lowly minion :p My subjects see me naked all the time too ";
			sender = pname;
			messageSendSpeed = sendSpeedBase * 2f;
			Bowserstories.Add("Fucking in Peachs Castle");
			messageSendSpeed = sendSpeedBase * 2f;
			BowserstoryTime.Add(clock.bgclock);
			break;
		case "110":
			msgContent = "heyy, he says he wants make me cum now. i',m gonna just try that <3";
			break;
		case "111":
			msgContent = "fuckkk sex is SO. GOOD. wow ";
			sender = pname;
			break;
		case "112":
			senderInbox = senderInboxOptions.Bowser;
			msgContent = "Word of advice...";
			sender = bname;
			break;
		case "113":
			senderInbox = senderInboxOptions.Peach;
			msgContent = "im so glad im trying it ;_; this is like life changuing rn";
			sender = pname;
			break;
		case "114":
			senderInbox = senderInboxOptions.Bowser;
			vidContent = "She likes it ROUGH!";
			vidUsed = "lariat choke";
			sender = bname;
			break;
		case "115":
			senderInbox = senderInboxOptions.Peach;
			msgContent = "Im losing my MIND OMGG";
			sender = pname;
			ShowNameAndTime = true;
			break;
		case "116":
			vidUsed = "dick in fg3";
			msgContent = "THIS IS ECSTASY";
			sender = pname;
			break;
		case "117":
			vidContent = "YESSS " + mname + " OMGOMG OMG";
			vidUsed = "clap ass 1";
			sender = pname;
			messageSendSpeed = sendSpeedBase * 4f;
			break;
		case "118":
			msgContent = "MY WHOLEE BODY JUST UGHHHH";
			sender = pname;
			break;
		case "119":
			senderInbox = senderInboxOptions.Peach;
			vidUsed = "date3";
			vidContent = "The day I realized I loved you.";
			setMessageTime = "03:32";
			setElapsed = 11000;
			sender = pname;
			break;
		case "120":
			vidUsed = "date4";
			vidContent = "You're everything I've been searching for.";
			setMessageTime = "03:34";
			setElapsed = 11000;
			break;
		case "121":
			msgContent = "HE'S FUCKING MEE";
			setMessageTime = "";
			setElapsed = 0;
			sender = pname;
			break;
		case "122":
			vidContent = "MY WHOLE HEART FEELS FUCKING ELECTRICC!!";
			vidUsed = "side-view fuck";
			PlayerPrefs.SetString("Unlock", PlayerPrefs.GetString("Unlock").Substring(0, 11) + "1" + PlayerPrefs.GetString("Unlock").Substring(12));
			sender = pname;
			sender = pname;
			messageSendSpeed = sendSpeedBase * 4f;
			break;
		case "123":
			PlayableAsset = PlayableAssetList[6];
			isTimeLineAnim = true;
			PlayerPrefs.SetString("Unlock", PlayerPrefs.GetString("Unlock").Substring(0, 18) + "1" + PlayerPrefs.GetString("Unlock").Substring(19));
			sender = pname;
			sender = pname;
			messageSendSpeed = sendSpeedBase * 4f;
			break;
		case "124":
			msgContent = (mname + mnamelastletter + mnamelastletter + mnamelastletter).ToString();
			sender = pname;
			messageSendSpeed = sendSpeedBase * 2f;
			break;
		case "125":
			senderInbox = senderInboxOptions.Peach;
			PlayableAsset = PlayableAssetList[0];
			isTimeLineAnim = true;
			messageSendSpeed = sendSpeedBase * 10f;
			sender = pname;
			break;
		case "126":
			senderInbox = senderInboxOptions.Peach;
			PlayableAsset = PlayableAssetList[2];
			isTimeLineAnim = true;
			messageSendSpeed = sendSpeedBase * 10f;
			sender = pname;
			break;
		case "127":
			senderInbox = senderInboxOptions.Peach;
			msgContent = "OMG I just came soo hard...";
			messageSendSpeed = sendSpeedBase * 2f;
			sender = pname;
			isTimeLineAnim = false;
			break;
		case "128":
			senderInbox = senderInboxOptions.Peach;
			PlayableAsset = PlayableAssetList[3];
			messageSendSpeed = sendSpeedBase * 10f;
			isTimeLineAnim = true;
			sender = pname;
			PlayerPrefs.SetString("Unlock", PlayerPrefs.GetString("Unlock").Substring(0, 18) + "1" + PlayerPrefs.GetString("Unlock").Substring(19));
			break;
		case "129":
			senderInbox = senderInboxOptions.Peach;
			msgContent = "that was SO good omg...";
			sender = pname;
			messageSendSpeed = sendSpeedBase * 4f;
			break;
		case "130":
			msgContent = "im finally not a virgin anymore :o  :))";
			sender = pname;
			break;
		case "131":
			msgContent = "hehe OMG you're the best... thanks so much for letting me do that <3";
			sender = pname;
			break;
		case "132":
			msgContent = "oh whoops it finally sent those old messages from this morning.";
			sender = pname;
			messageSendSpeed = sendSpeedBase * 4f;
			break;
		case "133":
			msgContent = "anyway he says i have to be careful with you for tonight";
			sender = pname;
			break;
		case "134":
			msgContent = "so if you do get here im gonna just be with him ok?";
			sender = pname;
			break;
		case "135":
			msgContent = "cause if i fuck a koopa and then fuck you it might give you some kind of infection";
			sender = pname;
			break;
		case "136":
			msgContent = "hello?";
			sender = pname;
			messageSendSpeed = sendSpeedBase * 4f;
			break;
		case "137":
			msgContent = "sorry about our plansss";
			sender = pname;
			break;
		case "138":
			msgContent = "we might go fuck a bit more. bye " + mname + "!!";
			sender = pname;
			break;
		case "139":
			msgContent = "hope youre ok";
			sender = pname;
			messageSendSpeed = sendSpeedBase * 4f;
			break;
		case "140":
			msgContent = "-Peach is offline-";
			sender = "Notification";
			ShowNameAndTime = true;
			break;
		case "141":
			ShowNameAndTime = true;
			msgContent = "That's it for now. Consider supporting me for more like this.";
			StoryPath = 5;
			nextmsg = 0;
			sender = "DryboneX";
			break;
		case "142":
			StoryPath = 5;
			nextmsg = 0;
			msgContent = " ";
			break;
		}
	}

	public void PathB()
	{
		msgContent = "";
		vidContent = "";
		vidUsed = "";
		string text = nextMsgName;
		if (text == null)
		{
			return;
		}
		switch (text)
		{
		case "0":
			senderInbox = senderInboxOptions.Peach;
			ShowNameAndTime = true;
			msgContent = "oh my god " + mname + " you were right. he kidnapped me Q_Q I'm so sorry";
			sender = pname;
			messageSendSpeed = sendSpeedBase * 4f;
			break;
		case "1":
			vidUsed = "3 in jail";
			vidContent = "I really need help! this wasnt how our special night was supposed to go... please save me";
			sender = pname;
			break;
		case "2":
			ShowNameAndTime = true;
			msgContent = "at least I've still got my phone, so I can message you. I'll send you lots of updates so you know I'm ok";
			sender = pname;
			break;
		case "3":
			msgContent = bname + "s started acting really weird since the picnic. he keeps taking photos of me and sending them to my inbox";
			sender = pname;
			messageSendSpeed = sendSpeedBase * 4f;
			break;
		case "4":
			msgContent = "you dont have him as a contact do you? i'll just forward you them. it might help.";
			sender = pname;
			break;
		case "5":
			ForceSendName = true;
			vidContent = "got her. valentines is ON";
			vidUsed = "perv1";
			dtbs.scenario = "shared drunk";
			Bowserstories.Add("perv1");
			Bowserstorycontent.Add("got her. valentines is ON");
			BowserstoryTime.Add(clock.bgclock);
			sender = bname + " >  " + pname;
			dtbs.scenario = "naive at castle";
			break;
		case "6":
			ForceSendName = true;
			vidContent = "prepare to screenshot";
			vidUsed = "perv 2";
			Bowserstories.Add("perv 2");
			Bowserstorycontent.Add("prepare to screenshot");
			BowserstoryTime.Add(clock.bgclock);
			sender = bname + " >  " + pname;
			break;
		case "7":
			ShowNameAndTime = true;
			msgContent = "aren't they so weird? why is he sending me these?";
			sender = pname;
			break;
		case "8":
			msgContent = "oh hes coming BRB";
			sender = pname;
			messageSendSpeed = sendSpeedBase * 4f;
			break;
		case "9":
			msgContent = "ewww " + mname + " he keeps trying to kiss me!!";
			sender = pname;
			break;
		case "10":
			senderInbox = senderInboxOptions.Peach;
			vidUsed = "kidnapped 0";
			sender = bname + " >  " + pname;
			Bowserstories.Add("kidnapped 0");
			BowserstoryTime.Add(clock.bgclock);
			dtbs.scenario = "public kiss";
			break;
		case "11":
			ShowNameAndTime = true;
			msgContent = "please save me quick this is so weird";
			sender = pname;
			break;
		case "12":
			msgContent = "ugh he's licking me everywhere :(";
			sender = pname;
			break;
		case "13":
			msgContent = "oh my god i think he wants to do more than kiss...";
			sender = pname;
			break;
		case "14":
			vidUsed = "kidnapped 2";
			sender = bname + " >  " + pname;
			messageSendSpeed = sendSpeedBase * 2f;
			Bowserstories.Add("kidnapped 2");
			BowserstoryTime.Add(clock.bgclock);
			break;
		case "15":
			ShowNameAndTime = true;
			msgContent = "hey I need to show you something. please dont be mad";
			sender = pname;
			messageSendSpeed = sendSpeedBase * 2f;
			break;
		case "16":
			vidUsed = "b lick p";
			vidUsed = "b lick p";
			sender = bname + " >  " + pname;
			messageSendSpeed = sendSpeedBase * 2f;
			break;
		case "17":
			ShowNameAndTime = true;
			msgContent = "this is what's happening :( i dont know how to stop him";
			sender = pname;
			messageSendSpeed = sendSpeedBase * 2f;
			break;
		case "18":
			msgContent = "oops he saw me texting you :( im so sorry";
			sender = pname;
			messageSendSpeed = sendSpeedBase * 2f;
			break;
		case "19":
			msgContent = "now he knows youre coming and hes gonna try to make you pay";
			sender = pname;
			break;
		case "20":
			senderInbox = senderInboxOptions.Bowser;
			vidUsed = "in chains 3";
			sender = bname;
			vidContent = "Your girl is sweet and innocent. It's time someone fixed that!";
			break;
		case "21":
			senderInbox = senderInboxOptions.Peach;
			ShowNameAndTime = true;
			if (mngr.Mode != 4)
			{
				msgContent = "sorryy he made me give him your contact. please dont read his messages just ignore him!!";
				BowserContactpublic.SetActive(value: true);
				BowserContact.SetActive(value: true);
			}
			else
			{
				msgContent = "sorryy he's sending snaps to you too. If you have his contact, please dont read his messages, just ignore him!!";
			}
			sender = pname;
			break;
		case "22":
			senderInbox = senderInboxOptions.Bowser;
			vidUsed = "first cock";
			sender = bname;
			vidContent = "Her first time seeing cock! Soon we'll all cherish this photo...";
			break;
		case "23":
			vidUsed = "bj side 1";
			vidContent = "She's holding on for you. Don't let this sweet girl down...";
			sender = bname;
			break;
		case "24":
			vidUsed = "bj side 3";
			vidContent = "She's tough... no wonder nobody's popped her yet";
			sender = bname;
			break;
		case "25":
			PlayerPrefs.SetString("Unlock", PlayerPrefs.GetString("Unlock").Substring(0, 12) + "1" + PlayerPrefs.GetString("Unlock").Substring(13));
			ShowNameAndTime = true;
			msgContent = "I'm giving her a rest. But I'll be back...";
			sender = bname;
			break;
		case "26":
			senderInbox = senderInboxOptions.Peach;
			ShowNameAndTime = true;
			msgContent = "HEY are you still there? sorry i was a bit busy with " + bname;
			sender = pname;
			break;
		case "27":
			msgContent = "but please come soon :( he's making me do some WEIRD things.";
			sender = pname;
			replyis = 0;
			break;
		case "28":
			msgContent = "you didnt look at his photos did you?";
			messageSendSpeed = sendSpeedBase * 6f;
			sender = pname;
			replies = true;
			replybar.canreply = true;
			replyReady = true;
			GiftCommunicator.name = "Held";
			reply1 = "Yes I did";
			reply2 = "Nope, I didn't";
			waitmode = 2;
			break;
		case "29":
			replies = false;
			replybar.canreply = false;
			replyReady = false;
			waitmode = 1;
			GiftCommunicator.name = "sent";
			if (replyis == 0)
			{
				msgContent = "why won't you respond to me?";
				LoveMinus();
			}
			if (replyis == 1)
			{
				ShowNameAndTime = true;
				msgContent = "HEY! I trusted you not to look at them :(";
				PurityMinus();
			}
			if (replyis == 2)
			{
				ShowNameAndTime = true;
				msgContent = "oh okie! if he texts you dont open it! just ignore him he's not worth it :)";
			}
			messageSendSpeed = sendSpeedBase * 4f;
			sender = pname;
			break;
		case "30":
			if (replyis == 1)
			{
				msgContent = "i was supposed to be your sweet little princess...";
			}
			if (replyis == 2)
			{
				msgContent = "and remember im still your sweet little princess ok? just come quick";
			}
			sender = pname;
			messageSendSpeed = sendSpeedBase * 4f;
			break;
		case "31":
			messageSendSpeed = sendSpeedBase * 4f;
			if (innocence > 3f)
			{
				msgContent = "oh " + bname + "'s back. he's taking me to his room now";
			}
			if (innocence < 4f)
			{
				msgContent = "sorry  " + bname + "'s back! i think i have to go to his room now";
			}
			break;
		case "32":
			sender = bname;
			senderInbox = senderInboxOptions.Bowser;
			vidUsed = "nearly titfucking";
			vidContent = "She wanted to talk to you, so I gave back her phone. But it won't come cheap";
			break;
		case "33":
			senderInbox = senderInboxOptions.Bowser;
			if (innocence > 3f)
			{
				vidUsed = "tit fuck on ground";
				vidContent = "She said the dungeon was too cold, so I brought her inside to warm up.";
			}
			if (innocence < 4f)
			{
				vidUsed = "tit fuck on ground tongue";
				vidContent = "She's starting to learn to co-operate!";
			}
			sender = bname;
			messageSendSpeed = sendSpeedBase * 4f;
			break;
		case "34":
			senderInbox = senderInboxOptions.Peach;
			ShowNameAndTime = true;
			sender = pname;
			if (innocence < 4f)
			{
				msgContent = "Is he still spamming you with pictures? we're not even doing anything... maybe block him.";
			}
			if (innocence > 3f)
			{
				msgContent = "he says hes just getting me to help relieve his stress, dont worry too much";
			}
			break;
		case "35":
			senderInbox = senderInboxOptions.Bowser;
			if (innocence > 3f)
			{
				vidUsed = "blowjob photo 2";
				vidContent = "She's getting used to it, but a little camera shy.";
			}
			if (innocence < 4f)
			{
				vidUsed = "blowjob photo";
				vidContent = "I got her kneeling for me";
			}
			sender = bname;
			break;
		case "36":
			vidUsed = "blowjob start";
			vidContent = "You were too slow!";
			messageSendSpeed = sendSpeedBase * 4f;
			sender = bname;
			break;
		case "37":
			if (innocence > 3f)
			{
				vidUsed = "blowjob long pump";
				vidContent = "Poor girl still won't suck without me forcing her.";
				PlayerPrefs.SetString("Unlock", PlayerPrefs.GetString("Unlock").Substring(0, 13) + "1" + PlayerPrefs.GetString("Unlock").Substring(14));
			}
			if (innocence < 4f)
			{
				vidUsed = "blowjob long quick";
				vidContent = "She's a fast learner";
				PlayerPrefs.SetString("Unlock", PlayerPrefs.GetString("Unlock").Substring(0, 14) + "1" + PlayerPrefs.GetString("Unlock").Substring(15));
			}
			sender = bname;
			messageSendSpeed = sendSpeedBase * 4f;
			break;
		case "38":
			PlayableAsset = PlayableAssetList[4];
			isTimeLineAnim = true;
			vidContent = "Next time you see her face, think of me!";
			sender = bname;
			PurityMinus();
			messageSendSpeed = sendSpeedBase * 4f;
			dtbs.scenario = "blowjob";
			break;
		case "39":
			ShowNameAndTime = true;
			msgContent = "Thanks for letting me use her, I needed that!";
			sender = bname;
			messageSendSpeed = sendSpeedBase * 2f;
			break;
		case "40":
			msgContent = "I'll let you two chat while I go prepare for round 2. You're welcome!";
			sender = bname;
			messageSendSpeed = sendSpeedBase * 2f;
			break;
		case "41":
			senderInbox = senderInboxOptions.Peach;
			ShowNameAndTime = true;
			if (innocence >= 3f)
			{
				msgContent = "Hey " + mname + "... " + bname + " just made me do something really gross";
			}
			if (innocence < 3f)
			{
				msgContent = "Hey so... I'm guessing you saw the video" + bname + " made...";
			}
			messageSendSpeed = sendSpeedBase * 4f;
			sender = pname;
			break;
		case "42":
			if (innocence >= 3f)
			{
				msgContent = "He kept sticking that big thing in my mouth, and made me suck it and suck it. i feel really dirty :(";
			}
			if (innocence < 3f)
			{
				msgContent = "I know it looked really weird and gross, but he said everybody does it. its called a blowjob.";
			}
			sender = pname;
			break;
		case "43":
			replyis = 0;
			vidUsed = "cum photo";
			if (innocence >= 3f)
			{
				vidContent = "I'm covered in this weird gunk now... is it dangerous?";
			}
			if (innocence < 3f)
			{
				vidContent = "Look at all the gunk he squirted on me... it smells really strong";
			}
			sender = pname;
			PlayerPrefs.SetString("Unlock", PlayerPrefs.GetString("Unlock").Substring(0, 15) + "1" + PlayerPrefs.GetString("Unlock").Substring(16));
			break;
		case "44":
			ShowNameAndTime = true;
			msgContent = "But " + bname + " said you would probably like seeing that... is that true... do you really like watching me suck that thing?";
			replies = true;
			replybar.canreply = true;
			replyReady = true;
			GiftCommunicator.name = "Held";
			reply1 = "Yes I do";
			reply2 = "No, I don't";
			waitmode = 2;
			messageSendSpeed = sendSpeedBase * 6f;
			sender = pname;
			break;
		case "45":
			replies = false;
			replybar.canreply = false;
			replyReady = false;
			waitmode = 1;
			GiftCommunicator.name = "sent";
			if (replyis == 0)
			{
				replybar.canreply = false;
				if (innocence >= 3f)
				{
					msgContent = "I really hope not... ";
				}
				if (innocence < 3f)
				{
					msgContent = "Wellll, hopefully you're ok with it...";
				}
			}
			if (replyis == 1)
			{
				ShowNameAndTime = true;
				if (innocence >= 3f)
				{
					msgContent = "What";
				}
				if (innocence < 3f)
				{
					msgContent = "Oh. So... you actually don't mind it?";
				}
			}
			if (replyis == 2)
			{
				ShowNameAndTime = true;
				if (innocence >= 3f)
				{
					msgContent = "He tricked me! I feel so stupid. sorry... i only did it cause he said you wouldnt mind :(";
				}
				if (innocence < 3f)
				{
					msgContent = "I'm sorry you have to see this, but I don't think you have much choice... He said it's only going to get worse when he comes back";
				}
			}
			sender = pname;
			messageSendSpeed = sendSpeedBase * 4f;
			break;
		case "46":
			replybar.canreply = false;
			if (replyis == 0)
			{
				if (innocence >= 3f)
				{
					msgContent = "the thought of that made me feel kind of weird about you :/";
					LoveMinus();
				}
				if (innocence < 3f)
				{
					msgContent = "I think he's going to make me do a lot more when he gets back.";
				}
			}
			if (replyis == 1)
			{
				msgContent = "I can't believe you actually enjoy seeing me being degraded like that. I thought you loved me";
				LoveMinus();
				if (innocence < 3f)
				{
					msgContent = "I'm so glad! " + bname + " wants me to do more stuff to him when he gets back. Maybe I'll do it, just for you!";
				}
			}
			if (replyis == 2)
			{
				msgContent = "Please don't hate me :( I really need you right now";
				if (innocence < 3f)
				{
					msgContent = "I think it might be better to just try enjoy it... that's what I do.";
					PurityMinus();
				}
			}
			sender = pname;
			messageSendSpeed = sendSpeedBase * 4f;
			break;
		case "47":
			messageSendSpeed = sendSpeedBase * 4f;
			if (innocence < 3f || replyis == 1 || replyis == 0)
			{
				msgContent = "wait brb";
			}
			else
			{
				msgContent = "omg wait brb";
			}
			sender = pname;
			break;
		case "48":
			senderInbox = senderInboxOptions.Bowser;
			vidContent = "She might not be able to reply for a while. Sorry!";
			vidUsed = "peach and bowser1";
			messageSendSpeed = sendSpeedBase * 4f;
			sender = bname;
			break;
		case "49":
			if (innocence < 2f)
			{
				vidUsed = "fucking 1";
			}
			else
			{
				vidUsed = "Fucking nearly version2";
			}
			messageSendSpeed = sendSpeedBase * 2f;
			vidContent = "Guess what we're doing next...";
			sender = bname;
			break;
		case "50":
			vidUsed = "dick in fg 1";
			messageSendSpeed = sendSpeedBase * 2f;
			vidContent = "this is it " + mname + ". she's about to be mine";
			sender = bname;
			break;
		case "51":
			senderInbox = senderInboxOptions.Peach;
			ShowNameAndTime = true;
			sender = pname;
			msgContent = "im so sorry... he put it in. please don't watch his next message";
			break;
		case "52":
			senderInbox = senderInboxOptions.Bowser;
			vidUsed = "dick in fg2";
			vidContent = "I win. Thanks for playing!";
			PurityMinus();
			sender = bname;
			break;
		case "53":
			vidUsed = "fuck on bed side";
			sender = bname;
			vidContent = "";
			break;
		case "54":
			senderInbox = senderInboxOptions.Peach;
			ShowNameAndTime = true;
			msgContent = "don't hate me... he's forcing me to do this";
			sender = pname;
			messageSendSpeed = sendSpeedBase * 4f;
			break;
		case "55":
			senderInbox = senderInboxOptions.Bowser;
			vidUsed = "leaning sex";
			messageSendSpeed = sendSpeedBase * 4f;
			sender = bname;
			break;
		case "56":
			senderInbox = senderInboxOptions.Peach;
			ShowNameAndTime = true;
			msgContent = bname + " squirted gunk inside me. am I gonna get pregnant now..?";
			sender = pname;
			break;
		case "57":
			vidUsed = "doggy face bowser";
			PurityMinus();
			sender = pname;
			vidContent = "this is whats happening right now. sorryy...";
			messageSendSpeed = sendSpeedBase * 4f;
			dtbs.scenario = "fucking";
			break;
		case "58":
			ShowNameAndTime = true;
			msgContent = "Oh, good news. " + bname + " said I can't get pregnant from a " + mobname + " :)";
			sender = pname;
			break;
		case "59":
			msgContent = "and he's stretched me out so it doesn't hurt as much anymore! yay";
			sender = pname;
			break;
		case "60":
			senderInbox = senderInboxOptions.Bowser;
			vidUsed = "lariat2";
			messageSendSpeed = sendSpeedBase * 4f;
			sender = bname;
			break;
		case "61":
			ShowNameAndTime = true;
			sender = bname;
			msgContent = "I can and will get her pregnant. But she doesn't need to know that!";
			break;
		case "62":
			vidUsed = "choking bj";
			messageSendSpeed = sendSpeedBase * 4f;
			sender = bname;
			break;
		case "63":
			senderInbox = senderInboxOptions.Peach;
			ShowNameAndTime = true;
			msgContent = "i know that last one looked scary, but don't worry. its kinda fun in an intense way!";
			sender = pname;
			break;
		case "64":
			senderInbox = senderInboxOptions.Bowser;
			vidUsed = "footjob1";
			messageSendSpeed = sendSpeedBase * 4f;
			sender = bname;
			break;
		case "65":
			senderInbox = senderInboxOptions.Peach;
			ShowNameAndTime = true;
			if (love >= 2f)
			{
				msgContent = "don't feel too bad for me :( im kind of getting used to it";
			}
			else if (innocence >= 2f)
			{
				msgContent = "its actually really fun... we should try it once you save me!";
			}
			else
			{
				msgContent = "this is really intense! you should try it with somebody!!";
			}
			sender = pname;
			break;
		case "66":
			senderInbox = senderInboxOptions.Bowser;
			vidUsed = "titfuck service";
			messageSendSpeed = sendSpeedBase * 4f;
			sender = bname;
			break;
		case "67":
			vidUsed = "peach riding";
			messageSendSpeed = sendSpeedBase * 4f;
			vidContent = "She's really starting to get it";
			sender = bname;
			break;
		case "68":
			senderInbox = senderInboxOptions.Peach;
			ShowNameAndTime = true;
			msgContent = "it's so lucky " + bname + " made me try this haha";
			sender = pname;
			break;
		case "69":
			senderInbox = senderInboxOptions.Bowser;
			vidUsed = "reverse cowgirl";
			messageSendSpeed = sendSpeedBase * 4f;
			LoveMinus();
			sender = bname;
			break;
		case "70":
			vidUsed = "peach riding grinding";
			messageSendSpeed = sendSpeedBase * 4f;
			LoveMinus();
			sender = bname;
			PlayerPrefs.SetString("Unlock", PlayerPrefs.GetString("Unlock").Substring(0, 16) + "1" + PlayerPrefs.GetString("Unlock").Substring(17));
			break;
		case "71":
			vidUsed = "clap ass 1";
			messageSendSpeed = sendSpeedBase * 4f;
			LoveMinus();
			sender = bname;
			break;
		case "72":
			PlayableAsset = PlayableAssetList[6];
			isTimeLineAnim = true;
			messageSendSpeed = sendSpeedBase * 4f;
			sender = bname;
			break;
		case "73":
			senderInbox = senderInboxOptions.Peach;
			PlayableAsset = PlayableAssetList[0];
			messageSendSpeed = sendSpeedBase * 8f;
			isTimeLineAnim = true;
			sender = pname;
			break;
		case "74":
			senderInbox = senderInboxOptions.Peach;
			PlayableAsset = PlayableAssetList[2];
			messageSendSpeed = sendSpeedBase * 8f;
			isTimeLineAnim = true;
			sender = pname;
			break;
		case "75":
			senderInbox = senderInboxOptions.Peach;
			msgContent = "OMG I just came soo hard...";
			isTimeLineAnim = false;
			sender = pname;
			break;
		case "76":
			senderInbox = senderInboxOptions.Peach;
			PlayableAsset = PlayableAssetList[3];
			messageSendSpeed = sendSpeedBase * 8f;
			isTimeLineAnim = true;
			sender = pname;
			PlayerPrefs.SetString("Unlock", PlayerPrefs.GetString("Unlock").Substring(0, 18) + "1" + PlayerPrefs.GetString("Unlock").Substring(19));
			break;
		case "77":
			senderInbox = senderInboxOptions.Peach;
			ShowNameAndTime = true;
			msgContent = "Omg... Bowser said I was really good, and now everybody wants to try me";
			sender = pname;
			messageSendSpeed = sendSpeedBase * 6f;
			break;
		case "78":
			senderInbox = senderInboxOptions.Peach;
			vidUsed = "pinup 1";
			vidContent = "Dawww... they look so cute...";
			sender = pname;
			messageSendSpeed = sendSpeedBase * 3f;
			break;
		case "79":
			senderInbox = senderInboxOptions.Bowser;
			PlayableAsset = PlayableAssetList[5];
			isTimeLineAnim = true;
			sender = bname;
			PlayerPrefs.SetString("Unlock", PlayerPrefs.GetString("Unlock").Substring(0, 17) + "1" + PlayerPrefs.GetString("Unlock").Substring(18));
			break;
		case "80":
			senderInbox = senderInboxOptions.Peach;
			ShowNameAndTime = true;
			if (love >= 1f)
			{
				msgContent = "Hey, I've gotten kind of used to it here, so there's no hurry to save me. I'll talk to you another day!";
			}
			if (love < 1f)
			{
				msgContent = "srry i think im gonna turn my phone off. he wants to go again... byee";
			}
			sender = pname;
			messageSendSpeed = sendSpeedBase * 4f;
			break;
		case "81":
			msgContent = "-Peach is offline-";
			sender = "Notification";
			ShowNameAndTime = true;
			break;
		case "82":
			ShowNameAndTime = true;
			msgContent = "That's it for now. Consider supporting me for more like this.";
			sender = "DryboneX";
			break;
		case "83":
			StoryPath = 5;
			nextmsg = 0;
			msgContent = " ";
			break;
		}
	}

	public void PathC()
	{
		msgContent = "";
		vidContent = "";
		vidUsed = "";
		string text = nextMsgName;
		if (text == null)
		{
			return;
		}
		switch (text)
		{
		case "0":
			senderInbox = senderInboxOptions.Peach;
			dtbs.scenario = "naive at castle";
			replyis = 0;
			ShowNameAndTime = true;
			msgContent = "Hey " + mname + ", I made it to his castle safely...";
			sender = pname;
			break;
		case "1":
			vidContent = "look how much food there is... he made a platter for the three of us";
			sender = pname;
			vidUsed = "so much food";
			break;
		case "2":
			vidContent = "its a bit hot in here but " + bname + " got lots of popsicles";
			vidUsed = "popsicle";
			sender = pname;
			break;
		case "3":
			vidContent = "he's doing my hair to cheer me up";
			vidUsed = "hair play";
			sender = pname;
			break;
		case "4":
			senderInbox = senderInboxOptions.Peach;
			msgContent = "he's being so friendly tonight ...";
			sender = pname;
			GiftCommunicator.name = "Held";
			reply1 = "Your dress..?";
			reply2 = "You're very close";
			sender = pname;
			replies = true;
			replyReady = true;
			replybar.canreply = true;
			replyis = 0;
			messageSendSpeed = sendSpeedBase * 4f;
			waitmode = 2;
			break;
		case "5":
			GiftCommunicator.name = "sent";
			if (replyis == 1)
			{
				msgContent = "yeahh it got a bit hot";
			}
			if (replyis == 2)
			{
				msgContent = "True, I guess we are";
			}
			if (replyis == 0)
			{
				if (pname == "Pepper")
				{
					msgContent = "we're eating peppers filled with sour cream.";
				}
				else
				{
					msgContent = "we're eating peaches filled with cream.";
				}
			}
			sender = pname;
			messageSendSpeed = sendSpeedBase * 2f;
			ShowNameAndTime = true;
			replies = false;
			replyReady = false;
			replybar.canreply = false;
			break;
		case "6":
			if (replyis == 1)
			{
				msgContent = "so lucky he had one of my spare shirts handy";
			}
			if (replyis == 2)
			{
				msgContent = "I've got to understand him as I've... stayed over at his place";
			}
			sender = pname;
			replyis = 0;
			break;
		case "7":
			vidContent = "do you like our matching hair?";
			vidUsed = "hair matching";
			Bowserstorycontent.Add("Think she's drunk yet?");
			BowserstoryTime.Add(clock.bgclock);
			Bowserstories.Add("hair matching 2");
			sender = pname;
			dtbs.scenario = "shared drunk";
			break;
		case "8":
			msgContent = "Bowser usually does silly things like this while I'm here...";
			sender = pname;
			break;
		case "9":
			msgContent = "hey have you played the pocky game?";
			sender = pname;
			break;
		case "10":
			senderInbox = senderInboxOptions.Peach;
			vidContent = "me and " + bname + " play this a lot";
			vidUsed = "pocky1";
			sender = pname;
			messageSendSpeed = sendSpeedBase * 4f;
			GiftCommunicator.name = "Held";
			reply1 = "He's being creepy";
			reply2 = "Enough champagne.";
			sender = pname;
			replies = true;
			replyReady = true;
			replybar.canreply = true;
			replyis = 0;
			messageSendSpeed = sendSpeedBase * 6f;
			waitmode = 2;
			break;
		case "11":
			GiftCommunicator.name = "sent";
			ShowNameAndTime = true;
			if (replyis == 1)
			{
				msgContent = "nooo its ok he's always like this when im here";
			}
			if (replyis == 2)
			{
				msgContent = "sorry! i've started liking it";
			}
			if (replyis == 0)
			{
				msgContent = bname + " won that round, he must have practised";
			}
			sender = pname;
			replies = false;
			replyReady = false;
			replybar.canreply = false;
			replyis = 0;
			break;
		case "12":
			msgContent = "omg he's put me in such a good mood...";
			sender = pname;
			break;
		case "13":
			msgContent = "will you get here soon?";
			sender = pname;
			break;
		case "14":
			msgContent = "I'm gonna have something for you when you arrive...";
			sender = pname;
			break;
		case "15":
			msgContent = bname + "'s showing me some new stuff.";
			sender = pname;
			break;
		case "16":
			msgContent = "ok just so you know, he's teaching me how to kiss better";
			sender = pname;
			messageSendSpeed = sendSpeedBase * 4f;
			reply1 = "Please stop kissing him :(";
			reply2 = "Don't kiss him.";
			GiftCommunicator.name = "Held";
			sender = pname;
			replies = true;
			replyReady = true;
			replybar.canreply = true;
			replyis = 0;
			messageSendSpeed = sendSpeedBase * 6f;
			waitmode = 2;
			break;
		case "17":
			ShowNameAndTime = true;
			GiftCommunicator.name = "sent";
			if (replyis == 0)
			{
				msgContent = "its nothing weird tho its just a little lesson";
			}
			if (replyis == 1)
			{
				msgContent = "Wait... do you still have feelings for me?";
			}
			if (replyis == 2)
			{
				msgContent = "Oh what? wait it's like not a big deal, right";
			}
			sender = pname;
			replies = false;
			replyReady = false;
			replybar.canreply = false;
			break;
		case "18":
			if (replyis == 0)
			{
				msgContent = "I'm learning some tricks for valentines day";
			}
			if (replyis == 1)
			{
				msgContent = "I didn't think you still wanted to see me...";
			}
			if (replyis == 2)
			{
				msgContent = "i just wanted to learn some new stuff for valentines day ";
			}
			sender = pname;
			break;
		case "19":
			if (replyis == 0)
			{
				msgContent = "and then I can use what i learn when I find the one...";
			}
			if (replyis == 1)
			{
				msgContent = "he just wanted to show me some stuff to do on valentines day ";
			}
			if (replyis == 2)
			{
				msgContent = "and he didnt pressure me or anything, i agreed to it ";
			}
			sender = pname;
			break;
		case "20":
			senderInbox = senderInboxOptions.Peach;
			vidContent = "here's what he's teaching me... you might want to learn about this too";
			if (replyis == 1)
			{
				vidContent = "a little look at what I'm learning";
			}
			if (replyis == 1 || replyis == 2)
			{
				vidContent = "dw, it's just little stuff like this";
			}
			vidUsed = "kiss1";
			sender = pname;
			messageSendSpeed = sendSpeedBase * 3f;
			break;
		case "21":
			vidContent = "I'm getting educated by " + bname + " of all people!";
			vidUsed = "kiss 2";
			sender = pname;
			Bowserstories.Add("kiss bowser");
			Bowserstorycontent.Add("She actually let me give her kissing lessons");
			BowserstoryTime.Add(clock.bgclock);
			dtbs.scenario = "public kiss";
			LoveMinus();
			break;
		case "22":
			ShowNameAndTime = true;
			msgContent = "How good did those videos look? I'm told they're what's called a ''french'' kiss";
			replyis = 0;
			sender = pname;
			messageSendSpeed = sendSpeedBase * 2f;
			break;
		case "23":
			msgContent = "By the way me and " + bname + " were talking, and I have something really big to tell you.";
			sender = pname;
			break;
		case "24":
			msgContent = "so um.. i think you were right about the whole blowjob thing. Basically " + bname + " talked to me, and he told me it's not as big a deal as I thought. Most girls actually do it all the time!!";
			PurityMinus();
			sender = pname;
			break;
		case "25":
			msgContent = "I'm sorry I kept saying no when you asked! i guess i was just always told that sexual things were really important, and that i shouldnt give it away lightly";
			sender = pname;
			break;
		case "26":
			senderInbox = senderInboxOptions.Peach;
			msgContent = "Soo " + mname + "... I want to finally have my first blowjob tonight.";
			sender = pname;
			GiftCommunicator.name = "Held";
			reply1 = "I hope you enjoy it";
			reply2 = "We're finally doing this!!";
			sender = pname;
			replies = true;
			replyReady = true;
			replybar.canreply = true;
			replyis = 0;
			messageSendSpeed = sendSpeedBase * 4f;
			break;
		case "27":
			GiftCommunicator.name = "sent";
			ShowNameAndTime = true;
			if (replyis == 1)
			{
				msgContent = "Oh thank you! apparently it's meant to be really pleasurable for me too <3 ";
			}
			if (replyis == 2)
			{
				msgContent = "I'm... still a bit nervous";
			}
			if (replyis == 0)
			{
				msgContent = "i literally CANNOT wait to try it";
			}
			sender = pname;
			replies = false;
			replyReady = false;
			replybar.canreply = false;
			break;
		case "28":
			vidContent = "I can finally have the romantic sexual relationship I always wanted... <3";
			vidUsed = "finally sexual";
			sender = pname;
			replyis = 0;
			break;
		case "29":
			msgContent = "omg my heart is going so fast now.";
			sender = pname;
			break;
		case "30":
			msgContent = "and yes ,to be honest I've always thought about trying it. i just never felt like it was the right time before";
			sender = pname;
			break;
		case "31":
			msgContent = "Ahhh and to think I have " + bname + " to thank for this! He made me realize blowjobs aren't a big deal";
			sender = pname;
			break;
		case "32":
			senderInbox = senderInboxOptions.Peach;
			vidContent = "seee i told you hes not bad... He's really trying to cheer me up! ";
			vidUsed = "finally sexual 2";
			sender = pname;
			PlayerPrefs.SetString("Unlock", PlayerPrefs.GetString("Unlock").Substring(0, 8) + "1" + PlayerPrefs.GetString("Unlock").Substring(9));
			break;
		case "33":
			msgContent = "heheehe im so excited now " + mname + " omg";
			sender = pname;
			break;
		case "34":
			ShowNameAndTime = true;
			msgContent = "oh yeah and I have one last surprise!";
			sender = pname;
			break;
		case "35":
			msgContent = "AHH should I tell you now??? idk";
			messageSendSpeed = sendSpeedBase * 4f;
			sender = pname;
			break;
		case "36":
			msgContent = "OK... soo basically";
			sender = pname;
			break;
		case "37":
			msgContent = "Since it seems I'm already good at kissing, we've decided he's also gonna let me practice my blowjobs on him too";
			sender = pname;
			break;
		case "38":
			senderInbox = senderInboxOptions.Peach;
			msgContent = "sorry i ruined the surprise...";
			GiftCommunicator.name = "Held";
			reply1 = "Don't do it!";
			reply2 = pname + " WHAT?!";
			sender = pname;
			replies = true;
			replyReady = true;
			replybar.canreply = true;
			replyis = 0;
			messageSendSpeed = sendSpeedBase * 6f;
			sender = pname;
			break;
		case "39":
			ShowNameAndTime = true;
			GiftCommunicator.name = "sent";
			if (replyis == 0)
			{
				msgContent = "I'm about to have such a memorable valentine's day";
			}
			if (replyis == 1)
			{
				msgContent = "what? why not?";
				reply1 = "He's tricking you to hurt me";
				reply2 = "You'll ruin our relationship";
				sender = pname;
				replies = true;
				replyReady = true;
				replybar.canreply = true;
				modifier = true;
				replyis = 0;
				messageSendSpeed = sendSpeedBase * 6f;
			}
			if (replyis == 2)
			{
				msgContent = "yep. He really thinks I'll be good at it";
			}
			sender = pname;
			break;
		case "40":
			if (!modifier)
			{
				if (replyis == 0)
				{
					msgContent = bname + "s a bit scary though...";
				}
				if (replyis == 1)
				{
					msgContent = "whats wrong " + mname + " :( should I actually stop?? he won't hurt me... I promise...";
				}
				if (replyis == 2)
				{
					msgContent = "i can't believe it's happening";
				}
			}
			if (modifier)
			{
				if (replyis == 1)
				{
					msgContent = "Wait, you still have feelings for me ???";
				}
				if (replyis == 2)
				{
					msgContent = "How am I ruining the relationship? I thought blowjobs weren't a big deal?";
				}
				if (replyis == 0)
				{
					msgContent = mname + ", it'll be fine... trust me";
					replyis = 1;
					modifier = false;
				}
			}
			sender = pname;
			break;
		case "41":
			if (!modifier)
			{
				if (replyis == 0)
				{
					msgContent = "but its all worth it for me to get experienced with this stuff... It's a princesses duty";
				}
				if (replyis == 1)
				{
					msgContent = "ok I'm so sorry I really dont wanna make you upset :( but I already agreed to the lessons.";
				}
				if (replyis == 2)
				{
					msgContent = "to be honest i was kind of nervous to tell you, but i just think you deserve to be the first one to know... I should tell Rosalina and Daisy too";
				}
			}
			if (modifier)
			{
				if (replyis == 1)
				{
					if (love > 1f)
					{
						msgContent = "Well... I don't want to hurt your feelings on valentines day... and if you think this is a bad idea...";
						PurityMinus();
					}
					else
					{
						msgContent = "You've not really shown them all that much...";
						LoveMinus();
					}
				}
				if (replyis == 2)
				{
					msgContent = "like I honestly dont get it... You've been talking for so long about how all you want is a blowjob from me, and now there's a perfect chance for me to learn how to do them right here. Like dont you want me to do it anymore?";
				}
			}
			sender = pname;
			break;
		case "42":
			if (!modifier)
			{
				if (replyis == 0)
				{
					msgContent = "and yes we're using a real penis and everything :) its gonna be a full proper lesson for me";
				}
				if (replyis == 1)
				{
					msgContent = "umm hello " + mname + "? I feel really bad but i can't like back out now, he's so excited to do thiss";
				}
				if (replyis == 2)
				{
					msgContent = "i know i've been kind of prudish, but " + bname + "'s really opened my eyes, i promise. Just watch my next video and i'll prove it";
				}
			}
			if (!modifier)
			{
				break;
			}
			if (replyis == 1)
			{
				if (love > 1f)
				{
					msgContent = "Okay, I'll head back to my castle then";
				}
				else
				{
					msgContent = "Bowser's a lot more open with his feelings with me... Maybe I should be open to trying this with him...";
				}
			}
			if (replyis == 2)
			{
				msgContent = "i'm sorry but ive been trying so hard with this whole sex thing and, and then you go and change your mind. its like we just never seem to see each other's perspective. And then its like literally like so easy with " + bname + ". he just talks to me and we understand each other?? why can't it just be like that";
				LoveMinus();
			}
			break;
		case "43":
			if (!modifier)
			{
				if (replyis == 0)
				{
					msgContent = "oh he's calling me over! ok time to start :) ";
				}
				if (replyis == 1)
				{
					msgContent = mname + "?? To be honest i might do this... i dont wanna let him down";
				}
				if (replyis == 2)
				{
					msgContent = "ok he's calling me over! time to start :) wish me luck...";
				}
			}
			if (modifier)
			{
				if (replyis == 1)
				{
					if (love > 1f)
					{
						msgContent = "I'm gonna say goodbye and get out of here right now";
					}
					else
					{
						msgContent = "I'm going to let him teach me how to do this";
					}
				}
				if (replyis == 2)
				{
					msgContent = "Ok " + bname + " says i need to just do it and learn. seriously, it's gonna be so much easier once i get this out of the way.";
				}
			}
			sender = pname;
			break;
		case "44":
			if (replyis == 0 || replyis == 2)
			{
				vidContent = "here we go!! my first time seeing a penis. are they all this huge?";
				vidUsed = "lesson 1 bj";
			}
			if (replyis == 1)
			{
				msgContent = "ok he's actually calling me to start now ... I'll keep you posted on how I go.";
			}
			if (modifier)
			{
				if (replyis == 1)
				{
					if (love > 1f)
					{
						msgContent = "oh my god " + mname + " I tried to leave just then and he chained me up Q_Q I'm so sorry";
						StoryPath = 2;
						nextmsg = 0;
					}
					else
					{
						msgContent = " ok he's actually calling me to start now ... I'll keep you posted on how I go.";
					}
				}
				if (replyis == 2)
				{
					msgContent = "ok he's actually calling me to start now so i gotta go. I'll just go quick and I'll keep you posted on how I go.";
				}
			}
			messageSendSpeed = sendSpeedBase * 4f;
			sender = pname;
			break;
		case "45":
			senderInbox = senderInboxOptions.Peach;
			ShowNameAndTime = true;
			vidContent = "i have no idea what im doing rn";
			vidUsed = "new bj 0";
			messageSendSpeed = sendSpeedBase * 2f;
			sender = pname;
			break;
		case "46":
			vidContent = "also i hope youre not worried about this! remember i'll be fine! its just training";
			vidUsed = "new bj 1";
			sender = pname;
			break;
		case "47":
			vidContent = "Oh, Bowser can also practise oral sex on me too!";
			vidUsed = "b lick p joy";
			Bowserstories.Add("new BJ public");
			Bowserstorycontent.Add("She doesn't even have " + mname + " on her mind any more");
			BowserstoryTime.Add(clock.bgclock);
			sender = pname;
			messageSendSpeed = sendSpeedBase * 2f;
			break;
		case "48":
			vidContent = "In this position, we can do it to each at the same time... so romantic...";
			vidUsed = "Sixty nine";
			PurityMinus();
			dtbs.scenario = "blowjob";
			sender = pname;
			messageSendSpeed = sendSpeedBase * 2f;
			break;
		case "49":
			ShowNameAndTime = true;
			vidContent = "I'm so bad at this, I can't fit even half of it in my moouth, and it keeps slipping out";
			vidUsed = "new bj 5";
			messageSendSpeed = sendSpeedBase * 2f;
			sender = pname;
			break;
		case "50":
			msgContent = "But Bowser really enjoys this. He thinks it's cute... I guesss it is.";
			LoveMinus();
			sender = pname;
			break;
		case "51":
			vidContent = "This is so much fun... Maybe that's the trick to it";
			vidUsed = "facefuck side 1";
			messageSendSpeed = sendSpeedBase * 4f;
			sender = pname;
			break;
		case "52":
			PlayerPrefs.SetString("Unlock", PlayerPrefs.GetString("Unlock").Substring(0, 9) + "1" + PlayerPrefs.GetString("Unlock").Substring(10));
			senderInbox = senderInboxOptions.Peach;
			ShowNameAndTime = true;
			msgContent = "OMG me and" + bname + " need to wash up, something just happened!";
			replyis = 0;
			sender = pname;
			break;
		case "53":
			msgContent = bname + "apparently ''came'' ove my face and I'm covered in something. I think I got some in my mouth as well";
			replyis = 0;
			sender = pname;
			break;
		case "54":
			msgContent = "Is it safe? I mean, it doesn't taste bad...";
			messageSendSpeed = sendSpeedBase * 4f;
			sender = pname;
			break;
		case "55":
			senderInbox = senderInboxOptions.Bowser;
			vidUsed = "patting head";
			vidContent = "I think she's starting to fall in love with me...";
			sender = bname;
			break;
		case "56":
			senderInbox = senderInboxOptions.Peach;
			msgContent = "But like, he's so patient with me while im just completely confused, and I couldn't fit it in...";
			sender = pname;
			break;
		case "57":
			msgContent = "he said that most cocks are much smaller than his... but I feel like I let him down...";
			sender = pname;
			break;
		case "58":
			msgContent = "Ok apparently him 'cumming' meant he felt really good. turns out its fine :)";
			sender = pname;
			break;
		case "59":
			senderInbox = senderInboxOptions.Peach;
			msgContent = "actually the cum kinda made a huge mess on my face.";
			GiftCommunicator.name = "Held";
			reply1 = "How slutty";
			reply2 = "show me please";
			sender = pname;
			replies = true;
			replyReady = true;
			replybar.canreply = true;
			replyis = 0;
			messageSendSpeed = sendSpeedBase * 6f;
			sender = pname;
			break;
		case "60":
			replies = false;
			GiftCommunicator.name = "sent";
			if (replyis == 0)
			{
				msgContent = "idk, i might try to swallow it all next time... ";
			}
			if (replyis == 1)
			{
				msgContent = "oh... okay... I see how it is";
			}
			if (replyis == 2)
			{
				msgContent = "Sure. I don't mind letting you learn as well";
			}
			sender = pname;
			break;
		case "61":
			if (replyis == 0)
			{
				msgContent = "it honestly tastes quite nice... like peaches!";
			}
			if (replyis == 1)
			{
				msgContent = "I have fun with Bowser... and you don't like it and throw a hissy fit";
			}
			if (replyis == 2)
			{
				PlayerPrefs.SetString("Unlock", PlayerPrefs.GetString("Unlock").Substring(0, 10) + "1" + PlayerPrefs.GetString("Unlock").Substring(11));
				vidUsed = "cum photo love";
				vidContent = "its a bit too messy for me... but Bowser loved it!";
			}
			sender = pname;
			break;
		case "62":
			msgContent = "anyway! i loved that!! maybe I'll start giving them out ot others";
			if (replyis == 1)
			{
				msgContent = "How can you call me a slut when you say you love me!";
				LoveMinus();
			}
			sender = pname;
			break;
		case "63":
			msgContent = "i mean Bowser was kinda difficult cause it was a bit big for me. but it was a fun challenge";
			if (replyis == 1)
			{
				msgContent = "beacause i gave literally ONE blowjob?if you had your way I'd be giving them every night. ";
			}
			sender = pname;
			break;
		case "64":
			msgContent = "i hope youre excited!! its actually really fun";
			if (replyis == 1)
			{
				msgContent = "I honestly just want to have a nice night... " + bname + " understands";
			}
			sender = pname;
			break;
		case "65":
			BowserstoryTime.Add(clock.bgclock);
			if (replyis != 1)
			{
				vidContent = "it's kind of a look! haha";
				vidUsed = "cum photo love 2";
			}
			if (replyis == 1)
			{
				msgContent = "Anyway.";
			}
			sender = pname;
			messageSendSpeed = sendSpeedBase * 2f;
			break;
		case "66":
			msgContent = "i really hope " + bname + " liked the blowjob";
			if (replyis == 1)
			{
				msgContent = "i just hope " + bname + " liked the blowjob";
			}
			replyis = 0;
			sender = pname;
			break;
		case "67":
			msgContent = "do you think he did? tbh he kept on shivering and moaning and stuff. like? idk";
			sender = pname;
			break;
		case "68":
			msgContent = "he squirmed when I had too much in my mouth... and I had to use my hand to caress the bits I couldn't reach ";
			sender = pname;
			break;
		case "69":
			msgContent = "i hope i wasnt hurting him D: although i squirmed and moaned a bit too";
			sender = pname;
			break;
		case "70":
			msgContent = "to be honest i always thought i wouldnt want this, but whenever " + bname + " talks about it...";
			modifier = false;
			sender = pname;
			break;
		case "71":
			senderInbox = senderInboxOptions.Peach;
			msgContent = "he always makes it sound fun?";
			GiftCommunicator.name = "Held";
			reply1 = "He talks about this?";
			reply2 = "What about when I talk about it?";
			sender = pname;
			replies = true;
			replyReady = true;
			replybar.canreply = true;
			messageSendSpeed = sendSpeedBase * 6f;
			sender = pname;
			break;
		case "72":
			GiftCommunicator.name = "sent";
			replies = false;
			if (replyis == 0)
			{
				msgContent = "that sounds weird LOL but im glad he helped me realize i liked it";
			}
			if (replyis == 1)
			{
				msgContent = "yeah he tells me about it when im kidnapped.. honestly it's pretty interesting";
			}
			if (replyis == 2)
			{
				msgContent = "yeah, it's nice seeing you get excited about stuff like this";
				if (love < 0f)
				{
					msgContent = "honestly, " + bname + " makes it sound more fun... especially for me";
				}
			}
			replyis = 0;
			sender = pname;
			replies = false;
			ShowNameAndTime = true;
			break;
		case "73":
			msgContent = "OMG he came back, and he loved it!";
			messageSendSpeed = sendSpeedBase * 2f;
			replyis = 0;
			sender = pname;
			modifier = false;
			break;
		case "74":
			msgContent = "he's gushing about how innocently I 'played' with his penis, and all the cute giggles...";
			replyis = 0;
			sender = pname;
			modifier = false;
			break;
		case "75":
			msgContent = "With enough practise, I'll be able to take it all in my mouth!";
			replyis = 0;
			sender = pname;
			break;
		case "76":
			ShowNameAndTime = true;
			msgContent = "omg WAIT " + mname;
			messageSendSpeed = sendSpeedBase * 2f;
			replyis = 0;
			sender = pname;
			break;
		case "77":
			msgContent = bname + " wants to teach me SEX TOO! He'll even let me show you over the phone";
			replyis = 0;
			sender = pname;
			break;
		case "78":
			senderInbox = senderInboxOptions.Peach;
			if (love > 0f)
			{
				msgContent = "WE'RE SO LUCKYY ;_; this is gonna be SO great! We're going learn about sex from Bowser";
			}
			if (love <= 0f)
			{
				msgContent = "I'M SO LUCKYY ;_; this is gonna be SO great! I'm about to have the greatest sex life ever!";
			}
			reply1 = "This is breaking my heart";
			reply2 = "This is insane";
			sender = pname;
			replies = true;
			replyReady = true;
			replybar.canreply = true;
			replyis = 0;
			messageSendSpeed = sendSpeedBase * 6f;
			sender = pname;
			break;
		case "79":
			GiftCommunicator.name = "sent";
			replies = false;
			if (replyis == 0)
			{
				msgContent = "isn't this amazing?? i'm gonna be trained by a literal expert o_o";
			}
			if (replyis == 1)
			{
				msgContent = "oh what?? " + mname + " what's wrong?? i thought you'd love seeing this";
				if (love <= 0f)
				{
					modifier = true;
				}
			}
			if (replyis == 2)
			{
				if (love > 0f)
				{
					msgContent = "I know!! How lucky are we to learn from him!!";
				}
				if (love <= 0f)
				{
					msgContent = "I know!! How lucky is this!!";
					modifier = true;
				}
			}
			sender = pname;
			replies = false;
			break;
		case "80":
			msgContent = "Is this the best valentines day or what!!!";
			if (replyis == 1)
			{
				msgContent = "please dont feel bad!! Remember you'll get to watch and learn too. Plus " + bname + " says I can't get pregnant from a " + mobname + ". its totally safe!";
				if (love <= 0f)
				{
					msgContent = "please dont feel bad!! Plus " + bname + " says I can't get pregnant from a " + mobname + ". its totally safe!";
				}
			}
			if (replyis == 2)
			{
				if (love > 0f)
				{
					msgContent = "he's going to show me basically everything to do with sex!! im gonna be like a sex EXPERT by the time you get here :))";
				}
				if (love <= 0f)
				{
					msgContent = "he's going to show me basically everything to do with sex!! im gonna be like a sex EXPERT after this :))";
				}
			}
			break;
		case "81":
			if (replyis == 0)
			{
				msgContent = "Hello? Get excited babe!! this is good!!";
			}
			if (replyis == 1)
			{
				if (love > 0f)
				{
					msgContent = "Besides, im here in his castle and everything, so i think now's the perfect time to learn. Who knows, you might enjoy having sex too";
				}
				if (love <= 0f)
				{
					msgContent = "Besides, im here in his castle and everything, so i think now's the perfect time to learn. And who better to learn with than him";
				}
			}
			if (replyis == 2)
			{
				if (love > 0f)
				{
					msgContent = "You are excited, arent you?";
				}
				if (love <= 0f)
				{
					msgContent = "You are excited, arent you?";
				}
			}
			break;
		case "82":
			senderInbox = senderInboxOptions.Peach;
			msgContent = "is everything ok?";
			if (replyis == 1)
			{
				msgContent = "So you'll be ok wont you? ";
				modifier = true;
			}
			if (replyis == 2)
			{
				if (love > 0f)
				{
					msgContent = "Hello?";
				}
				if (love <= 0f)
				{
					msgContent = "You've always wanted me to be open to sex, haven't you???";
				}
				modifier = true;
			}
			GiftCommunicator.name = "Held";
			reply1 = "I wanted to be your first";
			if (love > -1f)
			{
				reply2 = "He's tricking you to hurt me";
				modifier = true;
			}
			if (love < 0f)
			{
				reply2 = "He's obviously tricking you!";
			}
			replyis = 0;
			sender = pname;
			replies = true;
			replyReady = true;
			replybar.canreply = true;
			messageSendSpeed = sendSpeedBase * 6f;
			sender = pname;
			break;
		case "83":
			senderInbox = senderInboxOptions.Peach;
			GiftCommunicator.name = "sent";
			if (love > -1f)
			{
				if (replyis == 0)
				{
					msgContent = "Listen I hope you're all right... I know this is a bit awkward but it's gonna be soo good' I promise. Like if you could hear the things he's telling me right now you'd understand. He truly wants to help me. You just need to trust in this <3";
				}
				if (replyis == 1)
				{
					msgContent = "aww " + mname + ". That's really sweet... <3 But " + bname + "'s being SO generous right now";
				}
				if (replyis == 2)
				{
					msgContent = "Wait really?";
				}
			}
			if (love <= -1f)
			{
				if (replyis == 0)
				{
					msgContent = "Ok... just ignore me then.";
				}
				if (replyis == 1)
				{
					msgContent = "Hmm... Did you really...";
				}
				if (replyis == 2)
				{
					msgContent = mname.ToString();
				}
			}
			replies = false;
			sender = pname;
			break;
		case "84":
			replies = false;
			if (love > -1f && replyis == 2)
			{
				senderInbox = senderInboxOptions.Peach;
				PurityMinus();
				msgContent = "Omg you're right ;_; That makes so much sense";
				replies = false;
				sender = pname;
			}
			else
			{
				senderInbox = senderInboxOptions.Bowser;
				sender = bname;
				vidUsed = "front hj";
			}
			break;
		case "85":
			senderInbox = senderInboxOptions.Peach;
			replies = false;
			if (love > -1f)
			{
				if (replyis == 0)
				{
					msgContent = "I know I've never been that excited about sex before, but since talking with him tonight, I'm feeling REALLY into it. He's told me about things I never even knew were possible. Like have you heard an ''orgasm''?? It sounds like falling in love all over again! Maybe better...";
				}
				if (replyis == 1)
				{
					msgContent = "I know this is a bit awkward but it's gonna be soo good, I promise. Like if you could hear the things he's telling me right now you'd understand. He truly wants to help me. You just need to trust in this <3";
				}
				if (replyis == 2)
				{
					PurityMinus();
					msgContent = "I'M SOO DUMB of course this whole thing was a trick!! I'm getting out of here right now!!";
				}
				replies = false;
			}
			if (love <= -1f)
			{
				if (replyis == 0)
				{
					msgContent = "I'm actually trying to do something GOOD for our relationship, something that you've ALWAYS wanted me to learn for you, and now you just dont even wanna respond?";
				}
				if (replyis == 1)
				{
					msgContent = "Cause me and " + bname + " feel like you just wanted to be the first to attain me. So you could feel like a winner. ";
				}
				if (replyis == 2)
				{
					msgContent = "Youre treating me like I'm so naive. ";
				}
			}
			break;
		case "86":
			senderInbox = senderInboxOptions.Peach;
			if (love > -1f)
			{
				if (replyis == 0)
				{
					msgContent = "I learned girls can have orgasms too. And when we do, we feel this icy fire pulsing through our WHOLE bodies. Our mind goes NUMB and we feel nothing but pleasure... And you NEVER forget it. It's life changing <3 ";
				}
				if (replyis == 1)
				{
					msgContent = "He's opened my eyes to how good sex can be, and I'm SO excited. I want to experience it all. But I know it's always awkward the first time. I just don't know enough about this stuff, and I don't want it to be awkward. ";
				}
				if (replyis == 2)
				{
					PurityMinus();
					msgContent = "oh my god " + mname + " I tried to leave just then and he chained me up Q_Q I'm so sorry";
					StoryPath = 2;
					nextmsg = 0;
					sender = pname;
				}
			}
			if (love <= -1f)
			{
				if (replyis == 0)
				{
					msgContent = "You know, I've always felt that the key to a good relationship is communication. especially a sexual relationship. So maybe that's why I've never felt comfortable having sex with you.";
				}
				if (replyis == 1)
				{
					msgContent = "But i'm not an object to be attained. I'm a full autonomous person.";
					LoveMinus();
				}
				if (replyis == 2)
				{
					msgContent = "I feel like this whole time you've been worrying about me and " + bname + ", like I don't know how to judge someone for myself. I don't need you to protect me from every little thing. It's like our whole relationship revolves around you saving me. It's too much.";
				}
			}
			sender = pname;
			break;
		case "87":
			senderInbox = senderInboxOptions.Bowser;
			vidUsed = "tit fuck";
			sender = bname;
			break;
		case "88":
			senderInbox = senderInboxOptions.Peach;
			dtbs.scenario = "about to fuck";
			if (love > -1f)
			{
				if (replyis == 0)
				{
					msgContent = "It feels like a light has been turned on inside me, and I want to experience all of this. But I know it's always awkward the first time. I just don't know enough about this stuff, and I don't want to ruin things for some-one else.";
				}
				if (replyis == 1)
				{
					msgContent = "Besides... he's being really kind by offering this to us. I can't just turn someone down like that :( And I know it hurts now but imagine how sad " + bname + " would feel if I turned him down :(";
				}
				_ = replyis;
				_ = 2;
			}
			if (love <= -1f)
			{
				if (replyis == 0)
				{
					msgContent = "But that's fine. If you wanna just ignore me then be my guest. At least " + bname + " listens to me.";
					LoveMinus();
				}
				if (replyis == 1)
				{
					msgContent = "I can make my own decisions without a man choosing for me. And " + bname + " agrees.";
				}
				if (replyis == 2)
				{
					msgContent = "Just because you met me on a rescue, when I needed your help, doesn't mean I'm gonna always be a helpless damsel for you to defend.  And now that I'm actually getting along with " + bname + ", and I finally don't need a hero, you can't handle it?";
					LoveMinus();
				}
			}
			break;
		case "89":
			msgContent = "Anyway. I'm gonna do this really quick";
			if (love > -1f)
			{
				if (replyis == 0)
				{
					msgContent = "And this will give me a massive confidence boost, knowing how to do all these things. That'll help me lead my kingdom";
				}
				msgContent = "I need to do this. And I'm sure you of all people understand. So wish me luck ok! And please don't be mad. I'll be online with you the whole time.";
			}
			if (love <= -1f)
			{
				msgContent = "Anyway You'll be fine. Me fucking " + bname + "wont be the end of the world. besides, it'll give me such a confidence boost, and probably a lot of pleasure";
			}
			sender = pname;
			break;
		case "90":
			senderInbox = senderInboxOptions.Peach;
			if (love >= -1f)
			{
				msgContent = "It's time to start now... Bye <3";
			}
			if (love <= -2f)
			{
				msgContent = "Oh, time to start now. Wish me luck!!";
			}
			GiftCommunicator.name = "Held";
			reply1 = "I love you...";
			reply2 = "We were meant to do this together";
			sender = pname;
			replies = true;
			replyReady = true;
			replybar.canreply = true;
			replyis = 0;
			sender = pname;
			replyis = 0;
			sender = pname;
			messageSendSpeed = sendSpeedBase * 6f;
			break;
		case "92":
			GiftCommunicator.name = "sent";
			senderInbox = senderInboxOptions.Peach;
			msgContent = "the ''before'' photo. lol!";
			sender = pname;
			replies = false;
			break;
		case "91":
			vidContent = "your last pic of me as a virgin :3";
			vidUsed = "peach and bowser2";
			replies = false;
			sender = pname;
			messageSendSpeed = sendSpeedBase * 2f;
			break;
		case "93":
			vidUsed = "thigh job 1";
			vidContent = "He's just teasing me for now... those spikes look so scary, but they aren't sharp...";
			sender = pname;
			replies = false;
			break;
		case "94":
			vidContent = "There's so many fun things we can do without sticking it in me...";
			messageSendSpeed = sendSpeedBase * 2f;
			vidUsed = "footjob1";
			sender = pname;
			break;
		case "95":
			msgContent = "ahhh this is actually kinda nice! get excited!";
			sender = pname;
			break;
		case "96":
			vidContent = "yeahhh i toottallly see why you wanted this now x3";
			vidUsed = "Fucking nearly joy";
			sender = pname;
			break;
		case "97":
			senderInbox = senderInboxOptions.Peach;
			msgContent = "this is so funny! i cant believe im doing this with " + bname + " of all people. Like, he's so much bigger than me, I'm practically his toy!";
			messageSendSpeed = sendSpeedBase * 2f;
			sender = pname;
			break;
		case "98":
			senderInbox = senderInboxOptions.Bowser;
			Bowserstories.Add("missionary 1");
			Bowserstorycontent.Add("She looks so cute like this... ");
			BowserstoryTime.Add(clock.bgclock);
			vidUsed = "crouched Rub";
			sender = bname;
			break;
		case "99":
			senderInbox = senderInboxOptions.Peach;
			msgContent = mname + ". He put it in o_o";
			sender = pname;
			break;
		case "100":
			senderInbox = senderInboxOptions.Bowser;
			vidUsed = "front pop cherry";
			vidContent = "Thought you might like to see the moment";
			sender = bname;
			break;
		case "101":
			senderInbox = senderInboxOptions.Peach;
			vidContent = mname + " this feels amazing!! we have to try this!!";
			vidUsed = "from behind";
			messageSendSpeed = sendSpeedBase * 4f;
			sender = pname;
			break;
		case "102":
			Bowserstories.Add("peach riding grinding joy");
			Bowserstorycontent.Add("She confessed her love to me");
			messageSendSpeed = sendSpeedBase * 2f;
			BowserstoryTime.Add(clock.bgclock);
			dtbs.scenario = "fucking";
			vidContent = " Fuck, it feels so good when I rub my clit";
			vidUsed = "fuck on bed side";
			vidUsed = "leaning sex joy";
			sender = pname;
			break;
		case "103":
			msgContent = mname + ", he's gonna make me cum";
			sender = pname;
			break;
		case "104":
			msgContent = "I came... and I think that caused him to cum inside me... ";
			sender = pname;
			break;
		case "105":
			vidContent = "there's so much it's leaking out...";
			vidUsed = "creampie 1";
			messageSendSpeed = sendSpeedBase * 4f;
			PurityMinus();
			sender = pname;
			break;
		case "106":
			msgContent = "thankfully, he can't get me pregnant";
			if (love > -1f)
			{
				msgContent = "It's a shame I can't get pregnant from him...";
			}
			sender = pname;
			break;
		case "107":
			senderInbox = senderInboxOptions.Peach;
			msgContent = "We're still going at it";
			sender = pname;
			break;
		case "108":
			sender = pname;
			vidUsed = "crouched Penetrate Thrust";
			break;
		case "109":
			vidUsed = "peach riding  joy";
			vidContent = "he's loves looking at my body... and I love being on top";
			sender = pname;
			messageSendSpeed = sendSpeedBase * 2f;
			Bowserstories.Add("Fucking in Peachs Castle");
			messageSendSpeed = sendSpeedBase * 2f;
			BowserstoryTime.Add(clock.bgclock);
			break;
		case "110":
			vidUsed = "reverse cowgirl";
			msgContent = "he is madly in love with me... it feels nice to have a bit of power over him...";
			break;
		case "111":
			msgContent = "fuckkk sex is SO. GOOD. wow ";
			sender = pname;
			break;
		case "112":
			senderInbox = senderInboxOptions.Bowser;
			msgContent = "Word of advice...";
			sender = bname;
			break;
		case "113":
			senderInbox = senderInboxOptions.Peach;
			msgContent = "im so glad im trying it ;_; this is like life changuing rn";
			sender = pname;
			break;
		case "114":
			senderInbox = senderInboxOptions.Bowser;
			vidContent = "She orgasms REALLY easily from this!";
			vidUsed = "New Fingering";
			sender = bname;
			break;
		case "115":
			PlayerPrefs.SetString("Unlock", PlayerPrefs.GetString("Unlock").Substring(0, 20) + "1" + PlayerPrefs.GetString("Unlock").Substring(21));
			senderInbox = senderInboxOptions.Peach;
			msgContent = "Im losing my MIND OMGG";
			sender = pname;
			ShowNameAndTime = true;
			break;
		case "116":
			vidUsed = "dick in fg3";
			msgContent = "THIS IS ECSTASY";
			sender = pname;
			break;
		case "117":
			vidContent = "YESSS " + bname + " OMGOMG OMG";
			vidUsed = "clap ass 1";
			sender = pname;
			messageSendSpeed = sendSpeedBase * 4f;
			break;
		case "118":
			msgContent = "MY WHOLEE BODY JUST UGHHHH";
			sender = pname;
			break;
		case "119":
			senderInbox = senderInboxOptions.Peach;
			vidUsed = "date3";
			vidContent = "The day I realized I loved you.";
			setMessageTime = "03:32";
			setElapsed = 11000;
			sender = pname;
			break;
		case "120":
			vidUsed = "date4";
			vidContent = "You're everything I've been searching for.";
			setMessageTime = "03:34";
			setElapsed = 11000;
			break;
		case "121":
			msgContent = "HE'S FUCKING MEE";
			setMessageTime = "";
			setElapsed = 0;
			sender = pname;
			break;
		case "122":
			vidContent = "MY WHOLE HEART FEELS FUCKING ELECTRICC!!";
			vidUsed = "side-view fuck";
			PlayerPrefs.SetString("Unlock", PlayerPrefs.GetString("Unlock").Substring(0, 11) + "1" + PlayerPrefs.GetString("Unlock").Substring(12));
			sender = pname;
			sender = pname;
			messageSendSpeed = sendSpeedBase * 4f;
			break;
		case "123":
			PlayableAsset = PlayableAssetList[6];
			isTimeLineAnim = true;
			PlayerPrefs.SetString("Unlock", PlayerPrefs.GetString("Unlock").Substring(0, 18) + "1" + PlayerPrefs.GetString("Unlock").Substring(19));
			sender = pname;
			sender = pname;
			messageSendSpeed = sendSpeedBase * 4f;
			break;
		case "124":
			msgContent = (mname + mnamelastletter + mnamelastletter + mnamelastletter).ToString();
			sender = pname;
			messageSendSpeed = sendSpeedBase * 2f;
			break;
		case "125":
			senderInbox = senderInboxOptions.Peach;
			PlayableAsset = PlayableAssetList[0];
			isTimeLineAnim = true;
			messageSendSpeed = sendSpeedBase * 10f;
			sender = pname;
			break;
		case "126":
			senderInbox = senderInboxOptions.Peach;
			PlayableAsset = PlayableAssetList[2];
			isTimeLineAnim = true;
			messageSendSpeed = sendSpeedBase * 10f;
			sender = pname;
			break;
		case "127":
			senderInbox = senderInboxOptions.Peach;
			msgContent = "OMG I just came soo hard...";
			messageSendSpeed = sendSpeedBase * 2f;
			sender = pname;
			isTimeLineAnim = false;
			break;
		case "128":
			senderInbox = senderInboxOptions.Peach;
			PlayableAsset = PlayableAssetList[3];
			messageSendSpeed = sendSpeedBase * 10f;
			isTimeLineAnim = true;
			sender = pname;
			PlayerPrefs.SetString("Unlock", PlayerPrefs.GetString("Unlock").Substring(0, 18) + "1" + PlayerPrefs.GetString("Unlock").Substring(19));
			break;
		case "129":
			senderInbox = senderInboxOptions.Peach;
			ShowNameAndTime = true;
			msgContent = "Omg... Bowser said I was really good, and now everybody wants to try me";
			sender = pname;
			messageSendSpeed = sendSpeedBase * 6f;
			break;
		case "130":
			senderInbox = senderInboxOptions.Peach;
			vidUsed = "pinup 1";
			vidContent = "Dawww... they look so cute...";
			sender = pname;
			messageSendSpeed = sendSpeedBase * 3f;
			break;
		case "131":
			senderInbox = senderInboxOptions.Bowser;
			PlayableAsset = PlayableAssetList[5];
			isTimeLineAnim = true;
			sender = bname;
			PlayerPrefs.SetString("Unlock", PlayerPrefs.GetString("Unlock").Substring(0, 17) + "1" + PlayerPrefs.GetString("Unlock").Substring(18));
			break;
		case "132":
			senderInbox = senderInboxOptions.Peach;
			msgContent = "that was SO good omg...";
			sender = pname;
			messageSendSpeed = sendSpeedBase * 4f;
			break;
		case "133":
			msgContent = "im finally not a virgin anymore :o  :))";
			sender = pname;
			break;
		case "134":
			msgContent = "hehe OMG and I let " + bname + " take mine... " + bname + " of all people... err, koopas";
			sender = pname;
			break;
		case "135":
			msgContent = "oh whoops it finally sent those old messages from this morning.";
			sender = pname;
			messageSendSpeed = sendSpeedBase * 4f;
			break;
		case "136":
			msgContent = "yeah... funny how they sent while I was getting pounded by him";
			if (love < -2f)
			{
				msgContent = "yeah... disregard those";
			}
			sender = pname;
			break;
		case "137":
			msgContent = "sorry you weren't able to make it here tonight";
			if (love < -2f)
			{
				msgContent = " if you do get here im gonna just be with him ok?";
			}
			sender = pname;
			break;
		case "138":
			msgContent = "he'll drop me off at my castle tommorow, okay";
			if (love < -2f)
			{
				msgContent = " because... I quite like fucking him...";
			}
			sender = pname;
			break;
		case "139":
			msgContent = "hello?";
			sender = pname;
			messageSendSpeed = sendSpeedBase * 4f;
			break;
		case "140":
			msgContent = "sorry about our plansss";
			sender = pname;
			break;
		case "141":
			msgContent = "we might go fuck a bit more. bye " + mname + "!!";
			sender = pname;
			break;
		case "142":
			msgContent = "hope youre ok";
			sender = pname;
			messageSendSpeed = sendSpeedBase * 4f;
			break;
		case "143":
			msgContent = "-Peach is offline-";
			sender = "Notification";
			ShowNameAndTime = true;
			break;
		case "144":
			ShowNameAndTime = true;
			msgContent = "That's it for now. Consider supporting me for more like this.";
			StoryPath = 5;
			nextmsg = 0;
			sender = "DryboneX";
			break;
		case "145":
			StoryPath = 5;
			nextmsg = 0;
			msgContent = " ";
			break;
		}
	}

	public void PathD()
	{
		msgContent = "";
		vidContent = "";
		vidUsed = "";
		switch (nextMsgName)
		{
		case "0":
			ShowNameAndTime = true;
			msgContent = "oh my god " + mname + " you were right. he kidnapped me Q_Q I'm so sorry";
			sender = pname;
			messageSendSpeed = sendSpeedBase * 4f;
			break;
		case "1":
			ShowNameAndTime = true;
			msgContent = "note: Kidnapping path is unchanged since last update.";
			sender = "Erin";
			messageSendSpeed = sendSpeedBase * 4f;
			break;
		case "2":
			vidUsed = "3 in jail";
			vidContent = "I really need help! this wasnt how our special night was supposed to go... please save me";
			sender = pname;
			break;
		case "3":
			ShowNameAndTime = true;
			msgContent = "at least I've still got my phone, so I can message you. I'll send you lots of updates so you know I'm ok";
			sender = pname;
			break;
		case "4":
			msgContent = bname + "s started acting really weird since the picnic. he keeps taking photos of me and sending them to my inbox";
			sender = pname;
			messageSendSpeed = sendSpeedBase * 4f;
			break;
		case "5":
			msgContent = "you dont have him as a contact do you? i'll just forward you them. it might help.";
			sender = pname;
			break;
		case "6":
			ForceSendName = true;
			vidContent = "got her. valentines is ON";
			vidUsed = "perv1";
			sender = bname + " >  " + pname;
			break;
		case "7":
			ForceSendName = true;
			vidContent = "prepare to screenshot";
			vidUsed = "perv 2";
			sender = bname + " >  " + pname;
			break;
		case "8":
			ShowNameAndTime = true;
			msgContent = "aren't they so weird? why is he sending me these?";
			sender = pname;
			break;
		case "9":
			msgContent = "oh hes coming BRB";
			sender = pname;
			messageSendSpeed = sendSpeedBase * 4f;
			break;
		case "10":
			msgContent = "ewww " + mname + " he keeps trying to kiss me!!";
			sender = pname;
			break;
		case "11":
			vidUsed = "kidnapped 0";
			sender = bname + " >  " + pname;
			break;
		case "12":
			ShowNameAndTime = true;
			msgContent = "please save me quick this is so weird";
			sender = pname;
			break;
		case "13":
			msgContent = "ugh he's licking me everywhere :(";
			sender = pname;
			break;
		case "14":
			msgContent = "oh my god i think he wants to do more than kiss...";
			sender = pname;
			break;
		case "15":
			vidUsed = "kidnapped 2";
			sender = bname + " >  " + pname;
			messageSendSpeed = sendSpeedBase * 2f;
			break;
		case "16":
			ShowNameAndTime = true;
			msgContent = "hey I need to show you something. please dont be mad";
			sender = pname;
			messageSendSpeed = sendSpeedBase * 2f;
			break;
		case "17":
			vidUsed = "b lick p";
			sender = bname + " >  " + pname;
			messageSendSpeed = sendSpeedBase * 2f;
			break;
		case "18":
			ShowNameAndTime = true;
			msgContent = "this is what's happening :( i dont know how to stop him";
			sender = pname;
			messageSendSpeed = sendSpeedBase * 2f;
			break;
		case "19":
			msgContent = "oops he saw me texting you :( im so sorry";
			sender = pname;
			messageSendSpeed = sendSpeedBase * 2f;
			break;
		case "20":
			msgContent = "now he knows youre coming and hes gonna try to make you pay";
			sender = pname;
			break;
		case "21":
			vidUsed = "in chains 3";
			sender = bname;
			vidContent = "Your girl is sweet and innocent. It's time someone fixed that!";
			break;
		case "22":
			ShowNameAndTime = true;
			msgContent = "sorryy he made me give him your contact. please dont read his messages just ignore him!!";
			sender = pname;
			break;
		case "23":
			vidUsed = "first cock";
			sender = bname;
			vidContent = "Her first time seeing cock! Soon we'll all cherish this photo...";
			break;
		case "24":
			vidUsed = "bj side 1";
			vidContent = "She's holding on for you. Don't let this sweet girl down...";
			sender = bname;
			break;
		case "25":
			vidUsed = "bj side 3";
			vidContent = "She's tough... no wonder nobody's popped her yet";
			sender = bname;
			break;
		case "26":
			ShowNameAndTime = true;
			msgContent = "I'm giving her a rest. But I'll be back...";
			sender = bname;
			break;
		case "27":
			ShowNameAndTime = true;
			msgContent = "HEY are you still there? sorry i was a bit busy with " + bname;
			sender = pname;
			break;
		case "28":
			msgContent = "but please come soon :( he's making me do some WEIRD things.";
			sender = pname;
			replyis = 0;
			break;
		case "29":
			msgContent = "you didnt look at his photos did you?";
			messageSendSpeed = sendSpeedBase * 6f;
			sender = pname;
			replies = true;
			replybar.canreply = true;
			replyReady = true;
			reply1 = "Yes I did";
			reply2 = "Nope, I didn't";
			waitmode = 2;
			break;
		case "30":
			replies = false;
			replybar.canreply = false;
			replyReady = false;
			waitmode = 1;
			if (replyis == 0)
			{
				msgContent = "why won't you respond to me?";
				LoveMinus();
			}
			if (replyis == 1)
			{
				ShowNameAndTime = true;
				msgContent = "HEY! I trusted you not to look at them :(";
				PurityMinus();
			}
			if (replyis == 2)
			{
				ShowNameAndTime = true;
				msgContent = "oh okie! if he texts you dont open it! just ignore him he's not worth it :)";
			}
			messageSendSpeed = sendSpeedBase * 4f;
			sender = pname;
			break;
		case "31":
			if (replyis == 1)
			{
				msgContent = "i was supposed to be your sweet little princess...";
			}
			if (replyis == 2)
			{
				msgContent = "and remember im still your sweet little princess ok? just come quick";
			}
			sender = pname;
			messageSendSpeed = sendSpeedBase * 4f;
			break;
		case "32":
			messageSendSpeed = sendSpeedBase * 4f;
			if (innocence == 5f)
			{
				msgContent = "oh " + bname + "'s back. he's taking me to his room now";
			}
			if (innocence < 5f)
			{
				msgContent = "sorry  " + bname + "'s back! i think i have to go to his room now";
			}
			break;
		case "33":
			if (innocence == 5f)
			{
				vidUsed = "tit fuck on ground";
				vidContent = "She said the dungeon was too cold, so I brought her inside to warm up.";
			}
			if (innocence < 5f)
			{
				vidUsed = "tit fuck on ground tongue";
				vidContent = "She's starting to learn to co-operate!";
			}
			sender = bname;
			break;
		case "34":
			ShowNameAndTime = true;
			sender = pname;
			if (innocence < 5f)
			{
				msgContent = "Is he still spamming you with pictures? we're not even doing anything... maybe block him.";
			}
			if (innocence == 5f)
			{
				msgContent = "he says hes just getting me to help relieve his stress, dont worry too much";
			}
			break;
		case "35":
			if (innocence == 5f)
			{
				vidUsed = "blowjob photo 2";
				vidContent = "She's getting used to it, but a little camera shy.";
			}
			if (innocence < 5f)
			{
				vidUsed = "blowjob photo";
				vidContent = "I got her kneeling for me";
			}
			sender = bname;
			break;
		case "36":
			vidUsed = "blowjob start";
			vidContent = "You were too slow!";
			sender = bname;
			break;
		case "37":
			if (innocence == 5f)
			{
				vidUsed = "blowjob long pump";
				vidContent = "Poor girl still won't suck without me forcing her.";
			}
			if (innocence < 5f)
			{
				vidUsed = "blowjob long quick";
				vidContent = "She's a fast learner";
			}
			sender = bname;
			break;
		case "38":
			vidUsed = "blcs1";
			vidContent = "Next time you see her face, think of me!";
			sender = bname;
			PurityMinus();
			messageSendSpeed = sendSpeedBase * 4f;
			break;
		case "39":
			ShowNameAndTime = true;
			msgContent = "Thanks for letting me use her, I needed that!";
			sender = bname;
			break;
		case "40":
			msgContent = "I'll let you two chat while I go prepare for round 2. You're welcome!";
			sender = bname;
			break;
		case "41":
			ShowNameAndTime = true;
			if (innocence >= 4f)
			{
				msgContent = "Hey " + mname + "... " + bname + " just made me do something really gross";
			}
			if (innocence < 4f)
			{
				msgContent = "Hey so... I'm guessing you saw the video" + bname + " made...";
			}
			messageSendSpeed = sendSpeedBase * 4f;
			sender = pname;
			break;
		case "42":
			if (innocence >= 4f)
			{
				msgContent = "He kept sticking that big thing in my mouth, and made me suck it and suck it. i feel really dirty :(";
			}
			if (innocence < 4f)
			{
				msgContent = "I know it looked really weird and gross, but he said everybody does it. its called a blowjob.";
			}
			sender = pname;
			break;
		case "43":
			replyis = 0;
			vidUsed = "cum photo";
			if (innocence >= 4f)
			{
				vidContent = "I'm covered in this weird gunk now... is it dangerous?";
			}
			if (innocence < 4f)
			{
				vidContent = "Look at all the gunk he squirted on me... it smells really strong";
			}
			sender = pname;
			break;
		case "44":
			ShowNameAndTime = true;
			msgContent = "But " + bname + " said you would probably like seeing that... is that true... do you really like watching me suck that thing?";
			replies = true;
			replybar.canreply = true;
			replyReady = true;
			reply1 = "Yes I do";
			reply2 = "No, I don't";
			waitmode = 2;
			messageSendSpeed = sendSpeedBase * 6f;
			sender = pname;
			break;
		case "45":
			replies = false;
			replybar.canreply = false;
			replyReady = false;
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
			}
			if (replyis == 1)
			{
				ShowNameAndTime = true;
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
				ShowNameAndTime = true;
				if (innocence >= 4f)
				{
					msgContent = "He tricked me! I feel so stupid. sorry... i only did it cause he said you wouldnt mind :(";
				}
				if (innocence < 4f)
				{
					msgContent = "I'm sorry you have to see this, but I don't think you have much choice... He said it's only going to get worse when he comes back";
				}
			}
			sender = pname;
			messageSendSpeed = sendSpeedBase * 4f;
			break;
		case "46":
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
				msgContent = "I can't believe you actually enjoy seeing me being degraded like that. I thought you loved me";
				LoveMinus();
				if (innocence < 4f)
				{
					msgContent = "I'm so glad! " + bname + " wants me to do more stuff to him when he gets back. Maybe I'll do it, just for you!";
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
			sender = pname;
			messageSendSpeed = sendSpeedBase * 4f;
			break;
		case "47":
			messageSendSpeed = sendSpeedBase * 4f;
			if (innocence < 4f || replyis == 1 || replyis == 0)
			{
				msgContent = "wait brb";
			}
			else
			{
				msgContent = "omg wait brb";
			}
			sender = pname;
			break;
		case "48":
			replyis = 0;
			vidContent = "She might not be able to reply for a while. Sorry!";
			vidUsed = "peach and bowser1";
			sender = bname;
			break;
		case "49":
			vidUsed = "Fucking nearly version2";
			vidContent = "Guess what we're doing next...";
			sender = bname;
			break;
		case "50":
			vidUsed = "dick in fg 1";
			vidContent = "this is it " + mname + ". she's about to be mine";
			sender = bname;
			break;
		case "51":
			ShowNameAndTime = true;
			sender = pname;
			msgContent = "im so sorry... he put it in. please don't watch his next message";
			break;
		case "52":
			vidUsed = "dick in fg2";
			vidContent = "I win. Thanks for playing!";
			PurityMinus();
			sender = bname;
			break;
		case "53":
			vidUsed = "fuck on bed side";
			sender = bname;
			vidContent = "";
			break;
		case "54":
			ShowNameAndTime = true;
			msgContent = "don't hate me... he's forcing me to do this";
			sender = pname;
			messageSendSpeed = sendSpeedBase * 4f;
			break;
		case "55":
			vidUsed = "leaning sex";
			sender = bname;
			break;
		case "56":
			ShowNameAndTime = true;
			msgContent = bname + " squirted gunk inside me. am I gonna get pregnant now..?";
			sender = pname;
			break;
		case "57":
			vidUsed = "doggy face bowser";
			PurityMinus();
			sender = pname;
			vidContent = "Sorryy... thats what happens when you let me get kidnapped";
			break;
		case "58":
			ShowNameAndTime = true;
			msgContent = "Oh, good news. " + bname + " said I can't get pregnant from " + mobname + " :)";
			sender = pname;
			break;
		case "59":
			msgContent = "and he's stretched me out so it doesn't hurt as much anymore! yay";
			sender = pname;
			break;
		case "60":
			vidUsed = "lariat2";
			sender = bname;
			break;
		case "61":
			ShowNameAndTime = true;
			sender = bname;
			msgContent = "I can and will get her pregnant. But she doesn't need to know that!";
			break;
		case "62":
			vidUsed = "choking bj";
			sender = bname;
			break;
		case "63":
			ShowNameAndTime = true;
			msgContent = "i know that last one looked scary, but don't worry. its kinda fun in an intense way!";
			sender = pname;
			break;
		case "64":
			vidUsed = "footjob1";
			sender = bname;
			break;
		case "65":
			ShowNameAndTime = true;
			if (love >= 2f)
			{
				msgContent = "don't feel too bad for me :( im kind of getting used to it";
			}
			if (love < 2f)
			{
				if (innocence >= 3f)
				{
					msgContent = "its actually really fun... we should try it once you save me!";
				}
				if (innocence < 3f)
				{
					msgContent = "this is really intense! you should try it with somebody!!";
				}
			}
			sender = pname;
			break;
		case "66":
			vidUsed = "titfuck service";
			sender = bname;
			break;
		case "67":
			vidUsed = "peach riding";
			sender = bname;
			break;
		case "68":
			ShowNameAndTime = true;
			msgContent = "it's so lucky " + bname + " made me try this haha";
			sender = pname;
			break;
		case "69":
			vidUsed = "reverse cowgirl";
			LoveMinus();
			sender = bname;
			break;
		case "70":
			vidUsed = "peach riding grinding";
			LoveMinus();
			sender = bname;
			break;
		case "71":
			vidUsed = "clap ass 1";
			LoveMinus();
			sender = bname;
			break;
		case "72":
			vidUsed = "pile driver2";
			sender = bname;
			break;
		case "73":
			ShowNameAndTime = true;
			if (love >= 1f)
			{
				msgContent = "Hey, I've gotten kind of used to it here, so there's no hurry to save me. I'll talk to you another day!";
			}
			if (love < 1f)
			{
				msgContent = "srry i think im gonna turn my phone off. he wants to go again... byee";
			}
			sender = pname;
			break;
		case "74":
			ShowNameAndTime = true;
			msgContent = "That's it for now. Consider supporting me for more like this.";
			sender = "DryboneX";
			break;
		case "75":
			msgContent = " ";
			break;
		}
		if (sender == pname)
		{
			senderInbox = senderInboxOptions.Peach;
			SetsenderPrincess();
		}
		if (sender == bname)
		{
			senderInbox = senderInboxOptions.Bowser;
			MonoBehaviour.print("sender is now bowser");
			BowserContact.SetActive(value: true);
			BowserContactpublic.SetActive(value: true);
			SetsenderBully();
		}
	}

	public void BadEndingPath()
	{
		string text = nextMsgName;
		if (text == null)
		{
			return;
		}
		switch (text)
		{
		case "9":
			break;
		case "0":
			senderInbox = senderInboxOptions.Peach;
			sender = pname;
			msgContent = "Hey... " + mname + "...";
			break;
		case "1":
			msgContent = "I don't know how to say this...";
			sender = pname;
			break;
		case "2":
			msgContent = "Look, I want to have a proper relationship with " + bname;
			break;
		case "3":
			if (love == -5f)
			{
				msgContent = "Tonight's shown me your true colours, and how much more he cares about me than you";
			}
			else if (love < -2f)
			{
				msgContent = "Tonight's shown me who I really am. A slut. Bowser loves that about me... but you don't want that, do you?";
			}
			else
			{
				msgContent = "I've felt a spark with him that I've NEVER felt before";
			}
			break;
		case "4":
			if (love == -5f)
			{
				msgContent = "He's happy for me to be me. For me to be free! He's okay with me letting loose, and having fun. You aren't. You want to control me.";
			}
			else if (love < -2f)
			{
				msgContent = "And you deserve better, some-one who will stay loyal to you. Because I couldn't. I couldn't live up to the standards of being a princess.";
			}
			else
			{
				msgContent = "And it's not that I hate you, or anything... I hate having to break up with you on valentines day of all days... but I NEED him!";
			}
			break;
		case "5":
			if (love == -5f)
			{
				msgContent = "All you want is for me to be your perfect little princess, who obeys your every beck and call. I don't want to imagine what it would be like in the bedroom with you";
			}
			else if (love < -2f)
			{
				msgContent = "I couldn't even live up to the standards of being a good girlfriend for you.";
			}
			else
			{
				msgContent = "We'll still be best friends, okay. " + bname + "'s more than happy for us to still hang out, and ";
			}
			break;
		case "6":
			if (love == -5f)
			{
				msgContent = "Speaking of which... FUCK is " + bname + "awesome at sex! He makes sure I'm okay during all of the rough parts, he caresses and worships my body";
				break;
			}
			if (love < -2f)
			{
				msgContent = "And I'm dumping you on valentines day of all things... You should find some-one else... some-one better...";
				break;
			}
			msgContent = "i'll let you in on a little secret, " + mname + "... Rosalina has a crush on you. Like, a massive one. Bigger than " + bname + "'s penis!";
			break;
		case "7":
			if (love == -5f)
			{
				msgContent = "And his cock is so HUGE! Like, you wouldn't be able to pleasure me with that small prick of your's when his has kissed my womb. But the spikes are the best. Like I was scared at first but the orgasms they give me are mind-breaking";
			}
			else if (love < -2f)
			{
				msgContent = "Some-one who doesn't want to be " + bname + "'s personal porn-star";
			}
			else
			{
				msgContent = "Speaking of which, you've been enjoying the videos me and " + bname + " made, haven't you?";
			}
			break;
		case "8":
			if (love == -5f)
			{
				msgContent = "Why don't I show you why you will never be better than him. ";
			}
			else if (love < -2f)
			{
				msgContent = "Speaking of which, here's some stuff for your wank-bank. Consider it an early preview of what I will show the world";
			}
			else
			{
				msgContent = "If you want, I'll show you some things I'm going to let him do every day!";
			}
			break;
		}
	}

	public void VibratorSidePath()
	{
		msgContent = "";
		vidContent = "";
		vidUsed = "";
		string text = nextMsgName;
		if (text != null)
		{
			switch (text)
			{
			case "1":
				senderInbox = senderInboxOptions.Peach;
				LakituContact.SetActive(value: true);
				ShowNameAndTime = true;
				msgContent = "Oh, How does this work?";
				sender = "Peach";
				break;
			case "2":
				VibratorPathStarted = true;
				msgContent = "Oh my, it vibrates...";
				sender = "Peach";
				break;
			case "3":
				msgContent = "Mario, where was I meant to put it?";
				sender = "Peach";
				break;
			case "4":
				msgContent = "Will that feel good?";
				sender = "Peach";
				break;
			case "5":
				senderInbox = senderInboxOptions.Peach;
				msgContent = "Oh my, " + mname + "I'm going to cherish this gift";
				sender = "Peach";
				break;
			case "6":
				vidUsed = "vibrator tease clothed";
				vidContent = "Here, Look";
				sender = "Peach";
				break;
			case "7":
				vidUsed = "vibrator side";
				sender = "Peach";
				break;
			case "8":
				msgContent = "I wonder what it feels like inside me";
				sender = "Peach";
				break;
			case "10":
				vidUsed = "vibrator closeup";
				sender = "Peach";
				break;
			case "11":
				senderInbox = senderInboxOptions.Peach;
				vidUsed = "vibrator new 1";
				sender = "Peach";
				vidContent = "It feels so good inside me... I wonder...";
				break;
			case "12":
				vidUsed = "vibrator new anal";
				sender = "Peach";
				PlayerPrefs.SetString("Unlock", PlayerPrefs.GetString("Unlock").Substring(0, 19) + "1" + PlayerPrefs.GetString("Unlock").Substring(20));
				break;
			case "13":
				VibratorPathComplete = true;
				msgContent = " ";
				break;
			}
		}
	}

	public void CherrySidePath()
	{
		msgContent = "";
		vidContent = "";
		vidUsed = "";
		string text = nextMsgName;
		if (text != null)
		{
			switch (text)
			{
			case "1":
				senderInbox = senderInboxOptions.Peach;
				LakituContact.SetActive(value: true);
				ShowNameAndTime = true;
				msgContent = "Oh, Mario, a double Cherry! I wonder what it would feel like...";
				sender = "Peach";
				break;
			case "2":
				CherryPathStarted = true;
				msgContent = "Oh, I can feel my touch  on her, on me... If that makes sense";
				sender = "Peach";
				break;
			case "3":
				vidUsed = "Double Cherry Make Out";
				vidContent = "Like if I touch her clit, I feel my clit getting touched as well";
				sender = "Peach";
				break;
			case "4":
				vidContent = "I'm getting twice the pleasure from this";
				vidUsed = "Double Cherry Scissor";
				sender = "Peach";
				break;
			case "5":
				msgContent = "I think Bowser wants a turn";
				sender = "Peach";
				break;
			case "6":
				vidUsed = "Double Cherry TitJob Final";
				sender = "Peach";
				break;
			case "7":
				vidContent = "It's fun trying to keep in sync with... myself";
				vidUsed = "Double Cherry ButtJob";
				sender = "Peach";
				break;
			case "8":
				msgContent = "I might get the other girls to try this...";
				sender = "Peach";
				break;
			case "9":
				msgContent = "I can't even describe this feeling, it's so strange but so good...";
				sender = "Peach";
				break;
			case "10":
				vidContent = "I'm getting exhausted... my clone isn't";
				vidUsed = "Double Cherry Threesome";
				sender = "Peach";
				PlayerPrefs.SetString("Unlock", PlayerPrefs.GetString("Unlock").Substring(0, 19) + "1" + PlayerPrefs.GetString("Unlock").Substring(20));
				break;
			case "11":
				CherryPathComplete = true;
				msgContent = " ";
				break;
			case "13":
				nextMsgName = "0";
				nextmsg = 0;
				break;
			case "14":
				nextMsgName = "0";
				nextmsg = 0;
				break;
			}
		}
	}

	private void AddMessage()
	{
		LoveandInnocence = true;
		if (senderInbox == senderInboxOptions.Peach)
		{
			LatestButton = Object.Instantiate(ButtonPrefab, scrollerPeach.transform);
			MessageButtonsPeach.Add(LatestButton);
			LatestButton.transform.position = MessageButtonsPeach[MessageButtonsPeach.Count - 2].transform.position + MessageButtonsPeach[MessageButtonsPeach.Count - 2].GetComponent<PlayAnimAlternate>().IncrementTransform;
		}
		if (senderInbox == senderInboxOptions.Bowser)
		{
			LatestButton = Object.Instantiate(ButtonPrefab, scrollerBowser.transform);
			MessageButtonsBowser.Add(LatestButton);
			LatestButton.transform.position = MessageButtonsBowser[MessageButtonsBowser.Count - 2].transform.position + MessageButtonsBowser[MessageButtonsBowser.Count - 2].GetComponent<PlayAnimAlternate>().IncrementTransform;
		}
		if (senderInbox == senderInboxOptions.Lakitu)
		{
			LatestButton = Object.Instantiate(ButtonPrefab, scrollerLakitu.transform);
			MessageButtonsLakitu.Add(LatestButton);
			LatestButton.transform.position = MessageButtonsLakitu[MessageButtonsLakitu.Count - 2].transform.position + MessageButtonsLakitu[MessageButtonsLakitu.Count - 2].GetComponent<PlayAnimAlternate>().IncrementTransform;
		}
		LatestButtonScript = LatestButton.GetComponent<PlayAnimAlternate>();
		LatestButtonScript.elapsed = setElapsed;
		LatestButtonScript.VideoTextHolder = VideoTextHolder;
		LatestButtonScript.VideoSenderHolder = VideosenderHolder;
		LatestButtonScript.VideoTimeHolder = VideoTimeHolder;
		LatestButtonScript.snpcht = base.gameObject.GetComponent<SnapchatAlternate>();
		LatestButtonScript.clk = clock;
		LatestButtonScript.MessageText = msgContent;
		LatestButtonScript.VideoText = vidContent;
		LatestButtonScript.AnimationName = vidUsed;
		LatestButtonScript.ShowingNameAndTime = ShowNameAndTime;
		LatestButtonScript.SenderText = sender;
		LatestButtonScript.SendNextMessage = MessageSendsNext;
		LatestButtonScript.PlayableAsset = PlayableAsset;
		LatestButtonScript.isTimeLineAnim = isTimeLineAnim;
		LatestButtonScript.playableDirector = playableDirector;
		LatestButtonScript.canreply = replyReady;
		LatestButtonScript.MessageTime = setMessageTime;
		LatestButtonScript.SentByYou = sender == "You";
		currentmessage++;
		if (!(sender != "You"))
		{
			return;
		}
		if (replies)
		{
			if (StoryPath != 0 || nextmsg > 11)
			{
				a7.clip = askPhoneBuzz;
				a7.Play();
			}
			NotifButton();
			if (SendPreview && (StoryPath != 0 || nextmsg > 12))
			{
				MessagePreview();
			}
			return;
		}
		if (senderInbox == senderInboxOptions.Peach && Mathf.Abs(scrollerPeach.transform.localPosition.x) > 10f)
		{
			a7.clip = phoneBuzz;
			if (nextmsg > 11)
			{
				a7.Play();
			}
			NotifButton();
			if (SendPreview && (StoryPath != 0 || nextmsg > 12))
			{
				MessagePreview();
			}
		}
		if (senderInbox == senderInboxOptions.Bowser && Mathf.Abs(scrollerBowser.transform.localPosition.x) > 10f)
		{
			a7.clip = phoneBuzz;
			if (nextmsg > 11)
			{
				a7.Play();
			}
			NotifButton();
			if (SendPreview && (StoryPath != 0 || nextmsg > 12) && BowserContact.activeInHierarchy)
			{
				MessagePreview();
			}
		}
		if (senderInbox == senderInboxOptions.Lakitu && Mathf.Abs(scrollerLakitu.transform.localPosition.x) > 10f && LakituContact.activeInHierarchy)
		{
			a7.clip = phoneBuzz;
			if (nextmsg > 11)
			{
				a7.Play();
			}
			NotifButton();
			if (SendPreview && (StoryPath != 0 || nextmsg > 12))
			{
				MessagePreview();
			}
		}
	}

	private void AddFakeMessage()
	{
		LoveandInnocence = true;
		FakeLatestButton = Object.Instantiate(ButtonPrefab, scrollerPeach.transform);
		MessageButtonsPeach.Add(FakeLatestButton);
		FakeLatestButton.transform.position = MessageButtonsPeach[MessageButtonsPeach.Count - 2].transform.position + MessageButtonsPeach[MessageButtonsPeach.Count - 2].GetComponent<PlayAnimAlternate>().IncrementTransform + new Vector3(0f, -0.1f, 0f);
		FakeLatestButtonScript = FakeLatestButton.GetComponent<PlayAnimAlternate>();
		FakeLatestButtonScript.elapsed = setElapsed;
		FakeLatestButtonScript.VideoTextHolder = VideoTextHolder;
		FakeLatestButtonScript.VideoSenderHolder = VideosenderHolder;
		FakeLatestButtonScript.VideoTimeHolder = VideoTimeHolder;
		FakeLatestButtonScript.snpcht = base.gameObject.GetComponent<SnapchatAlternate>();
		FakeLatestButtonScript.clk = clock;
		FakeLatestButtonScript.MessageText = msgContent;
		FakeLatestButtonScript.VideoText = vidContent;
		FakeLatestButtonScript.AnimationName = vidUsed;
		FakeLatestButtonScript.ShowingNameAndTime = ShowNameAndTime;
		FakeLatestButtonScript.SenderText = sender;
		FakeLatestButtonScript.SendNextMessage = MessageSendsNext;
		FakeLatestButtonScript.PlayableAsset = PlayableAsset;
		FakeLatestButtonScript.isTimeLineAnim = isTimeLineAnim;
		FakeLatestButtonScript.playableDirector = playableDirector;
		FakeLatestButtonScript.canreply = replyReady;
		FakeLatestButtonScript.MessageTime = setMessageTime;
		FakeLatestButtonScript.SentByYou = false;
		a7.clip = phoneBuzz;
		if (nextmsg > 11)
		{
			a7.Play();
		}
		NotifButton();
		if (SendPreview && (StoryPath != 0 || nextmsg > 12) && sender != "You")
		{
			MessagePreview();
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
		component.senderName2.text = pname;
		notifcount++;
		if (messages.Count == 7)
		{
			scrollersprite.enabled = true;
		}
		GetComponent<Animator>().Play("cum photo");
		if (whoseInbox != sender)
		{
			a2.clip = phoneBuzz;
			a2.Play();
		}
	}

	public IEnumerator AutoSend()
	{
		AddMessage();
		if (!breakautosend && waitmode == 0)
		{
			yield return new WaitForSeconds(0.2f);
		}
	}

	public IEnumerator NewMessageTimer()
	{
		if (!breakautosend)
		{
			if (waitmode == 0)
			{
				yield return new WaitForSeconds(0.5f);
			}
			if (waitmode == 1)
			{
				yield return new WaitForSeconds(messageSendSpeed / 10f * 7f);
				if (!replies)
				{
					replybar.Typing();
				}
				if (replies && reply1 != "")
				{
					replybar.TypingReply();
				}
				yield return new WaitForSeconds(messageSendSpeed / 10f * 3f);
				replybar.EndTyping();
			}
			if (waitmode == 2)
			{
				yield return new WaitForSeconds(messageSendSpeed / 10f * 7f + 2.1f);
				if (!replies)
				{
					replybar.Typing();
				}
				if (replies && reply1 != "")
				{
					replybar.TypingReply();
				}
				yield return new WaitForSeconds(messageSendSpeed / 10f * 3f + 0.9f);
				replybar.EndTyping();
			}
			if (waitmode == 3)
			{
				yield return new WaitForSeconds(999999f);
			}
			if (waitmode == 4)
			{
				yield return new WaitForSeconds(messageSendSpeed + 25f);
				replybar.canreply = false;
				replybar.HideReplies();
			}
			if (!distraction && distraction)
			{
				StartCoroutine(SendDistraction());
			}
		}
		if (!breakautosend)
		{
			Conversation();
			nextmsg++;
			AddMessage();
		}
	}

	public void ViewReplies()
	{
		replybar.ShowReplies();
	}

	private void PurityMinus()
	{
		if (LoveandInnocence)
		{
			if (innocence > -5f && !a7.isPlaying)
			{
				innocence--;
				a7.clip = takePointSound;
				a7.Play();
			}
			effectanim.Play("Purity -");
			LoveandInnocence = false;
		}
	}

	private void LoveMinus()
	{
		if (LoveandInnocence)
		{
			if (love > -5f && !a7.isPlaying)
			{
				love--;
				a7.clip = takePointSound;
				a7.Play();
			}
			effectanim.Play("love -");
			LoveandInnocence = false;
		}
	}

	private void LovePlus()
	{
		if (LoveandInnocence)
		{
			if (love < 5f && !a7.isPlaying)
			{
				love++;
				a7.clip = addPointSound;
				a7.Play();
			}
			effectanim.Play("Love+");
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
		BreakSendCommunicator.name = "Distraction";
		yield return new WaitForSeconds(10f);
		vidUsed = "";
		vidContent = "";
		isTimeLineAnim = false;
		if (StoryPath == 0)
		{
			msgContent = "I just heard a loud noise!!";
		}
		else
		{
			msgContent = "I just heard a loud noise!! Bowser went to check it out.";
		}
		sender = pname;
		MessageSendsNext = false;
		AddFakeMessage();
		MessageSendsNext = true;
		int reserv = waitmode;
		waitmode = 3;
		yield return new WaitForSeconds(20f);
		waitmode = reserv;
		if (StoryPath == 0)
		{
			msgContent = "You didn't fire that cannon at Bowser's Castle, did you?";
		}
		else
		{
			msgContent = "He's coming back!";
		}
		sender = pname;
		MessageSendsNext = false;
		AddFakeMessage();
		MessageSendsNext = true;
		distraction = false;
		yield return new WaitForSeconds(10f);
		BreakSendCommunicator.name = "Ready";
	}

	public IEnumerator SendGift()
	{
		BreakSendCommunicator.name = "Distraction";
		yield return new WaitForSeconds(10f);
		vidUsed = "";
		vidContent = "";
		isTimeLineAnim = false;
		msgContent = "I just got your present... you really care Q_Q";
		sender = pname;
		MessageSendsNext = false;
		AddFakeMessage();
		MessageSendsNext = true;
		LovePlus();
		int reserv = waitmode;
		waitmode = 3;
		yield return new WaitForSeconds(4f);
		waitmode = reserv;
		distraction = false;
		yield return new WaitForSeconds(1f);
		BreakSendCommunicator.name = "Ready";
	}

	public void PeachPublics()
	{
		a7.clip = phoneSound;
		a7.Play();
		whoseStory = "Peach";
		anim.Play(publics[pCurrent]);
		CheckTimePublics(PeachstoryTime[pCurrent]);
		pCurrent = pSeen;
		publicController.SetActive(value: true);
		publicSender.text = "Pepper";
	}

	public void BowserPublics()
	{
		a7.clip = phoneSound;
		a7.Play();
		whoseStory = "Bowser";
		anim.Play(publics[bSeen]);
		CheckTimePublics(BowserstoryTime[bSeen]);
		bCurrent = bSeen;
		publicController.SetActive(value: true);
		publicSender.text = "Beast";
	}

	public void PublicBack()
	{
		if (whoseStory == "Peach")
		{
			if (pCurrent < 1)
			{
				anim.Play("snapchat public");
				publicController.SetActive(value: false);
				BackButton.SetActive(value: true);
			}
			else
			{
				MonoBehaviour.print("its peach");
				pCurrent--;
				anim.Play(Peachstories[pCurrent]);
				CheckTimePublics(PeachstoryTime[pCurrent]);
				VideoTextHolder.text = Peachstorycontent[pCurrent];
			}
		}
		if (whoseStory == "Bowser")
		{
			if (bCurrent < 1)
			{
				anim.Play("snapchat public");
				publicController.SetActive(value: false);
				BackButton.SetActive(value: true);
			}
			else
			{
				bCurrent--;
				anim.Play(Bowserstories[bCurrent]);
				CheckTimePublics(BowserstoryTime[bCurrent]);
				VideoTextHolder.text = Bowserstorycontent[bCurrent];
			}
		}
	}

	public void PublicForward()
	{
		if (whoseStory == "Peach")
		{
			if (pCurrent < Peachstories.Count - 1)
			{
				pCurrent++;
				if (pSeen < pCurrent)
				{
					pSeen++;
				}
				anim.Play(Peachstories[pCurrent]);
				CheckTimePublics(PeachstoryTime[pCurrent]);
				VideoTextHolder.text = Peachstorycontent[pCurrent];
			}
			else
			{
				pCurrent = 0;
				anim.Play("snapchat public");
				publicController.SetActive(value: false);
				BackButton.SetActive(value: true);
			}
		}
		if (!(whoseStory == "Bowser"))
		{
			return;
		}
		if (bCurrent < Bowserstories.Count - 1)
		{
			bCurrent++;
			if (bSeen < bCurrent)
			{
				bSeen++;
			}
			anim.Play(Bowserstories[bCurrent]);
			CheckTimePublics(BowserstoryTime[bCurrent]);
			VideoTextHolder.text = Bowserstorycontent[bCurrent];
		}
		else
		{
			bCurrent = 0;
			anim.Play("snapchat public");
			BackButton.SetActive(value: true);
			publicController.SetActive(value: false);
		}
	}

	[ContextMenu("PrivatePeach")]
	public void PrivatePeach()
	{
		whoseInbox = pname;
		anim.SetBool("peach", value: true);
		anim.SetBool("bowser", value: false);
		anim.SetBool("lakitu", value: false);
		scroller.transform.localPosition = new Vector3(scroller.transform.localPosition.x, PeachScrollValue, scroller.transform.localPosition.z);
		clicking = false;
	}

	[ContextMenu("PrivateBowser")]
	public void PrivateBowser()
	{
		whoseInbox = bname;
		anim.SetBool("peach", value: false);
		anim.SetBool("bowser", value: true);
		anim.SetBool("lakitu", value: false);
		scroller.transform.localPosition = new Vector3(scroller.transform.localPosition.x, BowserScrollValue, scroller.transform.localPosition.z);
		clicking = false;
	}

	[ContextMenu("PrivateLakitu")]
	public void PrivateLakitu()
	{
		whoseInbox = spyname;
		anim.SetBool("peach", value: false);
		anim.SetBool("bowser", value: false);
		anim.SetBool("lakitu", value: true);
		scroller.transform.localPosition = new Vector3(scroller.transform.localPosition.x, LakituScrollValue, scroller.transform.localPosition.z);
		clicking = false;
	}

	public void PrivateInboxSelector()
	{
		whoseInbox = "";
		anim.SetBool("peach", value: false);
		anim.SetBool("bowser", value: false);
		anim.SetBool("lakitu", value: false);
	}

	public void CheckTimePublics(string SentTime)
	{
		if (int.Parse(SentTime.Split(char.Parse(":"))[0]) == clock.hours)
		{
			if (clock.minutes - int.Parse(SentTime.Split(char.Parse(":"))[1]) > 1)
			{
				PublicTimeHolder.text = clock.minutes - int.Parse(SentTime.Split(char.Parse(":"))[1]) + " minutes ago";
			}
			else
			{
				PublicTimeHolder.text = "1 minute ago";
			}
		}
		else if (int.Parse(SentTime.Split(char.Parse(":"))[0]) + 1 == clock.hours)
		{
			if (clock.minutes < int.Parse(SentTime.Split(char.Parse(":"))[1]))
			{
				if (int.Parse(SentTime.Split(char.Parse(":"))[1]) - clock.minutes > 1)
				{
					PublicTimeHolder.text = int.Parse(SentTime.Split(char.Parse(":"))[1]) - clock.minutes + " minutes ago";
				}
				else
				{
					PublicTimeHolder.text = "1 minute ago";
				}
			}
			else
			{
				PublicTimeHolder.text = "1 hour ago";
			}
		}
		else if (clock.minutes < int.Parse(SentTime.Split(char.Parse(":"))[1]))
		{
			if (clock.hours == int.Parse(SentTime.Split(char.Parse(":"))[0]) + 2)
			{
				PublicTimeHolder.text = "1 hour ago";
			}
			else
			{
				PublicTimeHolder.text = clock.hours - int.Parse(SentTime.Split(char.Parse(":"))[0]) - 1 + " hours ago";
			}
		}
		else
		{
			PublicTimeHolder.text = clock.hours - int.Parse(SentTime.Split(char.Parse(":"))[0]) + " hours ago";
		}
		publicSender.text = sender;
	}

	private void NotifButton()
	{
		if (sender == pname)
		{
			Peachnotif.sprite = icon1;
		}
		if (sender == bname)
		{
			Bowsernotif.sprite = icon1;
		}
	}

	public void ViewStory(string who)
	{
		if (who == "Peach")
		{
			if (pSeen >= Peachstories.Count - 1)
			{
				pCurrent = 0;
			}
			else
			{
				pSeen++;
				pCurrent = pSeen;
			}
			a7.clip = phoneSound;
			a7.Play();
			whoseStory = "Peach";
			sender = "Peach";
			anim.Play(Peachstories[pCurrent]);
			VideoTextHolder.text = Peachstorycontent[pCurrent];
			ClipOpen = true;
			CheckTimePublics(PeachstoryTime[pCurrent]);
			BackButton.SetActive(value: false);
			publicController.SetActive(value: true);
		}
		if (who == "Bowser")
		{
			if (bSeen >= Bowserstories.Count - 1)
			{
				bCurrent = 0;
			}
			else
			{
				bSeen++;
				bCurrent = bSeen;
			}
			a7.clip = phoneSound;
			a7.Play();
			whoseStory = "Bowser";
			sender = "Bowser";
			anim.Play(Bowserstories[bCurrent]);
			VideoTextHolder.text = Bowserstorycontent[bCurrent];
			CheckTimePublics(BowserstoryTime[bCurrent]);
			ClipOpen = true;
			BackButton.SetActive(value: false);
			publicController.SetActive(value: true);
		}
	}

	public void MuteReplies()
	{
		SendPreview = !SendPreview;
	}
}
