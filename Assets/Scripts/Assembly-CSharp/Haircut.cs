using UnityEngine;

public class Haircut : MonoBehaviour
{
	public int haircut;

	public int Fringe;

	public int Hairback;

	public SpriteRenderer[] fringe;

	public SpriteRenderer[] back;

	public SpriteRenderer[] AllHair;

	public SpriteRenderer fringemidMug;

	public SpriteRenderer fringeleftMug;

	public SpriteRenderer fringerightMug;

	public SpriteRenderer bangleftMug;

	public SpriteRenderer bangrightMug;

	public SpriteRenderer ponytailMug;

	public SpriteRenderer hairbackMug;

	[Space]
	public Sprite fringe1;

	public Sprite fringe1edge;

	public Sprite fringe1R;

	public Sprite fringe1L;

	[Space]
	public Sprite fringe2;

	public Sprite fringe3;

	public Sprite fringe4;

	[Space]
	public Sprite back1;

	public Sprite back2;

	public Sprite back3;

	public Sprite back4;

	[Space]
	public Sprite bangs1;

	public Sprite bangs1R;

	public Sprite bangs1L;

	[Space]
	public Sprite ponytail1;

	public Sprite ponytail2;

	public Sprite ponytail3;

	[Space]
	public Sprite blank;

	private void Start()
	{
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
	}

	[ContextMenu("NextHaircut")]
	public void NextHaircut()
	{
		if (haircut < 5)
		{
			haircut++;
		}
		if (haircut == 5)
		{
			haircut = 1;
		}
		ApplyHaircut();
	}

	[ContextMenu("Apply Haircut")]
	public void ApplyHaircut()
	{
		SpriteRenderer[] array = fringe;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].sprite = blank;
		}
		array = back;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].sprite = blank;
		}
		Fringe = haircut;
		Hairback = haircut;
		if (haircut == 1)
		{
			fringemidMug.sprite = fringe1;
			fringerightMug.sprite = fringe1edge;
			fringeleftMug.sprite = fringe1edge;
			ponytailMug.sprite = ponytail1;
			bangleftMug.sprite = bangs1;
			bangrightMug.sprite = bangs1;
		}
		if (haircut == 2)
		{
			fringemidMug.sprite = fringe2;
			hairbackMug.sprite = back1;
			fringemidMug.enabled = true;
			hairbackMug.enabled = true;
		}
		if (haircut == 3)
		{
			fringemidMug.sprite = fringe3;
			hairbackMug.sprite = back1;
			fringemidMug.enabled = true;
			hairbackMug.sprite = back2;
			hairbackMug.enabled = true;
		}
		if (haircut == 4)
		{
			fringemidMug.sprite = fringe4;
			hairbackMug.sprite = back1;
			hairbackMug.sprite = back2;
			hairbackMug.enabled = true;
		}
	}

	[ContextMenu("Apply Fringe")]
	public void ApplyFringe()
	{
		SpriteRenderer[] array = fringe;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].sprite = blank;
		}
		if (Fringe == 1)
		{
			fringemidMug.sprite = fringe1;
			fringemidMug.enabled = true;
			fringerightMug.sprite = fringe1edge;
			fringerightMug.enabled = true;
			fringeleftMug.sprite = fringe1edge;
			fringeleftMug.enabled = true;
		}
		if (Fringe == 2)
		{
			fringemidMug.sprite = fringe2;
			fringemidMug.enabled = true;
		}
		if (Fringe == 3)
		{
			fringemidMug.sprite = fringe3;
			fringemidMug.enabled = true;
		}
		if (Fringe == 4)
		{
			fringemidMug.sprite = fringe4;
			fringemidMug.enabled = true;
		}
	}

	[ContextMenu("Apply Back")]
	public void ApplyBack()
	{
		SpriteRenderer[] array = back;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].sprite = blank;
		}
		if (Hairback == 1)
		{
			hairbackMug.sprite = back1;
			hairbackMug.enabled = true;
		}
	}
}
