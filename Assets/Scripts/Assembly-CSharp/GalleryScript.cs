using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using UnityEngine.UI;

public class GalleryScript : MonoBehaviour
{
	public GameObject MainSceneHolder;

	public GameObject PicnicSceneHolder;

	public GameObject NaiveOralSceneHolder;

	public GameObject KidnappedOralSceneHolder;

	public GameObject NaiveSexSceneHolder;

	public GameObject KidnappedSexSceneHolder;

	public GameObject CombinedSexSceneHolder;

	public GameObject MarioSceneHolder;

	public GameObject GiftSceneHolder;

	public GameObject BonusSceneHolder;

	public bool ClipOpen;

	public Animator Anim;

	public SpriteRenderer CensorBar;

	public int OpenMenu;

	public bool isTimeline;

	public List<TimelineAsset> PlayableAssetList;

	public TimelineAsset PlayableAsset;

	public TimelineAsset DefaultPlayableAsset;

	public PlayableDirector playableDirector;

	public GameObject ReturnButton;

	public GameObject TextBar;

	public Text VideoTextHolder;

	public SpriteRenderer TextBarGraphic;

	public Canvas TextWordGraphic1;

	public Canvas TextWordGraphic2;

	public string PreviousUnlock = "A000000000000000000000";

	public List<Button> ButtonSet1;

	public List<Button> ButtonSet2;

	public List<Button> ButtonSet3;

	public List<Button> ButtonSet4;

	public List<Button> ButtonSet5;

	public List<Button> ButtonSet6;

	public List<Button> ButtonSet7;

	public List<Button> ButtonSet8;

	public List<Button> ButtonSet9;

	public List<Button> ButtonSet10;

	public List<Button> ButtonSet11;

	public List<Button> ButtonSet12;

	public List<Button> ButtonSet13;

	public List<Button> ButtonSet14;

	public List<Button> ButtonSet15;

	public List<Button> ButtonSet16;

	public List<Button> ButtonSet17;

	public List<Button> ButtonSet18;

	public List<Button> ButtonSet19;

	public List<Button> ButtonSet21;

	public List<Button> ButtonSet20;

