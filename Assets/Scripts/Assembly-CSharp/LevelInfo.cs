using UnityEngine;

public class LevelInfo : MonoBehaviour
{
	public SpriteRenderer ren;

	public Sprite red;

	public Sprite yellow;

	public GameObject Level;

	public Transform LevelStart;

	public bool finished;

	public PolygonCollider2D confiner;

	public GameObject LevelRight;

	public GameObject LevelLeft;

	public GameObject LevelUp;

	public GameObject LevelDown;

	public bool r;

	public bool l;

	public bool u;

	public bool d;

	public bool rUnlocked;

	public bool lUnlocked;

	public bool uUnlocked;

	public bool dUnlocked;

	private void Start()
	{
		ren = GetComponent<SpriteRenderer>();
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
		if (finished)
		{
			ren.sprite = yellow;
		}
	}
}
