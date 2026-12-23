using System;
using System.Collections.Generic;
using UnityEngine;
using UEEngine;

public class UELocalInfo
{
	public const int MIN_PING_COUNT = 10;

	public const float PERIOD = 5f;

	private List<float> mPingLst = new List<float>();

	private float mCounter;

	private float mPing;

	private float mPower = 1f;

	private float mBatteryCheckTimer = 0f;

	private UEMinPingHint mHint;

	private UEFPSInfo mFPS;

	private DateTime mLocalDateTime = default(DateTime);

	private string mLocalDateTimeStr = string.Empty;

	private bool mCanCalocPing = true;

	public bool Dirty { get; set; }

	internal float Ping
	{
		get
		{
			return mPing;
		}
	}

	public UELocalInfo()
	{
		mHint = new UEMinPingHint(this);
		mFPS = new UEFPSInfo();
		mCanCalocPing = true;
		RefreshBattery();
	}

	public string GetWIFIText()
	{
		string empty = string.Empty;
		empty = ((!IsWIFI()) ? "LOCAL_3GS_TEXT" : "LOCAL_WIFI_TEXT");
		return UEGlobal.GetString(empty);
	}

	public bool IsWIFI()
	{
		if (Application.internetReachability == NetworkReachability.ReachableViaLocalAreaNetwork)
		{
			return true;
		}
		return false;
	}

	public void SetCalocPingState(bool can)
	{
		mCanCalocPing = can;
	}

	public void AddPing(float ping)
	{
		mPingLst.Add(ping);
	}

	public float RefreshBattery()
	{
		float level = SystemInfo.batteryLevel;
#if UNITY_ANDROID && !UNITY_EDITOR
		if (level < 0f)
		{
			try
			{
				using (AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
				using (AndroidJavaObject currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
				using (AndroidJavaObject filter = new AndroidJavaObject("android.content.IntentFilter", "android.intent.action.BATTERY_CHANGED"))
				using (AndroidJavaObject batteryIntent = currentActivity.Call<AndroidJavaObject>("registerReceiver", null, filter))
				{
					if (batteryIntent != null)
					{
						int rawLevel = batteryIntent.Call<int>("getIntExtra", "level", -1);
						int scale = batteryIntent.Call<int>("getIntExtra", "scale", -1);
						if (rawLevel >= 0 && scale > 0)
						{
							level = (float)rawLevel / (float)scale;
						}
					}
				}
			}
			catch (Exception ex)
			{
				UELogMan.LogMsg("GetBattery exception: " + ex.Message);
			}
		}
#endif
		if (level >= 0f)
		{
			level = Mathf.Clamp01(level);
			if (Mathf.Abs(level - mPower) > 0.005f)
			{
				mPower = level;
				Dirty = true;
			}
		}
		return mPower;
	}

	public void SetPower(string level)
	{
		if (float.TryParse(level, out float val))
		{
			if (val > 1f)
			{
				val /= 100f;
			}
			mPower = Mathf.Clamp01(val);
			Dirty = true;
		}
	}

	public POWER_STATE GetPowerPercent(ref float power)
	{
		RefreshBattery();
		power = mPower;
		if (mPower >= 0.7f)
		{
			return POWER_STATE.GOOD;
		}
		if (mPower >= 0.3f)
		{
			return POWER_STATE.MIDDLE;
		}
		return POWER_STATE.LOW;
	}

	public PING_STATE GetPingPercent(ref float ping)
	{
		if (mPing <= 100f)
		{
			ping = 1f;
			return PING_STATE.GOOD;
		}
		if (mPing <= 150f)
		{
			ping = 0.8f;
			return PING_STATE.MIDDLE_GOOD;
		}
		if (mPing <= 200f)
		{
			ping = 0.6f;
			return PING_STATE.MIDDLE;
		}
		if (mPing <= 250f)
		{
			ping = 0.4f;
			return PING_STATE.MIDDLE_LOWER;
		}
		ping = 0.2f;
		return PING_STATE.LOW;
	}

	protected void GeneralPing()
	{
		int count = mPingLst.Count;
		if (count >= 5)
		{
			mPing = 0f;
			for (int i = 0; i < count; i++)
			{
				mPing += mPingLst[i];
			}
			mPingLst.Clear();
			mPing /= count;
			Dirty = true;
		}
	}

	public string GetLocalTimeStr()
	{
		if (UEGlobal.GetGame() == null)
		{
			return string.Empty;
		}
		DateTime servLocalTime = UEGlobal.GetGame().GetServLocalTime();
		if (mLocalDateTime.Minute != servLocalTime.Minute || mLocalDateTime.Hour != servLocalTime.Hour)
		{
			mLocalDateTime = servLocalTime;
			mLocalDateTimeStr = mLocalDateTime.ToString("HH:mm");
		}
		return mLocalDateTimeStr;
	}

	public void Update(uint deltime)
	{
		if (UEGlobal.IsSessionGameState())
		{
			GeneralPing();
			mHint.Tick(deltime);
			if (mCanCalocPing)
			{
				mFPS.Tick(deltime);
			}
		}

		mBatteryCheckTimer += (float)deltime / 1000f;
		if (mBatteryCheckTimer >= 5f)
		{
			mBatteryCheckTimer = 0f;
			RefreshBattery();
		}
	}

	private void SendPingMsg()
	{
		if (mCanCalocPing)
		{
		}
	}
}
