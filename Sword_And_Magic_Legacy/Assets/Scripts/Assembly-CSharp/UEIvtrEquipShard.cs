public class UEIvtrEquipShard : UEIvtrItem
{
	public UEIvtrEquipShard(uint tid, uint expire)
		: base(tid, expire)
	{
		base.ClassID = IVTR_ITEMCLASS.ICID_EQUIPSHARD;
	}
}
