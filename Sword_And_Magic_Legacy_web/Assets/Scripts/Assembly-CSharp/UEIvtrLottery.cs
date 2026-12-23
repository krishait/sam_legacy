public class UEIvtrLottery : UEIvtrItem
{
	public UEIvtrLottery(uint tid, uint expire)
		: base(tid, expire)
	{
		base.ClassID = IVTR_ITEMCLASS.ICID_LOTTERY;
	}
}
