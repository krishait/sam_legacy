public class UERedPointHorcrux : UERedPointBase
{
	private UEHostHorcrux horMan;

	public override bool CanShow()
	{
		if (horMan == null)
		{
			horMan = UEGlobal.GetHostHorcruxMan();
		}
		if (horMan != null)
		{
			for (int i = 0; i < horMan.UnlockHorList.Count; i++)
			{
				if (horMan.UnlockHorList[i] != null && (horMan.UnlockHorList[i].CheckUpgrade() || horMan.UnlockHorList[i].CheckBreak()))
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
