using GNET;
using UEEngine;

public class UEGSCmdItem
{
	public static int On_GSCmd_PLAYER_REINFORCE_RESULT(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerReinforceResult uEGSS2CPlayerReinforceResult = gsCmd as UEGSS2CPlayerReinforceResult;
		DlgEquipReinforce dialog = UEGlobal.GetUIMan().GetDialog<DlgEquipReinforce>();
		if (uEGSS2CPlayerReinforceResult.op_result == 0)
		{
			if (dialog != null && dialog.IsShow())
			{
				dialog.ReinforceSucess(uEGSS2CPlayerReinforceResult.item_index);
			}
		}
		else if (dialog != null && dialog.IsShow())
		{
			dialog.ReinforceFail(uEGSS2CPlayerReinforceResult.item_index);
		}
		return 0;
	}

	public static int On_GSCmd_ITEM_TO_MONEY(UEGSCmd gsCmd)
	{
		UEGSS2CItemToMoney uEGSS2CItemToMoney = gsCmd as UEGSS2CItemToMoney;
		return 0;
	}

	public static int On_GSCmd_UPGRADE_EQUIP_RE(UEGSCmd gsCmd)
	{
		UEGSS2CUpgradeEquipRe uEGSS2CUpgradeEquipRe = gsCmd as UEGSS2CUpgradeEquipRe;
		UELogMan.LogError("On_GSCmd_UPGRADE_EQUIP_RE");
		DlgEquipUpgrade dialog = UEGlobal.GetUIMan().GetDialog<DlgEquipUpgrade>();
		if (dialog != null)
		{
			dialog.UpgradeBack((IVTR_TYPE)uEGSS2CUpgradeEquipRe.inventoryIndex, uEGSS2CUpgradeEquipRe.slot, uEGSS2CUpgradeEquipRe.level);
		}
		return 0;
	}

	public static int On_GSCmd_CASTRING_EQUIP_RE(UEGSCmd gsCmd)
	{
		UEGSS2CCastingEquipRe uEGSS2CCastingEquipRe = gsCmd as UEGSS2CCastingEquipRe;
		if (uEGSS2CCastingEquipRe.recastRe)
		{
			DlgEquipRecastConfirm dlgEquipRecastConfirm = UEGlobal.GetUIMan().OpenDialog<DlgEquipRecastConfirm>();
			if (dlgEquipRecastConfirm != null)
			{
				dlgEquipRecastConfirm.SetRecastItem((IVTR_TYPE)uEGSS2CCastingEquipRe.inventoryIndex, uEGSS2CCastingEquipRe.slot);
			}
			DlgEquipRecast dlgEquipRecast = UEGlobal.GetUIMan().OpenDialog<DlgEquipRecast>();
			if (dlgEquipRecast != null)
			{
				dlgEquipRecast.UpdateMaterialInfo();
			}
		}
		else
		{
			UEGlobal.GetUIMan().CloseDialog<DlgEquipRecastConfirm>();
			DlgEquipRecast dialog = UEGlobal.GetUIMan().GetDialog<DlgEquipRecast>();
			if (dialog != null)
			{
				dialog.RecastBack((IVTR_TYPE)uEGSS2CCastingEquipRe.inventoryIndex, uEGSS2CCastingEquipRe.slot);
			}
		}
		return 0;
	}

	public static int On_GSCmd_MERGE_EQUIPMENT_RESULT(UEGSCmd gsCmd)
	{
		UEGSS2CMegreEquipmentResutl uEGSS2CMegreEquipmentResutl = gsCmd as UEGSS2CMegreEquipmentResutl;
		if (uEGSS2CMegreEquipmentResutl.result == 0 || uEGSS2CMegreEquipmentResutl.result == 1)
		{
			DlgEquipInherit dialog = UEGlobal.GetUIMan().GetDialog<DlgEquipInherit>();
			if (dialog != null)
			{
				dialog.InheritBack(uEGSS2CMegreEquipmentResutl.result == 0, uEGSS2CMegreEquipmentResutl.mode == 1, uEGSS2CMegreEquipmentResutl.main_equip_index, uEGSS2CMegreEquipmentResutl.assist_equip_index);
			}
		}
		else
		{
			UEGlobal.NotifyGSError((GS_ERROR)uEGSS2CMegreEquipmentResutl.result);
		}
		return 0;
	}

	public static int On_GSCmd_EQUIP_TRAIN_RE(UEGSCmd gsCmd)
	{
		UEGSS2CEquipTrainRe uEGSS2CEquipTrainRe = gsCmd as UEGSS2CEquipTrainRe;
		if (uEGSS2CEquipTrainRe != null)
		{
			DlgEquipAdvance dialog = UEGlobal.GetUIMan().GetDialog<DlgEquipAdvance>();
			if (dialog != null)
			{
				dialog.OnCmdTrainStar(uEGSS2CEquipTrainRe);
			}
		}
		return 0;
	}

	public static int On_GSCmd_EQUIP_ADVANCE_RE(UEGSCmd gsCmd)
	{
		UEGSS2CEquipAdvanceRe uEGSS2CEquipAdvanceRe = gsCmd as UEGSS2CEquipAdvanceRe;
		if (uEGSS2CEquipAdvanceRe != null)
		{
			DlgEquipAdvance dialog = UEGlobal.GetUIMan().GetDialog<DlgEquipAdvance>();
			if (dialog != null)
			{
				dialog.OnCmdAdvance(uEGSS2CEquipAdvanceRe);
			}
		}
		return 0;
	}

	public static void RegistGSCmdItem(UEGSCmdHandler handler)
	{
		if (handler != null)
		{
			handler.RegisterCmdHandler(127, On_GSCmd_PLAYER_REINFORCE_RESULT);
			handler.RegisterCmdHandler(294, On_GSCmd_UPGRADE_EQUIP_RE);
			handler.RegisterCmdHandler(296, On_GSCmd_CASTRING_EQUIP_RE);
			handler.RegisterCmdHandler(300, On_GSCmd_MERGE_EQUIPMENT_RESULT);
			handler.RegisterCmdHandler(361, On_GSCmd_EQUIP_TRAIN_RE);
			handler.RegisterCmdHandler(362, On_GSCmd_EQUIP_ADVANCE_RE);
		}
	}
}
