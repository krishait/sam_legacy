using System;
using System.Collections.Generic;
using UEEngine;
using UEServantDef;

public class UEServantUitl
{
	public static float DefaultRateFactor = 1f;

	public static float MaxRateFactor()
	{
		SERVANT_REFINE_CONFIG servantRefineConfig = UEDataUtil.GetServantRefineConfig();
		if (servantRefineConfig != null)
		{
			return servantRefineConfig.quality_factor[servantRefineConfig.quality_factor.Length - 1];
		}
		return DefaultRateFactor;
	}

	public static float MinRateFactor()
	{
		SERVANT_REFINE_CONFIG servantRefineConfig = UEDataUtil.GetServantRefineConfig();
		if (servantRefineConfig != null)
		{
			return servantRefineConfig.quality_factor[0];
		}
		return DefaultRateFactor;
	}

	private static int FirstCompareInCollection(UEHostServant.ServantItem item1, UEHostServant.ServantItem item2)
	{
		if (item1 == null || item1.BaseConf == null || item2 == null || item2.BaseConf == null)
		{
			if (item1 == null || item1.BaseConf == null)
			{
				return -1;
			}
			if (item2 == null || item2.BaseConf == null)
			{
				return 1;
			}
			return 0;
		}
		if (item1.CanActive() && !item2.CanActive())
		{
			return -1;
		}
		if (!item1.CanActive() && item2.CanActive())
		{
			return 1;
		}
		if (item1.CanActive() && item2.CanActive())
		{
			return 0;
		}
		if (item1.CanUpgrade() && !item2.CanUpgrade())
		{
			return -1;
		}
		if (!item1.CanUpgrade() && item2.CanUpgrade())
		{
			return 1;
		}
		if (item1.CanUpgrade() && item2.CanUpgrade())
		{
			return 0;
		}
		if (item1.Actived && !item2.Actived)
		{
			return -1;
		}
		if (!item1.Actived && item2.Actived)
		{
			return 1;
		}
		return 0;
	}

	private static int FirstCompareInSummon(UEHostServant.ServantItem item1, UEHostServant.ServantItem item2)
	{
		if (item1 == null || item1.BaseConf == null || item2 == null || item2.BaseConf == null)
		{
			if (item1 == null || item1.BaseConf == null)
			{
				return -1;
			}
			if (item2 == null || item2.BaseConf == null)
			{
				return 1;
			}
			return 0;
		}
		if (item1.CanActive() && !item2.CanActive())
		{
			return -1;
		}
		if (!item1.CanActive() && item2.CanActive())
		{
			return 1;
		}
		if (item1.CanActive() && item2.CanActive())
		{
			return 0;
		}
		if (item1.Actived && !item2.Actived)
		{
			return -1;
		}
		if (!item1.Actived && item2.Actived)
		{
			return 1;
		}
		return 0;
	}

	private static int DefaultCampare(UEHostServant.ServantItem item1, UEHostServant.ServantItem item2)
	{
		if (item1.IsSummoned() && !item2.IsSummoned())
		{
			return -1;
		}
		if (!item1.IsSummoned() && item2.IsSummoned())
		{
			return 1;
		}
		if (item1.GetCurStoneCount() > item2.GetCurStoneCount())
		{
			return -1;
		}
		if (item1.GetCurStoneCount() < item2.GetCurStoneCount())
		{
			return 1;
		}
		int num = item1.GetShowStarNum() - item2.GetShowStarNum();
		if (num == 0)
		{
			int num2 = item1.BaseConf.req_level - item2.BaseConf.req_level;
			if (num2 == 0)
			{
				return 0;
			}
			return (num2 <= 0) ? 1 : (-1);
		}
		return (num <= 0) ? 1 : (-1);
	}

	public static int ServantItemDefaultCampare(UEHostServant.ServantItem item1, UEHostServant.ServantItem item2)
	{
		int num = FirstCompareInCollection(item1, item2);
		if (num != 0)
		{
			return num;
		}
		return DefaultCampare(item1, item2);
	}

	public static int ServantItemDefaultCampareForSummon(UEHostServant.ServantItem item1, UEHostServant.ServantItem item2)
	{
		int num = FirstCompareInSummon(item1, item2);
		if (num != 0)
		{
			return num;
		}
		return DefaultCampare(item1, item2);
	}

