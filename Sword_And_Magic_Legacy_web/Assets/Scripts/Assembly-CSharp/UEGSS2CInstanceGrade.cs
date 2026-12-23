using GNET.Common;

public class UEGSS2CInstanceGrade : UEGSCmd
{
	public struct BIND_ITEM
	{
		public uint item_tid;

		public int item_count;
	}

	public uint inst_id;

	public byte grade;

	public byte is_first_3star;

	public long exp;

	public long money;

	public int used_time;

	public int first_bind_cash;

	public long first_money;

	public long first_exp;

	public BIND_ITEM[] items;

	public UEGSS2CInstanceGrade()
		: base(108)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		inst_id = os.unmarshal_uint();
		grade = os.unmarshal_byte();
		is_first_3star = os.unmarshal_byte();
		exp = os.unmarshal_long();
		money = os.unmarshal_long();
		used_time = os.unmarshal_int();
		if (is_first_3star == 1)
		{
			first_bind_cash = os.unmarshal_int();
			first_money = os.unmarshal_long();
			first_exp = os.unmarshal_long();
			items = new BIND_ITEM[3];
			for (int i = 0; i < items.Length; i++)
			{
				items[i].item_tid = os.unmarshal_uint();
				items[i].item_count = os.unmarshal_int();
			}
		}
	}
}
