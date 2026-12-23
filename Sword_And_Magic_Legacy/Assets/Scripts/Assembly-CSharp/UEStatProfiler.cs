using System.Collections.Generic;
using UEEngine;
using UEPlatform;
using UnityEngine;

public class UEStatProfiler : UEProfilerBase
{
	public class UEStatistic
	{
		public ulong ResidentMemory;

		public int NumPlayer;

		public int NumNoSkinPlayer;

		public int NumNoWeaponPlayer;

		public int NumNoWingPlayer;

		public int NumNoMountPlayer;

		public int NumNPC;

		public int NumNoSkinNPC;

		public int NumMatter;

		public int NumSubObj;

		public int NumEnablePlayer;

		public int NumUnablePlayer;

		public string EnablePlayerNameStr;

		public string UnablePlayerNameStr;

		public int NumEnableNpc;

		public int NumUnableNpc;

		public string EnableNpcNameStr;

		public string UnableNpcNameStr;

		public int NumEnableMatter;

		public int NumUnableMatter;

		public string EnableMatterNameStr;

		public string UnableMatterNameStr;

		public void Reset()
		{
			ResidentMemory = 0uL;
			NumPlayer = 0;
			NumNoSkinPlayer = 0;
			NumNoWeaponPlayer = 0;
			NumNoWingPlayer = 0;
			NumNoMountPlayer = 0;
			NumNPC = 0;
			NumNoSkinNPC = 0;
			NumMatter = 0;
			NumSubObj = 0;
			NumEnablePlayer = 0;
			NumUnablePlayer = 0;
			EnablePlayerNameStr = string.Empty;
			UnablePlayerNameStr = string.Empty;
			NumEnableNpc = 0;
			NumUnableNpc = 0;
			EnableNpcNameStr = string.Empty;
			UnableNpcNameStr = string.Empty;
			NumEnableMatter = 0;
			NumUnableMatter = 0;
			EnableMatterNameStr = string.Empty;
			UnableMatterNameStr = string.Empty;
		}
	}

	private float mUpdateInterval = 0.5f;

	private float mLastTimeRec;

	private UEStatistic mStatInfo = new UEStatistic();

