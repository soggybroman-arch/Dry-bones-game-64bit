using System;
using UnityEngine;

public class BossHandler : MonoBehaviour
{
	public enum BossMode
	{
		Idle = 0,
		Gift = 1,
		BigFireHor = 2,
		SmallFireHor = 3,
		SmallFireVerUp = 4,
		LeapUp = 5,
		SmallFireVerDown = 6,
		Drop = 7,
		Run = 8,
		Bounce = 9,
		Vulnerable = 10,
		FireHit = 11,
		PushedOff = 12,
		Hurt = 13,
		Killed = 14,
		PostBoss = 15
	}

	public GameObject p;

	public int Health = 5;

	public GameDifficultyHandler GameHolder;

	public bool isHardMode;

	public BossMode CurrentMode = BossMode.BigFireHor;

	public BossMode PreviousMode;

	public float StateTime;

	public float BlockStateTime;

	public float FiredAmount;

	public float IdleTime;

	public Animator BossAnim;

	public GameObject BossHolder;

	public GameObject SmallFireBallPrefab;

	public GameObject MadeSmallFireBall;

	public GameObject BigFireBallPrefab;

	public GameObject MadeBigFireBall;

	public GameObject FireBallSpawnPosition;

	public float DefaultLeftPos = 430f;

	public float DefaultRightPos = 438f;

	public float GapLeftPos = 428f;

	public float GapRightPos = 440f;

	public float MaxLeftPos = 425f;

	public float MaxRightPos = 443f;

	public float FloorPosition = -49f;

	public float LavaPosition = -50f;

	public float LavaBouncePosition;

	public GameObject[] Bricks;

	public GameObject AfterPlatform;

	public GameObject[] HealthMMarkers;

	public GameObject PrincessHolder;

	public GameObject Mushroom;

	public GameObject FireFlower;

	public GameObject BowserGift;

	public GameObject StatCommunicator;

	public GameObject BreakSendCommunicator;

	public int Love;

	public float Rndm;

	private void Start()
	{
		p = GameObject.Find("playeranim");
		StatCommunicator = GameObject.FindWithTag("Stat Communicator");
		BreakSendCommunicator = GameObject.FindWithTag("Break Communicator");
		isHardMode = GameHolder.isHardMode;
	}

