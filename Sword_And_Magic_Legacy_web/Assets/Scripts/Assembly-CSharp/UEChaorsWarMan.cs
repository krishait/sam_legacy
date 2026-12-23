using System.Collections.Generic;
using GNET;
using UEEngine;
using UnityEngine;

public class UEChaorsWarMan : UETeamPlatformBaseMan
{
	public class ChaosWarInfo
	{
		public Vector3 worldCenter;

		public float length;

		public float width;
	}

	public const uint CHAORS_WAR_INSTANCEID = 7250u;

	public const int CHAORS_WAR_ID = 7248;

	private Dictionary<uint, int> mTodayCommonAwardDic = new Dictionary<uint, int>();

	public bool showSaveArenaMap;

	public bool showSaveArenaTick;

	public int ShowInTwoMin = 170000;

	private UECounter mSaveArenaCounter;

	public bool CmdMapShowSaveArean;

	public bool startResultDelay;

	public UEGSS2CChaosWarResult gsChaosWar;

	private UECounter mResultDelayCounter;

	private uint mResultDelayTime = 3000u;

	public ChaosWarInfo mUIChaosWar { get; set; }

	public UEChaorsWarMan()
		: base(PlatformType.CHAORS_WAR_INSTANCE)
	{
		mSaveArenaCounter = new UECounter();
		mSaveArenaCounter.period = (uint)ShowInTwoMin;
		mSaveArenaCounter.Reset();
		mResultDelayCounter = new UECounter();
		mResultDelayCounter.period = mResultDelayTime;
		mResultDelayCounter.Reset();
	}

	public int GetTodayCommonAward(uint instnceID)
	{
		if (mTodayCommonAwardDic.ContainsKey(instnceID))
		{
			return mTodayCommonAwardDic[instnceID];
		}
		return 0;
	}

	public void SetTodayCommonAward(uint instanceID, int num)
	{
		mTodayCommonAwardDic[instanceID] = num;
	}