	private void Start()
	{
		MonoBehaviour.print(PreviousUnlock);
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
		if (PreviousUnlock != PlayerPrefs.GetString("Unlock"))
		{
			PreviousUnlock = PlayerPrefs.GetString("Unlock");
			if (PlayerPrefs.GetString("Unlock")[1] == "1"[0])
			{
				foreach (Button item in ButtonSet1)
				{
					item.interactable = true;
				}
			}
			if (PlayerPrefs.GetString("Unlock")[2] == "1"[0])
			{
				foreach (Button item2 in ButtonSet2)
				{
					item2.interactable = true;
				}
			}
			if (PlayerPrefs.GetString("Unlock")[3] == "1"[0])
			{
				foreach (Button item3 in ButtonSet3)
				{
					item3.interactable = true;
				}
			}
			if (PlayerPrefs.GetString("Unlock")[4] == "1"[0])
			{
				foreach (Button item4 in ButtonSet4)
				{
					item4.interactable = true;
				}
			}
			if (PlayerPrefs.GetString("Unlock")[5] == "1"[0])
			{
				foreach (Button item5 in ButtonSet5)
				{
					item5.interactable = true;
				}
			}
			if (PlayerPrefs.GetString("Unlock")[6] == "1"[0])
			{
				foreach (Button item6 in ButtonSet6)
				{
					item6.interactable = true;
				}
			}
			if (PlayerPrefs.GetString("Unlock")[7] == "1"[0])
			{
				foreach (Button item7 in ButtonSet7)
				{
					item7.interactable = true;
				}
			}
			if (PlayerPrefs.GetString("Unlock")[8] == "1"[0])
			{
				foreach (Button item8 in ButtonSet8)
				{
					item8.interactable = true;
				}
			}
			if (PlayerPrefs.GetString("Unlock")[9] == "1"[0])
			{
				foreach (Button item9 in ButtonSet9)
				{
					item9.interactable = true;
				}
			}
			if (PlayerPrefs.GetString("Unlock")[10] == "1"[0])
			{
				foreach (Button item10 in ButtonSet10)
				{
					item10.interactable = true;
				}
			}
			if (PlayerPrefs.GetString("Unlock")[11] == "1"[0])
			{
				foreach (Button item11 in ButtonSet11)
				{
					item11.interactable = true;
				}
			}
			if (PlayerPrefs.GetString("Unlock")[12] == "1"[0])
			{
				foreach (Button item12 in ButtonSet12)
				{
					item12.interactable = true;
				}
			}
			if (PlayerPrefs.GetString("Unlock")[13] == "1"[0])
			{
				foreach (Button item13 in ButtonSet13)
				{
					item13.interactable = true;
				}
			}
			if (PlayerPrefs.GetString("Unlock")[14] == "1"[0])
			{
				foreach (Button item14 in ButtonSet14)
				{
					item14.interactable = true;
				}
			}
			if (PlayerPrefs.GetString("Unlock")[15] == "1"[0])
			{
				foreach (Button item15 in ButtonSet15)
				{
					item15.interactable = true;
				}
			}
			if (PlayerPrefs.GetString("Unlock")[16] == "1"[0])
			{
				foreach (Button item16 in ButtonSet16)
				{
					item16.interactable = true;
				}
			}
			if (PlayerPrefs.GetString("Unlock")[17] == "1"[0])
			{
				foreach (Button item17 in ButtonSet17)
				{
					item17.interactable = true;
				}
			}
			if (PlayerPrefs.GetString("Unlock")[18] == "1"[0])
			{
				foreach (Button item18 in ButtonSet18)
				{
					item18.interactable = true;
				}
			}
			if (PlayerPrefs.GetString("Unlock")[19] == "1"[0])
			{
				foreach (Button item19 in ButtonSet19)
				{
					item19.interactable = true;
				}
			}
			if (PlayerPrefs.GetString("Unlock")[20] == "1"[0])
			{
				foreach (Button item20 in ButtonSet20)
				{
					item20.interactable = true;
				}
			}
		}
		CensorBar.enabled = !ClipOpen;
		TextBar.SetActive(!ClipOpen);
		TextBarGraphic.enabled = !ClipOpen && VideoTextHolder.text != "";
		TextWordGraphic1.enabled = !ClipOpen;
		TextWordGraphic2.enabled = !ClipOpen;
		ReturnButton.SetActive(ClipOpen);
	}

	public void ReturnToMain()
	{
		MainSceneHolder.SetActive(value: true);
		PicnicSceneHolder.SetActive(value: false);
		NaiveOralSceneHolder.SetActive(value: false);
		KidnappedOralSceneHolder.SetActive(value: false);
		NaiveSexSceneHolder.SetActive(value: false);
		KidnappedSexSceneHolder.SetActive(value: false);
		CombinedSexSceneHolder.SetActive(value: false);
		GiftSceneHolder.SetActive(value: false);
		BonusSceneHolder.SetActive(value: false);
		MarioSceneHolder.SetActive(value: false);
		OpenMenu = 0;
	}

	public void OpenPicnicScenes()
	{
		MainSceneHolder.SetActive(value: false);
		PicnicSceneHolder.SetActive(value: true);
		OpenMenu = 1;
	}

	public void OpenNaiveOralScenes()
	{
		MainSceneHolder.SetActive(value: false);
		NaiveOralSceneHolder.SetActive(value: true);
		OpenMenu = 2;
	}

	public void OpenNaiveSexScenes()
	{
		MainSceneHolder.SetActive(value: false);
		NaiveSexSceneHolder.SetActive(value: true);
		OpenMenu = 3;
	}