	private static int StarNumCampare(UEHostServant.ServantItem item1, UEHostServant.ServantItem item2)
	{
		int num = item1.GetShowStarNum() - item2.GetShowStarNum();
		if (num != 0)
		{
			return (num <= 0) ? 1 : (-1);
		}
		int num2 = item1.BaseConf.req_level - item2.BaseConf.req_level;
		if (num2 != 0)
		{
			return (num2 <= 0) ? 1 : (-1);
		}
		if (item1.GetCurStoneCount() > item2.GetCurStoneCount())
		{
			return -1;
		}
		if (item1.GetCurStoneCount() < item2.GetCurStoneCount())
		{
			return 1;
		}
		return 0;
	}

	public static int ServantItemStarNumCampare(UEHostServant.ServantItem item1, UEHostServant.ServantItem item2)
	{
		int num = FirstCompareInCollection(item1, item2);
		if (num != 0)
		{
			return num;
		}
		return StarNumCampare(item1, item2);
	}

	public static int ServantItemStarNumCampareForSummon(UEHostServant.ServantItem item1, UEHostServant.ServantItem item2)
	{
		int num = FirstCompareInSummon(item1, item2);
		if (num != 0)
		{
			return num;
		}
		return StarNumCampare(item1, item2);
	}

	private static int FightPowerCampare(UEHostServant.ServantItem item1, UEHostServant.ServantItem item2)
	{
		int num = item1.GetShowFightPower() - item2.GetShowFightPower();
		if (num == 0)
		{
			int num2 = item1.BaseConf.req_level - item2.BaseConf.req_level;
			if (num2 == 0)
			{
				return 0;
			}
			return (num2 <= 0) ? 1 : (-1);
		}
		return (num <= 0) ? 1 : (-1);
	}

	public static int ServantItemFightPowerCampare(UEHostServant.ServantItem item1, UEHostServant.ServantItem item2)
	{
		int num = FirstCompareInCollection(item1, item2);
		if (num != 0)
		{
			return num;
		}
		return FightPowerCampare(item1, item2);
	}

	public static int ServantItemFightPowerCampareForSummon(UEHostServant.ServantItem item1, UEHostServant.ServantItem item2)
	{
		int num = FirstCompareInSummon(item1, item2);
		if (num != 0)
		{
			return num;
		}
		return FightPowerCampare(item1, item2);
	}

	private static int AttackCampare(UEHostServant.ServantItem item1, UEHostServant.ServantItem item2)
	{
		int num = item1.GetShowAttack() - item2.GetShowAttack();
		if (num == 0)
		{
			int num2 = item1.BaseConf.req_level - item2.BaseConf.req_level;
			if (num2 == 0)
			{
				return 0;
			}
			return (num2 <= 0) ? 1 : (-1);
		}
		return (num <= 0) ? 1 : (-1);
	}

	public static int ServantItemAttackCampare(UEHostServant.ServantItem item1, UEHostServant.ServantItem item2)
	{
		int num = FirstCompareInCollection(item1, item2);
		if (num != 0)
		{
			return num;
		}
		return AttackCampare(item1, item2);
	}

	public static int ServantItemAttackCampareForSummon(UEHostServant.ServantItem item1, UEHostServant.ServantItem item2)
	{
		int num = FirstCompareInSummon(item1, item2);
		if (num != 0)
		{
			return num;
		}
		return AttackCampare(item1, item2);
	}

	public static int DefenceCampare(UEHostServant.ServantItem item1, UEHostServant.ServantItem item2)
	{
		int num = item1.GetShowDefence() - item2.GetShowDefence();
		if (num == 0)
		{
			int num2 = item1.BaseConf.req_level - item2.BaseConf.req_level;
			if (num2 == 0)
			{
				return 0;
			}
			return (num2 <= 0) ? 1 : (-1);
		}
		return (num <= 0) ? 1 : (-1);
	}

	public static int ServantItemDefenceCampare(UEHostServant.ServantItem item1, UEHostServant.ServantItem item2)
	{
		int num = FirstCompareInCollection(item1, item2);
		if (num != 0)
		{
			return num;
		}
		return DefenceCampare(item1, item2);
	}

