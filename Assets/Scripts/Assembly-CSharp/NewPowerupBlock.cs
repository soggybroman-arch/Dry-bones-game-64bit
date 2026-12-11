using UnityEngine;

public class NewPowerupBlock : MonoBehaviour
{
	public bool Hittable = true;

	public bool Spawned = true;

	public bool Progressive;

	public bool FireFlowerOnly;

	public SpriteRenderer PowerUpImage;

	public Sprite MushroomImage;

	public Sprite FireFlowerImage;

	public GameObject PowerUpPrefabMushroom;

	public GameObject PowerUpPrefabFireFlower;

	public GameObject p;

	public PScript pScript;

	public Rigidbody2D rb;

	public SoundBank sfx;

	public bool SpawningFireFlower;

	public float SpawnTime = -1f;

	public float SpawnTimeMax = 0.2f;

	private Animator anim;

	public AudioSource a1;

	public GameObject Spawnpoint;

	private void Start()
	{
		rb = base.gameObject.GetComponent<Rigidbody2D>();
		anim = GetComponent<Animator>();
		a1 = base.gameObject.GetComponent<AudioSource>();
		sfx = GameObject.Find("Audio SFX").GetComponent<SoundBank>();
		p = GameObject.Find("playeranim");
		pScript = p.GetComponent<PScript>();
	}

	private void FixedUpdate()
	{
		SpawnTime -= Time.deltaTime;
		if (!Spawned && SpawnTime < 0f)
		{
			Spawned = true;
			if (SpawningFireFlower)
			{
				Object.Instantiate(PowerUpPrefabFireFlower, new Vector3(Spawnpoint.transform.position.x, Spawnpoint.transform.position.y, Spawnpoint.transform.position.z), Spawnpoint.transform.rotation, base.transform.parent);
			}
			else
			{
				Object.Instantiate(PowerUpPrefabMushroom, new Vector3(Spawnpoint.transform.position.x, Spawnpoint.transform.position.y, Spawnpoint.transform.position.z), Spawnpoint.transform.rotation, base.transform.parent);
			}
		}
		if (!Hittable && (pScript.dead || pScript.LevelOver))
		{
			Hittable = true;
			anim.Play("PowerUpIdle");
		}
	}

	public void Bump()
	{
		if (Hittable)
		{
			a1.Play();
			Hittable = false;
			SpawnTime = SpawnTimeMax;
			Spawned = false;
			anim.Play("PowerUpBump");
			if ((Progressive && pScript.powerup == 1) || (!Progressive && !FireFlowerOnly))
			{
				SpawningFireFlower = false;
				PowerUpImage.sprite = MushroomImage;
			}
			else
			{
				SpawningFireFlower = true;
				PowerUpImage.sprite = FireFlowerImage;
			}
		}
	}

	private void OnCollisionEnter(Collision collision)
	{
		MonoBehaviour.print(collision.gameObject.name + "," + (collision.gameObject.transform.position.y - base.transform.position.y));
		if (collision.gameObject.name.Contains("layer") && collision.gameObject.transform.position.y - base.transform.position.y < 0f && collision.gameObject.transform.position.y - base.transform.position.y > -2f)
		{
			Bump();
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		MonoBehaviour.print("trigger" + other.name);
		if (other.name.Contains("layer"))
		{
			Bump();
		}
	}
}
