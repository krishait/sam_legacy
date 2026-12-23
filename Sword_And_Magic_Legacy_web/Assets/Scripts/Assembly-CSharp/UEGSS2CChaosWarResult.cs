using GNET.Common;

public class UEGSS2CChaosWarResult : UEGSCmd
{
	public long roleid;

	public sbyte rank;

	public int item_tid1;

	public int item_num1;

	public int item_remain_num1;

	public int item_tid2;

	public int item_num2;

	public UEGSS2CChaosWarResult()
		: base(181)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		roleid = os.unmarshal_long();
		rank = os.unmarshal_sbyte();
		item_tid1 = os.unmarshal_int();
		item_num1 = os.unmarshal_int();
		item_remain_num1 = os.unmarshal_int();
		item_tid2 = os.unmarshal_int();
		item_num2 = os.unmarshal_int();
	}
}
