using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TweetReplyHandler : MonoBehaviour
{
	public Twitter twitter;

	public TwitterDatabase dtbs;

	public TextMeshProUGUI MainBody;

	public TextMeshProUGUI reply1Body;

	public TextMeshProUGUI reply2Body;

	public TextMeshProUGUI reply3Body;

	public TextMeshProUGUI reply4Body;

	public Image MainDp;

	public Image Reply1Dp;

	public Image Reply2Dp;

	public Image Reply3Dp;

	public Image Reply4Dp;

	public TextMeshProUGUI MainName;

	public TextMeshProUGUI reply1Name;

	public TextMeshProUGUI reply2Name;

	public TextMeshProUGUI reply3Name;

	public TextMeshProUGUI reply4Name;

	private TweetHandler GivenTweetScript;

	private void Start()
	{
	}

	private void FixedUpdate()
	{
	}

	public void UpdateReplies(GameObject GivenTweet)
	{
		MonoBehaviour.print(GivenTweet);
		GivenTweetScript = GivenTweet.GetComponent<TweetHandler>();
		MonoBehaviour.print(GivenTweetScript);
		MainBody.text = GivenTweetScript.reply1Body;
		reply1Body.text = GivenTweetScript.reply1Body;
		reply2Body.text = GivenTweetScript.reply2Body;
		reply3Body.text = GivenTweetScript.reply3Body;
		reply4Body.text = GivenTweetScript.reply4Body;
		MainDp.sprite = GivenTweetScript.dp.sprite;
		Reply1Dp.sprite = GivenTweetScript.dp.sprite;
		Reply2Dp.sprite = GivenTweetScript.dp.sprite;
		Reply3Dp.sprite = GivenTweetScript.dp.sprite;
		Reply4Dp.sprite = GivenTweetScript.dp.sprite;
		MainName.text = GivenTweetScript.reply1Name;
		reply1Name.text = GivenTweetScript.reply1Name;
		reply2Name.text = GivenTweetScript.reply2Name;
		reply3Name.text = GivenTweetScript.reply3Name;
		reply4Name.text = GivenTweetScript.reply4Name;
	}

	public void ReturnToTweets()
	{
		base.gameObject.SetActive(value: false);
	}
}
