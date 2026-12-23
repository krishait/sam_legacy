using System.Collections.Generic;

public class UEWelfareActivityWonderful : UEWelfareBase
{
	private List<UIDataWonderfulActivity> uidataLst;

	public UEWelfareActivityWonderful(UIDataWelfare uidata)
		: base(uidata)
	{
	}

	protected override void InitAwards()
	{
		base.InitAwards();
		uidataLst = UIDataUtil.GetLstWelfareWonderfulActivity();
	}
}
