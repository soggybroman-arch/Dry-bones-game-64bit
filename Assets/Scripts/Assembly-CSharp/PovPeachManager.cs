using System.Collections.Generic;
using UnityEngine;

public class PovPeachManager : MonoBehaviour
{
	public GameObject CensorBar;

	public AutoFace auto;

	public Transform bubbleorigin;

	public GameObject aBubble;

	public TextBubble thebubble;

	public List<GameObject> allbubbles;

	public Transform pos1;

	public Transform pos2;

	public Transform pos3;

	public PxMSoundManager sndmngr;

	public float arousal;

	public float pleasure;

	public int love;

	public int innocence;

	public int anger;

	private int randomno;

	private int randnext;

	private int randMsg;

	private int msgrange;

	public string currentMsg;

	public string dialog;

	public string op1;

	public string op2;

	public string op3;

	public string lastMsg;

	public POVControls controls;

	public GlowLevel lvls;

	public Animator anim;

	public float intensity;

	public int messagesOnScreen;

	public string pose = "blowjob";

	public string situation;

	public int act;

	public string herMood;

	public int mood;

	public string[] emotions;

	private AnimatorClipInfo[] clip;

	public AudioClip sound;

	public bool canSwitchRandomly;

	public bool thrusting;

	public string animReserve;

	public bool cantalk;

	public Sprite[] fringes;

	public SpriteRenderer fringe;

	public GameObject[] cumshots;

	public int chance;

	public int oneFour;

	public int eyeChance;

	public bool trigger;

	public Transform[] eyetargets;

	public GameObject irisL;

	public GameObject irisR;

	private int whatfringe;

	public CumMeter cumMeter;

	public GameObject ModCommunicator;

	public GameObject PovPoseCommunicator;

	public bool ButtonInteract;

	[ContextMenu("ResetValues")]
	public void ResetValues()
	{
		PovPoseCommunicator = GameObject.FindWithTag("PovPoseObject");
		if (PovPoseCommunicator.name.Contains("titjob"))
		{
			pose = "titjob";
		}
		else
		{
			pose = "blowjob";
		}
		arousal = 0f;
		pleasure = 0f;
		situation = "nothing";
		act = 0;
		herMood = "sad1";
		mood = 11;
		anger = 0;
		thrusting = false;
		canSwitchRandomly = false;
		animReserve = "";
		cantalk = false;
		chance = 0;
		oneFour = 0;
		eyeChance = 0;
		trigger = false;
		anim = GameObject.Find("Animator").GetComponent<Animator>();
		cumMeter.ResetValues();
		currentMsg = "I've never done this before...";
		NewBubble();
	}

	public void InteractDown()
	{
		ButtonInteract = true;
	}

	public void InteractUp()
	{
		ButtonInteract = false;
	}

	private void Start()
	{
		ResetValues();
	}

