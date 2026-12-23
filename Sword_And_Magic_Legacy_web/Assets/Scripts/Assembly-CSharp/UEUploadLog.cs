using System;
using System.Collections.Generic;

public class UEUploadLog
{
	private List<string> mLstLogCache = new List<string>();

	private UECounter mCntSend = new UECounter();

	private int mMaxNumPerSend = 1;

	private static UEUploadLog mInstance;

	private bool mUploadLog = true;

	public UEUploadLog()
	{
		mCntSend.period = 60000u;
		mCntSend.Reset();
		mMaxNumPerSend = 10;
	}

	public static UEUploadLog Get()
	{
		if (mInstance == null)
		{
			mInstance = new UEUploadLog();
		}
		return mInstance;
	}

	private void Clear()
	{
		mLstLogCache.Clear();
		mCntSend.Reset();
	}

	private string GetLogHead()
	{
		DateTime servLocalTime = UEGlobal.GetGame().GetServLocalTime();
		return string.Format("Role-{0} [{1:d4}.{2:d2}.{3:d2} {4:d2}.{5:d2}.{6:d2}]: ", UEGlobal.GetSession().CharacterID.ToString(), servLocalTime.Year, servLocalTime.Month, servLocalTime.Day, servLocalTime.Hour, servLocalTime.Minute, servLocalTime.Second);
	}

	public void AddUploadLog(string format, params string[] vars)
	{
		if (mUploadLog)
		{
			string logHead = GetLogHead();
			logHead += string.Format(format, vars);
			mLstLogCache.Add(logHead);
			UELogProfiler uELogProfiler = UEProfiler.Get().GetProfiler(ProfilerType.LOG) as UELogProfiler;
			if (uELogProfiler != null)
			{
				uELogProfiler.AddLog(logHead);
			}
		}
	}

	public void Tick(uint deltime)
	{
		if (mUploadLog)
		{
			mCntSend.IncCounter(deltime);
			if (mCntSend.IsFull() || mLstLogCache.Count >= mMaxNumPerSend)
			{
				UEC2SDlv.ClientLogReport(mLstLogCache);
				mLstLogCache.Clear();
				mCntSend.Reset();
			}
		}
	}
}
