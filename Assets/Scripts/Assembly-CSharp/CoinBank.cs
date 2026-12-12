using System;
using UnityEngine;

// Lightweight coin progression for phones, replacing the coin level (which is switched off on Android).
// Coins are earned by using the in-game phone: opening new messages and a once-a-day bonus.
public static class CoinBank
{
	public const int StartingCoins = 30;

	public const int NewMessageReward = 10;

	public const int DailyBonus = 40;

	public static string LastGain = "";

	public static float LastGainTime = -100f;

	public static bool Active
	{
		get { return Application.isMobilePlatform; }
	}

	public static int Coins
	{
		get { return PlayerPrefs.GetInt("pe_coins", StartingCoins); }
		set { PlayerPrefs.SetInt("pe_coins", Mathf.Max(0, value)); }
	}

	public static void Add(int amount, string reason)
	{
		if (!Active || amount <= 0)
		{
			return;
		}
		Coins += amount;
		LastGain = "+" + amount + " coins: " + reason;
		LastGainTime = Time.unscaledTime;
	}

	public static void CheckDailyBonus()
	{
		if (!Active)
		{
			return;
		}
		string today = DateTime.Now.ToString("yyyyMMdd");
		if (PlayerPrefs.GetString("pe_day", "") != today)
		{
			PlayerPrefs.SetString("pe_day", today);
			Add(DailyBonus, "daily bonus");
		}
	}
}
