using System.Collections.Generic;
using GNET;
using UEEngine;
using UEServantDef;

public class UEGSCmdServant
{
	public static int On_GSCmd_PLAYER_CHANGE_SERVANT_SHAPE(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerChangeServantShape uEGSS2CPlayerChangeServantShape = gsCmd as UEGSS2CPlayerChangeServantShape;
		UEPlayer player = UEGlobal.GetPlayer(uEGSS2CPlayerChangeServantShape.playerID);
		if (player != null)
		{
			player.SetServant(uEGSS2CPlayerChangeServantShape.servantShapeID);
		}
		DlgServantShape dialog = UEGlobal.GetUIMan().GetDialog<DlgServantShape>();
		if (dialog != null)
		{
			dialog.UpdateView();
		}
		return 0;
	}

	public static int On_GSCmd_SERVANT_DATA(UEGSCmd gsCmd)
	{
		UEGSS2CServantData uEGSS2CServantData = gsCmd as UEGSS2CServantData;
		UEHostServant hostServant = UEGlobal.GetHostServant();
		if (hostServant == null)
		{
			return 0;
		}
		hostServant.SummonLocationNum = uEGSS2CServantData.summon_location_num;
		for (int i = 0; i < uEGSS2CServantData.servant_count; i++)
		{
			InfoServant infoServant = uEGSS2CServantData.servant[i];
			if (infoServant == null)
			{
				continue;
			}
			UEHostServant.ServantItem servantItem = hostServant.GetServantItem(infoServant.tid);
			if (servantItem != null)
			{
				servantItem.Actived = true;
				servantItem.StarNum = infoServant.star_num;
				servantItem.Level = infoServant.level;
				servantItem.Exp = infoServant.exp;
				servantItem.FightPower = infoServant.fight_power;
				servantItem.Attack = infoServant.attack;
				servantItem.Defence = infoServant.defence;
				servantItem.HP = infoServant.hp;
				servantItem.AttackFactor = infoServant.attack_factor;
				servantItem.HpFactor = infoServant.hp_factor;
				servantItem.DefenceFactor = infoServant.defense_factor;
				for (int j = 0; j < infoServant.skill_num; j++)
				{
					servantItem.SetSkillPoint(infoServant.skill_point[j].skill, infoServant.skill_point[j].point);
				}
				for (int k = 0; k < infoServant.servant_equips.Length; k++)
				{
					servantItem.Equips[k] = infoServant.servant_equips[k];
				}
			}
		}
		for (int l = 0; l < uEGSS2CServantData.shape_count; l++)
		{
			hostServant.ActiveServantShape(uEGSS2CServantData.active_shape[l]);
		}
		for (int m = 0; m < uEGSS2CServantData.summon_count; m++)
		{
			hostServant.SummonServant(uEGSS2CServantData.summon_info[m].tid, uEGSS2CServantData.summon_info[m].location);
		}
		return 0;
	}

	public static int On_GSCmd_SERVANT_INFO_CHANGE(UEGSCmd gsCmd)
	{
		UEGSS2CServantInfoChange uEGSS2CServantInfoChange = gsCmd as UEGSS2CServantInfoChange;
		UEHostServant hostServant = UEGlobal.GetHostServant();
		if (hostServant == null)
		{
			return 0;
		}
		InfoServant servant = uEGSS2CServantInfoChange.servant;
		if (servant == null)
		{
			return 0;
		}
		bool flag = false;
		UEHostServant.ServantItem servantItem = hostServant.GetServantItem(servant.tid);
		if (servantItem != null)
		{
			flag = servantItem.Level < servant.level;
			servantItem.Actived = true;
			servantItem.StarNum = servant.star_num;
			servantItem.Level = servant.level;
			servantItem.Exp = servant.exp;
			servantItem.FightPower = servant.fight_power;
			servantItem.Attack = servant.attack;
			servantItem.Defence = servant.defence;
			servantItem.HP = servant.hp;
			servantItem.AttackFactor = servant.attack_factor;
			servantItem.HpFactor = servant.hp_factor;
			servantItem.DefenceFactor = servant.defense_factor;
			for (int i = 0; i < servant.skill_num; i++)
			{
				servantItem.SetSkillPoint(servant.skill_point[i].skill, servant.skill_point[i].point);
			}
			servantItem.Equips = servant.servant_equips;
		}
		DlgServantInfo dialog = UEGlobal.GetUIMan().GetDialog<DlgServantInfo>();
		if (dialog != null)
		{
			dialog.UpdateView(false);
		}
		DlgServantCollection dialog2 = UEGlobal.GetUIMan().GetDialog<DlgServantCollection>();
		if (dialog2 != null)
		{
			dialog2.UpdateView();
		}
		DlgServantExpStone dialog3 = UEGlobal.GetUIMan().GetDialog<DlgServantExpStone>();
		if (dialog3 != null)
		{
			dialog3.UpdateItem(servantItem);
		}
		if (flag)
		{
			if (UEGlobal.GetHostPlayer() != null && UEGlobal.GetHostPlayer().Servant != null)
			{
				UEGlobal.GetHostPlayer().Servant.OnServantLevelUpgrade();
			}
			if (dialog3 != null)
			{
				dialog3.ShowAddExpResult(servant.tid, true);
			}
		}
		return 0;
	}

