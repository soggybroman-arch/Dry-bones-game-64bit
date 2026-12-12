using Cinemachine;
using TMPro;
using UnityEngine;

public class PScript : MonoBehaviour
{
	[HideInInspector]
	public Rigidbody2D rb;

	private BoxCollider2D groundchecker;

	public bool JumpCheat;

	public bool PowerCheat;

	public float moveSpeed;

	public float sprintMultiplier;

	public float sprintDelay;

	private float sprintTimer;

	private bool jumpedDuringSprint;

	private float reserve;

	public float initialJumpForce;

	public float extraJumpForce;

	public float maxExtraJumpTime;

	public float delayToExtraJumpForce;

	private float jumpTimer;

	public bool playerJumped;

	public bool playerJumping;

	public Transform groundChecker;

	public bool isGrounded;

	public bool canjump;

	public bool falling;

	public Animator anim;

	public bool flipped;

	public GameObject animholder;

	public bool dead;

	public float deathtimer;

	public Vector3 checkpoint;

	public int coins;

	public AudioClip Acoin;

	public AudioClip AGift;

	public AudioClip Ajump;

	public AudioClip Apipe;

	public AudioClip Adie;

	public AudioClip AGrow;

	public AudioSource a1;

	public AudioSource a2;

	public int coyote;

	public bool canmove;

	private bool cananim = true;

	private bool cantalk;

	private bool talking;

	private GameObject warpTarget;

	public dialogue dialog;

	public bool ducking;

	private bool notducking;

	private bool pipeon;

	public GameObject fireball;

	public GameObject coin;

	public int powerup = 2;

	public float invincibility;

	public Sprite[] costume;

	public SpriteRenderer arm1;

	public SpriteRenderer arm2;

	public SpriteRenderer torso;

	public SpriteRenderer hat;

	public NPC npc;

	public NPCEndGame npcEnd;

	private TextMeshProUGUI coinCount;

	public bool up;

	public bool down;

	public bool left;

	public bool right;

	private bool shopping;

	public PhysicsMaterial2D groundedMat;

	public PhysicsMaterial2D noFrictionMat;

	public Animator invincibleAnim;

	private int timesincefireball;

	public RuntimeAnimatorController power1;

	public RuntimeAnimatorController power2;

	public RuntimeAnimatorController power3;

	public bool pressed;

	public bool LevelOver;

	private float h;

	private int endbonus;

	private GameObject endGoal;

	public CinemachineVirtualCamera vcam;

	private Tape tape;

	public MapMarker marker;

	public Transform mapman;

	public GameObject mapcam;

	public GameObject camTarget;

	public LevelInfo currentlvl;

	private OverallManager overall;

	public BowserBoss boss;

	public PolygonCollider2D mapConfiner;

	public CinemachineConfiner confined;

	public GameObject Shop;

	public GameObject CoinCountHolder;

	public GameObject MadeFireball;

	public bool inWater;

	public Vector2[] bonusCoin;

	private void Start()
	{
		canmove = true;
		QualitySettings.vSyncCount = 0;
		Application.targetFrameRate = 30;
		flipped = true;
		rb = base.gameObject.GetComponent<Rigidbody2D>();
		reserve = moveSpeed;
		// Phones have no keyboard to play the coin level, so start with plenty of coins there.
		if (Application.isMobilePlatform && coins < 9999)
		{
			coins = 9999;
		}
		coinCount = CoinCountHolder.GetComponent<TextMeshProUGUI>();
		overall = GameObject.Find("SceneManager").GetComponent<OverallManager>();
		marker.enabled = false;
		mapcam.SetActive(value: false);
	}

