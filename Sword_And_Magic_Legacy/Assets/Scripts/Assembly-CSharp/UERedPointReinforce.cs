using System.Collections.Generic;

public class UERedPointReinforce : UERedPointBase
{
	public override bool CanShow()
	{
		List<UIDataRedPointLevel> lstRedPointLevel = UIDataUtil.GetLstRedPointLevel();
		if (lstRedPointLevel != null && lstRedPointLevel.Count > 0 && UEGlobal.GetHostPlayer() != null && UEGlobal.IsLimited(lstRedPointLevel[0].equip_reinforce_limit))
		{
			return false;
		}
		UEInventory hostEquipment = UEGlobal.GetHostEquipment();
		UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_EQUIP_PACK);
		int num = ((hostEquipment != null) ? hostEquipment.GetSize() : 0);
		for (int i = 0; i < num && i < 10; i++)
		{
			UEIvtrEquip uEIvtrEquip = hostEquipment.GetItem(i) as UEIvtrEquip;
			if (uEIvtrEquip != null && hostPack != null)
			{
				int itemTotalNum = hostPack.GetItemTotalNum(uEIvtrEquip.EquipProp.reinforceNeedTid);
				int reinforceNeedCount = (int)uEIvtrEquip.EquipProp.reinforceNeedCount;
				bool flag = false;
				if (UEGlobal.GetHostTreasure() != null)
				{
					flag = UEGlobal.GetHostTreasure().CheckMoney(uEIvtrEquip.EquipProp.reinforceNeedMoney);
				}
				if (uEIvtrEquip.EquipProp.reinforceLv < uEIvtrEquip.EquipProp.reinforceMaxLv && reinforceNeedCount <= itemTotalNum && flag)
				{
					return true;
				}
			}
		}
		return false;
	}

	protected override void SetRedPointBtns()
	{
		int hostPlayerLevel = UEGlobal.GetHostPlayerLevel();
		UEClientSpecialConf clientSpecialConf = UEGlobal.GetClientSpecialConf();
		if (clientSpecialConf == null)
		{
			return;
		}
		if (hostPlayerLevel <= clientSpecialConf.EquipRefinceLevel)
		{
			DlgMainMenu dialog = UEGlobal.GetUIMan().GetDialog<DlgMainMenu>();
			if (dialog != null)
			{
				AddBtn(dialog._equipButton);
			}
		}
		DlgEquipMain dialog2 = UEGlobal.GetUIMan().GetDialog<DlgEquipMain>();
		if (dialog2 != null)
		{
			AddBtn(dialog2.GetTabCell(DlgEquipMain.ChildPanelEnum.reinfore));
		}
	}
}