	public static int On_GSCmd_SERVANT_GAIN_EXP(UEGSCmd gsCmd)
	{
		UEGSS2CServantGainExp uEGSS2CServantGainExp = gsCmd as UEGSS2CServantGainExp;
		UEHostServant hostServant = UEGlobal.GetHostServant();
		if (hostServant == null)
		{
			return 0;
		}
		List<uint> list = new List<uint>();
		if (uEGSS2CServantGainExp.tid != 0)
		{
			UEHostServant.ServantItem servantItem = hostServant.GetServantItem(uEGSS2CServantGainExp.tid);
			if (servantItem == null)
			{
				UELogMan.LogError("ServantGainExp, cannot find servant: " + uEGSS2CServantGainExp.tid);
				return 0;
			}
			servantItem.Exp += uEGSS2CServantGainExp.exp_add;
			list.Add(servantItem.GetID());
		}
		else
		{
			for (int i = 0; i < hostServant.ArrSummonedServant.Length; i++)
			{
				UEHostServant.ServantItem servantItem2 = hostServant.ArrSummonedServant[i];
				if (servantItem2 != null)
				{
					servantItem2.Exp += uEGSS2CServantGainExp.exp_add;
					list.Add(servantItem2.GetID());
				}
			}
		}
		DlgServantInfo dialog = UEGlobal.GetUIMan().GetDialog<DlgServantInfo>();
		if (dialog != null && dialog.Item != null)
		{
			for (int j = 0; j < list.Count; j++)
			{
				if (dialog.Item.GetID() == list[j])
				{
					dialog.UpdateView(false);
				}
			}
		}
		DlgServantCollection dialog2 = UEGlobal.GetUIMan().GetDialog<DlgServantCollection>();
		if (dialog2 != null)
		{
			dialog2.UpdateView();
		}
		DlgServantExpStone dialog3 = UEGlobal.GetUIMan().GetDialog<DlgServantExpStone>();
		if (dialog3 != null)
		{
			if (uEGSS2CServantGainExp.tid != 0)
			{
				dialog3.UpdateView();
				for (int k = 0; k < list.Count; k++)
				{
					dialog3.ShowAddExpResult(list[k], false);
				}
			}
			dialog3.UpdateItemExp(uEGSS2CServantGainExp.tid);
		}
		return 0;
	}

	public static int On_GSCmd_SERVANT_PACKBACK(UEGSCmd gsCmd)
	{
		UEGSS2CServantPayback uEGSS2CServantPayback = gsCmd as UEGSS2CServantPayback;
		return 0;
	}

	public static int On_GSCmd_SERVANT_UNLOCK_SUMMON_LOCATION_RE(UEGSCmd gsCmd)
	{
		UEGSS2CServantUnlockSummonLocationRe uEGSS2CServantUnlockSummonLocationRe = gsCmd as UEGSS2CServantUnlockSummonLocationRe;
		UEHostServant hostServant = UEGlobal.GetHostServant();
		if (hostServant == null)
		{
			return 0;
		}
		GS_ERROR ret = (GS_ERROR)uEGSS2CServantUnlockSummonLocationRe.ret;
		if (ret != GS_ERROR.ERR_SUCCESS)
		{
			UEGlobal.NotifyGSError(ret);
			return 0;
		}
		hostServant.SummonLocationNum = uEGSS2CServantUnlockSummonLocationRe.location_num;
		DlgServantSummonSlot dialog = UEGlobal.GetUIMan().GetDialog<DlgServantSummonSlot>();
		if (dialog != null)
		{
			dialog.UpdateView();
		}
		UEGlobal.ShowNotify(UEGlobal.GetString("SERVANT_GET_NEW_SUMMON_SLOT"), DlgTipMan.MessageType.SUCCES);
		return 0;
	}