	private void Update()
	{
		if (coins.ToString() != "")
		{
			if (CoinCountHolder.name.Contains("new"))
			{
				coins = int.Parse(CoinCountHolder.name.Replace("new", ""));
			}
			CoinCountHolder.name = coins.ToString();
			coinCount.text = CoinCountHolder.name;
		}
		h = Input.GetAxis("Horizontal");
		invincibility -= Time.deltaTime;
		if (invincibility > 0f)
		{
			invincibleAnim.Play("invisible");
			invincibility -= Time.deltaTime;
			if (invincibility < 2f)
			{
				canmove = true;
			}
		}
		else
		{
			invincibleAnim.Play("none");
		}
		currentlvl = mapman.GetComponent<MapMarker>().lvl;
		if (Shop != null)
		{
			shopping = Shop.activeSelf;
		}
		if (LevelOver)
		{
			vcam.Follow = endGoal.transform;
			rb.velocity = new Vector2(135f * Time.deltaTime, rb.velocity.y);
			if (rb.velocity.x > 0.3f && isGrounded)
			{
				flipped = true;
				if (powerup < 2 && !ducking)
				{
					anim.Play("run small");
				}
				if (powerup > 1 && !ducking)
				{
					anim.Play("run");
				}
			}
			if (!tape.GetComponent<AudioSource>().isPlaying)
			{
				MapScreen();
			}
		}
		_ = powerup;
		if (powerup == 1)
		{
			arm1.sprite = costume[0];
			arm2.sprite = costume[0];
			torso.sprite = costume[7];
			hat.sprite = costume[6];
			anim.runtimeAnimatorController = power1;
			if (PowerCheat)
			{
				powerup = 2;
			}
		}
		if (powerup == 2)
		{
			arm1.sprite = costume[0];
			hat.sprite = costume[2];
			torso.sprite = costume[1];
			arm2.sprite = costume[0];
			anim.runtimeAnimatorController = power1;
		}
		if (powerup == 3)
		{
			arm1.sprite = costume[3];
			torso.sprite = costume[4];
			hat.sprite = costume[5];
			arm2.sprite = costume[3];
			anim.runtimeAnimatorController = power1;
		}
		Vector3 vector = base.transform.InverseTransformDirection(rb.velocity);
		if (vector.y > 0f)
		{
			up = true;
			down = false;
		}
		if (vector.y < 0f)
		{
			up = false;
			down = true;
		}
		if (vector.x < 0f)
		{
			right = false;
			left = true;
		}
		if (vector.x > 0f)
		{
			left = false;
			right = true;
		}
		if (vector == new Vector3(0f, 0f, 0f))
		{
			left = false;
			right = false;
			up = false;
			down = false;
		}
		if (ducking)
		{
			rb.sharedMaterial = noFrictionMat;
		}
		if (!dead && canmove && !shopping)
		{
			if (JumpCheat)
			{
				canjump = true;
			}
			if (Input.GetKeyDown(KeyCode.Space) && canjump && !talking)
			{
				playerJumped = true;
				playerJumping = true;
				jumpTimer = Time.time;
				coyote = 0;
				canjump = false;
				if (ducking)
				{
					rb.AddForce(new Vector2(h * 58f, 0f));
				}
				if (!ducking)
				{
					if (powerup < 2)
					{
						anim.Play("jump small");
					}
					if (powerup > 1)
					{
						anim.Play("jump");
					}
				}
			}
			if (!pressed && Input.GetKeyUp(KeyCode.Space))
			{
				rb.AddForce(new Vector2(0f, (0f - extraJumpForce) * 2f));
				playerJumping = false;
				canjump = false;
				coyote = 0;
			}
			if (Time.time - jumpTimer > maxExtraJumpTime)
			{
				playerJumping = false;
			}
			if (rb.velocity.y < -1f)
			{
				falling = true;
			}
			if (Input.GetButtonDown("Horizontal") && !ducking)
			{
				sprintTimer = Time.time;
				jumpedDuringSprint = false;
			}
			if (!isGrounded)
			{
				rb.sharedMaterial = noFrictionMat;
			}
			if (!isGrounded && !falling && rb.velocity.y > 1f && !ducking)
			{
				rb.sharedMaterial = noFrictionMat;
				if (powerup < 2)
				{
					anim.Play("jump small");
				}
				if (powerup > 1)
				{
					anim.Play("jump");
				}
			}
			if (!isGrounded && rb.velocity.y < -0.5f && !ducking)
			{
				coyote--;
				if (powerup < 2)
				{
					anim.Play("fall small");
				}
				if (powerup > 1)
				{
					anim.Play("fall");
				}
			}
			if (!isGrounded && !playerJumping)
			{
				coyote--;
			}
			if (isGrounded && rb.velocity.x == 0f && cananim && Input.GetAxis("Vertical") > -0.3f && !ducking && !up && !down && !playerJumping && !anim.GetCurrentAnimatorStateInfo(0).IsName("onPhone") && !anim.GetCurrentAnimatorStateInfo(0).IsName("onPhoneSmall"))
			{
				if (powerup < 2)
				{
					anim.Play("idle smal");
				}
				if (powerup > 1)
				{
					anim.Play("idle");
				}
			}
			if (Input.GetKeyUp(KeyCode.S) || Input.GetKeyUp(KeyCode.DownArrow))
			{
				notducking = true;
				ducking = false;
			}
			if (notducking && isGrounded && !pressed)
			{
				ducking = false;
				notducking = true;
			}
			if (isGrounded)
			{
				if (!playerJumping)
				{
					coyote = 12;
				}
				anim.SetTrigger("ground");
				rb.sharedMaterial = groundedMat;
				if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
				{
					ducking = true;
					notducking = false;
					if (!pipeon && powerup > 1)
					{
						anim.Play("ducking");
					}
				}
				if ((Input.GetKeyUp(KeyCode.S) || Input.GetKeyUp(KeyCode.DownArrow)) && !pressed && isGrounded && !anim.GetCurrentAnimatorStateInfo(0).IsName("onPhone") && !anim.GetCurrentAnimatorStateInfo(0).IsName("onPhoneSmall"))
				{
					ducking = false;
					if (powerup < 2)
					{
						anim.Play("idle smal");
					}
					if (powerup > 1)
					{
						anim.Play("idle");
					}
				}
				if (!Input.GetKey(KeyCode.S) && !Input.GetKey(KeyCode.DownArrow))
				{
					ducking = false;
					notducking = true;
				}
				falling = false;
				if (rb.velocity.x > 0.3f)
				{
					flipped = true;
					if (powerup < 2 && !ducking)
					{
						anim.Play("run small");
					}
					if (powerup > 1 && !ducking)
					{
						anim.Play("run");
					}
				}
				if (rb.velocity.x < -0.3f)
				{
					flipped = false;
					if (powerup < 2 && !ducking)
					{
						anim.Play("run small");
					}
					if (powerup > 1 && !ducking)
					{
						anim.Play("run");
					}
				}
			}
		}
		if (!talking && canmove && cantalk && (Input.GetAxis("Vertical") != 0f || Input.GetKeyUp(KeyCode.W) || Input.GetKeyUp(KeyCode.S)))
		{
			dialog.Begin();
		}
		if (flipped)
		{
			animholder.transform.localScale = new Vector3(0.23f, 0.23f, 1f);
		}
		if (!flipped)
		{
			animholder.transform.localScale = new Vector3(-0.23f, 0.23f, 1f);
		}
		if (coyote > 1 && !playerJumping && !up)
		{
			canjump = true;
		}
		if (coyote < 1)
		{
			canjump = false;
		}
		if (isGrounded || inWater)
		{
			canjump = true;
		}
		if (coyote < 0)
		{
			coyote = 0;
		}
		if (deathtimer > 0f)
		{
			deathtimer--;
			if (deathtimer < 40f)
			{
				rb.constraints = RigidbodyConstraints2D.None;
				rb.constraints = RigidbodyConstraints2D.FreezeRotation;
				anim.Play("respawn");
				Respawn();
			}
		}
		if (deathtimer == 1f)
		{
			dead = false;
			rb.constraints = RigidbodyConstraints2D.FreezeRotation;
		}
		if (falling && coyote == 0 && !inWater)
		{
			canjump = false;
		}
		if (timesincefireball > 0)
		{
			timesincefireball--;
		}
		if (powerup == 3 && canmove && Input.GetButtonDown("Sprint") && timesincefireball < 1)
		{
			timesincefireball = 10;
			if (flipped)
			{
				MadeFireball = Object.Instantiate(fireball, new Vector3(base.gameObject.transform.position.x + 0.6f, base.gameObject.transform.position.y + 0.4f, 0f), Quaternion.identity);
				MadeFireball.transform.localScale = new Vector3(-0.5f, 0.5f, 0.5f);
			}
			if (!flipped)
			{
				MadeFireball = Object.Instantiate(fireball, new Vector3(base.gameObject.transform.position.x + -0.6f, base.gameObject.transform.position.y + 0.4f, 0f), Quaternion.identity);
				MadeFireball.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
			}
		}
	}

