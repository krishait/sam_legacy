public class UERedPointServantEquip : UERedPointBase
{
	public override bool CanShow()
	{
		if (UEGlobal.GetHostServant() != null)
		{
			return UEGlobal.GetHostServant().CanShowServantEquipRedPoint();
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
			AddBtn(dialog3.GetServantTab());
		}
		DlgServantPropertyMain dialog4 = UEGlobal.GetUIMan().GetDialog<DlgServantPropertyMain>();
		if (dialog4 != null)
		{
			AddBtn(dialog4.GetEquipTab());
		}
	}
}
