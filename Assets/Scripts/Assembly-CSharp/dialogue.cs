using TMPro;
using UnityEngine;

public class dialogue : MonoBehaviour
{
	public TextMeshProUGUI textmesh;

	public GameObject textbox;

	public NPC npc;

	public NPCEndGame npcEnd;

	private int currentpage;

	public PScript player;

	private bool talking;

	private int timer;

	public Animator phone;

	public GameObject shopApp;

	public GameObject GiftCommunicator;

	public PScript pscript;

	private void Start()
	{
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
		if (talking && timer < 2 && (Input.GetKeyDown(KeyCode.Space) || Input.GetAxis("Vertical") != 0f))
		{
			Next();
		}
		if (timer > 0)
		{
			timer--;
		}
		if (npc != null)
		{
			if (currentpage > npc.pages)
			{
				End();
				if (npc.GiveOutSnap)
				{
					base.gameObject.name = "GiveBowserSnap";
				}
			}
		}
		else if (npcEnd != null && currentpage > npcEnd.pages)
		{
			End();
			npcEnd.ChangeMode();
		}
		if (player.playerJumped)
		{
			if (npc != null)
			{
				npc.gameObject.GetComponent<Animator>().SetTrigger("jump");
			}
			else if (npcEnd != null)
			{
				npcEnd.gameObject.GetComponent<Animator>().SetTrigger("jump");
			}
		}
	}

	public void Begin()
	{
		if (npc != null)
		{
			if (npc.timer < 2)
			{
				timer = 30;
				player.Immobilize();
				currentpage = 1;
				textmesh.text = npc.one;
				talking = true;
				MonoBehaviour.print("startdialog");
				textbox.SetActive(value: true);
			}
		}
		else if (npcEnd != null && npcEnd.timer < 2)
		{
			timer = 30;
			player.Immobilize();
			currentpage = 1;
			textmesh.text = npcEnd.one;
			talking = true;
			MonoBehaviour.print("startdialog");
			textbox.SetActive(value: true);
		}
	}

	public void Next()
	{
		timer = 45;
		currentpage++;
		if (npc != null)
		{
			if (currentpage == 2)
			{
				textmesh.text = npc.two;
			}
			if (currentpage == 3)
			{
				textmesh.text = npc.three;
			}
			if (currentpage == 4)
			{
				textmesh.text = npc.four;
			}
			if (currentpage == 2 && npc.name.Contains("shop npc"))
			{
				GiftCommunicator.name = "shop";
				shopApp.SetActive(value: true);
			}
			if (currentpage == 3 && npc.name.Contains("lakitu"))
			{
				npc.gameObject.GetComponent<Animator>().Play("fly");
			}
			if (currentpage == 3 && npc.name.Contains("shop"))
			{
				End();
				OpenShop();
				npc.gameObject.GetComponent<Animator>().Play("cant talk");
			}
		}
		else if (npcEnd != null)
		{
			if (currentpage == 2)
			{
				textmesh.text = npcEnd.two;
			}
			if (currentpage == 3)
			{
				textmesh.text = npcEnd.three;
			}
			if (currentpage == 4)
			{
				textmesh.text = npcEnd.four;
			}
		}
	}

	private void End()
	{
		if (npc != null)
		{
			if (npc.instant)
			{
				npc.timer = 80;
			}
		}
		else if (npcEnd != null && npcEnd.instant)
		{
			npcEnd.timer = 80;
			npcEnd.ChangeMode();
		}
		timer = 0;
		currentpage = 0;
		textbox.SetActive(value: false);
		talking = false;
		player.EndTalk();
	}

	private void OpenShop()
	{
		phone.Play("SHOP");
	}
}
