using System.Collections.Generic;

public class UEHostVip
{
	public enum EXP_RATIO
	{
		BOUNTY_EXP_RATIO = 0,
		COMPENSATE_EXT_RATIO = 1
	}

	public int VipLevel { get; private set; }

	public int CashAdd { get; private set; }

	public int VipGiftReceived { get; private set; }

	public void UpdateInfo(byte level, int cash, int gift)
	{
		VipLevel = level;
		CashAdd = cash;
		VipGiftReceived = gift;
	}

	public static int GetFirstExpHaveAddition(EXP_RATIO type)
	{
		VIP_CONFIG vipConfig = UEDataUtil.GetVipConfig();
		if (vipConfig != null && vipConfig.level_conf != null)
		{
			for (int i = 0; i < vipConfig.level_conf.Length; i++)
			{
				switch (type)
				{
				case EXP_RATIO.BOUNTY_EXP_RATIO:
					if (vipConfig.level_conf[i].bounty_exp_ratio > 1f)
					{
						return i;
					}
					break;
				case EXP_RATIO.COMPENSATE_EXT_RATIO:
					if (vipConfig.level_conf[i].compensate_ext_ratio > 1f)
					{
						return i;
					}
					break;
				}
			}
		}
		return 0;
	}

	public static float GetExpAddition(EXP_RATIO type, int vipLevel)
	{
		VIP_CONFIG vipConfig = UEDataUtil.GetVipConfig();
		if (vipConfig != null && vipConfig.level_conf != null)
		{
			switch (type)
			{
			case EXP_RATIO.BOUNTY_EXP_RATIO:
				return vipConfig.level_conf[vipLevel].bounty_exp_ratio;
			case EXP_RATIO.COMPENSATE_EXT_RATIO:
				return vipConfig.level_conf[vipLevel].compensate_ext_ratio;
			}
		}
		return 1f;
	}

	public static string GetShowExpString(EXP_RATIO type)
	{
		int vipLevel = ((UEGlobal.GetVipInfo() != null) ? UEGlobal.GetVipInfo().VipLevel : 0);
		int firstExpHaveAddition = GetFirstExpHaveAddition(type);
		float num = 1f;
		num = ((!IsMyVipHaveExpAddtion(type)) ? GetExpAddition(type, firstExpHaveAddition) : GetExpAddition(type, vipLevel));
		return "+" + ((num - 1f) * 100f).ToString("0.#") + "%";
	}

	public static bool IsMyVipHaveExpAddtion(EXP_RATIO type)
	{
		int num = ((UEGlobal.GetVipInfo() != null) ? UEGlobal.GetVipInfo().VipLevel : 0);
		if (num >= GetFirstExpHaveAddition(type))
		{
			return true;
		}
		return false;
	}

	public static string GetVipIconName(int level)
	{
		int num = ((UEGlobal.GetVipInfo() != null) ? UEGlobal.GetVipInfo().VipLevel : 0);
		List<UIDataVip> lstVip = UIDataUtil.GetLstVip();
		if (num >= lstVip.Count)
		{
			return null;
		}
		return UIUtility.GetIconName((uint)lstVip[level].privilegeInfos[0].privilege_level);
	}
}