	public UEStatProfiler()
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
		mStatInfo.ResidentMemory = UEPlatformUtil.Get().GetCurResidentMemory();
		UEPlayerMan playerMan = UEGlobal.GetPlayerMan();
		if (playerMan != null)
		{
			Dictionary<long, UEElsePlayer> playerDict = playerMan.GetPlayerDict();
			Dictionary<long, UEElsePlayer>.Enumerator enumerator = playerDict.GetEnumerator();
			mStatInfo.NumPlayer = playerDict.Count;
			UEElsePlayer uEElsePlayer = null;
			while (enumerator.MoveNext())
			{
				uEElsePlayer = enumerator.Current.Value;
				if (uEElsePlayer != null)
				{
					if (uEElsePlayer.TestCheckHaveSkin() && !uEElsePlayer.IsResReady(UEMODEL_TYPE.SKIN))
					{
						mStatInfo.NumNoSkinPlayer++;
					}
					if (uEElsePlayer.TestCheckHaveWeapon() && !uEElsePlayer.IsResReady(UEMODEL_TYPE.ATTACH))
					{
						mStatInfo.NumNoWeaponPlayer++;
					}
					if (uEElsePlayer.TestCheckHaveMount() && uEElsePlayer.MountEntity == null)
					{
						mStatInfo.NumNoMountPlayer++;
					}
					if (uEElsePlayer.WingID != 0 && uEElsePlayer.WingEntity == null)
					{
						mStatInfo.NumNoWingPlayer++;
					}
					if (uEElsePlayer.Visible)
					{
						mStatInfo.NumEnablePlayer++;
						UEStatistic uEStatistic = mStatInfo;
						string enablePlayerNameStr = uEStatistic.EnablePlayerNameStr;
						uEStatistic.EnablePlayerNameStr = enablePlayerNameStr + uEElsePlayer.Name + "_" + uEElsePlayer.CID + "\n";
					}
					else
					{
						mStatInfo.NumUnablePlayer++;
						UEStatistic uEStatistic2 = mStatInfo;
						string enablePlayerNameStr = uEStatistic2.UnablePlayerNameStr;
						uEStatistic2.UnablePlayerNameStr = enablePlayerNameStr + uEElsePlayer.Name + "_" + uEElsePlayer.CID + "\n";
					}
				}
			}
		}
		UENPCMan nPCMan = UEGlobal.GetNPCMan();
		if (nPCMan != null)
		{
			Dictionary<long, UENPC> npcDict = nPCMan.GetNpcDict();
			Dictionary<long, UENPC>.Enumerator enumerator2 = npcDict.GetEnumerator();
			mStatInfo.NumNPC = npcDict.Count;
			mStatInfo.NumNoSkinNPC = 0;
			while (enumerator2.MoveNext())
			{
				UENPC value = enumerator2.Current.Value;
				if (value != null)
				{
					if (!value.IsResReady(UEMODEL_TYPE.SKIN))
					{
						mStatInfo.NumNoSkinNPC++;
					}
					if (value.Visible)
					{
						mStatInfo.NumEnableNpc++;
						UEStatistic uEStatistic3 = mStatInfo;
						string enablePlayerNameStr = uEStatistic3.EnableNpcNameStr;
						uEStatistic3.EnableNpcNameStr = enablePlayerNameStr + value.Name + "_" + value.TID + "_" + value.NID + "\n";
					}
					else
					{
						mStatInfo.NumUnableNpc++;
						UEStatistic uEStatistic4 = mStatInfo;
						string enablePlayerNameStr = uEStatistic4.UnableNpcNameStr;
						uEStatistic4.UnableNpcNameStr = enablePlayerNameStr + value.Name + "_" + value.TID + "_" + value.NID + "\n";
					}
				}
			}
		}
		UEMatterMan matterMan = UEGlobal.GetMatterMan();
		if (matterMan != null)
		{
			Dictionary<long, UEMatter> matterDict = matterMan.GetMatterDict();
			mStatInfo.NumMatter = matterDict.Count;
			Dictionary<long, UEMatter>.Enumerator enumerator3 = matterDict.GetEnumerator();
			while (enumerator3.MoveNext())
			{
				UEMatter value2 = enumerator3.Current.Value;
				if (value2 != null)
				{
					if (value2.Visible)
					{
						mStatInfo.NumEnableMatter++;
						mStatInfo.EnableMatterNameStr = value2.GetMatterName() + "_" + value2.TID + "_" + value2.MID + "\n";
					}
					else
					{
						mStatInfo.NumEnableMatter++;
						mStatInfo.EnableMatterNameStr = value2.GetMatterName() + "_" + value2.TID + "_" + value2.MID + "\n";
					}
				}
			}
		}
		UESubObjMan subObjMan = UEGlobal.GetSubObjMan();
		mStatInfo.NumSubObj = ((subObjMan != null) ? subObjMan.GetSubObjDict().Count : 0);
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
		text = text + "MEMORY: " + ((float)mStatInfo.ResidentMemory / num2).ToString("f2") + "MB\n";
		num = 2;
		GUI.Label(new Rect(UEProfiler.mCurDispPosX, UEProfiler.mCurDispPosY, UEProfiler.GetDispColumWidth(), UEProfiler.GetDispLineHeight() * num), text, gUIStyle);
		UEProfiler.mCurDispPosY += UEProfiler.GetDispLineHeight() * (num + 1);
		gUIStyle.normal.textColor = Color.green;
		text = "HostSpeed: " + ((UEGlobal.GetHostPlayer() == null) ? 0f : UEGlobal.GetHostPlayer().GetMoveSpeed()) + "\n";
		num = 1;
		GUI.Label(new Rect(UEProfiler.mCurDispPosX, UEProfiler.mCurDispPosY, UEProfiler.GetDispColumWidth(), UEProfiler.GetDispLineHeight() * num), text, gUIStyle);
		UEProfiler.mCurDispPosY += UEProfiler.GetDispLineHeight() * (num + 1);
		gUIStyle.normal.textColor = Color.blue;
		text = "Object Number:\n";
		string text2 = text;
		text = text2 + "PlayerNum: " + mStatInfo.NumPlayer + "\n";
		text2 = text;
		text = text2 + "NoLoadSkinNum: " + mStatInfo.NumNoSkinPlayer + "\n";
		text2 = text;
		text = text2 + "NoLoadWeaponNum: " + mStatInfo.NumNoWeaponPlayer + "\n";
		text2 = text;
		text = text2 + "NoLoadMountNum: " + mStatInfo.NumNoMountPlayer + "\n";
		text2 = text;
		text = text2 + "NoLoadWingNum: " + mStatInfo.NumNoWingPlayer + "\n";
		text2 = text;
		text = text2 + "NPCNum: " + mStatInfo.NumNPC + "\n";
		text2 = text;
		text = text2 + "NoLoadSkinNum: " + mStatInfo.NumNoSkinNPC + "\n";
		text2 = text;
		text = text2 + "MatterNum: " + mStatInfo.NumMatter + "\n";
		text2 = text;
		text = text2 + "SubObjNum: " + mStatInfo.NumSubObj + "\n";
		num = 10;
		GUI.Label(new Rect(UEProfiler.mCurDispPosX, UEProfiler.mCurDispPosY, UEProfiler.GetDispColumWidth(), UEProfiler.GetDispLineHeight() * num), text, gUIStyle);
		UEProfiler.mCurDispPosY += UEProfiler.GetDispLineHeight() * (num + 1);
		num = mStatInfo.NumEnableMatter + 1;
		gUIStyle.normal.textColor = Color.red;
		text = "enable Matter:" + mStatInfo.NumEnableMatter + "\n";
		text += mStatInfo.EnableMatterNameStr;
		GUI.Label(new Rect(UEProfiler.mCurDispPosX, UEProfiler.mCurDispPosY, UEProfiler.GetDispColumWidth(), UEProfiler.GetDispLineHeight() * num), text, gUIStyle);
		UEProfiler.mCurDispPosY += UEProfiler.GetDispLineHeight() * (num + 1);
		num = mStatInfo.NumUnableMatter + 1;
		gUIStyle.normal.textColor = Color.gray;
		text = "unable Matter:" + mStatInfo.NumUnableMatter + "\n";
		text += mStatInfo.UnableMatterNameStr;
		GUI.Label(new Rect(UEProfiler.mCurDispPosX, UEProfiler.mCurDispPosY, UEProfiler.GetDispColumWidth(), UEProfiler.GetDispLineHeight() * num), text, gUIStyle);
		UEProfiler.mCurDispPosY += UEProfiler.GetDispLineHeight() * (num + 1);
		UEProfiler.mCurDispPosX += UEProfiler.GetDispColumWidth();
		UEProfiler.mCurDispPosY = 0;
		text = "enable PlayerNum: " + mStatInfo.NumEnablePlayer + "\n";
		gUIStyle.normal.textColor = Color.yellow;
		num = mStatInfo.NumEnablePlayer + 1;
		text += mStatInfo.EnablePlayerNameStr;
		GUI.Label(new Rect(UEProfiler.mCurDispPosX, UEProfiler.mCurDispPosY, UEProfiler.GetDispColumWidth(), UEProfiler.GetDispLineHeight() * num), text, gUIStyle);
		UEProfiler.mCurDispPosY += UEProfiler.GetDispLineHeight() * (num + 1);
		text = "unable PlayerNum: " + mStatInfo.NumUnablePlayer + "\n";
		gUIStyle.normal.textColor = Color.gray;
		num = mStatInfo.NumUnablePlayer + 1;
		text += mStatInfo.UnablePlayerNameStr;
		GUI.Label(new Rect(UEProfiler.mCurDispPosX, UEProfiler.mCurDispPosY, UEProfiler.GetDispColumWidth(), UEProfiler.GetDispLineHeight() * num), text, gUIStyle);
		UEProfiler.mCurDispPosY += UEProfiler.GetDispLineHeight() * (num + 1);
		UEProfiler.mCurDispPosX += UEProfiler.GetDispColumWidth();
		UEProfiler.mCurDispPosY = 0;
		text = "enable NPCNum: " + mStatInfo.NumEnableNpc + "\n";
		gUIStyle.normal.textColor = Color.blue;
		num = mStatInfo.NumEnableNpc + 1;
		text += mStatInfo.EnableNpcNameStr;
		GUI.Label(new Rect(UEProfiler.mCurDispPosX, UEProfiler.mCurDispPosY, UEProfiler.GetDispColumWidth(), UEProfiler.GetDispLineHeight() * num), text, gUIStyle);
		UEProfiler.mCurDispPosY += UEProfiler.GetDispLineHeight() * (num + 1);
		text = "unable NPCNum: " + mStatInfo.NumUnableNpc + "\n";
		gUIStyle.normal.textColor = Color.gray;
		num = mStatInfo.NumUnableNpc + 1;
		text += mStatInfo.UnableNpcNameStr;
		GUI.Label(new Rect(UEProfiler.mCurDispPosX, UEProfiler.mCurDispPosY, UEProfiler.GetDispColumWidth(), UEProfiler.GetDispLineHeight() * num), text, gUIStyle);
		UEProfiler.mCurDispPosY += UEProfiler.GetDispLineHeight() * (num + 1);
	}
}