	[ContextMenu("Refind")]
	public void Refind()
	{
		ModCommunicator = GameObject.FindWithTag("GrandMasterObject");
		fringe = GameObject.Find("Fringe Mug").GetComponent<SpriteRenderer>();
		irisR = GameObject.Find("iris png right");
		irisL = GameObject.Find("iris png left");
		eyetargets[0] = GameObject.Find("normalR").GetComponent<Transform>();
		eyetargets[1] = GameObject.Find("normalL").GetComponent<Transform>();
		eyetargets[2] = GameObject.Find("downR").GetComponent<Transform>();
		eyetargets[3] = GameObject.Find("downL").GetComponent<Transform>();
		eyetargets[4] = GameObject.Find("upR").GetComponent<Transform>();
		eyetargets[5] = GameObject.Find("upL").GetComponent<Transform>();
		eyetargets[6] = GameObject.Find("backR").GetComponent<Transform>();
		eyetargets[7] = GameObject.Find("backL").GetComponent<Transform>();
		cumshots[0] = GameObject.Find("Cum on Jaw").transform.GetChild(0).gameObject;
		cumshots[1] = GameObject.Find("Cum on Jaw").transform.GetChild(1).gameObject;
		cumshots[2] = GameObject.Find("Cum on Jaw").transform.GetChild(2).gameObject;
		anim.Rebind();
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
		CensorBar.SetActive(value: false);
		herMood = emotions[mood];
		auto.mood = mood;
		auto.herMood = herMood;
		oneFour = Random.Range(1, 5);
		lvls.herArousal = arousal;
		lvls.herPleasure = pleasure;
		messagesOnScreen = allbubbles.Count;
		clip = anim.GetCurrentAnimatorClipInfo(0);
		Dialog();
		if (anim.GetCurrentAnimatorStateInfo(0).normalizedTime % 1f > 0.98f)
		{
			CycleAnim();
		}
		switch (pose)
		{
		case "blowjob":
			switch (clip[0].clip.name)
			{
			case "pov bj start nervous":
				situation = "nothing";
				cantalk = false;
				if (Input.GetKeyDown(KeyCode.LeftShift) || ButtonInteract)
				{
					currentMsg = "I hope I can do a good job...";
					NewBubble();
					anim.Play("pov hj 1 slow");
				}
				break;
			case "pov hj 1 slow":
				situation = "jerk";
				cantalk = true;
				break;
			case "pov hj 1":
				situation = "jerk";
				cantalk = true;
				break;
			case "pov bj 1":
				situation = "suck";
				break;
			case "pov bj 1 thrust 1":
				situation = "throat";
				canSwitchRandomly = false;
				if (anim.GetCurrentAnimatorStateInfo(0).normalizedTime % 1f > 0.95f)
				{
					if (thrusting)
					{
						anim.Play("pov bj 1 thrust 3 choke");
					}
					if (!thrusting)
					{
						anim.Play(animReserve.ToString());
					}
				}
				if (!thrusting)
				{
					anim.Play(animReserve.ToString());
				}
				if (arousal > 12f)
				{
					cumshots[0].SetActive(value: true);
				}
				if (pleasure > 10f)
				{
					cumshots[1].SetActive(value: true);
				}
				if (arousal > 19f)
				{
					cumshots[2].SetActive(value: true);
				}
				if (pleasure >= 15f)
				{
					fringe.sprite = fringes[3];
				}
				if (pleasure >= 35f)
				{
					fringe.sprite = fringes[4];
				}
				break;
			case "pov bj 1 thrust 3 choke":
				foreach (GameObject allbubble in allbubbles)
				{
					Object.Destroy(allbubble);
				}
				allbubbles.Clear();
				situation = "cough";
				cantalk = false;
				canSwitchRandomly = false;
				if (anim.GetCurrentAnimatorStateInfo(0).normalizedTime % 1f > 0.95f)
				{
					trigger = true;
					anim.Play("pov bj 1 gasp");
				}
				break;
			case "pov bj 1 gasp":
				situation = "gasp";
				canSwitchRandomly = false;
				if (anim.GetCurrentAnimatorStateInfo(0).normalizedTime % 1f > 0.95f)
				{
					if (oneFour == 1 || oneFour == 2)
					{
						anim.Play("pov hj 1 slow");
					}
					if (oneFour == 3 || oneFour == 4)
					{
						anim.Play("pov bj 1");
					}
				}
				break;
			case "pov headpat hj 1":
				situation = "patting";
				if (anim.GetCurrentAnimatorStateInfo(0).normalizedTime % 1f > 0.48f && anim.GetCurrentAnimatorStateInfo(0).normalizedTime % 1f < 0.5f)
				{
					if (anger > 1)
					{
						anger -= 2;
					}
					arousal++;
				}
				if (arousal > 5f)
				{
					fringe.sprite = fringes[0];
				}
				if (arousal >= 5f)
				{
					fringe.sprite = fringes[1];
				}
				if (arousal >= 15f)
				{
					fringe.sprite = fringes[2];
				}
				if (messagesOnScreen == 0 && randMsg == 3)
				{
					NewBubble();
				}
				cantalk = true;
				break;
			case "pov bj cum 1 shock":
				situation = "gasp";
				if (anim.GetCurrentAnimatorStateInfo(0).normalizedTime % 1f > 0.95f)
				{
					allbubbles.Clear();
					cantalk = true;
					anim.Play("pov bj cum 1 shock after");
				}
				break;
			case "pov bj cum 1 shock after":
				if (messagesOnScreen == 0 && cantalk)
				{
					NewBubble();
				}
				cantalk = false;
				break;
			}
			switch (situation)
			{
			case "nothing":
				act = 0;
				break;
			case "jerk":
				act = 1;
				break;
			case "jerk2":
				act = 2;
				break;
			case "suck":
				act = 3;
				break;
			case "suck2":
				act = 4;
				break;
			case "throat":
				act = 5;
				break;
			case "throat2":
				act = 6;
				break;
			case "cough":
				act = 7;
				break;
			case "gasping":
				act = 8;
				break;
			case "patting":
				act = 9;
				break;
			}
			if (Input.GetKeyDown(KeyCode.LeftShift) || ButtonInteract)
			{
				if (!thrusting)
				{
					animReserve = clip[0].clip.name;
				}
				thrusting = true;
				if (situation == "suck")
				{
					if (herMood == "happy1" || herMood == "happy2" || herMood == "pleasure1" || herMood == "pleasure2")
					{
						pleasure++;
					}
					else
					{
						if (anger < 40)
						{
							anger++;
						}
						if (pleasure > 0f)
						{
							pleasure--;
						}
					}
					anim.Play("pov bj 1 thrust 1");
				}
				if (situation == "jerk")
				{
					anim.Play("pov headpat hj 1");
				}
				lvls.Apply();
			}
			if (Input.GetKeyUp(KeyCode.LeftShift) || !ButtonInteract)
			{
				if (situation == "throat" && allbubbles.Count == 0)
				{
					NewBubble();
				}
				thrusting = false;
				if (situation == "patting")
				{
					anim.Play("pov hj 1 slow");
				}
			}
			if (anger > 8 && anger < 30)
			{
				mood = 0;
			}
			if (anger > 30)
			{
				mood = 1;
			}
			if (arousal > 5f && anger < 5)
			{
				mood = 6;
			}
			if (arousal > 15f && anger < 1)
			{
				mood = 7;
			}
			if (pleasure > 15f)
			{
				mood = 9;
			}
			if (pleasure > 23f)
			{
				mood = 10;
			}
			break;
		case "titjob":
			switch (clip[0].clip.name)
			{
			case "pov bj start nervous":
				anim.Play("pov titjob start");
				break;
			case "pov titjob slow":
				situation = "rub";
				cantalk = true;
				break;
			case "pov titjob slow base":
				situation = "rub";
				cantalk = true;
				break;
			case "pov titjob slow tip":
				situation = "rub";
				cantalk = true;
				break;
			case "pov titjob still tip":
				situation = "still";
				cantalk = true;
				break;
			case "pov titjob still shaft":
				situation = "still";
				cantalk = true;
				break;
			case "pov titjob still base":
				situation = "still";
				cantalk = true;
				break;
			case "pov titjob still lick":
				situation = "lick";
				cantalk = true;
				break;
			case "pov titjob tip lick":
				situation = "lick";
				cantalk = true;
				break;
			case "pov titjob shaft lick":
				situation = "lick";
				cantalk = true;
				break;
			case "pov titjob tip":
				situation = "fast";
				cantalk = true;
				break;
			case "pov titjob base":
				situation = "fast";
				cantalk = true;
				break;
			case "pov titjob still shaft headrub":
				situation = "patting";
				if (anim.GetCurrentAnimatorStateInfo(0).normalizedTime % 1f > 0.48f && anim.GetCurrentAnimatorStateInfo(0).normalizedTime % 1f < 0.5f)
				{
					if (anger > 1)
					{
						anger -= 2;
					}
					arousal++;
				}
				if (arousal > 5f)
				{
					fringe.sprite = fringes[0];
				}
				if (arousal >= 5f)
				{
					fringe.sprite = fringes[1];
				}
				if (arousal >= 15f)
				{
					fringe.sprite = fringes[2];
				}
				if (messagesOnScreen == 0 && randMsg == 3)
				{
					NewBubble();
				}
				cantalk = true;
				break;
			case "pov titjob still tip headrub":
				situation = "patting";
				if (anim.GetCurrentAnimatorStateInfo(0).normalizedTime % 1f > 0.48f && anim.GetCurrentAnimatorStateInfo(0).normalizedTime % 1f < 0.5f)
				{
					if (anger > 1)
					{
						anger -= 2;
					}
					arousal++;
				}
				if (arousal > 5f)
				{
					fringe.sprite = fringes[0];
				}
				if (arousal >= 5f)
				{
					fringe.sprite = fringes[1];
				}
				if (arousal >= 15f)
				{
					fringe.sprite = fringes[2];
				}
				if (messagesOnScreen == 0 && randMsg == 3)
				{
					NewBubble();
				}
				cantalk = true;
				break;
			case "pov titjob still base headrub":
				situation = "patting";
				if (anim.GetCurrentAnimatorStateInfo(0).normalizedTime % 1f > 0.48f && anim.GetCurrentAnimatorStateInfo(0).normalizedTime % 1f < 0.5f)
				{
					if (anger > 1)
					{
						anger -= 2;
					}
					arousal++;
				}
				if (arousal > 5f)
				{
					fringe.sprite = fringes[0];
				}
				if (arousal >= 5f)
				{
					fringe.sprite = fringes[1];
				}
				if (arousal >= 15f)
				{
					fringe.sprite = fringes[2];
				}
				if (messagesOnScreen == 0 && randMsg == 3)
				{
					NewBubble();
				}
				cantalk = true;
				break;
			case "pov titjob start":
				situation = "nothing";
				cantalk = false;
				if (Input.GetKeyDown(KeyCode.LeftShift))
				{
					chance = Random.Range(1, 5);
					if (chance == 1)
					{
						anim.Play("pov titjob slow");
					}
					if (chance == 2)
					{
						anim.Play("pov titjob slow tip");
					}
					if (chance == 3)
					{
						anim.Play("pov titjob slow base");
					}
				}
				break;
			case "pov titjob Cum":
				situation = "gasp";
				if (anim.GetCurrentAnimatorStateInfo(0).normalizedTime % 1f > 0.95f)
				{
					allbubbles.Clear();
					cantalk = true;
					anim.Play("pov titjob post came");
				}
				break;
			case "pov titjob post came":
				if (messagesOnScreen == 0 && cantalk)
				{
					NewBubble();
				}
				cantalk = false;
				break;
			}
			if (Input.GetKeyDown(KeyCode.LeftShift))
			{
				if (!thrusting)
				{
					animReserve = clip[0].clip.name;
				}
				thrusting = true;
				if (situation == "still" || situation == "lick")
				{
					if (herMood == "happy1" || herMood == "happy2" || herMood == "pleasure1" || herMood == "pleasure2")
					{
						pleasure++;
					}
					if (clip[0].clip.name == "pov titjob still shaft" || clip[0].clip.name == "pov titjob still lick" || clip[0].clip.name == "pov titjob shaft lick")
					{
						anim.Play("pov titjob thrust shaft");
					}
					if (clip[0].clip.name == "pov titjob still tip" || clip[0].clip.name == "pov titjob tip lick")
					{
						anim.Play("pov titjob thrust tip");
					}
					if (clip[0].clip.name == "pov titjob still base")
					{
						anim.Play("pov titjob thrust base");
					}
				}
				if (situation == "rub" || situation == "fast")
				{
					if (clip[0].clip.name == "pov titjob slow")
					{
						anim.Play("pov titjob still shaft headrub");
					}
					if (clip[0].clip.name == "pov titjob slow tip" || clip[0].clip.name == "pov titjob tip")
					{
						anim.Play("pov titjob still tip headrub");
					}
					if (clip[0].clip.name == "pov titjob slow base" || clip[0].clip.name == "pov titjob base")
					{
						anim.Play("pov titjob still base headrub");
					}
				}
				lvls.Apply();
			}
			if (Input.GetKeyUp(KeyCode.LeftShift))
			{
				if (situation == "thrust")
				{
					if (allbubbles.Count == 0)
					{
						NewBubble();
					}
					if (clip[0].clip.name == "pov titjob thrust shaft")
					{
						anim.Play("pov titjob still shaft");
					}
					if (clip[0].clip.name == "pov titjob thrust tip")
					{
						anim.Play("pov titjob still tip");
					}
					if (clip[0].clip.name == "pov titjob thrust base")
					{
						anim.Play("pov titjob still base");
					}
				}
				thrusting = false;
				if (situation == "patting")
				{
					if (clip[0].clip.name == "pov titjob still shaft headrub")
					{
						anim.Play("pov titjob slow");
					}
					if (clip[0].clip.name == "pov titjob still tip headrub")
					{
						anim.Play("pov titjob slow tip");
					}
					if (clip[0].clip.name == "pov titjob still base headrub")
					{
						anim.Play("pov titjob slow base");
					}
				}
			}
			if (anger > 8 && anger < 30)
			{
				mood = 0;
			}
			if (anger > 30)
			{
				mood = 1;
			}
			if (arousal > 5f && anger < 5)
			{
				mood = 6;
			}
			if (arousal > 15f && anger < 1)
			{
				mood = 7;
			}
			if (pleasure > 15f)
			{
				mood = 9;
			}
			if (pleasure > 23f)
			{
				mood = 10;
			}
			break;
		}
		EyesRandom();
		randomno = Random.Range(1, 211);
		if (randomno == 99 && lastMsg != currentMsg)
		{
			NewBubble();
		}
		if (Input.GetKeyDown(KeyCode.Q))
		{
			NewBubble();
		}
		if (allbubbles.Count <= 0 || !allbubbles[0])
		{
			return;
		}
		if (allbubbles[0].GetComponent<TextBubble>().timer < 0)
		{
			allbubbles.Remove(allbubbles[0]);
		}
		if (allbubbles[0].GetComponent<TextBubble>().timer > 0)
		{
			allbubbles[0].transform.position = Vector3.MoveTowards(allbubbles[0].transform.position, pos1.transform.position, 0.07f);
		}
		if (allbubbles.Count > 1)
		{
			if (allbubbles[1].GetComponent<TextBubble>().timer > 0)
			{
				allbubbles[1].transform.position = Vector3.MoveTowards(allbubbles[1].transform.position, pos2.transform.position, 0.07f);
			}
			if (allbubbles.Count > 2 && allbubbles[2].GetComponent<TextBubble>().timer > 0)
			{
				allbubbles[2].transform.position = Vector3.MoveTowards(allbubbles[2].transform.position, pos3.transform.position, 0.07f);
			}
		}
	}

