using System.Collections.Generic;

public class UnlockHorInfo
{
	private int mHorcruxStage;

	private HORCRUX_STAGE_CONFIG mStageConfig;

	private List<UEHostHorcrux.ATTR_OPEN_INFO> mAttrOpenInfo;

	public uint HorcruxId;

	public byte[] HorcruxStars;

	public float breakPro;

	public uint BreakTimeStamp;

	public int HorcruxStage
	{
		get
		{
			return mHorcruxStage;
		}
		set
		{
			mHorcruxStage = value;
			mStageConfig = null;
		}
	}

	public UnlockHorInfo(uint tid)
	{
		HorcruxId = tid;
		HorcruxStage = 1;
		breakPro = 0f;
		HorcruxStars = new byte[8];
	}

	public HORCRUX_STAGE_CONFIG GetStageConfig()
	{
		if (mStageConfig == null)
		{
			mStageConfig = UEHostHorcrux.GetHorcruxStageConfig(HorcruxId, mHorcruxStage);
		}
		return mStageConfig;
	}

	public UEHostHorcrux.HorcruxStageType GetStageType()
	{
		UEHostHorcrux.HorcruxStageType result = UEHostHorcrux.HorcruxStageType.Upgrade;
		HORCRUX_STAGE_CONFIG stageConfig = GetStageConfig();
		if (stageConfig != null)
		{
			bool flag = true;
			for (int i = 0; i < stageConfig.atr_items.Length; i++)
			{
				if (stageConfig.atr_items[i].is_open && i < HorcruxStars.Length && HorcruxStars[i] < stageConfig.atr_items[i].upper_limit)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				result = ((!stageConfig.can_break) ? UEHostHorcrux.HorcruxStageType.Max : UEHostHorcrux.HorcruxStageType.Break);
			}
		}
		return result;
	}

	public bool CheckUpgrade(bool showNotify = false)
	{
		HORCRUX_STAGE_CONFIG stageConfig = GetStageConfig();
		if (stageConfig == null)
		{
			return false;
		}
		if (GetStageType() != UEHostHorcrux.HorcruxStageType.Upgrade)
		{
			return false;
		}
		if (stageConfig == null)
		{
			return false;
		}
		UEHostPackSet hostPackSet = UEGlobal.GetHostPackSet();
		if (hostPackSet == null)
		{
			return false;
		}
		if (hostPackSet.GetItemNum(stageConfig.up_need_item_id) < stageConfig.up_need_item_num)
		{
			if (showNotify)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("HORCRUX_UPGRADE_ERR_ITEM"));
			}
			return false;
		}
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (!hostTreasure.CheckMoney(stageConfig.up_need_glod, showNotify))
		{
			return false;
		}
		return true;
	}

	public bool CheckBreak(bool showNotify = false)
	{
		HORCRUX_STAGE_CONFIG stageConfig = GetStageConfig();
		if (stageConfig == null)
		{
			return false;
		}
		if (!stageConfig.can_break)
		{
			return false;
		}
		if (GetStageType() != UEHostHorcrux.HorcruxStageType.Break)
		{
			return false;
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return false;
		}
		if (stageConfig.break_next_req_level > hostPlayer.Level)
		{
			if (showNotify)
			{
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("HORCRUX_BREAK_ERRO_LV"), stageConfig.break_next_req_level));
			}
			return false;
		}
		if (stageConfig.break_next_req_power > hostPlayer.FightPower)
		{
			if (showNotify)
			{
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("HORCRUX_BREAK_ERRO_POWER"), stageConfig.break_next_req_power));
			}
			return false;
		}
		UEHostPackSet hostPackSet = UEGlobal.GetHostPackSet();
		if (hostPackSet == null)
		{
			return false;
		}
		if (hostPackSet.GetItemNum(stageConfig.break_next_need_item_id) < stageConfig.break_next_need_item_num)
		{
			if (showNotify)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("HORCRUX_BREAK_ERRO_ITEM"));
			}
			return false;
		}
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (!hostTreasure.CheckMoney(stageConfig.break_next_need_money, showNotify))
		{
			return false;
		}
		return true;
	}

	public List<UEHostHorcrux.ATTR_OPEN_INFO> GetAttrOpenInfo()
	{
		if (mAttrOpenInfo == null)
		{
			mAttrOpenInfo = UEHostHorcrux.GetHorcruxAttrOpenInfo(HorcruxId);
		}
		return mAttrOpenInfo;
	}

	public bool CanActive()
	{
		if (HorcruxStage >= UEHostHorcrux.GetHorcruxConfig(HorcruxId).activeStage)
		{
			return true;
		}
		return false;
	}
}
