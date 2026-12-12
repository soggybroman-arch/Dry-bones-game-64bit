using UnityEngine;

public class Outfit : MonoBehaviour
{
	public int whatOutfit;

	public int handnumberleft;

	public int handnumberright;

	public SpriteRenderer GloveLeft;

	public SpriteRenderer GloveRight;

	public SpriteRenderer HandLeft;

	public SpriteRenderer HandRight;

	public Sprite[] gloves;

	public Sprite[] hands;

	public GameObject[] gloveObjects;

	public SpriteRenderer Glovemask1;

	public SpriteRenderer Glovemask2;

	public SpriteRenderer Glovemask3;

	public SpriteRenderer Glovemask4;

	public SpriteRenderer SelfieArmnudeL;

	public SpriteRenderer SelfieArmnudeR;

	public SpriteRenderer SelfieArmDressL;

	public SpriteRenderer SelfieArmDressR;

	public Sprite maskwhite;

	public Sprite maskskin;

	public bool otherphone;

	public int outfit;

	public GameObject spikedcollar;

	public GameObject ShoeR;

	public GameObject ShoeL;

	public GameObject TennisShoeR;

	public GameObject TennisShoeL;

	public GameObject RedHeelR;

	public GameObject RedHeelL;

	public GameObject SandalR;

	public GameObject SandalL;

	public SpriteRenderer[] Normal;

	public SpriteRenderer[] Tennis;

	public SpriteRenderer[] Bikini;

	public SpriteRenderer hat;

	public SpriteRenderer earringR;

	public SpriteRenderer earringL;

	public SpriteRenderer collar;

	public SpriteRenderer Normalbrooch;

	public SpriteRenderer Bikinibrooch;

	public SpriteRenderer top;

	public SpriteRenderer waist;

	public SpriteRenderer waistover;

	public SpriteRenderer belt;

	public SpriteRenderer skirt;

	public SpriteRenderer boobR;

	public SpriteRenderer boobL;

	public SpriteRenderer braR;

	public SpriteRenderer braL;

	public SpriteRenderer shoulderR;

	public SpriteRenderer shoulderL;

	public SpriteRenderer chest;

	public SpriteRenderer hips;

	public SpriteRenderer stomachmask;

	public SpriteRenderer waistmask;

	public SpriteRenderer chestmask;

	public SpriteRenderer foot1;

	public SpriteRenderer foot2;

	public SpriteRenderer shoe1;

	public SpriteRenderer shoe2;

	public Sprite waistnude;

	public Sprite stomachmasknude;

	public Sprite chestmasknude;

	private int rotation = 1;

	[Header("Body Rotation")]
	public Sprite hipsmug;

	public Sprite hips34;

	public Sprite hipsside;

	public Sprite waistmug;

	public Sprite waist34;

	public Sprite waistside;

	public Sprite chestmug;

	public Sprite chest34;

	public Sprite chestside;

	[Space]
	[Header("Normal")]
	public Sprite dresstop;

	public Sprite pinkdressboob;

	public Sprite normalbrooche;

	public Sprite dresswaist;

	public Sprite shoulderpuff;

	public Sprite dresscollar;

	public GameObject dressholder;

	public Sprite stomachmaskpink;

	public Sprite chestmaskpink;

	[Space]
	[Header("tennis")]
	public Sprite TennisTop;

	public Sprite TennisSkirt;

	[Space]
	[Header("yukata")]
	public GameObject yukataDressHolder;

	public SpriteRenderer sleeve1;

	public SpriteRenderer sleeve2;

	public SpriteRenderer sleeve3;

	public SpriteRenderer sleeve4;

	public Sprite yukatatop;

	[Space]
	[Header("bikini")]
	public Sprite bikinibra;

	public Sprite bikini;

	public Sprite bikinitop;

	public GameObject bikiniholder;

	public Sprite brooche2;

	[Space]
	private bool earringswitch;

	private bool spikecollar;

	private bool barefoot;

	private int earring;

	public Sprite earringDefault;

	public Sprite earringHeart;

	[Space]
	public Sprite blank;

	private bool HerGloves;

	public SceneManage scen;

	private Animator anim;

	public EventType KeyDown { get; private set; }

	private void Start()
	{
		NormalDress();
		GlovesOn();
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
		if (Input.GetKeyDown(KeyCode.K) && Input.GetKeyDown(KeyCode.Y))
		{
			if (whatOutfit < 5)
			{
				whatOutfit++;
			}
			if (whatOutfit == 5)
			{
				whatOutfit = 0;
			}
		}
		if (Input.GetKeyDown(KeyCode.Alpha1))
		{
			whatOutfit = 0;
		}
		if (Input.GetKeyDown(KeyCode.Alpha2))
		{
			whatOutfit = 1;
		}
		if (Input.GetKeyDown(KeyCode.Alpha3))
		{
			whatOutfit = 2;
		}
		if (Input.GetKeyDown(KeyCode.Alpha4))
		{
			whatOutfit = 3;
		}
		if (Input.GetKeyDown(KeyCode.Alpha5))
		{
			whatOutfit = 4;
		}
		anim = GetComponent<Animator>();
	}

