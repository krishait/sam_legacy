using System.Collections.Generic;

public class UERedPointGemInlay : UERedPointBase
{
	public static bool GEM_INLAY_RED;

	private List<UEIvtrEquip> equipmentList = new List<UEIvtrEquip>();

	private List<UEIvtrGem> gemList = new List<UEIvtrGem>();

	private UECounter counter = new UECounter();

	public UERedPointGemInlay()
	{
		counter.period = 10000u;
		counter.pause = false;
	}

	public override bool CanShow()
	{
		List<UIDataRedPointLevel> lstRedPointLevel = UIDataUtil.GetLstRedPointLevel();
		int hostPlayerLevel = UEGlobal.GetHostPlayerLevel();
		if (lstRedPointLevel != null && lstRedPointLevel.Count > 0 && UEGlobal.IsLimited(lstRedPointLevel[0].gem_inlay))
		{
			return false;
		}
		if (counter.IncCounter(800u))
		{
			counter.Reset();
			SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
			UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
			if (specialIDConfig != null && hostTreasure != null && !hostTreasure.CheckMoney(specialIDConfig.gem_inlay_money))
			{
				GEM_INLAY_RED = false;
				return GEM_INLAY_RED;
			}
			equipmentList.Clear();
			UEInventory hostEquipment = UEGlobal.GetHostEquipment();
			if (hostEquipment != null)
			{
				UEIvtrEquip uEIvtrEquip = null;
				for (int i = 0; i < hostEquipment.GetSize(); i++)
				{
					uEIvtrEquip = hostEquipment.GetItem(i) as UEIvtrEquip;
					if (uEIvtrEquip != null && uEIvtrEquip.GetSlotNum() > uEIvtrEquip.GetNowGemNum())
					{
						equipmentList.Add(uEIvtrEquip);
					}
				}
			}
			if (equipmentList.Count == 0)
			{
				GEM_INLAY_RED = false;
				return GEM_INLAY_RED;
			}
			gemList.Clear();
			hostEquipment = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_NORMAL_PACK);
			if (hostEquipment != null)
			{
				UEIvtrItem uEIvtrItem = null;
				for (int j = 0; j < hostEquipment.GetSize(); j++)
				{
					uEIvtrItem = hostEquipment.GetItem(j);
					if (uEIvtrItem != null && uEIvtrItem is UEIvtrGem)
					{
						gemList.Add(uEIvtrItem as UEIvtrGem);
					}
				}
			}
			if (gemList.Count == 0)
			{
				GEM_INLAY_RED = false;
				return GEM_INLAY_RED;
			}
			for (int k = 0; k < equipmentList.Count; k++)
			{
				for (int l = 0; l < gemList.Count; l++)
				{
					if (DlgGemInlay.CheckInlayCondition(equipmentList[k], gemList[l]))
					{
						GEM_INLAY_RED = true;
						return GEM_INLAY_RED;
					}
				}
			}
			GEM_INLAY_RED = false;
			return GEM_INLAY_RED;
		}
		return GEM_INLAY_RED;
	}

	protected override void SetRedPointBtns()
	{
		DlgGemInlay dialog = UEGlobal.GetUIMan().GetDialog<DlgGemInlay>();
		if (!(dialog != null) || !dialog.IsShow())
		{
			DlgMainMenu dialog2 = UEGlobal.GetUIMan().GetDialog<DlgMainMenu>();
			if (dialog2 != null)
			{
				AddBtn(dialog2._equipButton);
			}
			DlgEquipMain dialog3 = UEGlobal.GetUIMan().GetDialog<DlgEquipMain>();
			if (dialog3 != null)
			{
				AddBtn(dialog3.GetTabCell(DlgEquipMain.ChildPanelEnum.gem));
			}
		}
	}
}
