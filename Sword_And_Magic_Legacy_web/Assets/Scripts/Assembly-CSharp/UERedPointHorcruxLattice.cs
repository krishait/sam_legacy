using System.Collections.Generic;

public class UERedPointHorcruxLattice : UERedPointBase
{
	private UEHostHorcruxLattice horLatticeMan;

	public override bool CanShow()
	{
		if (horLatticeMan == null)
		{
			horLatticeMan = UEGlobal.GetHostHorcruxLatticeMan();
		}
		if (horLatticeMan != null)
		{
			List<UIDataHorcrux> lstHorcrux = UIDataUtil.GetLstHorcrux();
			for (int i = 0; i < lstHorcrux.Count; i++)
			{
				for (int j = 0; j < 8; j++)
				{
					if (horLatticeMan.CanUnlockNode((int)lstHorcrux[i].tid, j) || horLatticeMan.CanUpgradeNode((int)lstHorcrux[i].tid, j))
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	protected override void SetRedPointBtns()
	{
		DlgMain dialog = UEGlobal.GetUIMan().GetDialog<DlgMain>();
		if (dialog != null)
		{
			AddBtn(dialog._openMainButtons);
		}
		DlgMainMenu dialog2 = UEGlobal.GetUIMan().GetDialog<DlgMainMenu>();
		if (dialog2 != null)
		{
			AddBtn(dialog2._minionButton);
		}
		DlgMinionMain dialog3 = UEGlobal.GetUIMan().GetDialog<DlgMinionMain>();
		if (dialog3 != null)
		{
			AddBtn(dialog3._gridViewTab.GetCell(3));
		}
	}

	public override DlgButton.RedPointType GetRedPointType()
	{
		return DlgButton.RedPointType.Red;
	}
}