	public void OnTriggerEnter2D(Collider2D collision)
	{
		if (collision.name.Contains("killer") && invincibility < 0f && !down)
		{
			Hurt();
		}
		if (collision.name.Contains("bullet") && invincibility < 0f && !down)
		{
			Hurt();
		}
		if (collision.name.Contains("bullet") && !up)
		{
			collision.GetComponent<bulletEnemy>().ParentReset();
		}
		if (collision.tag == "enemy" && invincibility < 0f && collision.gameObject.transform.position.y > base.transform.position.y)
		{
			Hurt();
		}
		if (collision.name.Contains("spike") && invincibility < 0f)
		{
			_ = up;
		}
		if (collision.name.Contains("instakill"))
		{
			Instakill();
		}
		if (collision.name.Contains("water"))
		{
			inWater = true;
		}
		if (collision.name.Contains("Enemy") && invincibility < 0f)
		{
			_ = down;
		}
		if (collision.name.Contains("ShellKill") && invincibility < 0f && !down && !collision.GetComponentInParent<KoopaEnemy>().shellSFX.isPlaying)
		{
			Hurt();
		}
		if (collision.name.Contains("tape"))
		{
			tape = collision.GetComponentInParent<Tape>();
			endbonus = (int)tape.no;
			collision.GetComponentInParent<Animator>().Play("gate2");
			if (!LevelOver)
			{
				EndTape();
			}
		}
		if (collision.name.Contains("level end"))
		{
			collision.GetComponentInParent<Animator>().Play("gate2");
			tape = collision.GetComponentInParent<Tape>();
			LevelEnd();
		}
		if (collision.name.Contains("level quick end"))
		{
			QuickLevelEnd();
		}
		if (collision.tag == "checkpoint")
		{
			checkpoint = collision.transform.position;
			collision.GetComponent<Animator>().Play("flag change");
			collision.GetComponent<AudioSource>().Play();
			if (powerup < 2)
			{
				GetMushroom();
			}
		}
		if (collision.name.Contains("Flower"))
		{
			GetFireFlower();
			Object.Destroy(collision);
		}
		if (collision.name.Contains("Mushroom"))
		{
			GetMushroom();
			Object.Destroy(collision);
		}
		if (collision.name.Contains("camfocus") && !dead)
		{
			vcam.Follow = collision.transform;
			boss.Begin();
		}
		if (collision.name.Contains("npc"))
		{
			cantalk = true;
			if (!collision.name.Contains("End"))
			{
				npcEnd = null;
				dialog.npcEnd = null;
				npc = collision.GetComponent<NPC>();
				dialog.npc = collision.GetComponent<NPC>();
				if (!npc.instant)
				{
					cantalk = true;
					npc = collision.GetComponent<NPC>();
					dialog.npc = collision.GetComponent<NPC>();
				}
				if (npc.instant && npc.timer < 2)
				{
					cantalk = true;
					npc = collision.GetComponent<NPC>();
					dialog.npc = collision.GetComponent<NPC>();
					Immobilize();
					dialog.Begin();
				}
			}
			else
			{
				npcEnd = collision.GetComponent<NPCEndGame>();
				dialog.npcEnd = collision.GetComponent<NPCEndGame>();
				npc = null;
				dialog.npc = null;
				if (!npcEnd.instant)
				{
					cantalk = true;
					npcEnd = collision.GetComponent<NPCEndGame>();
					dialog.npcEnd = collision.GetComponent<NPCEndGame>();
				}
				if (npcEnd.instant && npcEnd.timer < 2)
				{
					cantalk = true;
					npcEnd = collision.GetComponent<NPCEndGame>();
					dialog.npcEnd = collision.GetComponent<NPCEndGame>();
					Immobilize();
					dialog.Begin();
				}
			}
		}
		if (collision.name.Contains("shop"))
		{
			cantalk = true;
			npc = collision.GetComponent<NPC>();
			dialog.npc = collision.GetComponent<NPC>();
			if (!npc.instant)
			{
				cantalk = true;
				npc = collision.GetComponent<NPC>();
				dialog.npc = collision.GetComponent<NPC>();
			}
			if (npc.instant && npc.timer < 2)
			{
				cantalk = true;
				npc = collision.GetComponent<NPC>();
				dialog.npc = collision.GetComponent<NPC>();
				Immobilize();
				dialog.Begin();
			}
		}
		if (collision.name.Contains("brick") || collision.name.Contains("block"))
		{
			MonoBehaviour.print(collision.name + (collision.transform.position.y - base.gameObject.transform.position.y));
		}
		if (collision.name.Contains("brick") && Mathf.Abs(collision.transform.position.x - base.gameObject.transform.position.x) < 2f && collision.transform.position.y - base.gameObject.transform.position.y > 0f && (bool)collision.GetComponent<NewBrickBlock>())
		{
			if (powerup == 1)
			{
				collision.GetComponent<NewBrickBlock>().Bump();
			}
			else
			{
				collision.GetComponent<NewBrickBlock>().Break();
			}
		}
		if (collision.name.Contains("block") && Mathf.Abs(collision.transform.position.x - base.gameObject.transform.position.x) < 2f && collision.transform.position.y - base.gameObject.transform.position.y > 0f)
		{
			if ((bool)collision.GetComponent<NewCoinBlock>())
			{
				collision.GetComponent<NewCoinBlock>().Bump();
			}
			if ((bool)collision.GetComponent<NewPowerupBlock>())
			{
				collision.GetComponent<NewPowerupBlock>().Bump();
			}
		}
		if (collision.name.Contains("Trigger") && Mathf.Abs(collision.transform.position.x - base.gameObject.transform.position.x) < 2f && collision.transform.position.y - base.gameObject.transform.position.y < 0f)
		{
			_ = (bool)collision.GetComponent<CannonScript>();
		}
	}

