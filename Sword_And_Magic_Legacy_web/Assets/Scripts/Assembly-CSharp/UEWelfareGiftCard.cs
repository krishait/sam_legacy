public class UEWelfareGiftCard : UEWelfareBase
{
	public UEWelfareGiftCard(UIDataWelfare uidata)
		: base(uidata)
	{
	}

	public override ActivityState GetState()
	{
		if (!UEFunctionSwtich.Get().CheckFuncSwitch(UEFunctionSwtich.FUNC_TYPE.FUNC_GIFT_CARD) || UEDistrictConf.IsDisableGiftCard())
		{
			return ActivityState.OutofDate;
		}
		return base.GetState();
	}
}
