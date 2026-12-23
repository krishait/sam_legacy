using System.Collections.Generic;

public class UERedPointUpgradeAdventrueNormal : UERedPointBase
{
	public override bool CanShow()
	{
		List<UIDataAdventure> lstAdventure = UIDataUtil.GetLstAdventure();
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan != null)
		{
			for (int i = 0; i < lstAdventure.Count; i++)
			{
				if (hostTaskMan.CanGetTaskAward((uint)lstAdventure[i].simple_id))
				{
					return true;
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
			AddBtn(dialog2._adventureButton);
		}
		DlgAdventureMain dialog3 = UEGlobal.GetUIMan().GetDialog<DlgAdventureMain>();
		if (dialog3 != null)
		{
			AddBtn(dialog3.GetTab(DlgAdventureMain.TabType.ADVENTURE));
		}
		DlgAdventureLevel dialog4 = UEGlobal.GetUIMan().GetDialog<DlgAdventureLevel>();
		if (dialog4 != null)
		{
			AddBtn(dialog4.GetTab(DlgAdventureLevel.AdventureStarRank.Normal));
		}
	}

	public override DlgButton.RedPointType GetRedPointType()
	{
		return DlgButton.RedPointType.Yellow;
	}
}