	public void CycleAnim()
	{
		if (Random.Range(1, 3) == 1)
		{
			eyeChance = Random.Range(1, 3);
		}
		switch (pose)
		{
		case "blowjob":
		{
			string text = situation;
			if (text == null)
			{
				break;
			}
			switch (text)
			{
			case "nothing":
				break;
			case "jerk2":
				break;
			case "suck2":
				break;
			case "throat":
				break;
			case "throat2":
				break;
			case "cough":
				break;
			case "gasp":
				break;
			case "edge":
				break;
			case "cum":
				break;
			case "came":
				break;
			case "jerk":
				chance = Random.Range(1, 25);
				if (arousal >= 10f || anger >= 20)
				{
					if (chance == 1)
					{
						anim.Play("pov bj 1");
					}
					if (chance == 2)
					{
						anim.Play("pov hj 1 slow");
					}
					if (chance == 3)
					{
						anim.Play("pov hj 1");
					}
					if (chance == 4)
					{
						anim.Play("pov bj hj");
					}
				}
				if (arousal < 10f && anger < 20)
				{
					if (chance == 1)
					{
						anim.Play("pov bj 1");
					}
					if (chance == 2)
					{
						anim.Play("pov bj 1");
					}
				}
				break;
			case "suck":
				chance = Random.Range(1, 25);
				if (arousal >= 10f || anger >= 20)
				{
					if (chance == 1)
					{
						anim.Play("pov hj slow");
					}
					if (chance == 3)
					{
						anim.Play("pov hj 1");
					}
					if (chance == 4)
					{
						anim.Play("pov bj hj");
					}
				}
				if (arousal < 10f && anger < 20 && chance > 0 && chance < 5)
				{
					anim.Play("pov hj 1 slow");
				}
				break;
			}
			break;
		}
		case "titjob":
			switch (situation)
			{
			case "rub":
				chance = Random.Range(1, 25);
				if (chance == 4)
				{
					anim.Play("pov titjob still shaft");
				}
				if (chance == 5)
				{
					anim.Play("pov titjob still tip");
				}
				if (chance == 6)
				{
					anim.Play("pov titjob still base");
				}
				if (chance == 7 && arousal >= 10f)
				{
					anim.Play("pov titjob still lick");
				}
				if (chance == 8 && arousal >= 10f)
				{
					anim.Play("pov titjob tip lick");
				}
				if (chance == 9 && arousal >= 10f)
				{
					anim.Play("pov titjob shaft lick");
				}
				if (chance == 10 && arousal >= 20f)
				{
					anim.Play("pov titjob tip");
				}
				if (chance == 11 && arousal >= 20f)
				{
					anim.Play("pov titjob base");
				}
				break;
			case "still":
				chance = Random.Range(1, 25);
				if (chance == 1)
				{
					anim.Play("pov titjob slow");
				}
				if (chance == 2)
				{
					anim.Play("pov titjob slow tip");
				}
				if (chance == 3)
				{
					anim.Play("pov titjob slow base");
				}
				if (chance == 7 && arousal >= 10f)
				{
					anim.Play("pov titjob still lick");
				}
				if (chance == 8 && arousal >= 10f)
				{
					anim.Play("pov titjob tip lick");
				}
				if (chance == 9 && arousal >= 10f)
				{
					anim.Play("pov titjob shaft lick");
				}
				if (chance == 10 && arousal >= 20f)
				{
					anim.Play("pov titjob tip");
				}
				if (chance == 11 && arousal >= 20f)
				{
					anim.Play("pov titjob base");
				}
				break;
			case "lick":
				chance = Random.Range(1, 25);
				if (chance == 1)
				{
					anim.Play("pov titjob slow");
				}
				if (chance == 2)
				{
					anim.Play("pov titjob slow tip");
				}
				if (chance == 3)
				{
					anim.Play("pov titjob slow base");
				}
				if (chance == 4)
				{
					anim.Play("pov titjob still shaft");
				}
				if (chance == 5)
				{
					anim.Play("pov titjob still tip");
				}
				if (chance == 6)
				{
					anim.Play("pov titjob still base");
				}
				if (chance == 10 && arousal >= 20f)
				{
					anim.Play("pov titjob tip");
				}
				if (chance == 11 && arousal >= 20f)
				{
					anim.Play("pov titjob base");
				}
				break;
			case "fast":
				chance = Random.Range(1, 25);
				if (chance == 1)
				{
					anim.Play("pov titjob slow");
				}
				if (chance == 2)
				{
					anim.Play("pov titjob slow tip");
				}
				if (chance == 3)
				{
					anim.Play("pov titjob slow base");
				}
				if (chance == 4)
				{
					anim.Play("pov titjob still shaft");
				}
				if (chance == 5)
				{
					anim.Play("pov titjob still tip");
				}
				if (chance == 6)
				{
					anim.Play("pov titjob still base");
				}
				if (chance == 7 && arousal >= 10f)
				{
					anim.Play("pov titjob still lick");
				}
				if (chance == 8 && arousal >= 10f)
				{
					anim.Play("pov titjob tip lick");
				}
				if (chance == 9 && arousal >= 10f)
				{
					anim.Play("pov titjob shaft lick");
				}
				break;
			case "nothing":
				break;
			}
			break;
		}
	}