	public void OpenKidnappedOralScenes()
	{
		MainSceneHolder.SetActive(value: false);
		KidnappedOralSceneHolder.SetActive(value: true);
		OpenMenu = 4;
	}

	public void OpenKidnappedSexScenes()
	{
		MainSceneHolder.SetActive(value: false);
		KidnappedSexSceneHolder.SetActive(value: true);
		OpenMenu = 5;
	}

	public void OpenGiftScenes()
	{
		MainSceneHolder.SetActive(value: false);
		GiftSceneHolder.SetActive(value: true);
		OpenMenu = 7;
	}

	public void OpenCombinedSexScenes()
	{
		MainSceneHolder.SetActive(value: false);
		CombinedSexSceneHolder.SetActive(value: true);
		OpenMenu = 6;
	}

	public void OpenBonusScenes()
	{
		MainSceneHolder.SetActive(value: false);
		BonusSceneHolder.SetActive(value: true);
		OpenMenu = 8;
	}

	public void OpenMarioScenes()
	{
		MainSceneHolder.SetActive(value: false);
		MarioSceneHolder.SetActive(value: true);
		OpenMenu = 9;
	}

	public void PlayAnimName(string AnimName)
	{
		ClipOpen = true;
		Anim.Play(AnimName);
		MainSceneHolder.SetActive(value: false);
		PicnicSceneHolder.SetActive(value: false);
		NaiveOralSceneHolder.SetActive(value: false);
		KidnappedOralSceneHolder.SetActive(value: false);
		NaiveSexSceneHolder.SetActive(value: false);
		KidnappedSexSceneHolder.SetActive(value: false);
		CombinedSexSceneHolder.SetActive(value: false);
		GiftSceneHolder.SetActive(value: false);
		BonusSceneHolder.SetActive(value: false);
		MarioSceneHolder.SetActive(value: false);
		isTimeline = false;
	}

	public void PlayAnimTimeline(int AnimCount)
	{
		ClipOpen = true;
		Anim.Play("Defaults");
		playableDirector.time = 0.0;
		playableDirector.Stop();
		playableDirector.Evaluate();
		playableDirector.playableAsset = PlayableAssetList[AnimCount];
		playableDirector.extrapolationMode = DirectorWrapMode.Loop;
		playableDirector.Play();
		MainSceneHolder.SetActive(value: false);
		PicnicSceneHolder.SetActive(value: false);
		NaiveOralSceneHolder.SetActive(value: false);
		KidnappedOralSceneHolder.SetActive(value: false);
		NaiveSexSceneHolder.SetActive(value: false);
		KidnappedSexSceneHolder.SetActive(value: false);
		CombinedSexSceneHolder.SetActive(value: false);
		GiftSceneHolder.SetActive(value: false);
		BonusSceneHolder.SetActive(value: false);
		MarioSceneHolder.SetActive(value: false);
		isTimeline = true;
	}

	public void ReturnFromAnimName()
	{
		if (ClipOpen)
		{
			if (isTimeline)
			{
				playableDirector.playableAsset = DefaultPlayableAsset;
				playableDirector.time = 0.0;
				playableDirector.extrapolationMode = DirectorWrapMode.None;
				playableDirector.Play();
			}
			isTimeline = false;
			ClipOpen = false;
			MonoBehaviour.print("Return");
			Anim.Play("Gallery");
			StopSceneAudio();
			if (OpenMenu == 0)
			{
				MainSceneHolder.SetActive(value: true);
			}
			else if (OpenMenu == 1)
			{
				PicnicSceneHolder.SetActive(value: true);
			}
			else if (OpenMenu == 2)
			{
				NaiveOralSceneHolder.SetActive(value: true);
			}
			else if (OpenMenu == 3)
			{
				NaiveSexSceneHolder.SetActive(value: true);
			}
			else if (OpenMenu == 4)
			{
				KidnappedOralSceneHolder.SetActive(value: true);
			}
			else if (OpenMenu == 5)
			{
				KidnappedSexSceneHolder.SetActive(value: true);
			}
			else if (OpenMenu == 6)
			{
				CombinedSexSceneHolder.SetActive(value: true);
			}
			else if (OpenMenu == 7)
			{
				GiftSceneHolder.SetActive(value: true);
			}
			else if (OpenMenu == 8)
			{
				BonusSceneHolder.SetActive(value: true);
			}
			else if (OpenMenu == 9)
			{
				MarioSceneHolder.SetActive(value: true);
			}
		}
	}