	public void Hurt()
	{
		if (invincibility < 0f)
		{
			if (powerup == 1)
			{
				anim.Play("hurt");
				dead = true;
				deathtimer = 80f;
				powerup = 0;
				a1.clip = Adie;
				a1.Play();
				vcam.Follow = camTarget.transform;
			}
			if (powerup > 1)
			{
				anim.Play("hurt1");
				powerup = 1;
				invincibility = 2.5f;
				a1.clip = Apipe;
				a1.Play();
			}
		}
	}

	public void Instakill()
	{
		anim.Play("hurt");
		dead = true;
		deathtimer = 80f;
		powerup = 0;
		a1.clip = Adie;
		a1.Play();
	}

	private void OnTriggerStay2D(Collider2D collision)
	{
		if (!collision.isTrigger)
		{
			isGrounded = true;
		}
		if (!collision.name.Contains("warppipe") || !canmove)
		{
			return;
		}
		pipeon = true;
		if (Input.GetAxis("Vertical") < 0f)
		{
			Immobilize();
			cananim = false;
			canmove = false;
			warpTarget = collision.GetComponent<AudioPicker>().audioSFX;
			base.gameObject.transform.position = new Vector3(collision.transform.position.x, base.transform.position.y, base.gameObject.transform.position.z);
			a1.clip = Apipe;
			a1.Play();
			if (powerup > 1)
			{
				anim.Play("downPipe");
			}
			if (powerup < 2)
			{
				anim.Play("downPipe smal");
			}
		}
	}

