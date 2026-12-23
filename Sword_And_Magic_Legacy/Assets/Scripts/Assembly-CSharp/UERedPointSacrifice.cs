public class UERedPointSacrifice : UERedPointBase
{
	public override bool CanShow()
	{
		if (UEGlobal.IsLimited(58))
		{
			return false;
		}
		UESacrificeMan sacrificeMan = UEGlobal.GetSacrificeMan();
		if (sacrificeMan != null)
		{
			return sacrificeMan.IsRemainingTimeWarning();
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
			AddBtn(dialog2.ButtonLeague);
		}
		DlgLeagueMain dialog3 = UEGlobal.GetUIMan().GetDialog<DlgLeagueMain>();
		if (dialog3 != null)
		{
			AddBtn(dialog3._gridViewTab.GetCell(3));
		}
	}

	public override DlgButton.RedPointType GetRedPointType()
	{
		return DlgButton.RedPointType.TimeLimit;
	}
}
