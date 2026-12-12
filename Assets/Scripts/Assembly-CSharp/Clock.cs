using System;
using UnityEngine;
using UnityEngine.UI;

public class Clock : MonoBehaviour
{
	public Text text;

	public string textClock;

	public string bgclock;

	public int state;

	public int minutes;

	public int hours = 5;

	private bool halver;

	private bool NextHour;

	public SnapchatAlternate snp;

	public bool homeClock;

	private void Awake()
	{
		minutes = 10;
		minutes = 5;
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
		if (!homeClock)
		{
			if (snp.Mode == 0)
			{
				if (state == 1)
				{
					DateTime now = DateTime.Now;
					LeadingZero(now.Hour);
					halver = !halver;
					if (halver)
					{
						minutes++;
					}
					string text = minutes.ToString();
					LeadingZero(now.Second);
					textClock = "20:" + text;
				}
				if (state == 2)
				{
					minutes = 54;
					minutes++;
					DateTime now2 = DateTime.Now;
					LeadingZero(now2.Hour);
					string text2 = minutes.ToString();
					LeadingZero(now2.Second);
					textClock = "20:" + text2;
				}
				if (state == 3)
				{
					DateTime now3 = DateTime.Now;
					LeadingZero(now3.Hour);
					string text3 = LeadingZero(now3.Minute);
					LeadingZero(now3.Second);
					textClock = "22:" + text3;
				}
			}
			if (snp.Mode == 1)
			{
				if (state == 0)
				{
					minutes = 54;
					minutes++;
					DateTime now4 = DateTime.Now;
					LeadingZero(now4.Hour);
					minutes.ToString();
					LeadingZero(now4.Second);
				}
				if (state == 1)
				{
					DateTime now5 = DateTime.Now;
					LeadingZero(now5.Hour);
					string text4 = LeadingZero(now5.Minute);
					LeadingZero(now5.Second);
					textClock = "05:" + text4;
				}
			}
		}
		DateTime now6 = DateTime.Now;
		LeadingZero(now6.Hour);
		string text5 = LeadingZero(now6.Minute);
		minutes = int.Parse(text5);
		LeadingZero(now6.Second);
		bgclock = hours + ":" + text5;
		this.text.text = bgclock;
		if (DateTime.Now.Minute == 59)
		{
			NextHour = true;
		}
		if (DateTime.Now.Minute == 0 && NextHour)
		{
			NextHour = false;
			hours++;
		}
	}

	private string LeadingZero(int n)
	{
		return n.ToString().PadLeft(2, '0');
	}
}
