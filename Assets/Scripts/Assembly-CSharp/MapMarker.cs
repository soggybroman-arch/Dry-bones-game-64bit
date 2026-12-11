using System.Collections.Generic;
using UnityEngine;

public class MapMarker : MonoBehaviour
{
	public Animator anim;

	public float time;

	public AudioSource a;

	public bool up;

	public bool down;

	public bool left;

	public bool right;

	public LevelInfo lvl;

	public LevelInfo defaultlvl;

	public GameObject Level;

	public List<GameObject> levels;

	public GameObject p;

	private BoxCollider2D box;

	public Vector2 pos;

	public Vector2 Newpos;

	public float distance;

	private void Start()
	{
		anim = GetComponent<Animator>();
		a = base.gameObject.GetComponent<AudioSource>();
		p = GameObject.Find("playeranim");
		box = GetComponent<BoxCollider2D>();
		pos = new Vector2(base.transform.position.x, base.transform.position.y);
	}

	private void FixedUpdate()
	{
		time -= Time.deltaTime;
		if (!lvl)
		{
			lvl = defaultlvl;
		}
		base.transform.position = lvl.gameObject.transform.position;
		Level = lvl.Level;
		if (!(time < 0f))
		{
			return;
		}
		if (Input.GetAxis("Horizontal") > 0.1f && (bool)lvl.LevelRight && (lvl.r || (lvl.rUnlocked && lvl.finished)))
		{
			lvl = lvl.LevelRight.GetComponent<LevelInfo>();
			time = 1f;
		}
		if (Input.GetAxis("Horizontal") < -0.1f && (bool)lvl.LevelLeft && (lvl.l || (lvl.lUnlocked && lvl.finished)))
		{
			lvl = lvl.LevelLeft.GetComponent<LevelInfo>();
			time = 1f;
		}
		if (Input.GetAxis("Vertical") > 0.1f && (bool)lvl.LevelUp && (lvl.u || (lvl.uUnlocked && lvl.finished)))
		{
			lvl = lvl.LevelUp.GetComponent<LevelInfo>();
			time = 1f;
		}
		if (Input.GetAxis("Vertical") < -0.1f && (bool)lvl.LevelDown && (lvl.d || (lvl.dUnlocked && lvl.finished)))
		{
			lvl = lvl.LevelDown.GetComponent<LevelInfo>();
			time = 1f;
		}
		if (!Input.GetKeyDown(KeyCode.Space))
		{
			return;
		}
		foreach (GameObject level in levels)
		{
			level.SetActive(value: false);
		}
		lvl.Level.SetActive(value: true);
		p.GetComponent<PScript>().StartLevel();
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		MonoBehaviour.print("on");
	}

	private void OnTriggerStay2D(Collider2D collision)
	{
	}

	private void OnTriggerExit2D(Collider2D collision)
	{
	}

	public void LoadPos()
	{
		MonoBehaviour.print("loadpos");
	}
}
