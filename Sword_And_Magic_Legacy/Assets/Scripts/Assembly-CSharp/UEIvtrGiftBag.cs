public class UEIvtrGiftBag : UEIvtrItem
{
	public UEIvtrGiftBag(uint tid, uint expire)
		: base(tid, expire)
	{
		base.ClassID = IVTR_ITEMCLASS.ICID_GIFTBAG;
	}
}