	private void FixedUpdate()
	{
		for (int i = 0; i < 5; i++)
		{
			HealthMMarkers[i].SetActive(i < Health);
		}
		Love = int.Parse(StatCommunicator.name.Split(char.Parse(","))[0]);
		if ((bool)BossHolder)
		{
			if (CurrentMode != BossMode.Bounce && CurrentMode != BossMode.Vulnerable)
			{
				if (BossHolder.transform.position.x > p.transform.position.x)
				{
					BossHolder.transform.localScale = new Vector3(0.3196f, 0.3196f, 0.02f);
				}
				if (BossHolder.transform.position.x < p.transform.position.x)
				{
					BossHolder.transform.localScale = new Vector3(-0.3196f, 0.3196f, 0.02f);
				}
			}
			if (CurrentMode != BossMode.Idle)
			{
				BreakSendCommunicator.name = "FightingBoss";
			}
			else
			{
				BreakSendCommunicator.name = "NormalSend";
			}
		}
		switch (CurrentMode)
		{
		case BossMode.Gift:
			if (StateTime == 0f)
			{
				Rndm = UnityEngine.Random.value;
				if (Love == 5 || (Love == 4 && Rndm > 0.5f))
				{
					if (BossHolder.transform.position.x < (DefaultLeftPos + DefaultRightPos) / 2f)
					{
						UnityEngine.Object.Instantiate(FireFlower, new Vector3(DefaultRightPos, FloorPosition + 8f, 0f), Quaternion.identity);
					}
					else
					{
						UnityEngine.Object.Instantiate(FireFlower, new Vector3(DefaultLeftPos, FloorPosition + 8f, 0f), Quaternion.identity);
					}
				}
				else if ((Love == 4 && Rndm <= 0.5f) || (Love == 3 && Rndm > 0.5f) || (Love == 2 && Rndm > 0.75f))
				{
					if (BossHolder.transform.position.x < (DefaultLeftPos + DefaultRightPos) / 2f)
					{
						UnityEngine.Object.Instantiate(Mushroom, new Vector3(DefaultRightPos, FloorPosition + 8f, 0f), Quaternion.identity);
					}
					else
					{
						UnityEngine.Object.Instantiate(Mushroom, new Vector3(DefaultLeftPos, FloorPosition + 8f, 0f), Quaternion.identity);
					}
				}
				else if ((Love == -3 && Rndm > 0.75f) || (Love == -4 && Rndm > 0.5f) || Love == -5)
				{
					if (BossHolder.transform.position.x < (DefaultLeftPos + DefaultRightPos) / 2f)
					{
						BowserGift = UnityEngine.Object.Instantiate(FireFlower, new Vector3(DefaultLeftPos, FloorPosition + 8f, 0f), Quaternion.identity);
					}
					else
					{
						BowserGift = UnityEngine.Object.Instantiate(FireFlower, new Vector3(DefaultRightPos, FloorPosition + 8f, 0f), Quaternion.identity);
					}
				}
			}
			StateTime += Time.deltaTime;
			if ((BossHolder.transform.position.x < (DefaultLeftPos + DefaultRightPos) / 2f && Love > 0) || (BossHolder.transform.position.x > (DefaultLeftPos + DefaultRightPos) / 2f && Love <= 0))
			{
				PrincessHolder.transform.position = new Vector3(Mathf.Lerp(DefaultRightPos, (DefaultRightPos + DefaultLeftPos) / 2f, StateTime), PrincessHolder.transform.position.y, PrincessHolder.transform.position.z);
				PrincessHolder.GetComponent<SpriteRenderer>().flipX = false;
			}
			else
			{
				PrincessHolder.transform.position = new Vector3(Mathf.Lerp(DefaultLeftPos, (DefaultRightPos + DefaultLeftPos) / 2f, StateTime), PrincessHolder.transform.position.y, PrincessHolder.transform.position.z);
				PrincessHolder.GetComponent<SpriteRenderer>().flipX = true;
			}
			if (StateTime > 1f)
			{
				if ((Love == -3 && Rndm > 0.75f) || (Love == -4 && Rndm > 0.5f) || Love == -5)
				{
					StateTime = 0f;
					UnityEngine.Object.Destroy(BowserGift);
					CurrentMode = BossMode.BigFireHor;
					BossAnim.Play("Fireball Charge");
				}
				else
				{
					StateTime = 0f;
					CurrentMode = BossMode.SmallFireHor;
				}
			}
			break;
		case BossMode.BigFireHor:
			StateTime += Time.deltaTime;
			if ((double)StateTime > 2.0 - (double)(5 - Health) * 0.2)
			{
				BossAnim.Play("Idle");
				StateTime = 0f;
				MadeBigFireBall = UnityEngine.Object.Instantiate(BigFireBallPrefab, FireBallSpawnPosition.transform.position, FireBallSpawnPosition.transform.rotation);
				MadeBigFireBall.GetComponent<BowserFireBall>().HorizontalSpeed = -1f * Mathf.Sign(FireBallSpawnPosition.transform.lossyScale.x);
				MadeBigFireBall.GetComponent<BowserFireBall>().VerticalChange = -1f;
				MadeBigFireBall.GetComponent<BowserFireBall>().VerticalSpeed = -3f;
				CurrentMode = BossMode.SmallFireHor;
			}
			break;
		case BossMode.SmallFireHor:
			StateTime += Time.deltaTime;
			if (FiredAmount > (float)(2 + (5 - Health)) && (double)StateTime > 1.0 - (double)(5 - Health) * 0.1)
			{
				StateTime = 0f;
				FiredAmount = 0f;
				CurrentMode = BossMode.SmallFireVerUp;
				BossAnim.Play("Fire Up");
			}
			else if ((double)StateTime > 1.3 - (double)(5 - Health) * 0.1)
			{
				FiredAmount++;
				StateTime = 0f;
				MadeSmallFireBall = UnityEngine.Object.Instantiate(SmallFireBallPrefab, FireBallSpawnPosition.transform.position, FireBallSpawnPosition.transform.rotation);
				MadeSmallFireBall.GetComponent<BowserFireBall>().HorizontalSpeed = -5f * Mathf.Sign(FireBallSpawnPosition.transform.lossyScale.x);
				MadeSmallFireBall.GetComponent<BowserFireBall>().VerticalChange = -2f;
				MadeSmallFireBall.GetComponent<BowserFireBall>().VerticalSpeed = -3f;
				MadeSmallFireBall.GetComponent<BowserFireBall>().MaxTime = 3f;
			}
			break;
		case BossMode.SmallFireVerUp:
			StateTime += Time.deltaTime;
			if (FiredAmount > (float)(2 + (5 - Health)) && (double)StateTime > 0.2)
			{
				StateTime = 0f;
				FiredAmount = 0f;
				CurrentMode = BossMode.LeapUp;
			}
			else if ((double)StateTime > 0.2)
			{
				FiredAmount++;
				StateTime = 0f;
				MadeSmallFireBall = UnityEngine.Object.Instantiate(SmallFireBallPrefab, FireBallSpawnPosition.transform.position, FireBallSpawnPosition.transform.rotation);
				MadeSmallFireBall.GetComponent<BowserFireBall>().HorizontalSpeed = -5f * Mathf.Sign(FireBallSpawnPosition.transform.lossyScale.x);
				MadeSmallFireBall.GetComponent<BowserFireBall>().MaxTime = 3f;
			}
			break;
		case BossMode.LeapUp:
			StateTime += Time.deltaTime;
			if (StateTime < 1f)
			{
				BossHolder.transform.Translate(0f, 13f * Time.deltaTime, 0f);
				break;
			}
			StateTime = 0f;
			CurrentMode = BossMode.SmallFireVerDown;
			BossAnim.Play("Hover");
			break;
		case BossMode.SmallFireVerDown:
			StateTime += Time.deltaTime;
			if (FiredAmount > (float)(2 + (5 - Health)) && (double)StateTime > 1.5 - (double)(5 - Health) * 0.1)
			{
				StateTime = 0f;
				FiredAmount = 0f;
				CurrentMode = BossMode.Drop;
				BossHolder.transform.position = new Vector3(Mathf.Clamp(p.transform.position.x, MaxLeftPos, MaxRightPos), BossHolder.transform.position.y, BossHolder.transform.position.z);
				BossAnim.Play("Idle");
			}
			else if ((double)StateTime > 1.0 - (double)(5 - Health) * 0.1 && FiredAmount <= (float)(2 + (5 - Health)))
			{
				FiredAmount++;
				StateTime = 0f;
				MadeSmallFireBall = UnityEngine.Object.Instantiate(SmallFireBallPrefab, new Vector3(p.transform.position.x, FireBallSpawnPosition.transform.position.y, 0f), FireBallSpawnPosition.transform.rotation);
				MadeSmallFireBall.GetComponent<BowserFireBall>().HorizontalSpeed = -7f * Mathf.Sign(FireBallSpawnPosition.transform.lossyScale.x);
				MadeSmallFireBall.GetComponent<BowserFireBall>().MaxTime = 3f;
			}
			break;
		case BossMode.Drop:
			BossHolder.transform.Translate(0f, -10f * Time.deltaTime, 0f);
			if (BossHolder.transform.position.y < FloorPosition)
			{
				GameObject[] bricks = Bricks;
				foreach (GameObject gameObject in bricks)
				{
					if (Mathf.Abs(gameObject.transform.position.x - BossHolder.transform.position.x) < 2f)
					{
						gameObject.GetComponent<Animator>().Play("BossBreak");
					}
				}
			}
			if (BossHolder.transform.position.y < LavaPosition)
			{
				StateTime = 0f;
				CurrentMode = BossMode.Bounce;
				BossAnim.Play("Vulnerable");
			}
			break;
		case BossMode.PushedOff:
			BossHolder.transform.Translate(0f, -10f * Time.deltaTime, 0f);
			if (BossHolder.transform.position.y < LavaPosition)
			{
				StateTime = 0f;
				CurrentMode = BossMode.Bounce;
				BossAnim.Play("Vulnerable");
			}
			break;
		case BossMode.Bounce:
			if (StateTime == 0f)
			{
				LavaBouncePosition = BossHolder.transform.position.x;
			}
			StateTime += Time.deltaTime;
			if (LavaBouncePosition < (GapLeftPos + GapRightPos) / 2f)
			{
				if (Love > 0)
				{
					PrincessHolder.transform.position = new Vector3(Mathf.Lerp((DefaultRightPos + DefaultLeftPos) / 2f, DefaultLeftPos, StateTime), PrincessHolder.transform.position.y, PrincessHolder.transform.position.z);
					PrincessHolder.GetComponent<SpriteRenderer>().flipX = false;
				}
				else
				{
					PrincessHolder.transform.position = new Vector3(Mathf.Lerp((DefaultRightPos + DefaultLeftPos) / 2f, DefaultRightPos, StateTime), PrincessHolder.transform.position.y, PrincessHolder.transform.position.z);
					PrincessHolder.GetComponent<SpriteRenderer>().flipX = true;
				}
				BossHolder.transform.position = new Vector3(Mathf.Lerp(LavaBouncePosition, DefaultRightPos, StateTime), 6f * Mathf.Sin(StateTime * 0.94f * (float)Math.PI) + LavaPosition, BossHolder.transform.position.z);
				if (StateTime >= 1f)
				{
					BossHolder.transform.position = new Vector3(DefaultRightPos, FloorPosition, BossHolder.transform.position.z);
					StateTime = 0f;
					CurrentMode = BossMode.Vulnerable;
				}
			}
			else
			{
				if (Love > 0)
				{
					PrincessHolder.transform.position = new Vector3(Mathf.Lerp((DefaultRightPos + DefaultLeftPos) / 2f, DefaultRightPos, StateTime), PrincessHolder.transform.position.y, PrincessHolder.transform.position.z);
					PrincessHolder.GetComponent<SpriteRenderer>().flipX = true;
				}
				else
				{
					PrincessHolder.transform.position = new Vector3(Mathf.Lerp((DefaultRightPos + DefaultLeftPos) / 2f, DefaultLeftPos, StateTime), PrincessHolder.transform.position.y, PrincessHolder.transform.position.z);
					PrincessHolder.GetComponent<SpriteRenderer>().flipX = false;
				}
				BossHolder.transform.position = new Vector3(Mathf.Lerp(LavaBouncePosition, DefaultLeftPos, StateTime), 6f * Mathf.Sin(StateTime * 0.94f * (float)Math.PI) + LavaPosition, BossHolder.transform.position.z);
				if (StateTime >= 1f)
				{
					BossHolder.transform.position = new Vector3(DefaultLeftPos, FloorPosition, BossHolder.transform.position.z);
					StateTime = 0f;
					CurrentMode = BossMode.Vulnerable;
				}
			}
			break;
		case BossMode.Vulnerable:
			StateTime += Time.deltaTime;
			if (StateTime >= 3f)
			{
				StateTime = 0f;
				CurrentMode = BossMode.Gift;
				BossAnim.Play("Idle");
			}
			break;
		case BossMode.Run:
			if (BossHolder.transform.position.x >= GapLeftPos && BossHolder.transform.position.x < DefaultLeftPos)
			{
				BossHolder.transform.Translate(0.3f, 0f, 0f);
				if (BossHolder.transform.position.x >= DefaultLeftPos)
				{
					BossHolder.transform.position = new Vector3(DefaultLeftPos, FloorPosition, BossHolder.transform.position.z);
					StateTime = 0f;
					CurrentMode = BossMode.Gift;
				}
				break;
			}
			if (BossHolder.transform.position.x <= GapRightPos && BossHolder.transform.position.x > DefaultRightPos)
			{
				BossHolder.transform.Translate(-0.3f, 0f, 0f);
				if (BossHolder.transform.position.x <= DefaultRightPos)
				{
					BossHolder.transform.position = new Vector3(DefaultRightPos, FloorPosition, BossHolder.transform.position.z);
					StateTime = 0f;
					CurrentMode = BossMode.Gift;
				}
				break;
			}
			BossHolder.transform.Translate(0.3f * Mathf.Sign(BossHolder.transform.lossyScale.x), 0f, 0f);
			if (BossHolder.transform.position.x > DefaultRightPos)
			{
				BossHolder.transform.position = new Vector3(DefaultRightPos, FloorPosition, BossHolder.transform.position.z);
				StateTime = 0f;
				CurrentMode = BossMode.Gift;
			}
			if (BossHolder.transform.position.x < DefaultLeftPos)
			{
				BossHolder.transform.position = new Vector3(DefaultLeftPos, FloorPosition, BossHolder.transform.position.z);
				StateTime = 0f;
				CurrentMode = BossMode.Gift;
			}
			break;
		case BossMode.FireHit:
			if (BlockStateTime == 0.75f)
			{
				if (CurrentMode != BossMode.BigFireHor)
				{
					BossAnim.Play("FireBall Block");
				}
				BossHolder.transform.Translate(0.3f * Mathf.Sign(BossHolder.transform.lossyScale.x), 0f, 0f);
			}
			BlockStateTime -= Time.deltaTime;
			if (BlockStateTime < 0f)
			{
				CurrentMode = PreviousMode;
			}
			break;
		case BossMode.Hurt:
			BossAnim.Play("Hurt");
			StateTime += Time.deltaTime;
			if (StateTime >= 1f)
			{
				if ((Health > 2 && !isHardMode) || (Health > 0 && isHardMode))
				{
					StateTime = 0f;
					FiredAmount = 0f;
					BossAnim.Play("Idle");
					CurrentMode = BossMode.Gift;
				}
				else
				{
					AfterPlatform.SetActive(value: true);
					CurrentMode = BossMode.PostBoss;
					UnityEngine.Object.Destroy(BossHolder);
				}
			}
			break;
		case BossMode.Idle:
			BossAnim.Play("Idle");
			IdleTime += Time.deltaTime;
			break;
		case BossMode.PostBoss:
			if (PrincessHolder.transform.position.x > p.transform.position.x)
			{
				PrincessHolder.GetComponent<SpriteRenderer>().flipX = false;
			}
			else
			{
				PrincessHolder.GetComponent<SpriteRenderer>().flipX = true;
			}
			PrincessHolder.name = "npc End";
			PrincessHolder.transform.position = new Vector3(PrincessHolder.transform.position.x, Mathf.Max(PrincessHolder.transform.position.y - 1f * Time.deltaTime, 23f), PrincessHolder.transform.position.z);
			break;
		case BossMode.Killed:
			break;
		}
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (collision.name.Contains("player"))
		{
			if (IdleTime >= 3f)
			{
				IdleTime = 0f;
				CurrentMode = BossMode.SmallFireHor;
				PreviousMode = BossMode.SmallFireHor;
				BossHolder.transform.position = new Vector3(DefaultRightPos, FloorPosition, BossHolder.transform.position.z);
				Health = 5;
			}
			else
			{
				IdleTime = 0f;
				CurrentMode = PreviousMode;
			}
		}
	}

	private void OnTriggerExit2D(Collider2D collision)
	{
		if (collision.name.Contains("player"))
		{
			PreviousMode = CurrentMode;
			CurrentMode = BossMode.Idle;
		}
	}
}
