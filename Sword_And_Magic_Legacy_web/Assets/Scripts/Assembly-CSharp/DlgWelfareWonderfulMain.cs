using UEWelfare;

public class DlgWelfareWonderfulMain : DlgWelfare
{
	public override void OnInit()
	{
		base.OnInit();
		InitData(WelfareShowType.WELFARE_WONDERFUL);
	}

	public override void OperateCall(string str)
	{
		if (mWelfares == null || mWelfares.Count == 0)
		{
			Close();
		}
	}
}