	public static int ServantItemDefenceCampareForSummon(UEHostServant.ServantItem item1, UEHostServant.ServantItem item2)
	{
		int num = FirstCompareInSummon(item1, item2);
		if (num != 0)
		{
			return num;
		}
		return DefenceCampare(item1, item2);
	}

	public static int HPCampare(UEHostServant.ServantItem item1, UEHostServant.ServantItem item2)
	{
		int num = item1.GetShowHP() - item2.GetShowHP();
		if (num == 0)
		{
			int num2 = item1.BaseConf.req_level - item2.BaseConf.req_level;
			if (num2 == 0)
			{
				return 0;
			}
			return (num2 <= 0) ? 1 : (-1);
		}
		return (num <= 0) ? 1 : (-1);
	}

	public static int ServantItemHPCampare(UEHostServant.ServantItem item1, UEHostServant.ServantItem item2)
	{
		int num = FirstCompareInCollection(item1, item2);
		if (num != 0)
		{
			return num;
		}
		return HPCampare(item1, item2);
	}

	public static int ServantItemHPCampareForSummon(UEHostServant.ServantItem item1, UEHostServant.ServantItem item2)
	{
		int num = FirstCompareInSummon(item1, item2);
		if (num != 0)
		{
			return num;
		}
		return HPCampare(item1, item2);
	}

	public static int GetServantItemFightPower(int skillFightPower, int attack, int defense, int hp)
	{
		int num = UEMathUtil.Ceil((float)attack * 5f + (float)defense * 15f + (float)hp * 0.3f);
		return skillFightPower + num;
	}

	public static int GetServantItemProp(int initValue, float factor, float rate, int level, int star)
	{
		float f = factor * rate * (float)(level - 1) * GetStarCoefficient(star);
		return initValue + UEMathUtil.Floor(f);
	}

	public static float GetStarCoefficient(int star)
	{
		SERVANT_COMMNON_CONFIG servantCommonConfig = UEDataUtil.GetServantCommonConfig();
		float result = 0f;
		if (servantCommonConfig != null && servantCommonConfig.star_conf != null)
		{
			int num = star - 1;
			if (num >= 0 && num < servantCommonConfig.star_conf.Length)
			{
				result = servantCommonConfig.star_conf[star - 1].coefficient;
			}
		}
		return result;
	}

	public static int GetServantItemSkillPoint(int initPoint, int starNum)
	{
		return (int)((float)initPoint * GetStarCoefficient(starNum));
	}

	public static bool CheckCanActiveServant()
	{
		if (UEGlobal.GetHostServant() == null)
		{
			return false;
		}
		List<UEHostServant.ServantItem> canActiveServants = UEGlobal.GetHostServant().GetCanActiveServants();
		if (canActiveServants == null)
		{
			return false;
		}
		return canActiveServants.Count > 0;
	}

	public static bool CheckCanUpgradeServant()
	{
		if (UEGlobal.GetHostServant() == null)
		{
			return false;
		}
		List<UEHostServant.ServantItem> canUpgradeServants = UEGlobal.GetHostServant().GetCanUpgradeServants();
		if (canUpgradeServants == null)
		{
			return false;
		}
		return canUpgradeServants.Count > 0;
	}

	public static void GetDesc(int idSkill, int level, out string useDesc, out string compDesc, out string name)
	{
		useDesc = string.Empty;
		compDesc = string.Empty;
		name = string.Empty;
		UIDataServantSkill uIDataServantSkill = null;
		List<UIDataServantSkill> lstServantSkill = UIDataUtil.GetLstServantSkill();
		for (int i = 0; i < lstServantSkill.Count; i++)
		{
			if (lstServantSkill[i].tid == idSkill)
			{
				uIDataServantSkill = lstServantSkill[i];
				break;
			}
		}
		if (uIDataServantSkill != null)
		{
			name = uIDataServantSkill.name;
			string exp = "0";
			if (uIDataServantSkill.descNum != null)
			{
				exp = uIDataServantSkill.descNum.Replace("level", level.ToString());
			}
			string exp2 = "0";
			if (uIDataServantSkill.compDescNum != null)
			{
				exp2 = uIDataServantSkill.compDescNum.Replace("level", level.ToString());
			}
			ExpressionTool.ExprResult exprResult = ExpressionTool.Compute(exp);
			ExpressionTool.ExprResult exprResult2 = ExpressionTool.Compute(exp2);
			try
			{
				useDesc = string.Format(uIDataServantSkill.useDesc, exprResult.num.ToString("0.##"));
				compDesc = string.Format(uIDataServantSkill.compDesc, exprResult2.num.ToString("0.##"));
			}
			catch (Exception ex)
			{
				UELogMan.LogError("Format skill desc error : " + uIDataServantSkill.useDesc + " or " + uIDataServantSkill.compDesc + "," + ex.ToString());
			}
		}
	}

