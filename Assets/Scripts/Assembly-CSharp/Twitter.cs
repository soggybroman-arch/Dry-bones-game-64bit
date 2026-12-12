using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Twitter : MonoBehaviour
{
	public bool canScrollUp;

	public bool canScrollDown;

	public GameObject scroller;

	public float scrollLevel;

	public GameObject latest;

	public GameObject latest2;

	public GameObject blankTweet;

	public GameObject blankTweetIMG;

	public bool picture;

	public GameObject scrollend;

	public GameObject scrolltop;

	public bool totop;

	public string custom;

	public int who;

	public int who2;

	private Animator tweetbase;

	public int whichtweet;

	public GetAnimName otherphone;

	public bool customtweet;

	public Image bigImage;

	public TwitterDatabase dtbs;

	public float timer;

	public float timeToNextTweet;

	public SnapchatAlternate snpcht;

	public bool repeat;

	public int tweettoAdd;

	public List<GameObject> pendingTweets;

	public GameObject addedTweet;

	public TweetHandler addedtweethandler;

	public GameObject jumpToLatest;

	public bool TwitCanScroll;

	public bool refreshing;

	private bool Autoscroll;

	private Vector2 screenPoint;

	private Vector2 clickPoint;

	private bool clicking;

	private float difference;

	private float clickspot;

	public Camera cam;

	public GameObject TopofScreen;

	private bool above;

	public int feedCount;

	public List<string> alltexts;

	public List<GameObject> allTweets;

	public Animator anim;

	public int likesno;

	private void Start()
	{
		tweetbase = base.gameObject.GetComponent<Animator>();
		scrollend.transform.position = latest.transform.position;
		RefreshTwitter();
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
		if (timer <= timeToNextTweet * snpcht.sendSpeedBase)
		{
			timer += 0.1f;
		}
		TwitCanScroll = anim.GetCurrentAnimatorClipInfo(0)[0].clip.name == "Twitter";
		difference = screenPoint.y - clickPoint.y;
		screenPoint = Input.mousePosition;
		if (TwitCanScroll)
		{
			if (clicking)
			{
				scroller.transform.position = new Vector3(scroller.transform.position.x, clickspot + difference / 200f, scroller.transform.position.z);
			}
			if (!clicking)
			{
				clickPoint = screenPoint;
			}
			if (FrameGate.MouseDown(0))
			{
				clickspot = scroller.transform.position.y;
				clicking = true;
			}
			if (FrameGate.MouseUp(0))
			{
				clicking = false;
			}
		}
		if ((bool)latest)
		{
			if (cam.WorldToScreenPoint(latest.transform.position).y > cam.WorldToScreenPoint(TopofScreen.transform.position).y + 0.1f)
			{
				if (Autoscroll && !above)
				{
					Autoscroll = false;
				}
				above = true;
			}
			if (cam.WorldToScreenPoint(latest.transform.position).y < cam.WorldToScreenPoint(TopofScreen.transform.position).y - 0.1f)
			{
				if (Autoscroll && above)
				{
					Autoscroll = false;
				}
				above = false;
			}
		}
		else
		{
			latest = allTweets[allTweets.Count - 1];
			latest2 = allTweets[allTweets.Count - 1];
		}
		if (!addedTweet && allTweets.Count > 0)
		{
			if ((bool)allTweets[allTweets.Count - 1])
			{
				addedTweet = allTweets[allTweets.Count - 1];
				addedtweethandler = addedTweet.GetComponent<TweetHandler>();
			}
			else
			{
				allTweets.RemoveAt(allTweets.Count - 1);
			}
		}
		if (Autoscroll)
		{
			if (above)
			{
				scroller.transform.position = new Vector2(scroller.transform.position.x, scroller.transform.position.y - 0.5f);
				MonoBehaviour.print("going down");
			}
			if (!above)
			{
				scroller.transform.position = new Vector2(scroller.transform.position.x, scroller.transform.position.y + 0.5f);
				MonoBehaviour.print("going up");
			}
			if (cam.WorldToScreenPoint(latest.transform.position).y > cam.WorldToScreenPoint(TopofScreen.transform.position).y - 1f && cam.WorldToScreenPoint(latest.transform.position).y < cam.WorldToScreenPoint(TopofScreen.transform.position).y + 1f)
			{
				Autoscroll = false;
			}
		}
		if (feedCount <= 10)
		{
			RandomTweet();
		}
		if (feedCount > 10 && timer >= timeToNextTweet * snpcht.sendSpeedBase)
		{
			RandomTweet();
			timer = 0f;
		}
		if (TwitCanScroll)
		{
			scrollLevel = Input.mouseScrollDelta.y / 2f;
		}
		if (scrolltop.transform.position.y < scrollend.transform.position.y)
		{
			canScrollUp = true;
		}
		if (scrolltop.transform.position.y > scrollend.transform.position.y && totop)
		{
			scroller.transform.position = new Vector2(scroller.transform.position.x, latest.transform.position.y);
			totop = false;
		}
		if (scroller.transform.position.y < scrolltop.transform.position.y)
		{
			canScrollDown = true;
		}
		_ = scroller.transform.position.y;
		_ = scrolltop.transform.position.y;
		if (TwitCanScroll)
		{
			if ((double)Input.mouseScrollDelta.y < -0.01 && canScrollDown)
			{
				ScrollUp();
			}
			if ((double)Input.mouseScrollDelta.y > 0.01 && canScrollUp)
			{
				ScrollDown();
			}
		}
		if (totop)
		{
			scroller.transform.position = new Vector2(scroller.transform.position.x, latest.transform.position.y);
		}
	}

	public void ScrollDown()
	{
		scroller.transform.position = new Vector2(scroller.transform.position.x, scroller.transform.position.y - 0.5f);
	}

	public void ScrollUp()
	{
		scroller.transform.position = new Vector2(scroller.transform.position.x, scroller.transform.position.y + 0.5f);
	}

	public void RandomTweet()
	{
		timer = 0f;
		who = Random.Range(0, 41);
		AddTweet();
	}

	public void AddTweet()
	{
		dtbs.hotness = 0;
		dtbs.body = "";
		dtbs.attachment = false;
		repeat = false;
		dtbs.who = who;
		dtbs.who2 = who2;
		dtbs.liked = false;
		dtbs.reply1Body = "";
		dtbs.reply2Body = "";
		dtbs.reply3Body = "";
		dtbs.reply4Body = "";
		dtbs.reply1Name = "";
		dtbs.reply2Name = "";
		dtbs.reply3Name = "";
		dtbs.reply4Name = "";
		if (who < 21)
		{
			who2 = Random.Range(0, dtbs.enemynames.Length);
			if (who2 == 0)
			{
				dtbs.hotness = Random.Range(110, 140);
				if (dtbs.scenario == "beginning")
				{
					dtbs.body = "Today's finally the day boys!";
				}
				if (dtbs.scenario == "phase2")
				{
					dtbs.body = "It's about time for some sweet revenge.";
				}
				if (dtbs.scenario == "phase4")
				{
					dtbs.body = "LETS SEE THOSE LEGS!";
				}
				if (dtbs.scenario == "naive at castle")
				{
					dtbs.body = "He did it. The princess is IN THE CASTLE";
				}
			}
			if (who2 == 1)
			{
				dtbs.hotness = Random.Range(110, 130);
				if (dtbs.scenario == "beginning")
				{
					dtbs.body = "fuck i slept in. hope i didnt miss anything";
				}
				if (dtbs.scenario == "phase2")
				{
					dtbs.body = "Has anyone heard any news?";
				}
				if (dtbs.scenario == "phase3")
				{
					dtbs.body = "OMG King bowser's with Peach already!!";
				}
				if (dtbs.scenario == "phase4")
				{
					dtbs.body = "YESS he snuck a lewd picture of her LOL!! Shouldn't have closed your eyes, babe!";
				}
				if (dtbs.scenario == "naive at castle")
				{
					dtbs.body = "Bowser just genuinely tricked her into come to the castle willingly LMAO";
				}
				if (dtbs.scenario == "blowjob" && snpcht.StoryPath == 2)
				{
					dtbs.body = "Holy... shit...";
					dtbs.pic = dtbs.pics[12];
					dtbs.attachment = true;
				}
				if (dtbs.scenario == "fucking")
				{
					dtbs.body = "Man I genuinely never thought this day would come. Im so happy";
				}
			}
			if (who2 == 2)
			{
				dtbs.hotness = Random.Range(120, 200);
				if (dtbs.scenario == "beginning")
				{
					dtbs.body = "there's a calm in the air... hehe";
				}
				if (dtbs.scenario == "phase2")
				{
					dtbs.body = "There's always a calm before the storm :)";
				}
				if (dtbs.scenario == "phase3")
				{
					dtbs.body = "YESSS YESS ITS HAPPENING";
				}
				if (dtbs.scenario == "phase4")
				{
					dtbs.body = "She is so hot... I want him to fuck her up.";
				}
				if (dtbs.scenario == "naive at castle")
				{
					dtbs.body = "HE ACTUALLY GOT HER IN HIS CASTLE";
				}
				if (dtbs.scenario == "blowjob" && snpcht.StoryPath == 2)
				{
					dtbs.body = "SHES SUCKING HIS DICK! I JUST CAME SO HARD OH MY GOD";
					dtbs.pic = dtbs.pics[12];
					dtbs.attachment = true;
				}
				if (dtbs.scenario == "fucking")
				{
					dtbs.body = "This is the fucking best day of my life";
				}
			}
			if (who2 == 3)
			{
				dtbs.hotness = Random.Range(80, 100);
				if (dtbs.scenario == "beginning")
				{
					dtbs.body = "fuck v-day. happy couples everywhere man";
				}
				if (dtbs.scenario == "phase2")
				{
					dtbs.body = "i hate when women laugh at some shit a guy says thats not even funny. <<";
				}
				if (dtbs.scenario == "phase3")
				{
					dtbs.body = "The Bowser Peach pic man... she looks so comfortable around him lmfao";
				}
				if (dtbs.scenario == "phase4")
				{
					dtbs.body = "Yepp just like a whore, she's trying to seduce him now. (And the rest of the world) hehe";
					dtbs.pic = dtbs.pics[4];
					dtbs.attachment = true;
				}
				if (dtbs.scenario == "naive at castle")
				{
					dtbs.body = "THEY'RE ABOUT TO FUCK! SAY GOODBYE PLUMBER MAN";
				}
				if (dtbs.scenario == "fucking")
				{
					dtbs.body = "Fuck you mario! The princess is here where she belongs!! And tomorrow, WERE GONNA FUCK HER TOO";
					dtbs.pic = dtbs.pics[13];
					dtbs.attachment = true;
				}
			}
			if (who2 == 4)
			{
				dtbs.hotness = Random.Range(90, 100);
				if (dtbs.scenario == "beginning")
				{
					dtbs.body = "fuck i feel like i might explode today";
				}
				if (dtbs.scenario == "phase2")
				{
					dtbs.body = "i need a good place to hook up, any recs?";
				}
				if (dtbs.scenario == "phase3")
				{
					dtbs.body = "lol I really hope peach and bowser are fucking, and it's not just some boring political meeting.";
				}
				if (dtbs.scenario == "phase4")
				{
					dtbs.body = "Oh god she's so hot I'm jerking off already.";
				}
				if (dtbs.scenario == "public kiss")
				{
					dtbs.body = "holy shit holy shit they're KISSING";
				}
				if (dtbs.scenario == "blowjob")
				{
					dtbs.body = "I CAME!! THAT WAS AMAZING";
				}
			}
			if (who2 == 5)
			{
				dtbs.hotness = Random.Range(110, 120);
				if (dtbs.scenario == "beginning")
				{
					dtbs.body = "women... yap yap yap yap";
				}
				if (dtbs.scenario == "phase2")
				{
					dtbs.body = "anyone know a quick way to get coins? my girl needs gifts pronto";
				}
				if (dtbs.scenario == "phase4")
				{
					dtbs.body = "My girlfriend's asking if I'm seeing the peach thing. I have to pretend I dont know anything lmao";
				}
				if (dtbs.scenario == "public kiss")
				{
					dtbs.body = "OH MY GOD BOWSER'S STORY";
				}
			}
			if (who2 == 6)
			{
				dtbs.hotness = Random.Range(110, 120);
				if (dtbs.scenario == "beginning")
				{
					dtbs.body = "oh shit i still need to download snap chat don't i";
				}
				if (dtbs.scenario == "phase2")
				{
					dtbs.body = "snap chat account set up and ready >:)";
				}
				if (dtbs.scenario == "phase3")
				{
					dtbs.hotness = Random.Range(20, 60);
					dtbs.body = "YESS BOWSER!!! GET IN THERE!!";
					dtbs.pic = dtbs.pics[4];
					dtbs.attachment = true;
				}
				if (dtbs.scenario == "phase4")
				{
					dtbs.body = "unnnnfff peach getting it out on bowsers snapchat";
				}
				if (dtbs.scenario == "naive at castle")
				{
					dtbs.body = "Holy shit apparently she's actually here! I have to go sneak a look";
				}
				if (dtbs.scenario == "public kiss")
				{
					dtbs.body = "I CAN HEAR THEM KISSING!! I'm on the other side of the door listening!! She's a BIG moaner ;D";
				}
				if (dtbs.scenario == "blowjob")
				{
					dtbs.body = "I heard her sucking his dick!! adfjasfasfjoaisjdfa";
				}
			}
			if (who2 == 7)
			{
				dtbs.hotness = Random.Range(70, 120);
				if (dtbs.scenario == "beginning")
				{
					dtbs.body = "i heard that peach isn't out with mario today even though its valentines lol";
				}
				if (dtbs.scenario == "phase2")
				{
					dtbs.body = "hooooly shit Bowser's moving in on Peach";
				}
				if (dtbs.scenario == "phase3")
				{
					dtbs.hotness = Random.Range(20, 40);
					dtbs.body = "THEYRE DRINKING TOGETHER.";
					dtbs.pic = dtbs.pics[6];
					dtbs.attachment = true;
					dtbs.liked = false;
					dtbs.scenario = "phase3";
				}
				if (dtbs.scenario == "public kiss")
				{
					dtbs.body = "Bowser kissing peach made me SO hard";
				}
				if (dtbs.scenario == "blowjob")
				{
					dtbs.body = "THIS IS THE GREATEST DAY EVER";
				}
				if (dtbs.scenario == "fucking")
				{
					dtbs.body = "I cannot believe this. I've spent my whole life masturbating to her selfies, and shots of her feet. But now... now we have AN ACTUAL SEX TAPE";
					dtbs.pic = dtbs.pics[13];
					dtbs.attachment = true;
				}
			}
			if (who2 == 8)
			{
				if (dtbs.scenario == "beginning")
				{
					dtbs.hotness = Random.Range(110, 120);
					dtbs.body = "is the plan still actually happening today?";
				}
				if (dtbs.scenario == "phase2")
				{
					dtbs.hotness = Random.Range(30, 60);
					dtbs.body = "A quick sketch of my dream. No constructive criticism please. #peach";
					dtbs.pic = dtbs.pics[3];
					dtbs.attachment = true;
					dtbs.liked = false;
					dtbs.scenario = "phase2";
				}
				if (dtbs.scenario == "phase3")
				{
					dtbs.hotness = Random.Range(80, 90);
					dtbs.body = "BOWSER'S GOING TO GET IT!!! YESS";
					dtbs.pic = dtbs.pics[4];
					dtbs.attachment = true;
					dtbs.liked = false;
					dtbs.scenario = "phase3";
				}
				if (dtbs.scenario == "phase4")
				{
					dtbs.hotness = Random.Range(70, 80);
					dtbs.body = "Yes bitch, work it!! I've almost nutted already!!";
					dtbs.pic = dtbs.pics[7];
					dtbs.attachment = true;
					dtbs.liked = false;
					dtbs.scenario = "phase3";
				}
				if (dtbs.scenario == "naive at castle")
				{
					dtbs.hotness = Random.Range(70, 80);
					dtbs.body = "NEW ARTWORK i am so fucking excited for tonight";
					dtbs.pic = dtbs.pics[9];
					dtbs.attachment = true;
					dtbs.liked = false;
				}
				if (dtbs.scenario == "public kiss")
				{
					dtbs.body = "I CAME... its over. As soon as i saw her kiss him, i jizzed.";
				}
				if (dtbs.scenario == "blowjob")
				{
					dtbs.body = "I ALREADY CAME BUT THE NEW VID GOT ME HARD AGAIN";
				}
			}
			if (who2 == 9)
			{
				dtbs.hotness = Random.Range(76, 100);
				if (dtbs.scenario == "beginning")
				{
					dtbs.body = "what's this im hearing about tonight? im so out of the loop";
				}
				if (dtbs.scenario == "phase2")
				{
					dtbs.body = "asdffkljsglsdfgj Peach baked a ''love of my life cake''. If we see who she gives it to, we'll find out who she's fucking";
					dtbs.pic = dtbs.pics[2];
					dtbs.attachment = true;
					dtbs.liked = false;
					dtbs.scenario = "phase2";
					dtbs.hotness = Random.Range(25, 60);
				}
				if (dtbs.scenario == "phase3")
				{
					dtbs.hotness = Random.Range(20, 40);
					dtbs.body = "PEACH IS WITH BOWSER FOR VALENTINES DAY THEY ARE OFFICIALLY FUCKING";
					dtbs.pic = dtbs.pics[4];
					dtbs.attachment = true;
					dtbs.liked = false;
					dtbs.scenario = "phase3";
				}
				if (dtbs.scenario == "phase4")
				{
					dtbs.body = "Bowser is sharing his scraps ;_; thank you king";
				}
				if (dtbs.scenario == "shared drunk")
				{
					dtbs.body = "YOU CAN SEE HER PANTIES IN THE NEWEST SNAP!!!";
				}
				if (dtbs.scenario == "public kiss")
				{
					dtbs.body = "THEYRE MAKING OUT!! SHE LOVES IT";
				}
				if (dtbs.scenario == "blowjob")
				{
					dtbs.body = "YESSS LMFAO FUCK YOU MARIO!!";
					dtbs.pic = dtbs.pics[12];
					dtbs.attachment = true;
				}
			}
			if (who2 == 10)
			{
				dtbs.hotness = Random.Range(100, 110);
				if (dtbs.scenario == "beginning")
				{
					dtbs.body = "woke up with wood but im saving it";
				}
				if (dtbs.scenario == "phase2")
				{
					dtbs.body = "Holy shit the plan is actually happening!! we're about to see some shit!";
				}
				if (dtbs.scenario == "phase3")
				{
					dtbs.body = "The fact that peach is drinking with bowser on valentines day shows what a slut she really is lmao";
				}
				if (dtbs.scenario == "phase4")
				{
					dtbs.hotness = Random.Range(10, 23);
					dtbs.body = "From Peach's public snapchat! I swear shes trying to get us off right now lmfao";
					dtbs.pic = dtbs.pics[8];
					dtbs.attachment = true;
					dtbs.liked = false;
					dtbs.scenario = "phase4";
				}
				if (dtbs.scenario == "naive at castle")
				{
					dtbs.body = "Holy shit we are actually seeing peach's panties!! I almost busted";
				}
				if (dtbs.scenario == "public kiss")
				{
					dtbs.body = "FUCK YES! GAG ON HIS TONGUE!!";
				}
				if (dtbs.scenario == "blowjob")
				{
					dtbs.hotness = Random.Range(70, 80);
					dtbs.body = "Quick sketch!! So much hype for whats happening right now!!";
					dtbs.pic = dtbs.pics[10];
					dtbs.attachment = true;
					dtbs.liked = false;
				}
				if (dtbs.scenario == "fucking")
				{
					dtbs.body = "I have cummed 3 times today and I am NOT stopping anytime soon. THANK YOU BOWSER";
					dtbs.pic = dtbs.pics[13];
					dtbs.attachment = true;
				}
			}
			if (who2 == 11)
			{
				dtbs.hotness = Random.Range(80, 90);
				if (dtbs.scenario == "beginning")
				{
					dtbs.body = "we on reconnaissance today ;)";
				}
				if (dtbs.scenario == "phase3")
				{
					dtbs.hotness = Random.Range(10, 23);
					dtbs.body = "Look what we saw ;)";
					dtbs.pic = dtbs.pics[4];
					dtbs.attachment = true;
					dtbs.liked = false;
					dtbs.scenario = "phase3";
				}
				if (dtbs.scenario == "phase4")
				{
					dtbs.body = "Dude does fucking Mario know he's getting cucked right now? hahaha";
				}
				if (dtbs.scenario == "naive at castle")
				{
					dtbs.body = "Now to watch Bowser's smooth talk win the day ;)";
				}
				if (dtbs.scenario == "fucking")
				{
					dtbs.body = "I hope bowser gives us a peice, since we helped make this happen :)";
				}
			}
			dtbs.Name = "@" + dtbs.enemynames[who2].ToString();
			dtbs.sprite = dtbs.pfps[who2];
			latest2 = Object.Instantiate(blankTweetIMG, scroller.transform);
			base.transform.SetParent(scroller.transform);
		}
		if (who > 20 && who < 37)
		{
			who2 = Random.Range(0, dtbs.toadnames.Length);
			if (who2 == 0)
			{
				dtbs.hotness = Random.Range(121, 127);
				if (dtbs.scenario == "beginning")
				{
					dtbs.body = "anyone know where to store canned corn? kinda unsure";
				}
				if (dtbs.scenario == "phase3")
				{
					dtbs.body = "guys is the picture of the Princess with bowser real?? it has to fake, right?";
				}
				if (dtbs.scenario == "phase4")
				{
					dtbs.body = "everybody, just because bowser posted a picture of peach, doesn't mean he's with her right now. He could have got that from anywhere.";
				}
				if (dtbs.scenario == "naive at castle")
				{
					dtbs.body = "I think the princess has been kidnapped! Somebody get Mario please!!";
				}
				if (dtbs.scenario == "public kiss")
				{
					dtbs.body = "Has the princess been drugged? :(";
				}
			}
			if (who2 == 1)
			{
				dtbs.hotness = Random.Range(455, 560);
				if (dtbs.scenario == "beginning")
				{
					dtbs.body = "Anyone need a valentine tonight? I'm open";
				}
				if (dtbs.scenario == "phase2")
				{
					dtbs.body = "Still open for valentines. Anyone.";
				}
				if (dtbs.scenario == "phase3")
				{
					dtbs.body = "Dude...? why is Peach doing this? I know its probably a political meeting but she's not supposed to drink, ever.";
				}
				if (dtbs.scenario == "phase4")
				{
					dtbs.body = "Peach's dress really is riding high in that photo...";
				}
				if (dtbs.scenario == "public kiss")
				{
					dtbs.body = "god damn. she's actually kissing him?? Are they in love?";
				}
			}
			if (who2 == 2)
			{
				dtbs.hotness = Random.Range(110, 120);
				if (dtbs.scenario == "beginning")
				{
					dtbs.body = "Some tough guy at the store snatched the last bouqet of flowers out of my hands. My girlfriend is gonna be so pissed when i show up tonight with nothing.";
				}
				if (dtbs.scenario == "phase2")
				{
					dtbs.body = "ugh still no gift for my girlfriend tonight. Just hope she doesn't find out I let some big guy take her flowers from me.";
				}
				if (dtbs.scenario == "phase3")
				{
					dtbs.body = "apparently Mario and the Princess broke up?? Can someone tell me whats happening?";
				}
				if (dtbs.scenario == "phase4")
				{
					dtbs.body = "Does anyone have bowser's snapchat??";
				}
				if (dtbs.scenario == "blowjob")
				{
					dtbs.body = "The Princess is such a sacred person in our lives. There have been temptations, but I never thought I would be led to something this depraved. Forgive me Princess... I masturbated to you.";
				}
			}
			if (who2 == 3)
			{
				dtbs.hotness = Random.Range(80, 120);
				if (dtbs.scenario == "beginning")
				{
					dtbs.body = "Valentines day tip; tonight won't be nearly as depressing if you can scrape up a date! Good luck fellows!";
				}
				if (dtbs.scenario == "phase3")
				{
					dtbs.body = "Just so everyone is aware, I work very closely with the Princess, and she has never touched liquor, and never will. That's against her honor as Princess.";
				}
				if (dtbs.scenario == "phase4")
				{
					dtbs.body = "The real Princess would not be letting her dress ride that high. I've taught her better than that. Those photos are fake.";
				}
				if (dtbs.scenario == "public kiss")
				{
					dtbs.body = "The princess would NEVER kiss king Koopa, such a claim is ridiculous. Of course, I cannot access his snapchat and verify, but I don't need to see.";
				}
				if (dtbs.scenario == "blowjob")
				{
					dtbs.body = "Can anyone share king Koopas's snapchat? I just want it to confirm the Princess's innocence.";
				}
				if (dtbs.scenario == "fucking")
				{
					dtbs.body = "guys ok enough shit, I NEED bowsers snapchat. Please anyone??";
				}
			}
			if (who2 == 4)
			{
				dtbs.hotness = Random.Range(90, 120);
				if (dtbs.scenario == "beginning")
				{
					dtbs.body = "Who to go out with tonight... they're all so clingy.";
				}
				if (dtbs.scenario == "beginning")
				{
					dtbs.body = "I just wish I could meet someone I was actually into yknow";
				}
				if (dtbs.scenario == "phase3")
				{
					dtbs.body = "HA! The Princess dumped mario!! Good riddance.";
				}
				if (dtbs.scenario == "phase4")
				{
					dtbs.body = "Guys can the princess tell if I screenshot her public snaps??";
				}
				if (dtbs.scenario == "naive at castle")
				{
					dtbs.body = "Oh my god... why is she doing this with him?? Does she know we can see her underwear? :(";
				}
				if (dtbs.scenario == "blowjob")
				{
					dtbs.body = "Oh GOD... ohhh no no no I need to clean my eyes ;_;";
				}
				if (dtbs.scenario == "fucking")
				{
					dtbs.body = "the new video made me feel SO weird but I cant look away ;__;";
				}
			}
			if (who2 == 5)
			{
				dtbs.hotness = Random.Range(100, 120);
				if (dtbs.scenario == "beginning")
				{
					dtbs.body = "its the one day of the year where I just can't deny it anymore. i wish i had a girl.";
				}
				if (dtbs.scenario == "phase")
				{
					dtbs.body = "actually fuck this, I don't need a gf right now. I'm happy to just spend my time finding coins.";
				}
				if (dtbs.scenario == "phase3")
				{
					dtbs.body = "What's the big deal with the Peach and Bowser pic? The princess has casual visits with Bowser all the time.";
				}
				if (dtbs.scenario == "phase4")
				{
					dtbs.body = "I still think this is a normal platonic picnic between her and bowser. Mario will be taking peach out for valentines any minute now.";
				}
				if (dtbs.scenario == "public kiss")
				{
					dtbs.body = "No... she kissed him :(  please don't go any farther princess...";
				}
				if (dtbs.scenario == "blowjob")
				{
					dtbs.body = "NOOOOOOOOOOOOOOOOOOO!! Mario WHY DIDNT YOU DO ANYTHING??";
				}
				if (dtbs.scenario == "fucking")
				{
					dtbs.body = "sigh... I'm heartbroken, but oh so horny. goodbye princess. guess i should finally jerk off to her now.";
				}
			}
			if (who2 == 6)
			{
				dtbs.hotness = Random.Range(150, 220);
				if (dtbs.scenario == "beginning")
				{
					dtbs.body = "The princess is out for valentines day. Party in her private quarters, anyone?";
				}
				if (dtbs.scenario == "phase2")
				{
					dtbs.body = "i guess if we do have a party in the castle, it'll have to end early. the princess always returns home by 9:00";
				}
				if (dtbs.scenario == "phase3")
				{
					dtbs.body = "@SuperMario: Bowser has the princess! Please tell me you're out on rescue right now?? I really don't want anything to happen to her. :(";
				}
				if (dtbs.scenario == "phase4")
				{
					dtbs.body = "@SuperMario: Bowser is taking photos of her now! Please save the princess!";
				}
				if (dtbs.scenario == "blowjob")
				{
					dtbs.body = "I'm sorry Princess... I vowed I would never think of you innapropriately, let alone masturbate to your image, but tonight was just too much. I caved.";
				}
				if (dtbs.scenario == "fucking")
				{
					dtbs.body = "She had sex with him... I can't beleive it. Well, at least we all have that video to enjoy now... :(";
				}
			}
			if (who2 == 7)
			{
				dtbs.hotness = Random.Range(60, 90);
				if (dtbs.scenario == "beginning")
				{
					dtbs.body = "I wonder what the princess is doing for v-day ^_^ probably seeing mario! but we never know";
				}
				if (dtbs.scenario == "phase2")
				{
					dtbs.body = "The Princess always seems to save her most revealing outfits for Valentines Day. I think she's teasing us! What will we see her wearing today?";
				}
				if (dtbs.scenario == "phase3")
				{
					dtbs.body = "HUGE!! The Princess is on a date with Bowser!! Has she finally left Mario??";
				}
				if (dtbs.scenario == "phase4")
				{
					dtbs.body = "Bowser's snapchat is going off right now.";
				}
				if (dtbs.scenario == "shared drunk")
				{
					dtbs.body = "LOOK AT THEM!! They're practically in love!";
				}
				if (dtbs.scenario == "public kiss")
				{
					dtbs.body = "I TOLD YOU THEY WERE IN LOVE!!";
				}
			}
			if (who2 == 8)
			{
				dtbs.hotness = Random.Range(15, 20);
				if (dtbs.scenario == "beginning")
				{
					dtbs.body = "Happy Valentine's day Princess Peach fans! What are some of your favourite memories of the princess?";
				}
				if (dtbs.scenario == "phase2")
				{
					dtbs.body = "We've had reports that Princess Peach is having a valentine's picnic! No Mario though. Could something be wrong?? More details to come.";
					dtbs.pic = dtbs.pics[0];
					dtbs.attachment = true;
				}
				if (dtbs.scenario == "phase3")
				{
					dtbs.body = "Breaking news: Princess Peach may now be in a public relationship with Bowser. The two were reportedly spotted drunk in the park this Valentine's.";
					dtbs.pic = dtbs.pics[4];
					dtbs.attachment = true;
					dtbs.hotness = Random.Range(12, 16);
				}
				if (dtbs.scenario == "phase4")
				{
					dtbs.body = "NEWS: Princess Peach has released a flirty video of her with Bowser on her public snapchat.";
					dtbs.pic = dtbs.pics[7];
					dtbs.attachment = true;
					dtbs.hotness = Random.Range(12, 16);
				}
				if (dtbs.scenario == "naive at castle")
				{
					dtbs.body = "NEWS: A risque photo of Princess Peach has been reportedly leaked. The picture officially reveals the color of her underwear to be pink.";
					dtbs.hotness = Random.Range(12, 16);
				}
				if (dtbs.scenario == "public kiss")
				{
					dtbs.body = "NEWS: The Princess is officially in love with King Koopa, as seen in a leaked video of the couple kissing passionately. Mario has yet to speak on the matter, but some speculate he is currently enjoying the video privately.";
					dtbs.hotness = Random.Range(9, 13);
				}
				if (dtbs.scenario == "public kiss")
				{
					dtbs.body = "BREAKING NEWS!! Peach finally released a sex video!! Oh my god sorry I'm going offline, i HAVE TO enjoy this moment!!!";
					dtbs.pic = dtbs.pics[12];
					dtbs.attachment = true;
					dtbs.hotness = Random.Range(9, 13);
				}
				dtbs.hotness = Random.Range(12, 16);
			}
			if (who2 == 9)
			{
				dtbs.hotness = Random.Range(7, 10);
				if (dtbs.scenario == "beginning")
				{
					dtbs.body = "If you can't tell the difference between Mushroom LEADERSHIP and Koopa DICTATORSHIP, you should not be allowed at the royal speeches. Simple as that.";
				}
				if (dtbs.scenario == "phase2")
				{
					dtbs.body = "This app should be a SAFE SPACE. Anybody who likes or shares content that objectifies and sexualizes women, please block and delete me now.";
					dtbs.liked = true;
				}
				if (dtbs.scenario == "phase3")
				{
					dtbs.body = "Any remotely humane kingdom would do EVERYTHING it can, to provide an equitable distribution of coins for all.";
					dtbs.liked = true;
				}
				if (dtbs.scenario == "fucking")
				{
					dtbs.body = "The Princess is a MASSIVE sell out, giving her body to a tyrant. Anyone who still supports her after this, BLOCK ME";
				}
			}
			if (who2 == 10)
			{
				dtbs.hotness = Random.Range(30, 45);
				if (dtbs.scenario == "beginning")
				{
					dtbs.body = "It's time for MUSHROOM voices to take a seat. When are people going to start giving voices to the females who fled Koopa rule?";
					dtbs.liked = true;
				}
				if (dtbs.scenario == "phase3")
				{
					dtbs.body = "Your friendly reminder that this holiday was founded in misogyny. Expensive gifts are designed to manipulate women into an unnatural state of monogamy (sexual slavery)";
					dtbs.liked = true;
				}
				if (dtbs.scenario == "phase4")
				{
					dtbs.body = "The most attractive thing in a man is power... AND thick strong arms lmao";
					dtbs.liked = true;
				}
				if (dtbs.scenario == "public kiss")
				{
					dtbs.body = "Good for Peach!! She DESERVES to nab a powerful man! Chase that clout baby!!";
				}
				if (dtbs.scenario == "fucking")
				{
					dtbs.body = "Girl what the fuck... I mean I'm sex-positive and all but DAMN. o_O";
				}
			}
			if (who2 == 11)
			{
				dtbs.hotness = Random.Range(11, 30);
				if (dtbs.scenario == "beginning")
				{
					dtbs.body = "Not another big lunky man holding a door open for me.  Just one of the many ways they subconsciously assert control over our actions.";
					dtbs.liked = true;
				}
				if (dtbs.scenario == "phase2")
				{
					dtbs.body = "Try telling me we have equality once you realise 23% of those without a home in this kingdom are WOMEN.";
					dtbs.liked = true;
				}
				if (dtbs.scenario == "phase3")
				{
					dtbs.liked = true;
					dtbs.body = "A study found that promiscuity is the most viable reproductive strategy in the animal kingdom. Further proof that marriage is something men created to assert dominance over us.";
				}
				if (dtbs.scenario == "phase4")
				{
					dtbs.liked = true;
					dtbs.body = "If you're a powerful woman, and your boyfriend earns less than you, don't be shy to treat yourself today lmao.";
				}
				if (dtbs.scenario == "fucking")
				{
					dtbs.body = "PRINCESS PEACH IS FINALLY LIBERATED!! NO MORE TRADIONALIST BULLSHIT! FROM NOW ON, ONLY LOVE AND PLEASURE <3<3<3";
				}
			}
			dtbs.Name = "@" + dtbs.toadnames[who2].ToString();
			dtbs.sprite = dtbs.toadpfps[who2];
			latest2 = Object.Instantiate(blankTweetIMG, scroller.transform);
			base.transform.SetParent(scroller.transform);
		}
		if (who == 37)
		{
			dtbs.hotness = 15;
			dtbs.Name = "@WaRiO";
			dtbs.sprite = dtbs.Wariopfp;
			if (dtbs.scenario == "beginning")
			{
				dtbs.body = "WAHAHAHA! The air smelss like... WOMEN!!";
			}
			if (dtbs.scenario == "phase2")
			{
				dtbs.body = "Ohhh! valentine!! i can smell the desperate women! HAHAHA";
			}
			if (dtbs.scenario == "shared drunk")
			{
				dtbs.body = "Enjoy my sloppy seconds Bowser HAHAHAHA";
			}
			latest2 = Object.Instantiate(blankTweetIMG, scroller.transform);
			base.transform.SetParent(scroller.transform);
		}
		if (who == 38)
		{
			dtbs.hotness = 3;
			dtbs.Name = "@KingBowser";
			dtbs.sprite = dtbs.Bowserpfp;
			if (dtbs.scenario == "phase2")
			{
				dtbs.body = "Now's a good time to be following my private snapchat. Stay tuned...";
			}
			latest2 = Object.Instantiate(blankTweetIMG, scroller.transform);
			base.transform.SetParent(scroller.transform);
			if (dtbs.scenario == "shared drunk")
			{
				dtbs.body = "Enjoy the latest photo minions. I'm already way beyond seeing her panties.";
			}
		}
		if (who == 39)
		{
			dtbs.hotness = 1080;
			dtbs.Name = "@GreenMachine2";
			dtbs.sprite = dtbs.Luigipfp;
			if (dtbs.scenario == "beginning")
			{
				dtbs.body = "Daisy sent me flowers from her spa getaway :) im-a so lucky";
			}
			if (dtbs.scenario == "phase2")
			{
				dtbs.body = "I wish I could be with-a Daisy tonight. Should I go to her spa and surprise her? Hoho!";
			}
			if (dtbs.scenario == "phase3")
			{
				dtbs.body = "I'm off to see Daisy at her spa, with a BIG box of chocolates!";
			}
			if (dtbs.scenario == "shared drunk")
			{
				dtbs.body = "Bros... is there really such thing as a co-ed sauna? Like, the nude kind?";
			}
			if (dtbs.scenario == "shared drunk")
			{
				dtbs.body = "Bros... is there such thing as a co-ed sauna? Like, the nude kind?";
			}
			if (dtbs.scenario == "public kiss")
			{
				dtbs.body = "Just saw Daisy go into a steam room with... waluigi... without any clothes";
			}
			if (dtbs.scenario == "blowjob")
			{
				dtbs.body = "I just got dumped on valentines day :(";
			}
			if (dtbs.scenario == "cumshot shared")
			{
				dtbs.body = "Just saw Daisy go into a steam room with... waluigi... without any clothes";
			}
			if (dtbs.scenario == "about to fuck")
			{
				dtbs.body = "WHY DID SHE DO THIS";
			}
			if (dtbs.scenario == "fucking")
			{
				dtbs.body = "Losing Daisy hurts, but these lewds of princess Peach make it allll better :)  Sorry bro!!";
			}
			latest2 = Object.Instantiate(blankTweetIMG, scroller.transform);
			base.transform.SetParent(scroller.transform);
		}
		if (who == 40)
		{
			dtbs.hotness = 2;
			dtbs.Name = "@PrincessPeachToadstool";
			if (snpcht.love > -2f && snpcht.love < 4f)
			{
				dtbs.sprite = dtbs.peachpfps[0];
			}
			if (snpcht.love >= 4f)
			{
				dtbs.sprite = dtbs.peachpfps[1];
			}
			if (snpcht.love < -1f && snpcht.love > -5f)
			{
				dtbs.sprite = dtbs.peachpfps[2];
			}
			if (snpcht.love < -4f)
			{
				dtbs.sprite = dtbs.peachpfps[3];
			}
			if (dtbs.scenario == "beginning")
			{
				dtbs.body = "Woke up feeling like everything's gonna change today :)";
			}
			if (dtbs.scenario == "phase2")
			{
				if (snpcht.love <= 1f)
				{
					dtbs.body = "Loneliness is a terrible thing to go through on Valentines day. To anyone lonely tonight, just know that I love you all, physically & mentally <3";
				}
				if (snpcht.love > 1f)
				{
					dtbs.body = "Happy Valentine's day!! Hope you've all found a special someone someone who fills up all the holes in your life <3 I know I have";
				}
			}
			if (dtbs.scenario == "phase3")
			{
				dtbs.body = "Happy Valentine's day!! Hope you've all found that person who fills up all the holes in your life <3 I know I have";
			}
			if (dtbs.scenario == "phase4")
			{
				dtbs.body = "Been reading so much politics this year <3 But finding another influential person to talk politics with is a new kind of thrill! I'm learning so much right now...";
			}
			if (dtbs.scenario == "public kiss")
			{
				dtbs.body = "Just realized I've had Bowser and all his followers on auto-block. Sorry!! Unblocked now, and instantly got flooded with love and support! <3";
				dtbs.reply1Body = "reply1B";
				dtbs.reply2Body = "reply2B";
				dtbs.reply3Body = "reply3B";
				dtbs.reply4Body = "reply4B";
				dtbs.reply1Name = "0,1";
				dtbs.reply2Name = "0,1";
				dtbs.reply3Name = "0,1";
				dtbs.reply4Name = "0,1";
			}
			if (dtbs.scenario == "phase?")
			{
				dtbs.body = "So I found out recently that I've been in an abusive relationship for a while, where I was pressured to do sexual things (i never did though). I'm very happy to say that things with Bowser are so much better, and I'm finally being encouraged to freely embrace sexuality <3<3";
			}
			if (dtbs.scenario == "fucking")
			{
				dtbs.body = "For anyone worried, the sexy pics of me going around weren't an accident ^_^ Bowser has been encouraging me to overcome my sexual rerpression, and he thought this was the perfect thing! Feel free to enjoy them <3";
			}
			latest2 = Object.Instantiate(blankTweetIMG, scroller.transform);
			base.transform.SetParent(scroller.transform);
		}
		if (dtbs.scenario == "recon")
		{
			dtbs.hotness = 17;
			who = 1;
			who2 = 11;
			dtbs.body = "guess who saw the princess having a picnic alone on V-day lmfaooo";
			dtbs.Name = "@" + dtbs.enemynames[who2].ToString();
			dtbs.sprite = dtbs.pfps[who2];
			latest2 = Object.Instantiate(blankTweetIMG, scroller.transform);
			base.transform.SetParent(scroller.transform);
			dtbs.pic = dtbs.pics[0];
			dtbs.attachment = true;
			dtbs.liked = false;
			dtbs.scenario = "phase2";
		}
		if (dtbs.scenario == "b&p")
		{
			dtbs.hotness = 11;
			who = 1;
			who2 = 0;
			dtbs.body = "guys...... peach is with bowser....... this is real.";
			dtbs.Name = "@" + dtbs.enemynames[who2].ToString();
			dtbs.sprite = dtbs.pfps[who2];
			latest2 = Object.Instantiate(blankTweetIMG, scroller.transform);
			base.transform.SetParent(scroller.transform);
			dtbs.pic = dtbs.pics[4];
			dtbs.hotness = 13;
			dtbs.attachment = true;
			dtbs.liked = false;
			dtbs.scenario = "phase3";
		}
		if (dtbs.scenario == "sunset")
		{
			dtbs.hotness = 11;
			who = 1;
			who2 = 6;
			dtbs.body = "Are you guys all looking at king bowser's snapchat right now? cause its good...";
			dtbs.Name = "@" + dtbs.enemynames[who2].ToString();
			dtbs.sprite = dtbs.pfps[who2];
			latest2 = Object.Instantiate(blankTweetIMG, scroller.transform);
			base.transform.SetParent(scroller.transform);
			dtbs.pic = dtbs.pics[7];
			dtbs.hotness = 13;
			dtbs.attachment = true;
			dtbs.liked = false;
			dtbs.scenario = "phase4";
		}
		latest2.GetComponent<TweetHandler>().FillInData();
		dtbs.original = dtbs.hotness;
		timer = 0f;
		string text = ((dtbs.body.Length >= 17) ? dtbs.body.Substring(0, 17) : dtbs.body);
		foreach (string alltext in alltexts)
		{
			if (alltext == text)
			{
				repeat = true;
				break;
			}
		}
		if (!repeat && dtbs.body.Length > 2)
		{
			pendingTweets.Add(latest2);
			if (pendingTweets[0] == null)
			{
				pendingTweets.Remove(pendingTweets[0]);
				return;
			}
			alltexts.Add(text);
			allTweets.Add(latest2);
			feedCount++;
		}
		else
		{
			dtbs.hotness = 0;
			dtbs.body = "";
			dtbs.attachment = false;
			repeat = false;
			dtbs.who = who;
			dtbs.who2 = who2;
			dtbs.liked = false;
			Object.Destroy(latest2);
			latest2 = null;
		}
	}

	public void PositionTweet()
	{
		Object.Destroy(addedtweethandler.picture);
		Object.Destroy(addedtweethandler.blocker);
		addedTweet.transform.position = new Vector2(latest.transform.position.x, latest.transform.position.y + 0.5f);
		latest = addedTweet;
		if (addedtweethandler.liked)
		{
			addedtweethandler.likedByPeach.SetActive(value: true);
			addedtweethandler.contentHolder.transform.position = new Vector2(addedtweethandler.contentHolder.transform.position.x, addedtweethandler.contentHolder.transform.position.y - 0.1f);
			addedTweet.transform.position = new Vector2(latest.transform.position.x, latest.transform.position.y + 0.1f);
			addedtweethandler.holder.transform.position = new Vector2(addedtweethandler.holder.transform.position.x, addedtweethandler.holder.transform.position.y - 0.1f);
		}
		scrolltop.transform.position = latest.transform.position;
		jumpToLatest.transform.position = latest.transform.position;
	}

	public void PositionPic()
	{
		addedTweet.transform.position = new Vector2(latest.transform.position.x, latest.transform.position.y + 1.34f);
		latest = addedTweet;
		addedtweethandler.holder.transform.position = new Vector2(addedtweethandler.holder.transform.position.x, addedtweethandler.holder.transform.position.y - 0.8f);
		if (addedtweethandler.liked)
		{
			addedtweethandler.likedByPeach.SetActive(value: true);
			addedtweethandler.contentHolder.transform.position = new Vector2(addedtweethandler.contentHolder.transform.position.x, addedtweethandler.contentHolder.transform.position.y - 0.1f);
			addedTweet.transform.position = new Vector2(latest.transform.position.x, latest.transform.position.y + 0.1f);
			addedtweethandler.holder.transform.position = new Vector2(addedtweethandler.holder.transform.position.x, addedtweethandler.holder.transform.position.y - 0.1f);
		}
		scrolltop.transform.position = latest.transform.position;
		jumpToLatest.transform.position = latest.transform.position;
	}

	public void JumpToTop()
	{
		Autoscroll = true;
	}

	public void ViewBigImage()
	{
	}

	public void RefreshTwitter()
	{
		refreshing = true;
		StartCoroutine(RefreshingTwitter());
	}

	public IEnumerator RefreshingTwitter()
	{
		while (pendingTweets.Count > 0)
		{
			yield return new WaitForSeconds(0.1f);
			if (pendingTweets[0] == null)
			{
				pendingTweets.Remove(pendingTweets[0]);
				RefreshTwitter();
				break;
			}
			addedTweet = pendingTweets[0];
			addedtweethandler = addedTweet.GetComponent<TweetHandler>();
			if (addedtweethandler.body.text == "" || repeat)
			{
				pendingTweets.Remove(pendingTweets[0]);
				Object.Destroy(addedTweet);
				addedTweet = null;
				addedtweethandler = null;
				continue;
			}
			if (addedtweethandler.attachment)
			{
				PositionPic();
			}
			if (!addedtweethandler.attachment)
			{
				PositionTweet();
			}
			pendingTweets.Remove(pendingTweets[0]);
			yield return null;
		}
		if (pendingTweets.Count == 0)
		{
			yield return new WaitForSeconds(0.01f);
			refreshing = false;
		}
	}
}
