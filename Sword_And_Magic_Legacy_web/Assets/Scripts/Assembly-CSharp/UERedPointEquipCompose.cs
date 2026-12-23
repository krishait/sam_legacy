using System.Collections.Generic;

public class UERedPointEquipCompose : UERedPointBase
{
	public override bool CanShow()
	{
		bool materialEnough = false;
		bool alternativeEnough = false;
		bool moneyEnough = false;
		List<UEEqiupForgeMan.EQUIP_LEVEL_ID> composeMatchTypes = UEEqiupForgeMan.GetInstance().GetComposeMatchTypes();
		for (int i = 0; i < composeMatchTypes.Count; i++)
		{
			List<EQUIPMENT_ESSENCE> professionEquip = UEEqiupForgeMan.GetInstance().GetProfessionEquip(composeMatchTypes[i]);
			if (professionEquip == null)
			{
				break;
			}
			List<UEEqiupForgeMan.COMPOSE_MATERIAL> materialList = null;
			for (int j = 0; j < professionEquip.Count; j++)
			{
				UEEqiupForgeMan.GetInstance().CheckComposeCondition(professionEquip[j], true, false, ref materialList, ref materialEnough, ref alternativeEnough, ref moneyEnough);
				if ((materialEnough || alternativeEnough) && moneyEnough && IsBetterEquipment(professionEquip[j]))
				{
					return true;
				}
			}
		}
		return false;
	}

	protected override void SetRedPointBtns()
	{
		DlgEquipMain dialog = UEGlobal.GetUIMan().GetDialog<DlgEquipMain>();
		if (dialog != null)
		{
			AddBtn(dialog.GetTabCell(DlgEquipMain.ChildPanelEnum.forge));
		}
	}

	public static bool IsBetterEquipment(EQUIPMENT_ESSENCE essence)
	{
		bool result = true;
		UEInventory hostEquipment = UEGlobal.GetHostEquipment();
		if (hostEquipment != null)
		{
			for (int i = 0; i < hostEquipment.GetSize(); i++)
			{
				UEIvtrEquip uEIvtrEquip = hostEquipment.GetItem(i) as UEIvtrEquip;
				if (uEIvtrEquip != null && uEIvtrEquip.EquipMask == essence.equip_mask)
				{
					if (uEIvtrEquip.GetEquipmentLevel() > essence.level)
					{
						result = false;
					}
					if (uEIvtrEquip.GetEquipmentLevel() == essence.level && uEIvtrEquip.Quality >= essence.item_prop.item_quality)
					{
						result = false;
					}
				}
			}
		}
		return result;
	}
}