	// Silence everything the video started, the same way the phone's own back button does.
	private void StopSceneAudio()
	{
		SnapchatAlternate snap = Object.FindObjectOfType<SnapchatAlternate>();
		if (snap != null)
		{
			AudioSource[] sources = new AudioSource[6] { snap.a1, snap.a2, snap.a3, snap.a4, snap.a5, snap.a6 };
			foreach (AudioSource src in sources)
			{
				if (src != null)
				{
					src.Stop();
				}
			}
			if (snap.audiopick != null && snap.audiopick.dildoin != null && snap.audiopick.dildoout != null)
			{
				snap.audiopick.DildoOff();
			}
		}
		AudioPicker picker = (Anim != null) ? Anim.GetComponent<AudioPicker>() : null;
		if (picker != null)
		{
			if (picker.audio1 != null) picker.audio1.Stop();
			if (picker.bwow != null) picker.bwow.Stop();
			if (picker.SFX != null) picker.SFX.Stop();
			if (picker.SFX2 != null) picker.SFX2.Stop();
			if (picker.audioPeach != null && picker.audioPeach.GetComponent<AudioSource>() != null)
			{
				picker.audioPeach.GetComponent<AudioSource>().Stop();
			}
			if (picker.dildoin != null && picker.dildoout != null)
			{
				picker.DildoOff();
			}
		}
	}

	public void Relock()
	{
		PlayerPrefs.SetString("Unlock", "A000000000000000000000");
		foreach (Button item in ButtonSet1)
		{
			item.interactable = false;
		}
		foreach (Button item2 in ButtonSet2)
		{
			item2.interactable = false;
		}
		foreach (Button item3 in ButtonSet3)
		{
			item3.interactable = false;
		}
		foreach (Button item4 in ButtonSet4)
		{
			item4.interactable = false;
		}
		foreach (Button item5 in ButtonSet5)
		{
			item5.interactable = false;
		}
		foreach (Button item6 in ButtonSet6)
		{
			item6.interactable = false;
		}
		foreach (Button item7 in ButtonSet7)
		{
			item7.interactable = false;
		}
		foreach (Button item8 in ButtonSet8)
		{
			item8.interactable = false;
		}
		foreach (Button item9 in ButtonSet9)
		{
			item9.interactable = false;
		}
		foreach (Button item10 in ButtonSet10)
		{
			item10.interactable = false;
		}
		foreach (Button item11 in ButtonSet11)
		{
			item11.interactable = false;
		}
		foreach (Button item12 in ButtonSet12)
		{
			item12.interactable = false;
		}
		foreach (Button item13 in ButtonSet13)
		{
			item13.interactable = false;
		}
		foreach (Button item14 in ButtonSet14)
		{
			item14.interactable = false;
		}
		foreach (Button item15 in ButtonSet15)
		{
			item15.interactable = false;
		}
		foreach (Button item16 in ButtonSet16)
		{
			item16.interactable = false;
		}
		foreach (Button item17 in ButtonSet17)
		{
			item17.interactable = false;
		}
		foreach (Button item18 in ButtonSet18)
		{
			item18.interactable = false;
		}
		foreach (Button item19 in ButtonSet19)
		{
			item19.interactable = false;
		}
		foreach (Button item20 in ButtonSet20)
		{
			item20.interactable = false;
		}
	}
}
