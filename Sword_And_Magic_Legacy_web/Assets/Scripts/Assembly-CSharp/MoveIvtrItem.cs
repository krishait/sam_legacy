public class MoveIvtrItem
{
	public uint tid;

	public IVTR_TYPE srcIvtrType;

	public int srcSlot;

	public IVTR_TYPE destIvtrType;

	public int destSlot;

	public MoveIvtrItem()
	{
		srcSlot = (destSlot = 0);
		tid = 0u;
		srcIvtrType = IVTR_TYPE.IVTR_INVALID;
		destIvtrType = IVTR_TYPE.IVTR_INVALID;
	}

	public MoveIvtrItem(uint tid, IVTR_TYPE srcIvtrType, int srcSlot, IVTR_TYPE destIvtrType, int destSlot)
	{
		this.tid = tid;
		this.srcIvtrType = srcIvtrType;
		this.srcSlot = srcSlot;
		this.destIvtrType = destIvtrType;
		this.destSlot = destSlot;
	}
}