	private void OnTriggerExit2D(Collider2D collision)
	{
		isGrounded = false;
		if (collision.name.Contains("pipe"))
		{
			pipeon = false;
		}
		if (collision.name.Contains("npc"))
		{
			cantalk = false;
		}
		if (collision.name.Contains("water"))
		{
			inWater = false;
		}
	}

	private void GetMushroom()
	{
		if (powerup > 1)
		{
			CoinGet(5);
		}
		if (powerup < 2)
		{
			powerup = 2;
		}
		a2.clip = AGrow;
		a2.Play();
	}

	private void GetFireFlower()
	{
		powerup = 3;
		a2.clip = AGrow;
		a2.Play();
	}

	public void Warp()
	{
		base.gameObject.transform.position = new Vector3(warpTarget.transform.position.x, warpTarget.transform.position.y, base.gameObject.transform.position.z);
		if (powerup > 1)
		{
			anim.Play("upPipe");
		}
		if (powerup < 2)
		{
			anim.Play("upPipe smal");
		}
	}

	public void Warp2()
	{
		anim.Play("fall");
		warpTarget = null;
		talking = false;
		cananim = true;
		canmove = true;
		rb.constraints = RigidbodyConstraints2D.None;
		rb.constraints = RigidbodyConstraints2D.FreezeRotation;
	}

	public void EndTalk()
	{
		Mobilize();
	}

	public void CoinGet(int coini)
	{
		a2.clip = Acoin;
		a2.Play();
		coins += coini;
		CoinCountHolder.name = coins.ToString();
	}

	public void GiftGet()
	{
		a2.clip = AGift;
		a2.Play();
	}

