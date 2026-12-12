using UnityEngine;
using UnityEngine.SceneManagement;

public class NPCEndGame : MonoBehaviour
{
	public string one;

	public string two;

	public string three;

	public string four;

	public int pages;

	public int timer;

	public bool instant;

	private bool instant2;

	public bool toadWalk;

	public int dist;

	private int distance;

	public bool flip;

	public GameObject ModCommunicator;

	public GameObject StatCommunicator;

	public int CurrentLove = 5;

	public int CurrentPurity = 5;

	public int CurrentPath = -1;

	private PScript p;

	public GameObject PovPoseCommunicator;

	private void Start()
	{
		StatCommunicator = (PovPoseCommunicator = GameObject.FindWithTag("PovPoseObject"));
		GameObject.FindWithTag("Stat Communicator");
		if (instant)
		{
			instant2 = true;
		}
		distance = dist;
		p = GameObject.Find("playeranim").GetComponent<PScript>();
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
		if (CurrentLove != int.Parse(StatCommunicator.name.Split(char.Parse(","))[0]) || CurrentPurity != int.Parse(StatCommunicator.name.Split(char.Parse(","))[1]))
		{
			CurrentLove = int.Parse(StatCommunicator.name.Split(char.Parse(","))[0]);
			CurrentPurity = int.Parse(StatCommunicator.name.Split(char.Parse(","))[1]);
			if (CurrentLove == 5 && CurrentPurity <= 3)
			{
				PovPoseCommunicator.name = "blowjob";
			}
			if (four != "")
			{
				pages = 4;
			}
			if (four == "")
			{
				pages = 3;
			}
			if (three == "")
			{
				pages = 2;
			}
			if (two == "")
			{
				pages = 1;
			}
		}
		if (timer > 0)
		{
			instant = false;
			timer--;
		}
		if (timer < 2 && instant2)
		{
			instant = true;
		}
	}

	public void ChangeMode()
	{
		ModCommunicator = GameObject.FindWithTag("GrandMasterObject");
		ModCommunicator.name = "GameMode: 3";
		SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
		Object.Destroy(base.gameObject);
	}
}
