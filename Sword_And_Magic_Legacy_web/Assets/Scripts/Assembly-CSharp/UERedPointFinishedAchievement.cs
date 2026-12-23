using System.Collections.Generic;

public class UERedPointFinishedAchievement : UERedPointBase
{
	public override bool CanShow()
	{
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan == null)
		{
			return false;
		}
		if (hostTaskMan.GetAwardAchievementList() == null || hostTaskMan.GetAwardAchievementList().Count < 1)
		{
			return false;
		}
		int i = 0;
		for (int count = hostTaskMan.GetAwardAchievementList().Count; i < count; i++)
		{
			if (hostTaskMan.IsAchieveIdInXML(hostTaskMan.GetAwardAchievementList()[i]))
			{
				return true;
			}
		}
		return false;
	}

	protected override void SetRedPointBtns()
	{
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan == null)
		{
			return;
		}
		List<uint> awardAchievementList = hostTaskMan.GetAwardAchievementList();
		if (awardAchievementList != null)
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
				AddBtn(dialog3.GetTab(DlgAdventureMain.TabType.ACHIEVEMENT));
			}
		}
	}

	public override DlgButton.RedPointType GetRedPointType()
	{
		return DlgButton.RedPointType.Yellow;
	}
}
