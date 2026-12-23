using GNET.Rpcdata;
using UEPlayerDef;
using UnityEngine;

public class UEHostMarry
{
	public enum REMOVE_ENGAGE_TYPE
	{
		ENGAGE_SPONSOR = 0,
		ENGAGE_SPONSOR_RECOVER = 1,
		ENGAGE_CONFIRM = 2
	}

	public CoupleMember CoupleInfo;

	private UEHostPlayer mHostPlayer;

	private MARRIED_CONFIG mMarryConfig;

	public string GetHostWedTypeName()
	{
		if (CoupleInfo != null && CoupleInfo.wedding_index == 0)
		{
			return UEGlobal.GetString("MARRY_WEDDING_LOW");
		}
		if (CoupleInfo != null && CoupleInfo.wedding_index == 1)
		{
			return UEGlobal.GetString("MARRY_WEDDING_HIGHT");
		}
		return UEGlobal.GetString("MARRY_WEDDING_NO");
	}

	public bool CanDoMarryOp(bool showNotify = true)
	{
		if (UEGlobal.IsServerCentral())
		{
			if (showNotify)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("ARENA_FORBID"));
			}
			return false;
		}
		if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			if (showNotify)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_OP_FORBID"));
			}
			return false;
		}
		return true;
	}

	public bool CanShowEngaged(long targetId, bool showNotify = false)
	{
		MARRIED_CONFIG marryConfig = UEDataUtil.GetMarryConfig();
		if (marryConfig == null)
		{
			return false;
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return false;
		}
		if (hostPlayer.MarriageState != MARRIAGE_STATE.SINGLE)
		{
			if (showNotify)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("ENGAGE_ERRO_MARRY_STATE"));
			}
			return false;
		}
		if (hostPlayer.Level < marryConfig.engage_role_lv)
		{
			if (showNotify)
			{
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("ENGAGE_ERRO_NO_ROLE_LV"), marryConfig.engage_role_lv));
			}
			return false;
		}
		UEElsePlayer elsePlayer = UEGlobal.GetElsePlayer(targetId);
		if (elsePlayer == null)
		{
			if (showNotify)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("ENGAGE_ERRO_NO_TARGET"));
			}
			return false;
		}
		if (elsePlayer.MarriageState == MARRIAGE_STATE.ENGAGEMENT || elsePlayer.MarriageState == MARRIAGE_STATE.REMOVE_ENGAGED)
		{
			if (showNotify)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("ENGAGE_ERRO_TARGET_ENGAGE"));
			}
			return false;
		}
		if (elsePlayer.MarriageState == MARRIAGE_STATE.MARRIED || elsePlayer.MarriageState == MARRIAGE_STATE.INDIVORCE)
		{
			if (showNotify)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("ENGAGE_ERRO_TARGET_MARRY"));
			}
			return false;
		}
		if (!CheckEngageItem())
		{
			if (showNotify)
			{
				string itemName = UEDataUtil.GetItemName((uint)marryConfig.engage_item_id);
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("ENGAGE_ERRO_NO_ITEM"), itemName));
			}
			return false;
		}
		return true;
	}

	public bool CanEngaged(long targetId, bool showNotify = false)
	{
		MARRIED_CONFIG marryConfig = UEDataUtil.GetMarryConfig();
		if (marryConfig == null)
		{
			return false;
		}
		if (!CanShowEngaged(targetId, showNotify))
		{
			return false;
		}
		return true;
	}

	public bool CheckEngageItem()
	{
		MARRIED_CONFIG marryConfig = UEDataUtil.GetMarryConfig();
		if (marryConfig == null)
		{
			return false;
		}
		if (marryConfig.engage_item_id > 0)
		{
			UEHostPackSet hostPackSet = UEGlobal.GetHostPackSet();
			int num = ((hostPackSet != null) ? hostPackSet.GetItemNum((uint)marryConfig.engage_item_id) : 0);
			if (num < marryConfig.engage_item_num)
			{
				return false;
			}
		}
		return true;
	}

	public void GetMarrySection(int lv, ref int min, ref int max)
	{
		MARRIED_CONFIG marryConfig = UEDataUtil.GetMarryConfig();
		if (marryConfig != null)
		{
			int num = lv - 1;
			if (num >= 0 && num < marryConfig.marryStages.Length)
			{
				min = marryConfig.marryStages[num].min;
				max = marryConfig.marryStages[num].max;
			}
		}
	}

	public int GetCurMarryRepu()
	{
		if (CoupleInfo != null)
		{
			return CoupleInfo.intimacy;
		}
		return 0;
	}

	public int GetCurMarryLv()
	{
		MARRIED_CONFIG marryConfig = UEDataUtil.GetMarryConfig();
		if (marryConfig != null)
		{
			int curMarryRepu = GetCurMarryRepu();
			for (int i = 0; i < marryConfig.marryStages.Length; i++)
			{
				if (curMarryRepu >= marryConfig.marryStages[i].min && curMarryRepu <= marryConfig.marryStages[i].max)
				{
					return i + 1;
				}
			}
			return GetMaxMarryLv();
		}
		return 0;
	}

	public int GetMaxMarryLv()
	{
		MARRIED_CONFIG marryConfig = UEDataUtil.GetMarryConfig();
		if (marryConfig != null)
		{
			int num = 0;
			for (int i = 0; i < marryConfig.marryStages.Length; i++)
			{
				if (marryConfig.marryStages[i].max > 0)
				{
					num++;
				}
			}
			return num;
		}
		return 0;
	}

	public void GetMarryStarPos(ref int mapId, ref Vector3 pos)
	{
		MARRIED_CONFIG marryConfig = UEDataUtil.GetMarryConfig();
		UETaskMan taskMan = UEGlobal.GetTaskMan();
		if (marryConfig != null && taskMan != null)
		{
			UETaskDef.UETask taskTempByID = taskMan.GetTaskTempByID((uint)marryConfig.marry_task_id);
			mapId = taskTempByID.navParam.mapID;
			pos = taskTempByID.navParam.pos.pos;
		}
	}

	public void Tick(uint delTime)
	{
		if (mHostPlayer == null)
		{
			mHostPlayer = UEGlobal.GetHostPlayer();
		}
		if (mMarryConfig == null)
		{
			mMarryConfig = UEDataUtil.GetMarryConfig();
		}
		if (mHostPlayer == null || mMarryConfig == null)
		{
			return;
		}
		bool flag = false;
		if (mHostPlayer.MarriageState == MARRIAGE_STATE.ENGAGEMENT || mHostPlayer.MarriageState == MARRIAGE_STATE.REMOVE_ENGAGED)
		{
			UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
			if (hostTaskMan != null)
			{
				UETaskDef.ActiveTask activeTaskByID = hostTaskMan.GetActiveTaskByID((uint)mMarryConfig.marry_task_id);
				if (activeTaskByID != null)
				{
					flag = true;
				}
			}
		}
		UEHostMarry hostMerry = UEGlobal.GetHostMerry();
		if (hostMerry != null && !hostMerry.CanDoMarryOp(false))
		{
			flag = false;
		}
		if (flag)
		{
			UEGlobal.GetUIMan().OpenDialog<DlgMarriageWeddingPush>();
		}
		else
		{
			UEGlobal.GetUIMan().CloseDialog<DlgMarriageWeddingPush>();
		}
	}

	public bool CanMarry(bool ShowNotify)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		MARRIED_CONFIG marryConfig = UEDataUtil.GetMarryConfig();
		if (hostPlayer == null || marryConfig == null)
		{
			return false;
		}
		if (hostPlayer.SkinID != (uint)marryConfig.marry_dressId)
		{
			if (ShowNotify)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("MARRY_ACTIVE_DRESS"));
			}
			return false;
		}
		return true;
	}

	public string GetSpouseName()
	{
		long hostPlayerID = UEGlobal.GetHostPlayerID();
		if (CoupleInfo != null && CoupleInfo.marry_status != 0)
		{
			if (CoupleInfo.wife == hostPlayerID)
			{
				return CoupleInfo.husband_name.getString("UNICODE");
			}
			if (CoupleInfo.husband == hostPlayerID)
			{
				return CoupleInfo.wife_name.getString("UNICODE");
			}
		}
		return string.Empty;
	}

	public int GetCurMarryTransProgressSec()
	{
		MARRIED_CONFIG marryConfig = UEDataUtil.GetMarryConfig();
		if (marryConfig == null)
		{
			return 0;
		}
		int curMarryLv = GetCurMarryLv();
		if (curMarryLv <= 0 || curMarryLv > marryConfig.stages.Length)
		{
			return 0;
		}
		return marryConfig.stages[curMarryLv - 1].arrive_progress_sec;
	}
}
