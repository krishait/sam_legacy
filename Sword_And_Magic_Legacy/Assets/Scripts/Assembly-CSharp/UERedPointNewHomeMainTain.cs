public class UERedPointNewHomeMainTain : UERedPointBase
{
	public override bool CanShow()
	{
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		if (homelandMan != null)
		{
			UEHomeLandMan.HostHouseInfo hostHomeInfo = homelandMan.GetHostHomeInfo();
			if (hostHomeInfo != null)
			{
				if (hostHomeInfo.maintainstate == 2 || hostHomeInfo.maintainstate == 1)
				{
					return true;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	protected override void SetRedPointBtns()
	{
		DlgHostPlayer dialog = UEGlobal.GetUIMan().GetDialog<DlgHostPlayer>();
		if (dialog != null)
		{
			AddBtn(dialog._prof);
		}
		DlgHostMain dialog2 = UEGlobal.GetUIMan().GetDialog<DlgHostMain>();
		if (dialog2 != null)
		{
			AddBtn(dialog2._tabView.GetCell(1));
		}
	}

	public override DlgButton.RedPointType GetRedPointType()
	{
		return DlgButton.RedPointType.Warning;
	}
}
