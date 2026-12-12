using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GetAnimName : MonoBehaviour
{
	public Animator anim;

	public Animator receiver;

	public Animator cloneanim;

	private Animation currentanim;

	public string NowPlaying;

	public Snapchat snpcht;

	public string NextAnim;

	public int w;

	public List<string> outbox;

	public bool canadd;

	public GameObject clone;

	public GetAnimName Clone;

	private AudioSource asource;

	public AudioClip GetMessage;

	public bool TextMessage;

	public string vidContent;

	public string msgContent;

	public string sender;

	public string currentName;

	private string tag1;

	public string youreViewing;

	public Outfit outfit;

	public string reply1;

	public string reply2;

	public Twitter twitter;

	public string custom;

	public int who;

	public bool customtweet;

	public ReplyBar replyer;

	private bool oldVer;

	public int GameMode;

	public string p = "Peach";

	public string b = "Bowser";

	public string m = "Mario";

	private void Start()
	{
		canadd = true;
		asource = base.gameObject.GetComponent<AudioSource>();
		if (!oldVer && GameMode == 1)
		{
			anim.Play("1 ily");
		}
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
		anim.speed = 0f;
		w = anim.GetCurrentAnimatorClipInfo(0).Length;
		_ = new string[w];
		for (int i = 0; i < w; i++)
		{
			if (NowPlaying != anim.GetCurrentAnimatorClipInfo(0)[i].clip.name)
			{
				snpcht.addingtext = false;
				NowPlaying = anim.GetCurrentAnimatorClipInfo(0)[i].clip.name;
				if (!snpcht.pause)
				{
					SendMail();
				}
			}
			youreViewing = receiver.GetCurrentAnimatorClipInfo(0)[i].clip.name;
		}
		if (NowPlaying.Contains("TextMessage") || NowPlaying.Contains("TextMessage2"))
		{
			TextMessage = true;
		}
		else
		{
			TextMessage = false;
		}
		if (oldVer)
		{
			if (TextMessage)
			{
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("1st text"))
				{
					msgContent = "Please come quick! We cant let him ruin our first night together...";
					sender = "Peach";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("demo") && anim.GetCurrentAnimatorStateInfo(0).IsTag("demo"))
				{
					sender = "Drybone";
					msgContent = "That's the end of this demo. Thank you for supporting me";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("4"))
				{
					vidContent = "Are you on your way? I'm waiting!";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("3"))
				{
					vidContent = "Today is gonna be so perfect. I can't wait for you to get here";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("4"))
				{
					vidContent = "Are you on your way? I'm waiting!";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("5"))
				{
					vidContent = "hey mario, bowser just texted asking if i can go meet with him";
					reply1 = "Tell him you're busy. He can see you another time.";
					reply2 = "Please don't go to see him. It's our special night";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("A1"))
				{
					vidContent = "ok my love. i'll tell him i have a special  date planned with you.";
					reply1 = "";
					reply2 = "";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("B1"))
				{
					vidContent = "Mario... its valentines and he's got nobody to share it with. he's probably lonely";
					reply1 = "";
					reply2 = "";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("B2"))
				{
					vidContent = "Umm he really wanted to see me, soo I told him he could come to our picnic instead. Hope that's ok!";
					reply1 = "Tonight was our special private night.";
					reply2 = "OK... If you want Princess.";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("BA1"))
				{
					vidContent = "eww mario... what exactly were you planning tonight?";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("BA2"))
				{
					vidContent = "please don't ruin another valentines day by being horny";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("BB1"))
				{
					vidContent = "It'll be ok! The more the merrier <3";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("BB2"))
				{
					vidContent = "you can just kiss me some other day";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("A2"))
				{
					vidContent = "Oh no... I think he decided to come here instead! What do I do?";
					reply1 = "I'll come get him to leave.";
					reply2 = "Let's try not to make him mad.";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("AA1"))
				{
					vidContent = "Thank you <3   I'm really sorry about this! Dating a princess will be hard sometimes :(";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("AB1"))
				{
					vidContent = "it's okay mario. We can have a private night some other time.";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("AB2"))
				{
					vidContent = "besides, I'm still not ready for anything sexual.";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("AA2"))
				{
					vidContent = "I hope you get here quick! We cant let him ruin our special night together...";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("AA3"))
				{
					vidContent = "Though I was hoping for some valentines day kissing :(";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("AAA1"))
				{
					vidContent = "oh my! he's here already! gosh he came fast didn't he...";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("AAA2"))
				{
					vidContent = "get here soon ok? its kinda weird with just me and him";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("AAA3"))
				{
					vidContent = "bowser started eating the cake I made you...";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("AAA4"))
				{
					vidContent = "Don't worry, I saved some for you!";
					reply1 = "Just on't let him ruin everything.";
					reply2 = "Thank you darling <3";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("BBB1"))
				{
					vidContent = "look who's heeeere~! he came way before you did!";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("BBB2"))
				{
					vidContent = "now we're just waiting for you. be quick ok?";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("BBB3"))
				{
					vidContent = "bowser really loves my cake!";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("BBB4"))
				{
					vidContent = "don't worry we saved some for you";
					reply1 = "Hey! I thought that was for me!";
					reply2 = "Thank you Princess.";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("BBBA"))
				{
					vidContent = "not my fault he took your cake. maybe you should have been here to stop him.";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("BBBB"))
				{
					vidContent = "that's ok sweetie. bowser says you're missing out";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("AAAA"))
				{
					vidContent = "I'm really sorry! I'll make sure you get the last piece! You deserve it <3";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("AAAB"))
				{
					vidContent = "Oh no... he just took the last one. I'm really sorry Mario! I couldn't stop him";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("C1"))
				{
					vidContent = "whoops bowser went through my phone. he found all the poems you wrote me lol";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("C2"))
				{
					vidContent = "i tried to stop him but hes way too big to fight. now were just going through them together teehee";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("C3"))
				{
					vidContent = "this spot is so romantic... im getting butterflies";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("C4"))
				{
					vidContent = "are you still coming? the champagne's about to run out";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("C5"))
				{
					vidContent = "hurry please. we might need to leave soon";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("C6"))
				{
					vidContent = "It's getting dark. Bowser's gonna take me to his castle ok?";
					reply1 = "I don't want you going to his castle.";
					reply2 = "Please wait a little longer!";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("CA1"))
				{
					vidContent = "haha I can tell you're jealous. don't worry i trust bowser! don't you? ;)";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("CB1"))
				{
					vidContent = "I'm sorry Mario! I waited as long as I could. But it's getting dark out here...";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("CA2"))
				{
					vidContent = "Anyway byyyeee!";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("CB2"))
				{
					vidContent = "It's ok there's always next valentine's day! And DW, Bowser promised to take care of me. TTYL! XOX";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("D1"))
				{
					vidContent = "I showed Bowser some of the cute poems you wrote me. hope you don't mind!";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("D2"))
				{
					vidContent = "don't worry he said they were cute :3";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("D3"))
				{
					vidContent = "i'm having champagne! get here quick if you wanna see me drunk. teehee!";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("D4"))
				{
					vidContent = "ths spot is so romantic... i wish you were here so i could kiss you hard";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("D5"))
				{
					vidContent = "that champagne made me really drowsy...";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("D6"))
				{
					vidContent = "I might need to go now. I'm feeling really weird...";
					reply1 = "Don't move, I'm coming to help!";
					reply2 = "Please wait a tiny bit longer!";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("DA1"))
				{
					vidContent = "yes come rescue me! I wanna be back in your arms!";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("DA2"))
				{
					vidContent = "i can't stay awake... i'm gonna nap while I wait for you. see you in my dreams XOX";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("DB1"))
				{
					vidContent = "nah I just asked bowser to take me home. it's safer that way.";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("DB2"))
				{
					vidContent = "he's taking me back to my castle. I'll see you another day.";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("1A"))
				{
					vidContent = "im so sorry mario, bowser tricked me. im locked up in his castle, please help!";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("end"))
				{
					sender = "Drybone";
					vidContent = "That is the end of this demo. Thank you for your support.";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("ily1"))
				{
					msgContent = "u know I love u... like a lot.";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("ily2"))
				{
					msgContent = "I know I should have invited you in, but I just don't want us moving too fast. I'm sorry...";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("ily3"))
				{
					msgContent = "Are you there?  Please don't be mad at me! ";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("ily4"))
				{
					msgContent = "I know you're probably mad at me but I really need help! I'm scared!";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("ily5"))
				{
					msgContent = "Bowser got his phone out. he keeps taking pictures of me...";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("after1"))
				{
					sender = "Peach";
					msgContent = "Sorry, he took my phone. But he went out for a bit so i got it back";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("after2"))
				{
					msgContent = "I'm so sorry you had to see that. i never wanna do that again";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("after3"))
				{
					msgContent = "Oh mario... please don't hate me. he forced me to do it";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("after4"))
				{
					msgContent = "oh good... well i'm ok just get here soon.";
				}
				if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("after2"))
				{
					replyer.canreply = true;
					reply1 = "I saw everything.";
					reply2 = "No... no videos";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("g1"))
				{
					sender = "Peach";
					msgContent = "He  got it inside me, Mario! It hurts!! It's way too big for me!";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("g2"))
				{
					sender = "Peach";
					msgContent = "He squirted gunk inside me... am i gonna get pregnant??";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("g3"))
				{
					sender = "Peach";
					msgContent = "Oh, good news. Bowser said I can't get pregnant from koopas... and he's stretched me out so it doesn't hurt as much anymore";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("g4"))
				{
					sender = "Bowser";
					msgContent = "I can and will get her pregnant. But she doesn't need to know that";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("g5"))
				{
					sender = "Peach";
					msgContent = "Sex isnt that bad when you get used to it. If you want i'll tell you what its like later...  kinda tingly!";
				}
				if (anim.GetCurrentAnimatorStateInfo(0).IsTag("g6"))
				{
					sender = "Peach";
					msgContent = "Hey, I've gotten kind of used to it here, so there's no hurry to save me. I'll talk to you another day!";
				}
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("maybe"))
			{
				vidContent = "You know what... maybe I can send some pictures from my royal bath ;) just for you";
				sender = "Peach";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("jail"))
			{
				vidContent = "Mario, please help! Bowser got me! I'm in his castle!";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("in chains"))
			{
				vidContent = "I heard tonight was your special date night! What's the matter? Didn't end the way you planned?";
				sender = "Bowser";
			}
			if (anim.GetCurrentAnimatorStateInfo(0).IsTag("in chains"))
			{
				sender = "Bowser";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("in chains2"))
			{
				vidContent = "You weren't wrong. This is going to be a special night... Just not for you!";
				sender = "Bowser";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("bj0"))
			{
				vidContent = "She's a fighter!";
				sender = "Bowser";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("bj1"))
			{
				vidContent = "be glad you get to witness this!";
				sender = "Bowser";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("bj2"))
			{
				vidContent = "bet this makes you hard doesn't it?";
				sender = "Bowser";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("bj3"))
			{
				vidContent = "the next time you see her face, think of this";
				sender = "Bowser";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("bj3"))
			{
				vidContent = "the next time you see her face, think of me";
				sender = "Bowser";
			}
			if (anim.GetCurrentAnimatorStateInfo(0).IsTag("cumphoto"))
			{
				sender = "Peach";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("cumphoto"))
			{
				vidContent = "is this gross gunk dangerous? it smells so strong...";
			}
			if (anim.GetCurrentAnimatorStateInfo(0).IsTag("f1"))
			{
				sender = "Bowser";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("f1"))
			{
				vidContent = "Guess what's next!";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("f2"))
			{
				vidContent = "God she's tight. I'll have to break her in";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("f4"))
			{
				vidContent = "Not such a princess anymore is she!";
			}
			if (anim.GetCurrentAnimatorStateInfo(0).IsTag("f3"))
			{
				sender = "Peach";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("f3"))
			{
				vidContent = "This is what's happening while you're out there wasting time";
			}
			if (anim.GetCurrentAnimatorStateInfo(0).IsTag("f5"))
			{
				sender = "Bowser";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("f5"))
			{
				vidContent = "I don't even need to force her anymore!";
			}
			if (anim.GetCurrentAnimatorStateInfo(0).IsTag("f6"))
			{
				sender = "Bowser";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("f6"))
			{
				vidContent = "you could've had this if you weren't such a bitch! see ya!";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("2A"))
			{
				vidContent = "Notice anything Mario? That's right! Bowser got me a cute collar!";
				sender = "Bowser";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("2B"))
			{
				sender = "Bowser";
				vidContent = "The princess wanted me to send you a photo! wouldn't want you to feel left out!";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("1 ily"))
			{
				sender = "Peach";
				vidContent = "A girl is only this tight once!";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("2D"))
			{
				vidContent = "You were right, sex is great... you should try it with someone!";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("tit fuck"))
			{
				sender = "Bowser";
				vidContent = "Looks like shes starting to enjoy herself!";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("1"))
			{
				vidContent = "Happy valentines day Mario! I cant wait to see you <3";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("2"))
			{
				vidContent = "I baked a special cake for you < 3 I’m waiting for you at our  secret picnic spot";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("3"))
			{
				vidContent = "Today is gonna be so perfect. I can't wait for you to get here";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("4"))
			{
				vidContent = "Are you on your way? I'm waiting!";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("5"))
			{
				vidContent = "hey mario, bowser just texted asking if i can go meet with him";
				reply1 = "Tell him you're busy. He can see you another time.";
				reply2 = "Please don't go to see him. It's our special night";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("A1"))
			{
				vidContent = "ok my love. i'll tell him i have a special  date planned with you.";
				reply1 = "";
				reply2 = "";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("B1"))
			{
				vidContent = "Mario... its valentines and he's got nobody to share it with. he's probably lonely";
				reply1 = "";
				reply2 = "";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("B2"))
			{
				vidContent = "Umm he really wanted to see me, soo I told him he could come to our picnic instead. Hope that's ok!";
				reply1 = "But tonight was our special private night.";
				reply2 = "OK... If you want Princess.";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("BA1"))
			{
				vidContent = "eww mario... what exactly were you planning tonight?";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("BA2"))
			{
				vidContent = "please don't ruin another valentines day by being horny";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("BB1"))
			{
				vidContent = "It'll be ok! The more the merrier <3";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("BB2"))
			{
				vidContent = "you can just kiss me some other day";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("A2"))
			{
				vidContent = "Oh no... I think he decided to come here instead! What do I do?";
				reply1 = "I'll come get him to leave.";
				reply2 = "Let's try not to make him mad.";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("AA1"))
			{
				vidContent = "Thank you <3   I'm really sorry about this! Dating a princess will be hard sometimes :(";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("AB1"))
			{
				vidContent = "it's okay mario. We can have a private night some other time.";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("AB2"))
			{
				vidContent = "besides, I'm still not ready for anything sexual.";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("AA2"))
			{
				vidContent = "I hope you get here quick! We cant let him ruin our special night together...";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("AA3"))
			{
				vidContent = "Though I was hoping for some valentines day kissing :(";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("AAA1"))
			{
				vidContent = "oh my! he's here already! gosh he came fast didn't he...";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("AAA2"))
			{
				vidContent = "get here soon ok? its kinda weird with just me and him";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("AAA3"))
			{
				vidContent = "bowser started eating the cake I made you...";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("AAA4"))
			{
				vidContent = "Don't worry, I saved some for you!";
				reply1 = "Just on't let him ruin everything.";
				reply2 = "Thank you darling <3";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("BBB1"))
			{
				vidContent = "look who's heeeere~! he came way before you did!";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("BBB2"))
			{
				vidContent = "now we're just waiting for you. be quick ok?";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("BBB3"))
			{
				vidContent = "bowser really loves my cake!";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("BBB4"))
			{
				vidContent = "don't worry we saved some for you";
				reply1 = "Hey! I thought that was for me!";
				reply2 = "Thank you Princess.";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("BBBA"))
			{
				vidContent = "what was I supposed to do? he's huge. maybe you should have been here to stop him.";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("BBBB"))
			{
				vidContent = "that's ok sweetie. bowser says you're missing out";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("AAAA"))
			{
				vidContent = "I'm really sorry! I'll make sure you get the last piece! You deserve it <3";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("AAAB"))
			{
				vidContent = "Oh no... he just took the last one. I'm really sorry Mario! I couldn't stop him";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("C1"))
			{
				vidContent = "whoops bowser went through my phone. he found all the poems you wrote me lol";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("C2"))
			{
				vidContent = "i would have stopped him but hes way too big to fight. now were just going through them together teehee";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("C3"))
			{
				vidContent = "this spot is so romantic... im getting butterflies";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("C4"))
			{
				vidContent = "are you still coming? the champagne's about to run out";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("C5"))
			{
				vidContent = "hurry please. we might need to leave soon";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("C6"))
			{
				vidContent = "It's getting dark. Bowser's gonna take me to his castle ok?";
				reply1 = "I don't want you going to his castle.";
				reply2 = "Please wait a little longer!";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("CA1"))
			{
				vidContent = "haha I can tell you're jealous. don't worry i trust bowser! don't you? ;)";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("CB1"))
			{
				vidContent = "I'm sorry Mario! I waited as long as I could. But it's getting dark out here...";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("CA2"))
			{
				vidContent = "Anyway byyyeee!";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("CB2"))
			{
				vidContent = "It's ok there's always next valentine's day! And DW, Bowser promised to take care of me. TTYL! XOX";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("D1"))
			{
				vidContent = "I showed Bowser some of the cute poems you wrote me. hope you don't mind!";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("D2"))
			{
				vidContent = "don't worry he said they were cute :3";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("D3"))
			{
				vidContent = "i'm having champagne! get here quick if you wanna see me drunk. teehee!";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("D4"))
			{
				vidContent = "ths spot is so romantic... i wish you were here so i could kiss you hard";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("D5"))
			{
				vidContent = "that champagne made me really drowsy...";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("D6"))
			{
				vidContent = "I might need to go now. I'm feeling really weird...";
				reply1 = "Don't move, I'm coming to help!";
				reply2 = "Please wait a tiny bit longer!";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("DA1"))
			{
				vidContent = "yes come rescue me! I wanna be back in your arms!";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("DA2"))
			{
				vidContent = "i can't stay awake... i'm gonna nap while I wait for you. see you in my dreams XOX";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("DB1"))
			{
				vidContent = "nah I just asked bowser to take me home. it's safer that way.";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("DB2"))
			{
				vidContent = "he's taking me back to my castle. I'll see you another day.";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("1A"))
			{
				vidContent = "im so sorry mario, bowser tricked me. im locked up in his castle, please help!";
				sender = "Bowser";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("1B"))
			{
				sender = "Bowser";
				vidContent = "She begged me not to send you this!";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("blowjob"))
			{
				sender = "Peach";
				vidContent = "I bet you've never even gotten this far with her. Here's a tip, next time try a little force!";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("1D"))
			{
				sender = "Peach";
				vidContent = "That was horrible! I just wanna be back in your arms and never have to think about sex again!";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("tit fuck"))
			{
				sender = "Bowser";
				vidContent = "No need to rush. She doesnt want to go home after all!";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("what to wear"))
			{
				vidContent = "What should I wear today?";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("where are you"))
			{
				vidContent = "hello?? where are you";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("suck tip"))
			{
				vidContent = "Uh oh! the princess is angry! but I'm sure i can change her tune";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("press"))
			{
				vidContent = "I guess the princess WAS still a virgin after all! well, not for long";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("press1"))
			{
				vidContent = "look who came around! game over!";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("throat 2"))
			{
				vidContent = "Sorry mario... peachy cant come to the phone right now";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("help2"))
			{
				vidContent = "Soo why does bowser think we've done it before? Did you tell him that?";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("mating"))
			{
				vidContent = "guess who stole her phone";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("valentine"))
			{
				MonoBehaviour.print("yep");
				vidContent = "Happy valentines day Mario! I can't wait to see you tonight <3";
				reply1 = "Love you";
				reply2 = "I'm not coming";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("changed"))
			{
				MonoBehaviour.print("yep2");
				vidContent = "Btw I think i'm finally ready to... you know ^_^";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("changed2"))
			{
				vidContent = "I can't believe I just sent that! my heart is pounding! ttys!";
				reply1 = "Love you";
				reply2 = "I'm not coming";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("changed3"))
			{
				vidContent = "Mario, help! I've been captured by bowser and he locked me in his castle!";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("changed4"))
			{
				vidContent = "Please rescue me! we cant let this spoil our plans";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("faasf"))
			{
				vidContent = "I guess there's one good thing about being kidnapped.";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("afs"))
			{
				vidContent = "LOL bowser thought you and I were engaged!";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("7aadf"))
			{
				vidContent = "can you hurry? bowser keeps making lewd jokes... you two would get along.";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("8asfd"))
			{
				vidContent = "i showed him some of the poems you wrote me. Hope you dont mind! He thinks they're cute!";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("9adfas"))
			{
				vidContent = "bowser thought we had done it before? …um why did you tell him that?";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("10asdf"))
			{
				vidContent = "be careful when you fight bowser this time. He’s gotten a lot bigger and stronger";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("11asdf"))
			{
				vidContent = "woow he can actually fit his whole hand around my waist now";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("12asf"))
			{
				vidContent = "his legs are like 10x the size of mine";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("13asdf"))
			{
				vidContent = "ok maybe you’re not the only guy who likes touching my legs?";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("14"))
			{
				vidContent = "ok i guess you were telling the truth when you said all guys get horny like you";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("15"))
			{
				vidContent = "um you should hurry he keeps trying to get me to do weird things lol";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("16"))
			{
				vidContent = "ok soo... I just saw my first dick";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("17"))
			{
				vidContent = "are all dicks this gross? and youre expecting to put yours INSIDE OF ME?";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("18"))
			{
				vidContent = "look what he's trying to do to me! HELP";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("19"))
			{
				vidContent = "i hope you know what I have to deal with while waiting for you.";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("20"))
			{
				vidContent = "see what happens when you don't hurry?";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("21"))
			{
				vidContent = "i cant believe youre putting me through this!";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("22"))
			{
				vidContent = "look how gross this is! I am NEVER DOING THAT AGAIN";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("23"))
			{
				vidContent = "uh oh... he also wants me to try the other thing... i hope youre nearly here";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("24"))
			{
				vidContent = "i told him he's too big and it wont fit, but that just made him try harder";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("25"))
			{
				vidContent = "i hope youre seeing this. you always wanted to be there for my first time";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("26"))
			{
				vidContent = "he's fucking me. i feel like im on fire";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("27"))
			{
				vidContent = "it feels more intense than i thought it would";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("28"))
			{
				vidContent = "if you had told me it felt like this... i might have tried it";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("29"))
			{
				vidContent = "that was really intense! you should try it with somebody!!";
			}
			if (receiver.GetCurrentAnimatorStateInfo(0).IsTag("30"))
			{
				vidContent = "srry i think im gonna turn my phone off. he wants to go again... byee";
			}
		}
		if (!oldVer)
		{
			_ = TextMessage;
		}
	}

	public void TextOn()
	{
		TextMessage = true;
	}

	public void GetMessageContent()
	{
	}

	public void TextOff()
	{
		TextMessage = false;
	}

	private IEnumerator StartClone()
	{
		yield return new WaitForSeconds(1f);
		clone.SetActive(value: true);
	}

	public void SendMail()
	{
		canadd = false;
		asource.clip = GetMessage;
		asource.Play();
		outfit.SelectedOutfit();
		MonoBehaviour.print("Sendmail Video");
		snpcht.AddVideoToInbox();
		canadd = true;
	}

	public void SendVid()
	{
		MonoBehaviour.print("soaaa");
		asource.clip = GetMessage;
		asource.Play();
		outfit.SelectedOutfit();
		if (!TextMessage)
		{
			snpcht.AddVideoToInbox();
			canadd = true;
		}
		if (TextMessage)
		{
			canadd = true;
		}
	}

	public IEnumerator SendText()
	{
		canadd = false;
		yield return new WaitForSeconds(1f);
		MonoBehaviour.print("loop");
		asource.clip = GetMessage;
		asource.Play();
		outfit.SelectedOutfit();
		canadd = true;
	}
}
