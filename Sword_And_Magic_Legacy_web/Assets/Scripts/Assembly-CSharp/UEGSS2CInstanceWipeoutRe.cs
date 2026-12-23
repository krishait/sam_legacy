using System.Collections.Generic;
using GNET.Common;

public class UEGSS2CInstanceWipeoutRe : UEGSCmd
{
	public class ItemInfo
	{
		public uint id;

		public int count;

		public byte pack;

		public uint slot;
	}

	public class WipeResult
	{
		public long battle_exp;

		public long battle_money;

		public long evaluate_exp;

		public long evaluate_money;

		public int item_count;

		public List<ItemInfo> items = new List<ItemInfo>();
	}

	public uint wipeout_tid;

	public sbyte times;

	public WipeResult result;

	public UEGSS2CInstanceWipeoutRe()
		: base(111)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		wipeout_tid = os.unmarshal_uint();
		times = os.unmarshal_sbyte();
		result = new WipeResult();
		result.battle_exp = os.unmarshal_long();
		result.battle_money = os.unmarshal_long();
		result.evaluate_exp = os.unmarshal_long();
		result.evaluate_money = os.unmarshal_long();
		result.item_count = os.unmarshal_int();
		for (int i = 0; i < result.item_count; i++)
		{
			ItemInfo itemInfo = new ItemInfo();
			itemInfo.id = os.unmarshal_uint();
			itemInfo.count = os.unmarshal_int();
			itemInfo.pack = os.unmarshal_byte();
			itemInfo.slot = os.unmarshal_ushort();
			result.items.Add(itemInfo);
		}
	}
}