	public DYNAMIC_INSTANCE_CONFIG GetChaorsWarInstanceConfig(uint configId)
	{
		CHAOS_WAR_CONFIG chaorsWarConfig = GetChaorsWarConfig(configId);
		DATA_TYPE dt;
		if (chaorsWarConfig != null)
		{
			return UEGlobal.GetDataMan().GetData((uint)chaorsWarConfig.instance_tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as DYNAMIC_INSTANCE_CONFIG;
		}
		return null;
	}

	public CHAOS_WAR_CONFIG GetChaorsWarConfig(uint configId)
	{
		DATA_TYPE dt;
		return UEGlobal.GetDataMan().GetData(configId, ID_SPACE.ID_SPACE_CONFIG, out dt) as CHAOS_WAR_CONFIG;
	}

	public override void RegisterRe(PlatformRegister_Re p)
	{
		base.RegisterRe(p);
		RegisterInfo registerInfo = GetRegisterInfo((uint)p.tid);
		registerInfo.type = ClientPlatformType.CHAORS_WAR_INSTANCE;
		DlgChaosBattle dialog = UEGlobal.GetUIMan().GetDialog<DlgChaosBattle>();
		if (dialog != null)
		{
			dialog.RefreshRegisterState();
		}
	}

	public override void ReceiveError(PlatformRegister_Re p)
	{
		base.ReceiveError(p);
		switch (p.retcode)
		{
		case 130:
		{
			string playerName2 = UEGlobal.GetPlayerName(p.err_role, false);
			UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("ARENA_MEMBER_FAILED"), playerName2));
			break;
		}
		case 121:
		{
			string playerName = UEGlobal.GetPlayerName(p.err_role, false);
			UEGlobal.ShowNotify(playerName + UEGlobal.GetString("ROLE_NOT_IN_LINE"));
			break;
		}
		case 115:
			UEGlobal.NotifyNetError((NET_ERROR)p.retcode);
			break;
		default:
			UEGlobal.NotifyNetError((NET_ERROR)p.retcode);
			break;
		}
	}

	public TeamPlatform_STATE GetChaorsWarState()
	{
		if (RegisterInfoList.Count == 0)
		{
			return TeamPlatform_STATE.UnRegister;
		}
		return RegisterInfoList[0].state;
	}

	public override bool CheckCanRegister(uint instanceid)
	{
		if (instanceid == 7250 && !UEFunctionSwtich.Get().CheckFuncSwitch(UEFunctionSwtich.FUNC_TYPE.FUNC_CHAOS_WAR))
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("CHAOS_WAR_SWITCH_CLOSE"));
			return false;
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null && hostPlayer.Team != null)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("CHAOS_WAR_TEAM_REGISTE_ERRO"));
			return false;
		}
		UEDungeon dungeon = UEGlobal.GetDungeon();
		if (dungeon != null && dungeon.CheckRegister(instanceid, true) != UEDungeon.DUNGEON_REGISTE_RESULT.REGISTE_OK)
		{
			return false;
		}
		return true;
	}

	protected override void DungeonCancel(uint tid, bool isRegist)
	{
		base.DungeonCancel(tid, isRegist);
		DlgChaosBattle dialog = UEGlobal.GetUIMan().GetDialog<DlgChaosBattle>();
		if (dialog != null)
		{
			dialog.RefreshRegisterState();
		}
		DlgTeamWaiting dialog2 = UEGlobal.GetUIMan().GetDialog<DlgTeamWaiting>();
		if (dialog2 != null)
		{
			dialog2.UpdateTeamInfo();
		}
	}

	public override void Tick(uint delTime)
	{
		base.Tick(delTime);
		if (mSaveArenaCounter == null || mResultDelayCounter == null)
		{
			return;
		}
		if (showSaveArenaTick)
		{
			mSaveArenaCounter.IncCounter(delTime);
			if (mSaveArenaCounter.IsFull())
			{
				mSaveArenaCounter.Reset();
				showSaveArenaTick = false;
				showSaveArenaMap = true;
				WorldDrawSaveLine();
			}
		}
		if (!startResultDelay)
		{
			return;
		}
		mResultDelayCounter.IncCounter(delTime);
		if (mResultDelayCounter.IsFull())
		{
			mResultDelayCounter.Reset();
			startResultDelay = false;
			DlgChaosBattleResult dlgChaosBattleResult = UEGlobal.GetUIMan().OpenDialog<DlgChaosBattleResult>();
			if (dlgChaosBattleResult != null && gsChaosWar != null)
			{
				dlgChaosBattleResult.Init(gsChaosWar);
			}
		}
	}

	public void WorldDrawSaveLine()
	{
		UEWorld curWorld = UEGlobal.GetCurWorld();
		if (curWorld != null)
		{
			List<Vector3> rectPointLstOnTerrain = curWorld.GetRectPointLstOnTerrain(mUIChaosWar.worldCenter, mUIChaosWar.length, mUIChaosWar.width);
			for (int i = 0; i < rectPointLstOnTerrain.Count; i++)
			{
				rectPointLstOnTerrain[i] = new Vector3(rectPointLstOnTerrain[i].x, rectPointLstOnTerrain[i].y + 0.1f, rectPointLstOnTerrain[i].z);
			}
			DrawChaosWarLine(rectPointLstOnTerrain);
		}
	}

	public void SetSaveArean(int id)
	{
		if (UEGlobal.GetChaorsWarMan() != null)
		{
			UEGlobal.GetChaorsWarMan().showSaveArenaTick = true;
		}
		List<UIDataChaosWar> lstChaosWar = UIDataUtil.GetLstChaosWar();
		if (lstChaosWar == null)
		{
			return;
		}
		for (int i = 0; i < lstChaosWar.Count; i++)
		{
			if (lstChaosWar[i].param == id)
			{
				mUIChaosWar = new ChaosWarInfo();
				mUIChaosWar.worldCenter = new Vector3(lstChaosWar[i].x, lstChaosWar[i].y, lstChaosWar[i].z);
				mUIChaosWar.length = lstChaosWar[i].width;
				mUIChaosWar.width = lstChaosWar[i].length;
			}
		}
	}

	public static void DestorylineRender()
	{
		UEWorld curWorld = UEGlobal.GetCurWorld();
		if (curWorld != null && !(curWorld.lineRender == null) && curWorld.lineRender != null)
		{
			curWorld.lineRender.positionCount = 0;
			UEMonoTools.Destroy(curWorld.lineRender.gameObject);
			curWorld.lineRender = null;
		}
	}

	private void DrawChaosWarLine(List<Vector3> vectors)
	{
		UEWorld curWorld = UEGlobal.GetCurWorld();
		if (curWorld != null)
		{
			curWorld.lineRender = CreateLineRender();
			curWorld.lineRender.positionCount = vectors.Count;
			for (int i = 0; i < vectors.Count; i++)
			{
				curWorld.lineRender.SetPosition(i, vectors[i]);
			}
		}
	}

	private LineRenderer CreateLineRender()
	{
		UEWorld curWorld = UEGlobal.GetCurWorld();
		if (curWorld == null)
		{
			return null;
		}
		if (null == curWorld.lineRender)
		{
			GameObject gameObject = UEGameObjectUtil.NewGameObject("tlinerender");
			curWorld.lineRender = gameObject.GetComponent<LineRenderer>();
			if (null == curWorld.lineRender)
			{
				curWorld.lineRender = gameObject.AddComponent<LineRenderer>();
			}
			curWorld.lineRender.material = new Material(Shader.Find("UE/Effect/Effect_additive"));
			curWorld.lineRender.startColor = Color.green; curWorld.lineRender.endColor = Color.green;
			curWorld.lineRender.startWidth = 0.08f; curWorld.lineRender.endWidth = 0.08f;
		}
		return curWorld.lineRender;
	}

	public override void RegisterCancelRe(PlatformCancel_Re re)
	{
		if (re.tid == 0 && RegisterInfoList.Count > 0)
		{
			re.tid = (int)RegisterInfoList[0].instanceId;
		}
		base.RegisterCancelRe(re);
	}
}
