using GNET.Common;

public class UEGSS2CObjectBuffNotify : UEGSCmd
{
	public class Buff_T
	{
		public ushort buff;

		public ushort level;

		public int persistTime;

		public int buffEndTime;

		public long sender;
	}

	public long id;

	public short count;

	public Buff_T[] buffList;

	public UEGSS2CObjectBuffNotify()
		: base(50)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		id = os.unmarshal_long();
		count = os.unmarshal_short();
		buffList = new Buff_T[count];
		for (int i = 0; i < buffList.Length; i++)
		{
			buffList[i] = new Buff_T();
			buffList[i].buff = os.unmarshal_ushort();
			buffList[i].level = os.unmarshal_ushort();
			buffList[i].persistTime = os.unmarshal_int();
			buffList[i].buffEndTime = os.unmarshal_int();
			buffList[i].sender = os.unmarshal_long();
		}
	}
}