	public static int On_GSCmd_SERVANT_SUMMON_RE(UEGSCmd gsCmd)
	{
		UEGSS2CServantSummonRe uEGSS2CServantSummonRe = gsCmd as UEGSS2CServantSummonRe;
		UEHostServant hostServant = UEGlobal.GetHostServant();
		if (hostServant == null)
		{
			return 0;
		}
		GS_ERROR ret = (GS_ERROR)uEGSS2CServantSummonRe.ret;
		if (ret != GS_ERROR.ERR_SUCCESS)
		{
			UEGlobal.NotifyGSError(ret);
			return 0;
		}
		for (int i = 0; i < uEGSS2CServantSummonRe.count; i++)
		{
			hostServant.SummonServant(uEGSS2CServantSummonRe.summon_info[i].tid, uEGSS2CServantSummonRe.summon_info[i].location);
		}
		DlgServantMain dialog = UEGlobal.GetUIMan().GetDialog<DlgServantMain>();
		if (dialog != null)
		{
			dialog.UpdateView();
		}
		DlgServantCollection dialog2 = UEGlobal.GetUIMan().GetDialog<DlgServantCollection>();
		if (dialog2 != null)
		{
			dialog2.UpdateView(false, false);
			dialog2.UpdateSummonView();
		}
		return 0;
	}

	public static int On_GSCmd_SERVANT_UNLOCK_SHAPE(UEGSCmd gsCmd)
	{
		UEGSS2CServantUnlockShape uEGSS2CServantUnlockShape = gsCmd as UEGSS2CServantUnlockShape;
		UEHostServant hostServant = UEGlobal.GetHostServant();
		if (hostServant == null)
		{
			return 0;
		}
		hostServant.ActiveServantShape(uEGSS2CServantUnlockShape.shape_id);
		DlgServantShape dialog = UEGlobal.GetUIMan().GetDialog<DlgServantShape>();
		if (dialog != null)
		{
			dialog.UpdateView();
		}
		UEGlobal.ShowNotify(UEGlobal.GetString("SERVANT_UNLOCK_FATE"), DlgTipMan.MessageType.SPECIAL);
		return 0;
	}

