using System.Collections.Generic;
using UEEngine;

public class UEHostWing
{
	public class WingInfo
	{
		public class UnLock
		{
			public int id;

			public WING_STATE state;

			public int[] attrValue;

			public int bless;

			public int item_index;

			public int stage;

			public int quench_point_conut;

			public List<UEGSS2CWingInfo.QuenchInfo> quenchingInfos = new List<UEGSS2CWingInfo.QuenchInfo>();
		}

		public class TimeInfo
		{
			public uint id;

			public uint timeStamp;
		}

		public int curID;

		public int curSwitchID;

		public List<UnLock> lstUnlock = new List<UnLock>();

		public List<TimeInfo> lstTimeInfo = new List<TimeInfo>();

		public UnLock GetWingInfo(int wingID)
		{
			if (lstUnlock != null)
			{
				for (int i = 0; i < lstUnlock.Count; i++)
				{
					if (lstUnlock[i] != null && lstUnlock[i].id == wingID && lstUnlock[i].state == WING_STATE.WING_STATE_OK)
					{
						return lstUnlock[i];
					}
				}
			}
			return null;
		}
	}

	public WingInfo mInfo;

	private UEGSS2CWingQuenchRe needToConfigrmresult;

	private UEGSS2CWingQuenchRe unSavedQuenchingResult;

	public UEHostWing()
	{
		mInfo = new WingInfo();
	}

	public void SetNeedToConfirmResult(UEGSS2CWingQuenchRe cmd)
	{
		needToConfigrmresult = cmd;
	}

	public void OnConfirmResult(UEGSS2CWingQuenchResultConfirmRe cmd)
	{
		if (cmd != null && needToConfigrmresult != null && cmd.type == needToConfigrmresult.type && cmd.value == needToConfigrmresult.value && cmd.wing_tid == needToConfigrmresult.wing_tid && cmd.pointIndex == needToConfigrmresult.pointIndex)
		{
			UpdateWingQuenchingPointInfo(cmd.wing_tid, cmd.pointIndex, cmd.type, cmd.value);
			needToConfigrmresult = null;
		}
	}

	public void SetUnSavedQuenchingResult(UEGSS2CWingQuenchRe cmd)
	{
		unSavedQuenchingResult = cmd;
	}

	public bool IsQuenchingResultUnSaved(ref UEGSS2CWingQuenchRe info)
	{
		if (unSavedQuenchingResult == null)
		{
			info = null;
			return false;
		}
		info = unSavedQuenchingResult;
		return true;
	}

	public void ClearQuenchingUnSavedresult()
	{
		unSavedQuenchingResult = null;
	}

