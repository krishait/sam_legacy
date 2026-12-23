public class UERedPointVipGift : UERedPointBase
{
	public override bool CanShow()
	{
		if (UEGlobal.GetHostPlayer() != null)
		{
			if (UEGlobal.GetHostUser() == null)
			{
				return false;
			}
			UEHostVip vipInfo = UEGlobal.GetHostUser().VipInfo;
			if (vipInfo == null)
			{
				return false;
			}
			for (int i = 1; i <= vipInfo.VipLevel; i++)
			{
				if ((vipInfo.VipGiftReceived & (1 << i)) == 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	protected override void SetRedPointBtns()
	{
		DlgChargeMain dialog = UEGlobal.GetUIMan().GetDialog<DlgChargeMain>();
		if (dialog != null && dialog._gridViewTab != null)
		{
			AddBtn(dialog._gridViewTab.GetCell(2));
		}
		DlgChargeVIP dialog2 = UEGlobal.GetUIMan().GetDialog<DlgChargeVIP>();
		if (dialog2 != null && dialog2.ScrollView != null)
		{
			AddBtn(dialog2.ScrollView.GetCell(0));
		}
	}

	public override DlgButton.RedPointType GetRedPointType()
	{
		return DlgButton.RedPointType.Yellow;
	}
}
