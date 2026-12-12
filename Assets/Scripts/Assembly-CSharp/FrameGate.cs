using UnityEngine;

// The game's logic counts frames and was written for 30 frames per second.
// On phones the picture is drawn at 60 fps while the frame-counting scripts still tick
// 30 times a second, so animations get smoother without the game running faster.
public static class FrameGate
{
	private const float TickLength = 1f / 30f;

	private static int frame = -1;

	private static bool tick = true;

	private static bool lastWasTick = true;

	private static float acc;

	private static bool downLatch;

	private static bool upLatch;

	public static bool Enabled
	{
		get { return Application.isMobilePlatform; }
	}

	// True on frames where the 30-per-second game logic should not run.
	public static bool Skip
	{
		get
		{
			if (!Enabled)
			{
				return false;
			}
			Refresh();
			return !tick;
		}
	}

	public static void SetRate(int original)
	{
		if (Enabled)
		{
			QualitySettings.vSyncCount = 0;
			Application.targetFrameRate = 60;
			if (QualitySettings.antiAliasing < 4)
			{
				QualitySettings.antiAliasing = 4;
			}
		}
		else
		{
			Application.targetFrameRate = original;
		}
	}

	// Like Input.GetMouseButtonDown, but a tap that lands on a skipped frame is kept for the next tick.
	public static bool MouseDown(int button)
	{
		if (!Enabled || button != 0)
		{
			return Input.GetMouseButtonDown(button);
		}
		Refresh();
		return tick && downLatch;
	}

	public static bool MouseUp(int button)
	{
		if (!Enabled || button != 0)
		{
			return Input.GetMouseButtonUp(button);
		}
		Refresh();
		return tick && upLatch;
	}

	public static void Refresh()
	{
		if (frame == Time.frameCount)
		{
			return;
		}
		frame = Time.frameCount;
		if (lastWasTick)
		{
			downLatch = false;
			upLatch = false;
		}
		if (Input.GetMouseButtonDown(0))
		{
			downLatch = true;
		}
		if (Input.GetMouseButtonUp(0))
		{
			upLatch = true;
		}
		acc += Time.unscaledDeltaTime;
		if (acc >= TickLength - 0.003f)
		{
			tick = true;
			acc -= TickLength;
			if (acc > TickLength - 0.003f)
			{
				acc = 0f;
			}
			if (acc < 0f)
			{
				acc = 0f;
			}
		}
		else
		{
			tick = false;
		}
		lastWasTick = tick;
	}
}
