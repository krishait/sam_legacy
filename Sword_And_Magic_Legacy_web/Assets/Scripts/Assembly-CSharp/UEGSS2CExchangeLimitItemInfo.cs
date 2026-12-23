using GNET.Common;

public class UEGSS2CExchangeLimitItemInfo : UEGSCmd
{
	public struct item_info
	{
		public int id;

		public int count;

		public int limit;
	}

	public int item_count;

	public item_info[] items;

	public UEGSS2CExchangeLimitItemInfo()
		: base(284)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		item_count = os.unmarshal_int();
		items = new item_info[item_count];
		for (int i = 0; i < items.Length; i++)
		{
			items[i].id = os.unmarshal_int();
			items[i].count = os.unmarshal_int();
			items[i].limit = os.unmarshal_int();
		}
	}
}