	public static int GetServantExpStoneCount(ExpStoneType type)
	{
		if (UEGlobal.GetHostPackSet() != null)
		{
			return UEGlobal.GetHostPackSet().GetItemNum(GetServantExpStoneID(type));
		}
		return 0;
	}

	public static uint GetServantExpStoneID(ExpStoneType type)
	{
		SERVANT_COMMNON_CONFIG servantCommonConfig = UEDataUtil.GetServantCommonConfig();
		if (servantCommonConfig != null)
		{
			switch (type)
			{
			case ExpStoneType.Stone1:
				return servantCommonConfig.servant_exp_stone_id1;
			case ExpStoneType.Stone2:
				return servantCommonConfig.servant_exp_stone_id2;
			case ExpStoneType.Stone3:
				return servantCommonConfig.servant_exp_stone_id3;
			}
		}
		return 0u;
	}

	public static void CheckUnlockServantShape(uint servantID)
	{
		if (UEGlobal.GetHostServant() == null)
		{
			return;
		}
		List<UIDataServantShape> profServantShapes = UEGlobal.GetHostServant().GetProfServantShapes();
		for (int i = 0; i < profServantShapes.Count; i++)
		{
			if (UEGlobal.GetHostServant().IsShapeRequireServant(profServantShapes[i].tid, servantID) && UEGlobal.GetHostServant().CanUnlockServantShape(profServantShapes[i].tid) && UEGlobal.GetQuickActionMan() != null)
			{
				UEGlobal.GetQuickActionMan().AddNewAction(UEQuickActionMan.ActionType.UNLOCK_SERVANT_ACTIVE_SKILL, profServantShapes[i].tid);
			}
		}
	}

	public static int GetAddExp(ExpStoneType type)
	{
		DATA_TYPE dt;
		MINION_MATERIAL_ESSENCE mINION_MATERIAL_ESSENCE = UEGlobal.GetDataMan().GetData(GetServantExpStoneID(type), ID_SPACE.ID_SPACE_ESSENCE, out dt) as MINION_MATERIAL_ESSENCE;
		if (mINION_MATERIAL_ESSENCE != null)
		{
			return mINION_MATERIAL_ESSENCE.material_param;
		}
		return 0;
	}

	public static int GetSkillLevel(int starNum)
	{
		if (UEDataUtil.GetServantCommonConfig() != null)
		{
			int num = starNum - 1;
			float[] skill_star_scale = UEDataUtil.GetServantCommonConfig().skill_star_scale;
			if (num >= 0 && num < skill_star_scale.Length)
			{
				return (int)skill_star_scale[num];
			}
		}
		return 0;
	}

	public static bool CheckCanInlayServantEquip()
	{
		if (UEGlobal.GetHostServant() == null)
		{
			return false;
		}
		UEHostServant.ServantItem[] summonServants = UEGlobal.GetHostServant().GetSummonServants();
		if (summonServants == null)
		{
			return false;
		}
		for (int i = 0; i < summonServants.Length; i++)
		{
			if (summonServants[i] != null && summonServants[i].GetInitAssistSkill() != null && summonServants[i].CheckCanInlay(i))
			{
				return true;
			}
		}
		return false;
	}

	public static bool CheckCanUpgradeServantEquip()
	{
		if (UEGlobal.GetHostServant() == null)
		{
			return false;
		}
		UEHostServant.ServantItem[] summonServants = UEGlobal.GetHostServant().GetSummonServants();
		if (summonServants == null)
		{
			return false;
		}
		for (int i = 0; i < summonServants.Length; i++)
		{
			if (summonServants[i] != null && summonServants[i].GetInitAssistSkill() != null && summonServants[i].CheckCanUpgradeEquip(i))
			{
				return true;
			}
		}
		return false;
	}
}