	public static int On_GSCmd_SERVANT_UPGRADE_RE(UEGSCmd gsCmd)
	{
		UEGSS2CServantUpgradeRe uEGSS2CServantUpgradeRe = gsCmd as UEGSS2CServantUpgradeRe;
		UEHostServant hostServant = UEGlobal.GetHostServant();
		if (hostServant == null)
		{
			return 0;
		}
		GS_ERROR ret = (GS_ERROR)uEGSS2CServantUpgradeRe.ret;
		if (ret != GS_ERROR.ERR_SUCCESS)
		{
			UEGlobal.NotifyGSError(ret);
			return 0;
		}
		UEHostServant.ServantItem servantItem = hostServant.GetServantItem(uEGSS2CServantUpgradeRe.tid);
		if (servantItem != null)
		{
			if (servantItem.Actived)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("SERVANT_UPGRADE_SUCCESS"), DlgTipMan.MessageType.SPECIAL);
			}
			else
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("SERVANT_ACTIVE_SUCCESS"), DlgTipMan.MessageType.SPECIAL);
				if (UEGlobal.GetHostServant() != null && UEGlobal.GetHostServant().GetServantItem(uEGSS2CServantUpgradeRe.tid) != null)
				{
					UEGrowthyMan.SendUserItemInfo(GROWTHY_USERITEM_CLASS.PET, GROWTHY_USERITEM_STATETYPE.OWN, uEGSS2CServantUpgradeRe.tid.ToString(), UEGlobal.GetHostServant().GetServantItem(uEGSS2CServantUpgradeRe.tid).Level.ToString());
				}
			}
		}
		hostServant.SetServantStarNum(uEGSS2CServantUpgradeRe.tid, uEGSS2CServantUpgradeRe.star_num);
		DlgServantInfo dialog = UEGlobal.GetUIMan().GetDialog<DlgServantInfo>();
		if (dialog != null)
		{
			dialog.UpdateView(uEGSS2CServantUpgradeRe.tid);
		}
		DlgServantCollection dialog2 = UEGlobal.GetUIMan().GetDialog<DlgServantCollection>();
		if (dialog2 != null)
		{
			dialog2.UpdateView();
		}
		UEServantUitl.CheckUnlockServantShape(uEGSS2CServantUpgradeRe.tid);
		return 0;
	}

	public static int On_GSCmd_REFINE_SERVANT_RE(UEGSCmd gsCmd)
	{
		UEGSS2CRefineServantRe uEGSS2CRefineServantRe = gsCmd as UEGSS2CRefineServantRe;
		GS_ERROR res = (GS_ERROR)uEGSS2CRefineServantRe.res;
		if (res != GS_ERROR.ERR_SUCCESS)
		{
			UEGlobal.NotifyGSError(res);
			return 0;
		}
		DlgServantInfo dialog = UEGlobal.GetUIMan().GetDialog<DlgServantInfo>();
		if (dialog != null)
		{
			dialog.RefineRe();
		}
		return 0;
	}

	public static int On_GSCmd_SERVANT_EQUIP_OP_RE(UEGSCmd gsCmd)
	{
		UEGSS2CServantEquipOpRe uEGSS2CServantEquipOpRe = gsCmd as UEGSS2CServantEquipOpRe;
		GS_ERROR result = (GS_ERROR)uEGSS2CServantEquipOpRe.result;
		if (result != GS_ERROR.ERR_SUCCESS)
		{
			UEGlobal.NotifyGSError(result);
			return 0;
		}
		if (uEGSS2CServantEquipOpRe.op_type == SERVANT_OP_TYPE.UPGRADE)
		{
			DlgServantEquip dialog = UEGlobal.GetUIMan().GetDialog<DlgServantEquip>();
			if (dialog != null)
			{
				dialog.UpgradeRe(uEGSS2CServantEquipOpRe.servant_id, uEGSS2CServantEquipOpRe.servant_equip_mask, uEGSS2CServantEquipOpRe.upgrade_result == 0);
			}
		}
		else if (uEGSS2CServantEquipOpRe.op_type == SERVANT_OP_TYPE.INLAY)
		{
			DlgServantEquip dialog2 = UEGlobal.GetUIMan().GetDialog<DlgServantEquip>();
			if (dialog2 != null)
			{
				dialog2.InlayRe(uEGSS2CServantEquipOpRe.servant_id, uEGSS2CServantEquipOpRe.servant_equip_mask, uEGSS2CServantEquipOpRe.equip_index);
			}
		}
		else if (uEGSS2CServantEquipOpRe.op_type == SERVANT_OP_TYPE.UNLAY)
		{
			DlgServantEquip dialog3 = UEGlobal.GetUIMan().GetDialog<DlgServantEquip>();
			if (dialog3 != null)
			{
				dialog3.UnlayRe(uEGSS2CServantEquipOpRe.servant_id, uEGSS2CServantEquipOpRe.servant_equip_mask);
			}
		}
		return 0;
	}

	public static int On_GSCmd_SERVANT_EQUIP_DECOMPOSE_RE(UEGSCmd gsCmd)
	{
		UEGSS2CServantEquipDecomposeRe uEGSS2CServantEquipDecomposeRe = gsCmd as UEGSS2CServantEquipDecomposeRe;
		DlgServantEquipDecompose dialog = UEGlobal.GetUIMan().GetDialog<DlgServantEquipDecompose>();
		if (dialog != null)
		{
			dialog.DecomposeRe();
		}
		DlgServantEquip dialog2 = UEGlobal.GetUIMan().GetDialog<DlgServantEquip>();
		if (dialog2 != null)
		{
			dialog2.DecomposeRe();
		}
		return 0;
	}

	public static void RegistGSCmdServant(UEGSCmdHandler handler)
	{
		if (handler != null)
		{
			handler.RegisterCmdHandler(210, On_GSCmd_PLAYER_CHANGE_SERVANT_SHAPE);
			handler.RegisterCmdHandler(211, On_GSCmd_SERVANT_DATA);
			handler.RegisterCmdHandler(212, On_GSCmd_SERVANT_INFO_CHANGE);
			handler.RegisterCmdHandler(213, On_GSCmd_SERVANT_GAIN_EXP);
			handler.RegisterCmdHandler(214, On_GSCmd_SERVANT_PACKBACK);
			handler.RegisterCmdHandler(215, On_GSCmd_SERVANT_UNLOCK_SUMMON_LOCATION_RE);
			handler.RegisterCmdHandler(216, On_GSCmd_SERVANT_SUMMON_RE);
			handler.RegisterCmdHandler(217, On_GSCmd_SERVANT_UPGRADE_RE);
			handler.RegisterCmdHandler(218, On_GSCmd_SERVANT_UNLOCK_SHAPE);
			handler.RegisterCmdHandler(219, On_GSCmd_REFINE_SERVANT_RE);
			handler.RegisterCmdHandler(373, On_GSCmd_SERVANT_EQUIP_OP_RE);
			handler.RegisterCmdHandler(374, On_GSCmd_SERVANT_EQUIP_DECOMPOSE_RE);
		}
	}
}