	private void OnSceneGUI()
	{
		if (Event.current.isKey && Event.current.type == KeyDown)
		{
			if (Event.current.keyCode == KeyCode.O)
			{
				RightHand();
			}
			if (Event.current.keyCode == KeyCode.P)
			{
				LeftHand();
			}
		}
	}

	public void SelectedOutfit()
	{
		if (whatOutfit == 40)
		{
			if (whatOutfit == 0)
			{
				Nude();
			}
			if (whatOutfit == 1)
			{
				NormalDress();
				GlovesOn();
			}
			if (whatOutfit == 2)
			{
				NormalDress();
				GlovesOff();
			}
			if (whatOutfit == 3)
			{
				TennisOutfit();
			}
			if (whatOutfit == 4)
			{
				BikiniOutfit();
			}
			if (whatOutfit == 5)
			{
				YukataOutfit();
			}
		}
	}

	[ContextMenu("Left Hand")]
	public void LeftHand()
	{
		if (handnumberleft == hands.Length)
		{
			handnumberleft = 0;
		}
		if (handnumberleft < hands.Length)
		{
			handnumberleft++;
		}
		GloveLeft.sprite = gloves[handnumberleft];
		HandLeft.sprite = hands[handnumberleft];
	}

	[ContextMenu("Right Hand")]
	public void RightHand()
	{
		if (handnumberright == hands.Length)
		{
			handnumberright = 0;
		}
		if (handnumberright < hands.Length)
		{
			handnumberright++;
		}
		GloveLeft.sprite = gloves[handnumberright];
		HandRight.sprite = hands[handnumberright];
	}

