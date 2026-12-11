using System.Collections;
using UnityEngine;

public class SpriteManager : MonoBehaviour
{
	public Texture2D[] mSprites;

	private Texture2D currentSprite;

	private int counter;

	public float switchTime = 0.5f;

	public Rect r_Sprite;

	private void Start()
	{
		counter = 0;
		StartCoroutine("SwitchSprite");
	}

	private void OnGUI()
	{
		GUI.DrawTexture(r_Sprite, currentSprite);
	}

	private IEnumerator SwitchSprite()
	{
		currentSprite = mSprites[counter];
		if (counter < mSprites.Length)
		{
			counter++;
		}
		else
		{
			counter = 0;
		}
		yield return new WaitForSeconds(switchTime);
		StartCoroutine("SwitchSprite");
	}
}