	public void EyesRandom()
	{
		if (eyeChance == 1)
		{
			irisR.transform.position = Vector3.MoveTowards(irisR.transform.position, eyetargets[0].transform.position, Vector3.Distance(irisR.transform.position, eyetargets[0].transform.position) * 0.2f);
			irisL.transform.position = Vector3.MoveTowards(irisL.transform.position, eyetargets[1].transform.position, Vector3.Distance(irisL.transform.position, eyetargets[1].transform.position) * 0.2f);
		}
		if (eyeChance == 2)
		{
			irisR.transform.position = Vector3.MoveTowards(irisR.transform.position, eyetargets[2].transform.position, Vector3.Distance(irisR.transform.position, eyetargets[2].transform.position) * 0.2f);
			irisL.transform.position = Vector3.MoveTowards(irisL.transform.position, eyetargets[3].transform.position, Vector3.Distance(irisL.transform.position, eyetargets[3].transform.position) * 0.2f);
		}
		if (eyeChance == 3)
		{
			irisR.transform.position = Vector3.MoveTowards(irisR.transform.position, eyetargets[4].transform.position, 0.1f);
			irisL.transform.position = Vector3.MoveTowards(irisL.transform.position, eyetargets[5].transform.position, 0.1f);
		}
		if (eyeChance == 4)
		{
			irisR.transform.position = Vector3.MoveTowards(irisR.transform.position, eyetargets[6].transform.position, 0.1f);
			irisL.transform.position = Vector3.MoveTowards(irisL.transform.position, eyetargets[7].transform.position, 0.1f);
		}
	}

