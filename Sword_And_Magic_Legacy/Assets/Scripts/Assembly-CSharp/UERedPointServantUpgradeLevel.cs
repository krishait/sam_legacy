public class UERedPointServantUpgradeLevel : UERedPointBase
{
	public override bool CanShow()
	{
		if (UEGlobal.GetHostServant() != null)
		{
			for (int i = 0; i < UEGlobal.GetHostServant().GetCurSummonNum(); i++)
			{
				UEHostServant.ServantItem summonServant = UEGlobal.GetHostServant().GetSummonServant(i);
				if (summonServant != null && summonServant.CanShowUpgradeRedPoint())
				{
					return true;
				}
			}
			return false;
		}
		return false;
	}

	protected override void SetRedPointBtns()
	{
		DlgServantPropertyMain dialog = UEGlobal.GetUIMan().GetDialog<DlgServantPropertyMain>();
		if (dialog != null)
		{
			AddBtn(dialog.GetFirstTab());
		}
	}
}