	[ContextMenu("GlovesOff")]
	public void GlovesOff()
	{
		GameObject[] array = gloveObjects;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(value: false);
		}
		if (Glovemask1 != null)
		{
			Glovemask1.sprite = maskskin;
		}
		if (Glovemask2 != null)
		{
			Glovemask2.sprite = maskskin;
		}
		if (Glovemask1 != null)
		{
			Glovemask3.sprite = maskskin;
		}
		if (Glovemask1 != null)
		{
			Glovemask4.sprite = maskskin;
		}
	}

	[ContextMenu("GlovesOn")]
	public void GlovesOn()
	{
		GameObject[] array = gloveObjects;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(value: true);
		}
		Glovemask3.sprite = maskwhite;
		Glovemask4.sprite = maskwhite;
	}

	[ContextMenu("Rotation Cycle")]
	public void RotationCycle()
	{
		if (rotation == 3)
		{
			hips.sprite = hipsside;
			waist.sprite = waistside;
			chest.sprite = chestside;
			rotation = 0;
		}
		if (rotation == 2)
		{
			hips.sprite = hips34;
			waist.sprite = waist34;
			chest.sprite = chest34;
			rotation = 3;
		}
		if (rotation == 1)
		{
			hips.sprite = hipsmug;
			waist.sprite = waistmug;
			chest.sprite = chestmug;
			rotation = 2;
		}
		if (rotation == 0)
		{
			rotation = 1;
		}
	}

	[ContextMenu("nude")]
	public void Nude()
	{
		MonoBehaviour.print("calling nude");
		if (base.gameObject.name == "Animator")
		{
			if (shoulderL != null)
			{
				shoulderL.sprite = blank;
			}
			if (shoulderR != null)
			{
				shoulderR.sprite = blank;
			}
			if (waist != null)
			{
				waist.sprite = waistnude;
			}
			Normalbrooch.enabled = false;
			Bikinibrooch.enabled = false;
			collar.sprite = blank;
			top.sprite = blank;
			belt.sprite = blank;
			skirt.sprite = blank;
			boobR.enabled = true;
			boobL.enabled = true;
			braR.sprite = blank;
			braL.sprite = blank;
			waistmask.sprite = chestmasknude;
			chestmask.sprite = chestmasknude;
			dressholder.SetActive(value: false);
			shoulderL.sprite = blank;
			shoulderR.sprite = blank;
			waistover.enabled = false;
			yukataDressHolder.SetActive(value: false);
			sleeve1.enabled = false;
			sleeve2.enabled = false;
			sleeve3.enabled = false;
			sleeve4.enabled = false;
			bikiniholder.SetActive(value: false);
			TennisShoeL.SetActive(value: false);
			TennisShoeR.SetActive(value: false);
			RedHeelL.SetActive(value: false);
			RedHeelR.SetActive(value: false);
			SandalL.SetActive(value: false);
			SandalR.SetActive(value: false);
			SelfieArmnudeL.enabled = true;
			SelfieArmnudeR.enabled = true;
			SelfieArmDressR.enabled = false;
			SelfieArmDressL.enabled = false;
		}
	}

	[ContextMenu("Normal Dress")]
	public void NormalDress()
	{
		if (!otherphone)
		{
			Nude();
			RedHeelR.SetActive(value: true);
			RedHeelL.SetActive(value: true);
			waist.sprite = dresswaist;
			bikiniholder.SetActive(value: false);
			collar.sprite = dresscollar;
			Normalbrooch.enabled = true;
			top.sprite = dresstop;
			belt.sprite = blank;
			skirt.sprite = blank;
			braR.sprite = pinkdressboob;
			braL.sprite = pinkdressboob;
			shoulderL.sprite = shoulderpuff;
			shoulderR.sprite = shoulderpuff;
			dressholder.SetActive(value: true);
			waistover.enabled = true;
			waistmask.sprite = stomachmaskpink;
			chestmask.sprite = chestmaskpink;
			SelfieArmnudeL.enabled = false;
			SelfieArmnudeR.enabled = false;
			SelfieArmDressR.enabled = true;
			SelfieArmDressL.enabled = true;
		}
	}

	[ContextMenu("Tennis")]
	public void TennisOutfit()
	{
		Nude();
		GameObject[] array = gloveObjects;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(value: false);
		}
		if (Glovemask1 != null)
		{
			Glovemask1.sprite = maskskin;
		}
		if (Glovemask2 != null)
		{
			Glovemask2.sprite = maskskin;
		}
		if (Glovemask1 != null)
		{
			Glovemask3.sprite = maskskin;
		}
		if (Glovemask1 != null)
		{
			Glovemask4.sprite = maskskin;
		}
		SelfieArmnudeL.enabled = true;
		SelfieArmnudeR.enabled = true;
		SelfieArmDressR.enabled = false;
		SelfieArmDressL.enabled = false;
		waist.sprite = dresswaist;
		skirt.sprite = TennisSkirt;
		RedHeelR.SetActive(value: false);
		RedHeelL.SetActive(value: false);
		TennisShoeL.SetActive(value: true);
		TennisShoeR.SetActive(value: true);
		top.sprite = TennisTop;
		collar.sprite = dresscollar;
		waistover.enabled = true;
		braR.sprite = pinkdressboob;
		braL.sprite = pinkdressboob;
		waistmask.sprite = stomachmaskpink;
		chestmask.sprite = chestmaskpink;
	}

	[ContextMenu("Yukata")]
	public void YukataOutfit()
	{
		Nude();
		bikiniholder.SetActive(value: false);
		yukataDressHolder.SetActive(value: true);
		top.sprite = yukatatop;
		sleeve1.enabled = true;
		sleeve2.enabled = true;
		sleeve3.enabled = true;
		sleeve4.enabled = true;
		SandalL.SetActive(value: true);
		SandalR.SetActive(value: true);
	}

	[ContextMenu("Bikini")]
	public void BikiniOutfit()
	{
		Nude();
		bikiniholder.SetActive(value: true);
		boobR.enabled = false;
		boobL.enabled = false;
		braL.sprite = bikinibra;
		braR.sprite = bikinibra;
		top.sprite = bikinitop;
		Bikinibrooch.enabled = true;
		SandalL.SetActive(value: true);
		SandalR.SetActive(value: true);
	}

	[ContextMenu("Earrings")]
	public void EarringSwitch()
	{
		earringswitch = true;
		if (earringswitch && earring == 0)
		{
			earring = 1;
			earringswitch = false;
		}
		if (earringswitch && earring == 1)
		{
			earring = 2;
			earringswitch = false;
		}
		if (earringswitch && earring == 2)
		{
			earring = 0;
			earringswitch = false;
		}
		earringswitch = true;
	}

	[ContextMenu("collar")]
	public void Collar()
	{
		if (spikecollar)
		{
			spikedcollar.SetActive(value: false);
		}
		if (!spikecollar)
		{
			spikedcollar.SetActive(value: true);
		}
		spikecollar = !spikecollar;
	}

	[ContextMenu("shoes")]
	public void Shoes()
	{
		if (barefoot)
		{
			ShoeL.SetActive(value: false);
			ShoeR.SetActive(value: false);
		}
		if (!barefoot)
		{
			ShoeL.SetActive(value: true);
			ShoeR.SetActive(value: true);
		}
		barefoot = !barefoot;
	}
}