	public void SetWingInfo(UEGSS2CWingInfo cmd)
	{
		mInfo.curID = cmd.wingID;
		int canWingNum = GetCanWingNum();
		if (cmd.go_ahead <= 0)
		{
			return;
		}
		for (int i = 0; i < cmd.num; i++)
		{
			WingInfo.UnLock unLock = new WingInfo.UnLock();
			unLock.id = cmd.Info[i].tid;
			unLock.stage = cmd.Info[i].stage;
			unLock.state = ((cmd.Info[i].stage != 2) ? WING_STATE.WING_STATE_UPGRADE : WING_STATE.WING_STATE_OK);
			unLock.attrValue = new int[10];
			WING_CONFIG wingConfig = UEDataUtil.GetWingConfig((uint)unLock.id);
			if (wingConfig == null)
			{
				return;
			}
			WING_UPGRADE_CONFIG wingUpgradeConfig = UEDataUtil.GetWingUpgradeConfig(wingConfig.upgrade_tid);
			if (wingUpgradeConfig == null)
			{
				return;
			}
			for (int j = 0; j < 10; j++)
			{
				unLock.attrValue[j] = wingUpgradeConfig.attr_item[j].incr_attr_each_up * cmd.Info[i].sub_level[j];
			}
			unLock.bless = cmd.Info[i].bless;
			unLock.item_index = cmd.Info[i].item_index;
			unLock.quench_point_conut = cmd.Info[i].quench_point_conut;
			if (unLock.quench_point_conut > 0)
			{
				unLock.quenchingInfos.AddRange(cmd.Info[i].quenchingInfos);
			}
			bool flag = false;
			for (int k = 0; k < mInfo.lstUnlock.Count; k++)
			{
				if (mInfo.lstUnlock[k].id == unLock.id)
				{
					mInfo.lstUnlock[k] = unLock;
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				mInfo.lstUnlock.Add(unLock);
			}
			mInfo.lstUnlock.Sort(SortByIndex);
			DlgWing dialog = UEGlobal.GetUIMan().GetDialog<DlgWing>();
			if (dialog != null && dialog.mNowPage == 3 && dialog.mCurSelWingID > 0)
			{
				WingInfo.UnLock unlockInfo = GetUnlockInfo(dialog.mCurSelWingID);
				dialog.BreakSet(unlockInfo);
			}
		}
		for (int l = 0; l < mInfo.lstUnlock.Count; l++)
		{
			if (IsAttrFull(mInfo.lstUnlock[l].id) && mInfo.lstUnlock[l].state == WING_STATE.WING_STATE_UPGRADE && mInfo.lstUnlock[l].stage < 2)
			{
				mInfo.lstUnlock[l].state = WING_STATE.WING_STATE_BREAK;
			}
		}
		if (cmd.num == 1 && cmd.purpose == 1)
		{
			WingCell wingCell = new WingCell();
			wingCell.wingID = cmd.Info[0].tid;
			wingCell.state = WING_STATE.WING_STATE_UPGRADE;
			wingCell.isActive = false;
			List<UIDataWing> lstWing = UIDataUtil.GetLstWing();
			for (int m = 0; m < lstWing.Count; m++)
			{
				if (wingCell.wingID == lstWing[m].tid)
				{
					wingCell.name = lstWing[m].name;
					break;
				}
			}
			DlgWing dialog2 = UEGlobal.GetUIMan().GetDialog<DlgWing>();
			if (dialog2 != null)
			{
				bool flag2 = false;
				for (int n = 0; n < dialog2.cellData.Count; n++)
				{
					if (dialog2.cellData[n].wingID == cmd.Info[0].tid)
					{
						dialog2.cellData[n] = wingCell;
						flag2 = true;
						break;
					}
				}
				int canWingNum2 = GetCanWingNum();
				if (canWingNum == 0 && canWingNum2 == 1)
				{
					UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
					if (hostPlayer != null)
					{
						UEHostUser hostUser = UEGlobal.GetHostUser();
						if (hostUser == null)
						{
							return;
						}
						hostUser.HostWing.RequestWing(1, cmd.Info[0].tid);
					}
				}
				int index = 0;
				for (int num = 0; num < mInfo.lstUnlock.Count; num++)
				{
					if (mInfo.lstUnlock[num].id == cmd.Info[0].tid)
					{
						index = num;
						break;
					}
				}
				dialog2.RefreshGold();
				dialog2.ShowMsgTip(5);
				if (flag2)
				{
					dialog2.UpgradeSet(mInfo.lstUnlock[index]);
					dialog2.UpdateLeftScroll();
				}
			}
			if (GetUnlockInfo(cmd.Info[0].tid) != null)
			{
				UEGrowthyMan.SendUserItemInfo(GROWTHY_USERITEM_CLASS.WING, GROWTHY_USERITEM_STATETYPE.OWN, cmd.Info[0].tid.ToString(), GetUnlockInfo(cmd.Info[0].tid).stage.ToString());
			}
		}
		else if (cmd.num == 0 && cmd.wingID > 0)
		{
			DlgWing dialog3 = UEGlobal.GetUIMan().GetDialog<DlgWing>();
			if (dialog3 != null)
			{
				dialog3.UpdateSwitchBtn(cmd.wingID);
			}
		}
		else
		{
			DlgWing dialog4 = UEGlobal.GetUIMan().GetDialog<DlgWing>();
			if (dialog4 != null && dialog4.IsShow())
			{
				int firstCanDo = dialog4.GetFirstCanDo();
				dialog4.UIInit(dialog4.cellData[firstCanDo].wingID);
			}
		}
	}

	public void SetUpgradeInfo(UEGSS2CWingTrain_Re cmd)
	{
		WingInfo.UnLock unlockInfo = GetUnlockInfo(cmd.wingID);
		if (unlockInfo == null)
		{
			return;
		}
		WING_CONFIG wingConfig = UEDataUtil.GetWingConfig((uint)cmd.wingID);
		if (wingConfig == null)
		{
			return;
		}
		WING_UPGRADE_CONFIG wingUpgradeConfig = UEDataUtil.GetWingUpgradeConfig(wingConfig.upgrade_tid);
		if (wingUpgradeConfig == null)
		{
			return;
		}
		WingInfo.UnLock unLock = new WingInfo.UnLock();
		unLock.id = cmd.wingID;
		unLock.state = WING_STATE.WING_STATE_UPGRADE;
		unLock.attrValue = new int[10];
		for (int i = 0; i < 10; i++)
		{
			unLock.attrValue[i] = wingUpgradeConfig.attr_item[i].incr_attr_each_up * cmd.sub_level[i];
		}
		unLock.item_index = cmd.item_index;
		int num = -1;
		int num2 = -1;
		for (int j = 0; j < mInfo.lstUnlock.Count; j++)
		{
			if (mInfo.lstUnlock[j].id != cmd.wingID)
			{
				continue;
			}
			for (int k = 0; k < 10; k++)
			{
				if (wingUpgradeConfig.attr_item[k].is_open_attr > 0)
				{
					num2++;
				}
				if (mInfo.lstUnlock[j].attrValue[k] != unLock.attrValue[k])
				{
					num = k;
					break;
				}
			}
			mInfo.lstUnlock[j] = unLock;
			break;
		}
		DlgWing dialog = UEGlobal.GetUIMan().GetDialog<DlgWing>();
		if (!(dialog != null))
		{
			return;
		}
		if (IsAttrFull(unLock.id))
		{
			dialog.FireEffect = false;
			dialog.UITweenPlay(unLock.id);
			dialog.BreakSet(unLock);
		}
		else if (cmd.wingID == dialog.mCurSelWingID)
		{
			dialog.FireCellTween();
			dialog.UpgradeSet(unLock);
			if (num2 != -1)
			{
				dialog.UpgradeBack(num2);
			}
		}
		dialog.RefreshGold();
	}

	public void SetBreakInfo(UEGSS2CWingUpgrade_Re cmd)
	{
		if (!cmd.bSucceed)
		{
			WING_CONFIG wingConfig = UEDataUtil.GetWingConfig((uint)cmd.wingID);
			if (wingConfig == null)
			{
				return;
			}
			WING_UPGRADE_CONFIG wingUpgradeConfig = UEDataUtil.GetWingUpgradeConfig(wingConfig.upgrade_tid);
			if (wingUpgradeConfig == null)
			{
				return;
			}
			WingInfo.UnLock unLock = new WingInfo.UnLock();
			unLock.id = cmd.wingID;
			unLock.state = WING_STATE.WING_STATE_BREAK;
			unLock.attrValue = new int[10];
			for (int i = 0; i < 10; i++)
			{
				unLock.attrValue[i] = cmd.sub_level[i] * wingUpgradeConfig.attr_item[i].incr_attr_each_up;
			}
			unLock.bless = cmd.bless;
			for (int j = 0; j < mInfo.lstUnlock.Count; j++)
			{
				if (mInfo.lstUnlock[j].id == cmd.wingID)
				{
					mInfo.lstUnlock[j] = unLock;
					break;
				}
			}
			DlgWing dialog = UEGlobal.GetUIMan().GetDialog<DlgWing>();
			if (dialog != null)
			{
				dialog.FireBreakEffect();
				dialog.EffectFly(cmd.bless);
				dialog.BreakSet(unLock);
				dialog.ShowMsgTip(1);
				dialog.RefreshGold();
			}
			return;
		}
		WingInfo.UnLock unLock2 = new WingInfo.UnLock();
		unLock2.id = cmd.wingID;
		unLock2.state = WING_STATE.WING_STATE_OK;
		unLock2.attrValue = new int[10];
		for (int k = 0; k < 10; k++)
		{
			unLock2.attrValue[k] = cmd.sub_level[k];
		}
		unLock2.bless = cmd.bless;
		int canWingNum = GetCanWingNum();
		for (int l = 0; l < mInfo.lstUnlock.Count; l++)
		{
			if (mInfo.lstUnlock[l].id == cmd.wingID)
			{
				mInfo.lstUnlock[l] = unLock2;
				break;
			}
		}
		int canWingNum2 = GetCanWingNum();
		int timeActiveNum = GetTimeActiveNum();
		bool bFirstWing = false;
		if (canWingNum == 0 && canWingNum2 == 1 && timeActiveNum == 0)
		{
			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
			if (hostPlayer != null)
			{
				UEHostUser hostUser = UEGlobal.GetHostUser();
				if (hostUser == null)
				{
					return;
				}
				hostUser.HostWing.RequestWing(1, cmd.wingID);
				bFirstWing = true;
			}
		}
		WingCell wingCell = new WingCell();
		wingCell.wingID = cmd.wingID;
		wingCell.isActive = false;
		List<UIDataWing> lstWing = UIDataUtil.GetLstWing();
		for (int m = 0; m < lstWing.Count; m++)
		{
			if (wingCell.wingID == lstWing[m].tid)
			{
				wingCell.name = lstWing[m].name;
				break;
			}
		}
		DlgWing dialog2 = UEGlobal.GetUIMan().GetDialog<DlgWing>();
		if (dialog2 != null)
		{
			for (int n = 0; n < dialog2.cellData.Count; n++)
			{
				if (dialog2.cellData[n].wingID == cmd.wingID)
				{
					dialog2.cellData[n] = wingCell;
					break;
				}
			}
			dialog2.OKSet(unLock2, bFirstWing);
			dialog2.StopLoopEffect();
		}
		DlgWingMain dialog3 = UEGlobal.GetUIMan().GetDialog<DlgWingMain>();
		if (dialog3 != null)
		{
			dialog3.ReFreshQuenchingTab();
		}
	}

	public int GetCanWingNum()
	{
		int num = 0;
		for (int i = 0; i < mInfo.lstUnlock.Count; i++)
		{
			if (mInfo.lstUnlock[i].state == WING_STATE.WING_STATE_OK)
			{
				num++;
			}
		}
		return num;
	}

	public bool IsAttrFull(int id)
	{
		bool flag = false;
		WING_CONFIG wingConfig = UEDataUtil.GetWingConfig((uint)id);
		if (wingConfig == null)
		{
			flag = false;
		}
		WING_UPGRADE_CONFIG wingUpgradeConfig = UEDataUtil.GetWingUpgradeConfig(wingConfig.upgrade_tid);
		if (wingUpgradeConfig == null)
		{
			flag = false;
		}
		bool flag2 = false;
		bool flag3 = true;
		for (int i = 0; i < mInfo.lstUnlock.Count; i++)
		{
			if (mInfo.lstUnlock[i].id != id)
			{
				continue;
			}
			flag2 = true;
			for (int j = 0; j < 10; j++)
			{
				if (wingUpgradeConfig.attr_item[j].is_open_attr > 0 && wingUpgradeConfig.attr_item[j].attr_max_num != mInfo.lstUnlock[i].attrValue[j])
				{
					flag3 = false;
					break;
				}
			}
		}
		flag = flag2 && flag3;
		if (flag)
		{
			for (int k = 0; k < mInfo.lstUnlock.Count; k++)
			{
				if (mInfo.lstUnlock[k].id == id && mInfo.lstUnlock[k].stage < 2)
				{
					mInfo.lstUnlock[k].state = WING_STATE.WING_STATE_BREAK;
					break;
				}
			}
		}
		return flag;
	}

	public WING_UI_TYPE GetUnSavedWingQuenchingDisPlayType()
	{
		if (unSavedQuenchingResult != null)
		{
			return GetWingUIType(unSavedQuenchingResult.wing_tid);
		}
		return WING_UI_TYPE.InValid;
	}

	public WING_UI_TYPE GetWingUIType(int wingId)
	{
		if (wingId < 0)
		{
			return WING_UI_TYPE.InValid;
		}
		List<UIDataWing> lstWing = UIDataUtil.GetLstWing();
		if (lstWing != null)
		{
			int i = 0;
			for (int count = lstWing.Count; i < count; i++)
			{
				if (lstWing[i] != null && lstWing[i].tid == wingId)
				{
					return (WING_UI_TYPE)lstWing[i].disPlayType;
				}
			}
		}
		return WING_UI_TYPE.InValid;
	}

	public List<int> GetAllWingID(WING_UI_TYPE type = WING_UI_TYPE.All)
	{
		List<int> list = new List<int>();
		List<UIDataWing> lstWing = UIDataUtil.GetLstWing();
		if (lstWing != null)
		{
			for (int i = 0; i < lstWing.Count; i++)
			{
				if (lstWing[i] != null)
				{
					bool flag = false;
					if (type == WING_UI_TYPE.All)
					{
						flag = true;
					}
					else if (type == (WING_UI_TYPE)lstWing[i].disPlayType)
					{
						flag = true;
					}
					if (flag)
					{
						list.Add((int)lstWing[i].tid);
					}
				}
			}
		}
		return list;
	}

	public List<int> GetLevelOkID(WING_UI_TYPE type = WING_UI_TYPE.All)
	{
		List<int> list = new List<int>();
		List<UIDataWing> lstWing = UIDataUtil.GetLstWing();
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (lstWing != null)
		{
			for (int i = 0; i < lstWing.Count; i++)
			{
				if (lstWing[i] == null)
				{
					continue;
				}
				bool flag = false;
				if (type == WING_UI_TYPE.All)
				{
					flag = true;
				}
				else if (type == (WING_UI_TYPE)lstWing[i].disPlayType)
				{
					flag = true;
				}
				if (flag)
				{
					WING_CONFIG wingConfig = UEDataUtil.GetWingConfig(lstWing[i].tid);
					if (wingConfig != null && hostPlayer != null && hostPlayer.Level >= wingConfig.unlock_level)
					{
						list.Add((int)lstWing[i].tid);
					}
				}
			}
		}
		return list;
	}

	public List<WingCell> GetWingCellData()
	{
		List<WingCell> list = new List<WingCell>();
		List<int> levelOkID = GetLevelOkID();
		for (int i = 0; i < mInfo.lstUnlock.Count; i++)
		{
			WingCell wingCell = new WingCell();
			wingCell.state = mInfo.lstUnlock[i].state;
			wingCell.wingID = mInfo.lstUnlock[i].id;
			list.Add(wingCell);
		}
		for (int j = 0; j < levelOkID.Count; j++)
		{
			bool flag = true;
			for (int k = 0; k < mInfo.lstUnlock.Count; k++)
			{
				if (mInfo.lstUnlock[k].id == levelOkID[j])
				{
					flag = false;
				}
			}
			if (flag)
			{
				WingCell wingCell2 = new WingCell();
				wingCell2.state = WING_STATE.WING_STATE_LOCKED;
				wingCell2.wingID = levelOkID[j];
				list.Add(wingCell2);
			}
		}
		return list;
	}

	public List<WingCell> GetAllCanQuenchingCellData()
	{
		List<WingCell> list = new List<WingCell>();
		List<int> levelOkID = GetLevelOkID();
		if (mInfo != null && mInfo.lstUnlock != null)
		{
			for (int i = 0; i < mInfo.lstUnlock.Count; i++)
			{
				if (mInfo.lstUnlock[i] != null && mInfo.lstUnlock[i].state == WING_STATE.WING_STATE_OK)
				{
					WING_QUENCHING_CONFIG wingQuenchingConfig = UEDataUtil.GetWingQuenchingConfig((uint)mInfo.lstUnlock[i].id);
					if (wingQuenchingConfig != null)
					{
						WingCell wingCell = new WingCell();
						wingCell.state = WING_STATE.WING_STATE_OK;
						wingCell.wingID = mInfo.lstUnlock[i].id;
						list.Add(wingCell);
					}
				}
			}
		}
		for (int j = 0; j < levelOkID.Count; j++)
		{
			bool flag = true;
			for (int k = 0; k < mInfo.lstUnlock.Count; k++)
			{
				if (mInfo.lstUnlock[k].id == levelOkID[j] && mInfo.lstUnlock[k].state == WING_STATE.WING_STATE_OK)
				{
					flag = false;
				}
			}
			if (flag)
			{
				WING_QUENCHING_CONFIG wingQuenchingConfig2 = UEDataUtil.GetWingQuenchingConfig((uint)levelOkID[j]);
				if (wingQuenchingConfig2 != null)
				{
					WingCell wingCell2 = new WingCell();
					wingCell2.state = WING_STATE.WING_STATE_LOCKED;
					wingCell2.wingID = levelOkID[j];
					list.Add(wingCell2);
				}
			}
		}
		return list;
	}

	public bool isWingCanQuenching(int wingID)
	{
		WingInfo.UnLock wingInfo = GetWingInfo(wingID);
		if (wingInfo == null)
		{
			return false;
		}
		List<int> levelOkID = GetLevelOkID();
		if (levelOkID == null)
		{
			return false;
		}
		bool flag = false;
		for (int i = 0; i < levelOkID.Count; i++)
		{
			if (levelOkID[i] == wingID)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return false;
		}
		WING_QUENCHING_CONFIG wingQuenchingConfig = UEDataUtil.GetWingQuenchingConfig((uint)wingID);
		if (wingQuenchingConfig == null)
		{
			return false;
		}
		int fee = wingQuenchingConfig.fee;
		long num = ((UEGlobal.GetHostTreasure() == null) ? 0 : UEGlobal.GetHostTreasure().Money);
		if (fee > num)
		{
			return false;
		}
		int consumeItemNum = wingQuenchingConfig.consumeItemNum;
		int num2 = ((UEGlobal.GetHostPackSet() != null) ? UEGlobal.GetHostPackSet().GetItemNum((uint)wingQuenchingConfig.consumeItemTid) : 0);
		if (consumeItemNum > num2)
		{
			return false;
		}
		if (!DoesHostHaveAnyElementWing())
		{
			return false;
		}
		return true;
	}

	public int GetCanQuenchingNum(WING_UI_TYPE type = WING_UI_TYPE.All)
	{
		if (mInfo != null && mInfo.lstUnlock != null)
		{
			int num = 0;
			for (int i = 0; i < mInfo.lstUnlock.Count; i++)
			{
				WingInfo.UnLock unLock = mInfo.lstUnlock[i];
				if (unLock == null)
				{
					continue;
				}
				if (type != WING_UI_TYPE.All)
				{
					UIDataWing wingUIData = GetWingUIData(unLock.id);
					if (wingUIData != null && wingUIData.disPlayType == (int)type && unLock.state == WING_STATE.WING_STATE_OK && UEDataUtil.GetWingQuenchingConfig((uint)unLock.id) != null)
					{
						num++;
					}
				}
				else if (unLock.state == WING_STATE.WING_STATE_OK && UEDataUtil.GetWingQuenchingConfig((uint)unLock.id) != null)
				{
					num++;
				}
			}
			return num;
		}
		return 0;
	}

	public UIDataWing GetWingUIData(int wingId)
	{
		List<UIDataWing> lstWing = UIDataUtil.GetLstWing();
		if (lstWing != null)
		{
			int i = 0;
			for (int count = lstWing.Count; i < count; i++)
			{
				if (lstWing[i] != null && lstWing[i].tid == wingId)
				{
					return lstWing[i];
				}
			}
		}
		return null;
	}

	public bool DoesHostHaveAnyElementWing()
	{
		SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
		if (specialIDConfig != null)
		{
			int[] element_wing_tid = specialIDConfig.element_wing_tid;
			if (element_wing_tid != null)
			{
				for (int i = 0; i < element_wing_tid.Length; i++)
				{
					int num = ((UEGlobal.GetHostPackSet() != null) ? UEGlobal.GetHostPackSet().GetItemNum((uint)element_wing_tid[i]) : 0);
					if (num > 0)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public void UpdateWingQuenchingPointInfo(int wingTid, int pointIndex, int type, int value)
	{
		if ((mInfo == null && pointIndex < 0) || type < 0 || type >= 5 || value < 0)
		{
			return;
		}
		WING_QUENCHING_CONFIG wingQuenchingConfig = UEDataUtil.GetWingQuenchingConfig((uint)wingTid);
		if (wingQuenchingConfig == null)
		{
			return;
		}
		WingInfo.UnLock wingInfo = mInfo.GetWingInfo(wingTid);
		if (wingInfo == null || wingInfo.quenchingInfos == null)
		{
			return;
		}
		if (pointIndex < wingInfo.quench_point_conut)
		{
			wingInfo.quenchingInfos[pointIndex].type = type;
			wingInfo.quenchingInfos[pointIndex].value = value;
		}
		else if (pointIndex == wingInfo.quench_point_conut)
		{
			if (pointIndex < wingQuenchingConfig.quench_point_count)
			{
				UEGSS2CWingInfo.QuenchInfo quenchInfo = new UEGSS2CWingInfo.QuenchInfo();
				quenchInfo.type = type;
				quenchInfo.value = value;
				wingInfo.quenchingInfos.Add(quenchInfo);
				wingInfo.quench_point_conut++;
			}
		}
		else
		{
			UELogMan.LogError("Wrong QuenchingPoint Index: " + pointIndex + " for Wing: " + wingTid);
		}
	}

	public WingInfo.UnLock GetWingInfo(int Tid)
	{
		if (mInfo == null)
		{
			return null;
		}
		return mInfo.GetWingInfo(Tid);
	}

	public uint GetActiveTimeStamp(uint wingID)
	{
		uint result = 0u;
		for (int i = 0; i < mInfo.lstTimeInfo.Count; i++)
		{
			if (wingID == mInfo.lstTimeInfo[i].id)
			{
				result = mInfo.lstTimeInfo[i].timeStamp;
				break;
			}
		}
		return result;
	}

	public bool CanCurWingBeCalled(int wingID)
	{
		bool result = false;
		WING_CONFIG wingConfig = UEDataUtil.GetWingConfig((uint)wingID);
		if (wingConfig == null)
		{
			return result;
		}
		WingInfo.UnLock unlockInfo = GetUnlockInfo(wingID);
		if (unlockInfo != null && unlockInfo.state == WING_STATE.WING_STATE_OK)
		{
			result = true;
		}
		return result;
	}

	public WingInfo.UnLock GetUnlockInfo(int id)
	{
		for (int i = 0; i < mInfo.lstUnlock.Count; i++)
		{
			if (mInfo.lstUnlock[i].id == id)
			{
				return mInfo.lstUnlock[i];
			}
		}
		return null;
	}

	public WING_UPGRADE_CONFIG GetUpgradeConfigByID(int id)
	{
		WING_CONFIG wingConfig = UEDataUtil.GetWingConfig((uint)id);
		if (wingConfig == null)
		{
			return null;
		}
		return UEDataUtil.GetWingUpgradeConfig(wingConfig.upgrade_tid);
	}

	public bool BeAcitveTimeLimit(int id)
	{
		bool result = true;
		for (int i = 0; i < mInfo.lstTimeInfo.Count; i++)
		{
			if (id == mInfo.lstTimeInfo[i].id && mInfo.lstTimeInfo[i].timeStamp != 0)
			{
				result = false;
				break;
			}
		}
		return result;
	}

	public int GetWingAttrOpenNum(int id)
	{
		WING_UPGRADE_CONFIG wingUpgradeConfig = UEDataUtil.GetWingUpgradeConfig((uint)id);
		if (wingUpgradeConfig == null)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < wingUpgradeConfig.attr_item.Length; i++)
		{
			if (wingUpgradeConfig.attr_item[i].is_open_attr > 0)
			{
				num++;
			}
		}
		return num;
	}

	public bool IsFrontOK(uint id)
	{
		bool result = false;
		for (int i = 0; i < mInfo.lstUnlock.Count; i++)
		{
			if (mInfo.lstUnlock[i].id == id && mInfo.lstUnlock[i].state == WING_STATE.WING_STATE_OK)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public int GetTimeActiveNum()
	{
		int num = 0;
		for (int i = 0; i < mInfo.lstTimeInfo.Count; i++)
		{
			if (mInfo.lstTimeInfo[i].timeStamp != 0)
			{
				num++;
			}
		}
		return num;
	}

	public void SetWingTimeLimitActiveInfo(UEGSS2CWing_Time_Limit_Active cmd)
	{
		for (int i = 0; i < cmd.num; i++)
		{
			WingInfo.TimeInfo timeInfo = new WingInfo.TimeInfo();
			timeInfo.id = cmd.info[i].ID;
			timeInfo.timeStamp = (uint)cmd.info[i].timeStamp;
			bool flag = false;
			for (int j = 0; j < mInfo.lstTimeInfo.Count; j++)
			{
				if (mInfo.lstTimeInfo[j].id == timeInfo.id)
				{
					mInfo.lstTimeInfo[j] = timeInfo;
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				mInfo.lstTimeInfo.Add(timeInfo);
			}
		}
		if (cmd.num != 1)
		{
			return;
		}
		if (cmd.info[0].timeStamp == 0)
		{
			for (int k = 0; k < mInfo.lstUnlock.Count; k++)
			{
				if (!CanCurWingBeCalled((int)UEGlobal.GetHostPlayer().WingID) && CanCurWingBeCalled(mInfo.lstUnlock[k].id) && UEGlobal.GetHostPlayer().WingID != mInfo.lstUnlock[k].id)
				{
					UEGlobal.GetHostPlayer().WingID = (uint)mInfo.lstUnlock[k].id;
					break;
				}
			}
		}
		DlgWing dialog = UEGlobal.GetUIMan().GetDialog<DlgWing>();
		if (dialog != null)
		{
			dialog.UpdateLeftScroll();
			dialog.SetLimitActiveShow((int)cmd.info[0].ID);
		}
	}

	public void RequestWing(byte oper, int wingID)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			if (oper == 1)
			{
				UEC2SCmd.CmdWingSwitch(wingID, 1);
			}
			if (GetUnlockInfo(wingID) != null)
			{
				UEGrowthyMan.SendUserItemInfo(GROWTHY_USERITEM_CLASS.WING, GROWTHY_USERITEM_STATETYPE.EQUIP, wingID.ToString(), GetUnlockInfo(wingID).stage.ToString());
			}
		}
	}

	public bool BeInTimeLimitActiveList(int id)
	{
		bool result = false;
		for (int i = 0; i < mInfo.lstTimeInfo.Count; i++)
		{
			if (id == mInfo.lstTimeInfo[i].id)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	private int SortByIndex(WingInfo.UnLock info1, WingInfo.UnLock info2)
	{
		int num = -1;
		int num2 = -1;
		List<UIDataWing> lstWing = UIDataUtil.GetLstWing();
		for (int i = 0; i < lstWing.Count; i++)
		{
			if (info1.id == lstWing[i].tid)
			{
				num = i;
			}
			if (info2.id == lstWing[i].tid)
			{
				num2 = i;
			}
		}
		return (num >= num2) ? 1 : (-1);
	}

	public bool CanWingBeTimeActive(uint wingID)
	{
		WingInfo.UnLock unlockInfo = GetUnlockInfo((int)wingID);
		if (unlockInfo != null)
		{
			return false;
		}
		if (BeInTimeLimitActiveList((int)wingID))
		{
			return false;
		}
		WING_CONFIG wingConfig = UEDataUtil.GetWingConfig(wingID);
		uint num = 0u;
		uint num2 = 0u;
		uint num3 = 0u;
		uint num4 = 0u;
		if (wingConfig != null)
		{
			num = wingConfig.time_limit_active[0].time_limit_active_task_tid;
			num2 = wingConfig.time_limit_active[0].time_limit_active_task_cnt;
			num3 = wingConfig.time_limit_active[1].time_limit_active_task_tid;
			num4 = wingConfig.time_limit_active[1].time_limit_active_task_cnt;
		}
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan == null)
		{
			return false;
		}
		bool flag = false;
		if (num != 0)
		{
			UETaskDef.UETask taskTempByID = UEGlobal.GetTaskMan().GetTaskTempByID(num);
			if (taskTempByID == null)
			{
				return false;
			}
			if (hostTaskMan.GetTaskCompleteCount(num) >= num2)
			{
				flag = true;
			}
		}
		bool flag2 = false;
		if (num3 != 0)
		{
			UETaskDef.UETask taskTempByID2 = UEGlobal.GetTaskMan().GetTaskTempByID(num3);
			if (taskTempByID2 == null)
			{
				return false;
			}
			if (hostTaskMan.GetTaskCompleteCount(num3) >= num4)
			{
				flag2 = true;
			}
		}
		else
		{
			flag2 = true;
		}
		return flag && flag2;
	}

	public bool CanWingUnlock(uint wingID)
	{
		WingInfo.UnLock unlockInfo = GetUnlockInfo((int)wingID);
		if (unlockInfo != null)
		{
			return false;
		}
		WING_CONFIG wingConfig = UEDataUtil.GetWingConfig(wingID);
		if (wingConfig == null)
		{
			return false;
		}
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan == null)
		{
			return false;
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (wingConfig.unlock_front_id != 0 && !IsFrontOK(wingConfig.unlock_front_id))
		{
			return false;
		}
		if (hostPlayer != null && hostPlayer.Level < wingConfig.unlock_level)
		{
			return false;
		}
		if (wingConfig.unlock_task_id != 0 && hostTaskMan != null && hostTaskMan.GetTaskCompleteCount(wingConfig.unlock_task_id) < wingConfig.unlock_task_cnt)
		{
			return false;
		}
		return true;
	}

	public bool CanWingUpgradeOrBreak(uint id)
	{
		WingInfo.UnLock unlockInfo = GetUnlockInfo((int)id);
		if (unlockInfo == null)
		{
			return false;
		}
		WING_UPGRADE_CONFIG upgradeConfigByID = GetUpgradeConfigByID((int)id);
		if (upgradeConfigByID == null)
		{
			return false;
		}
		if (unlockInfo.state == WING_STATE.WING_STATE_UPGRADE)
		{
			int num = ((UEGlobal.GetHostPackSet() != null) ? UEGlobal.GetHostPackSet().GetItemNum((uint)upgradeConfigByID.up_req_item[unlockInfo.item_index].up_req_item_tid) : 0);
			if (num < upgradeConfigByID.up_req_item[unlockInfo.item_index].up_req_item_num)
			{
				return false;
			}
			return true;
		}
		if (unlockInfo.state == WING_STATE.WING_STATE_BREAK)
		{
			int num2 = ((UEGlobal.GetHostPackSet() != null) ? UEGlobal.GetHostPackSet().GetItemNum(upgradeConfigByID.active_need_item_id) : 0);
			int active_need_item_num = upgradeConfigByID.active_need_item_num;
			if (num2 >= active_need_item_num && UEGlobal.GetHostTreasure() != null && UEGlobal.GetHostTreasure().CheckMoney(upgradeConfigByID.active_need_money))
			{
				return true;
			}
		}
		return false;
	}

	public static string GetWingStageString(uint stage)
	{
		if (stage == 0)
		{
			return UEGlobal.GetString("WING_STAGE");
		}
		return string.Format(UEGlobal.GetString("WING_LEVEL_DES"), stage);
	}
}
