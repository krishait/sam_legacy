public class DlgMarriageWeddingPush : DlgPanel
{
	public DlgButton OpenButton;

	public override void OnInit()
	{
		base.OnInit();
		if (OpenButton != null)
		{
			OpenButton.SetOnClickCallback(OnOpenClick);
		}
	}

	private void OnOpenClick()
	{
		UEHostMarry hostMerry = UEGlobal.GetHostMerry();
		if ((hostMerry == null || hostMerry.CanDoMarryOp()) && hostMerry != null && hostMerry.CoupleInfo != null && hostMerry.CanMarry(true))
		{
			long hostPlayerID = UEGlobal.GetHostPlayerID();
			long num = 0L;
			if (hostPlayerID == hostMerry.CoupleInfo.husband)
			{
				num = hostMerry.CoupleInfo.wife;
			}
			if (hostPlayerID == hostMerry.CoupleInfo.wife)
			{
				num = hostMerry.CoupleInfo.husband;
			}
			if (num != 0)
			{
				UEC2SCmd.GetMarry(num);
				UEGlobal.ShowNotify(UEGlobal.GetString("MARRY_SEND"));
			}
		}
	}
}
