public class UEIvtrCommon : UEIvtrItem
{
	public UEIvtrCommon(uint tid, uint expire)
		: base(tid, expire)
	{
		base.ClassID = IVTR_ITEMCLASS.ICID_COMMON;
	}
}