	private void FixedUpdate()
	{
		int value = Random.Range(-1, 100);
		anim.SetInteger("rand", value);
	}

	[ContextMenu("SpeechBubble")]
	public void NewBubble()
	{
		if (!(dialog != "") || !(dialog != lastMsg))
		{
			return;
		}
		if (allbubbles.Count > 2)
		{
			foreach (GameObject allbubble in allbubbles)
			{
				Object.Destroy(allbubble);
			}
			allbubbles.Clear();
		}
		GameObject gameObject = Object.Instantiate(aBubble, bubbleorigin.position, Quaternion.identity, base.gameObject.transform);
		thebubble = gameObject.GetComponent<TextBubble>();
		allbubbles.Add(thebubble.gameObject);
		thebubble.msg.text = dialog;
		lastMsg = dialog;
	}

	public void Dialog()
	{
		op1 = "";
		op2 = "";
		op3 = "";
		switch (herMood)
		{
		case "angry1":
			switch (situation)
			{
			case "gasp":
				op1 = "Hey! What's wrong with you!";
				op2 = "You jerk! You almost choked me!";
				op3 = "What are you trying to do??";
				if (trigger)
				{
					anger += 3;
				}
				break;
			}
			trigger = false;
			break;
		case "angry2":
			switch (situation)
			{
			case "gasp":
				op1 = "Stop choking me, prick!";
				op2 = "You're gonna suffocate me!";
				op3 = "Stop it, you sick freak";
				if (trigger)
				{
					anger += 3;
				}
				break;
			}
			trigger = false;
			break;
		case "bored1":
			switch (situation)
			{
			}
			trigger = false;
			break;
		case "bored2":
			switch (situation)
			{
			}
			trigger = false;
			break;
		case "flirty1":
			switch (situation)
			{
			}
			trigger = false;
			break;
		case "flirty2":
			switch (situation)
			{
			}
			trigger = false;
			break;
		case "happy1":
			switch (situation)
			{
			case "gasp":
				op1 = "You like that?";
				op2 = "Did that feel good?";
				op3 = "I felt that way back in my throat.";
				if (trigger)
				{
					pleasure++;
				}
				break;
			}
			trigger = false;
			break;
		case "happy2":
			switch (situation)
			{
			case "gasp":
				op1 = "That's such a rush!";
				if (trigger)
				{
					pleasure += 2f;
				}
				break;
			}
			trigger = false;
			break;
		case "normal":
			switch (situation)
			{
			}
			trigger = false;
			break;
		case "pleasure1":
			switch (situation)
			{
			}
			trigger = false;
			break;
		case "pleasure2":
			switch (situation)
			{
			}
			trigger = false;
			break;
		case "sad1":
			switch (situation)
			{
			case "nothing":
				op1 = "Umm...";
				op2 = "Mario..?";
				op3 = "Are you ready?";
				break;
			case "jerk":
				op1 = "Is this good?";
				op2 = "Umm... Like this?";
				op3 = "Isn't this weird?";
				break;
			case "gasp":
				op1 = "Oh my god! You can't do that to me!";
				op2 = "Stop! I can't handle that!";
				op3 = "That's way too rough, Mario!";
				if (trigger)
				{
					anger += 6;
				}
				break;
			}
			trigger = false;
			break;
		case "sad2":
			switch (situation)
			{
			}
			trigger = false;
			break;
		case "scared1":
			switch (situation)
			{
			}
			trigger = false;
			break;
		case "scared2":
			switch (situation)
			{
			}
			trigger = false;
			break;
		case "shocked1":
			switch (situation)
			{
			}
			trigger = false;
			break;
		case "shocked2":
			switch (situation)
			{
			}
			trigger = false;
			break;
		case "teasing1":
			switch (situation)
			{
			}
			trigger = false;
			break;
		case "teasing2":
			switch (situation)
			{
			}
			trigger = false;
			break;
		}
		msgrange = 4;
		if (op3 == "")
		{
			msgrange = 3;
		}
		if (op2 == "")
		{
			msgrange = 2;
		}
		if (op1 == "")
		{
			msgrange = 1;
		}
		randMsg = Random.Range(1, msgrange);
		if (randMsg == 1)
		{
			dialog = op1;
		}
		if (randMsg == 2)
		{
			dialog = op2;
		}
		if (randMsg == 3)
		{
			dialog = op3;
		}
	}

	public void OldDialog()
	{
		op1 = "";
		op2 = "";
		op3 = "";
		switch (act | mood)
		{
		}
		msgrange = 4;
		if (op3 == "")
		{
			msgrange = 3;
		}
		if (op2 == "")
		{
			msgrange = 2;
		}
		if (op1 == "")
		{
			msgrange = 1;
		}
		randMsg = Random.Range(1, msgrange);
		if (randMsg == 1)
		{
			dialog = op1;
		}
		if (randMsg == 2)
		{
			dialog = op2;
		}
		if (randMsg == 3)
		{
			dialog = op3;
		}
	}
}