	private void FixedUpdate()
	{
		if (dead)
		{
			rb.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezeRotation;
		}
		if (!isGrounded && !up && !down && !left && !right && !falling)
		{
			moveSpeed = 0f;
		}
		else
		{
			moveSpeed = reserve;
		}
		if (dead || !canmove || shopping)
		{
			return;
		}
		if (!ducking || (ducking && !isGrounded))
		{
			if ((Input.GetButton("Sprint") && Time.time - sprintTimer > sprintDelay && canjump) || jumpedDuringSprint)
			{
				rb.velocity = new Vector2(Input.GetAxis("Horizontal") * moveSpeed * Time.deltaTime * sprintMultiplier, rb.velocity.y);
				if (playerJumped)
				{
					jumpedDuringSprint = true;
				}
			}
			else
			{
				rb.velocity = new Vector2(Input.GetAxis("Horizontal") * moveSpeed * Time.deltaTime, rb.velocity.y);
			}
		}
		if (playerJumped && !pressed)
		{
			a1.clip = Ajump;
			a1.Play();
			if (inWater)
			{
				rb.AddForce(new Vector2(0f, initialJumpForce * 0.5f));
			}
			else
			{
				rb.AddForce(new Vector2(0f, initialJumpForce));
			}
			playerJumped = false;
		}
		if (playerJumping)
		{
			rb.AddForce(new Vector2(0f, extraJumpForce));
		}
	}

	public void EndTape()
	{
		canmove = false;
		if (!tape.GetComponent<AudioSource>().isPlaying)
		{
			tape.GetComponent<AudioSource>().Play();
		}
		endGoal = tape.camfocus;
		if (currentlvl != null)
		{
			currentlvl.finished = true;
		}
		LevelOver = true;
		for (int i = 0; i < endbonus; i++)
		{
			Object.Instantiate(coin, new Vector3(base.gameObject.transform.position.x + bonusCoin[i].x, base.gameObject.transform.position.y + bonusCoin[i].y, 0f), Quaternion.identity);
		}
	}

	public void LevelEnd()
	{
		canmove = false;
		if (!tape.GetComponent<AudioSource>().isPlaying)
		{
			tape.GetComponent<AudioSource>().Play();
		}
		if (currentlvl != null)
		{
			currentlvl.finished = true;
		}
		LevelOver = true;
		endGoal = tape.camfocus;
	}

	public void QuickLevelEnd()
	{
		canmove = false;
		marker.enabled = true;
		mapcam.SetActive(value: true);
		vcam.Follow = mapman;
		if (currentlvl != null)
		{
			currentlvl.finished = true;
		}
		LevelOver = true;
	}

	public void BeatGame()
	{
	}

	public void Respawn()
	{
		powerup = 2;
		base.gameObject.transform.position = new Vector3(checkpoint.x, checkpoint.y - 0.7f, base.gameObject.transform.position.z);
		boss.Respawn();
	}

	public void Die()
	{
		if (invincibility < 0f)
		{
			if (powerup == 1)
			{
				anim.Play("hurt");
				dead = true;
				deathtimer = 80f;
				powerup = 0;
				a1.clip = Adie;
				a1.Play();
			}
			if (powerup == 2)
			{
				anim.Play("hurt1");
				powerup = 1;
				invincibility = 2.5f;
				a1.clip = Apipe;
				a1.Play();
			}
			if (powerup == 3)
			{
				anim.Play("hurt1");
				invincibility = 2.5f;
				powerup = 2;
				a1.clip = Apipe;
				a1.Play();
			}
		}
	}

	public void UnDie()
	{
		dead = false;
		canmove = true;
	}

	public void Immobilize()
	{
		rb.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezeRotation;
		talking = true;
		cananim = false;
		canmove = false;
		cananim = false;
	}

	public void Mobilize()
	{
		talking = false;
		cananim = true;
		canmove = true;
		cananim = true;
		rb.constraints = RigidbodyConstraints2D.None;
		rb.constraints = RigidbodyConstraints2D.FreezeRotation;
	}

	public void MapScreen()
	{
		canmove = false;
		marker.enabled = true;
		mapcam.SetActive(value: true);
		mapman.GetComponent<MapMarker>().LoadPos();
		vcam.Follow = mapman;
	}

	public void StartLevel()
	{
		currentlvl = marker.lvl;
		canmove = true;
		mapcam.SetActive(value: false);
		LevelOver = false;
		vcam.Follow = camTarget.transform;
		base.transform.position = currentlvl.LevelStart.transform.position;
		checkpoint = base.transform.position;
		marker.enabled = false;
	}
}
