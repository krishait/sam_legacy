using GNET.Common;

public class UEGSS2CCoolDownData : UEGSCmd
{
	public class item
	{
		public short idx;

		public int cdTime;

		public int maxCDTime;
	}

	public short count;

	public item[] itemList;

	public UEGSS2CCoolDownData()
		: base(53)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		count = os.unmarshal_short();
		itemList = new item[count];
		for (int i = 0; i < count; i++)
		{
			itemList[i] = new item();
			itemList[i].idx = os.unmarshal_short();
			itemList[i].cdTime = os.unmarshal_int();
			itemList[i].maxCDTime = os.unmarshal_int();
		}
	}
}
