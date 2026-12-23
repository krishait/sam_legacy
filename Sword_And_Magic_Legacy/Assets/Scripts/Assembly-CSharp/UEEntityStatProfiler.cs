using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class UEEntityStatProfiler : UEProfilerBase
{
	public class UEStatistic
	{
		public ulong ResidentMemory;

		public int NumTickEntity;

		public int NumAddEntity;

		public int NumDelEntity;

		public int NumPreCacheEntity;

		public int NumEnableTickEntity;

		public int NumUnableTickEntity;

		public string EnableTickNameStr;

		public string UnableTickNameStr;

		public string EnableAddNameStr;

		public string EnableDelNameStr;

		public string EnablePreCacheNameStr;

		public void Reset()
		{
			ResidentMemory = 0uL;
			NumTickEntity = 0;
			NumAddEntity = 0;
			NumDelEntity = 0;
			NumPreCacheEntity = 0;
			NumEnableTickEntity = 0;
			NumUnableTickEntity = 0;
			EnableTickNameStr = string.Empty;
			UnableTickNameStr = string.Empty;
			EnableAddNameStr = string.Empty;
			EnableDelNameStr = string.Empty;
			EnablePreCacheNameStr = string.Empty;
		}
	}

	private float mUpdateInterval = 0.5f;

	private float mLastTimeRec;

	private UEStatistic mStatInfo = new UEStatistic();

	public UEEntityStatProfiler()
	{
		mLastTimeRec = Time.realtimeSinceStartup;
	}

	public override void Update()
	{
		if (Time.realtimeSinceStartup > mLastTimeRec + mUpdateInterval)
		{
			CollectStatInfo();
		}
	}

	private void CollectStatInfo()
	{
		mStatInfo.Reset();
		UEScene scene = UEEngineRoot.Scene;
		if (scene == null)
		{
			return;
		}
		UEScnEntityMan entityMan = scene.EntityMan;
		if (entityMan == null)
		{
			return;
		}
		Dictionary<long, UEEntity> entityDic = entityMan.GetEntityDic();
		Dictionary<long, UEEntity> entityDic2 = entityMan.GetEntityDic();
		Dictionary<long, UEEntity>.Enumerator enumerator = entityDic2.GetEnumerator();
		mStatInfo.NumTickEntity = entityDic2.Count;
		UEEntity uEEntity = null;
		while (enumerator.MoveNext())
		{
			uEEntity = enumerator.Current.Value;
			if (uEEntity != null)
			{
				if (uEEntity.Visible)
				{
					mStatInfo.NumEnableTickEntity++;
					UEStatistic uEStatistic = mStatInfo;
					string enableTickNameStr = uEStatistic.EnableTickNameStr;
					uEStatistic.EnableTickNameStr = enableTickNameStr + uEEntity.PathName + "_" + uEEntity.GUID + "\n";
				}
				else
				{
					mStatInfo.NumUnableTickEntity++;
					UEStatistic uEStatistic2 = mStatInfo;
					string enableTickNameStr = uEStatistic2.UnableTickNameStr;
					uEStatistic2.UnableTickNameStr = enableTickNameStr + uEEntity.PathName + "_" + uEEntity.GUID + "\n";
				}
			}
		}
		List<UEEntity> addlst = entityMan.GetAddlst();
		mStatInfo.NumAddEntity = addlst.Count;
		foreach (UEEntity item in addlst)
		{
			UEStatistic uEStatistic3 = mStatInfo;
			string enableTickNameStr = uEStatistic3.EnableAddNameStr;
			uEStatistic3.EnableAddNameStr = enableTickNameStr + item.PathName + "_" + item.GUID + "\n";
		}
		List<UEEntity> addlst2 = entityMan.GetAddlst();
		mStatInfo.NumAddEntity = addlst2.Count;
		foreach (UEEntity item2 in addlst2)
		{
			UEStatistic uEStatistic4 = mStatInfo;
			string enableTickNameStr = uEStatistic4.EnableDelNameStr;
			uEStatistic4.EnableDelNameStr = enableTickNameStr + item2.PathName + "_" + item2.GUID + "\n";
		}
		List<UEEntity> addlst3 = entityMan.GetAddlst();
		mStatInfo.NumAddEntity = addlst3.Count;
		foreach (UEEntity item3 in addlst3)
		{
			UEStatistic uEStatistic5 = mStatInfo;
			string enableTickNameStr = uEStatistic5.EnablePreCacheNameStr;
			uEStatistic5.EnablePreCacheNameStr = enableTickNameStr + item3.PathName + "_" + item3.GUID + "\n";
		}
	}

	public override void OnGUI()
	{
		int num = 0;
		GUIStyle gUIStyle = new GUIStyle();
		gUIStyle.fontSize = UEProfiler.GetFontSize();
		gUIStyle.alignment = TextAnchor.UpperLeft;
		gUIStyle.normal.textColor = Color.yellow;
		float num2 = 1048576f;
		string text = "FPS: " + UEEngineRoot.RealTime.FPS.ToString("f2") + "\n";
		gUIStyle.normal.textColor = Color.blue;
		text = "Object Number:\n";
		string text2 = text;
		text = text2 + "EntityNum: " + mStatInfo.NumTickEntity + "\n";
		text2 = text;
		text = text2 + "EnableTickEntityNum: " + mStatInfo.NumEnableTickEntity + "\n";
		text2 = text;
		text = text2 + "UnableTickEntityNum: " + mStatInfo.NumUnableTickEntity + "\n";
		text2 = text;
		text = text2 + "AddEntityNum: " + mStatInfo.NumAddEntity + "\n";
		text2 = text;
		text = text2 + "DelEntityNum: " + mStatInfo.NumDelEntity + "\n";
		text2 = text;
		text = text2 + "PreCacheEntityNum: " + mStatInfo.NumPreCacheEntity + "\n";
		num = 7;
		GUI.Label(new Rect(UEProfiler.mCurDispPosX, UEProfiler.mCurDispPosY, UEProfiler.GetDispColumWidth(), UEProfiler.GetDispLineHeight() * num), text, gUIStyle);
		UEProfiler.mCurDispPosY += UEProfiler.GetDispLineHeight() * (num + 1);
		num = mStatInfo.NumEnableTickEntity + 1;
		gUIStyle.normal.textColor = Color.red;
		text = "EnableTickEntity:" + mStatInfo.NumEnableTickEntity + "\n";
		text += mStatInfo.EnableTickNameStr;
		GUI.Label(new Rect(UEProfiler.mCurDispPosX, UEProfiler.mCurDispPosY, UEProfiler.GetDispColumWidth(), UEProfiler.GetDispLineHeight() * num), text, gUIStyle);
		UEProfiler.mCurDispPosY += UEProfiler.GetDispLineHeight() * (num + 1);
		num = mStatInfo.NumUnableTickEntity + 1;
		gUIStyle.normal.textColor = Color.gray;
		text = "UnableTickEntity:" + mStatInfo.NumUnableTickEntity + "\n";
		text += mStatInfo.UnableTickNameStr;
		GUI.Label(new Rect(UEProfiler.mCurDispPosX, UEProfiler.mCurDispPosY, UEProfiler.GetDispColumWidth(), UEProfiler.GetDispLineHeight() * num), text, gUIStyle);
		UEProfiler.mCurDispPosY += UEProfiler.GetDispLineHeight() * (num + 1);
		UEProfiler.mCurDispPosX += UEProfiler.GetDispColumWidth();
		UEProfiler.mCurDispPosY = 0;
		text = "AddEntityNum: " + mStatInfo.NumAddEntity + "\n";
		gUIStyle.normal.textColor = Color.yellow;
		num = mStatInfo.NumAddEntity + 1;
		text += mStatInfo.EnableAddNameStr;
		GUI.Label(new Rect(UEProfiler.mCurDispPosX, UEProfiler.mCurDispPosY, UEProfiler.GetDispColumWidth(), UEProfiler.GetDispLineHeight() * num), text, gUIStyle);
		UEProfiler.mCurDispPosY += UEProfiler.GetDispLineHeight() * (num + 1);
		text = "DelEntityNum: " + mStatInfo.NumDelEntity + "\n";
		gUIStyle.normal.textColor = Color.gray;
		num = mStatInfo.NumDelEntity + 1;
		text += mStatInfo.EnableDelNameStr;
		GUI.Label(new Rect(UEProfiler.mCurDispPosX, UEProfiler.mCurDispPosY, UEProfiler.GetDispColumWidth(), UEProfiler.GetDispLineHeight() * num), text, gUIStyle);
		UEProfiler.mCurDispPosY += UEProfiler.GetDispLineHeight() * (num + 1);
		UEProfiler.mCurDispPosX += UEProfiler.GetDispColumWidth();
		UEProfiler.mCurDispPosY = 0;
		text = "PreCacheEntityNum: " + mStatInfo.NumPreCacheEntity + "\n";
		gUIStyle.normal.textColor = Color.blue;
		num = mStatInfo.NumPreCacheEntity + 1;
		text += mStatInfo.EnablePreCacheNameStr;
		GUI.Label(new Rect(UEProfiler.mCurDispPosX, UEProfiler.mCurDispPosY, UEProfiler.GetDispColumWidth(), UEProfiler.GetDispLineHeight() * num), text, gUIStyle);
		UEProfiler.mCurDispPosY += UEProfiler.GetDispLineHeight() * (num + 1);
	}
}
