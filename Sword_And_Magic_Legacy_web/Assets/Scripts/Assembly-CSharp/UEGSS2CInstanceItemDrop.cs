using GNET.Common;

public class UEGSS2CInstanceItemDrop : UEGSCmd
{
	public class DropItemInfo
	{
		public uint version;

		public int tid;

		public int expire_date;

		public int state;

		public uint count;

		public ushort content_length;

		public byte[] content;

		public void UnMarshal(OctetsStreamLE os)
		{
			version = os.unmarshal_uint();
			tid = os.unmarshal_int();
			if (tid > 0)
			{
				expire_date = os.unmarshal_int();
				state = os.unmarshal_int();
				count = os.unmarshal_uint();
				content_length = os.unmarshal_ushort();
				content = new byte[content_length];
				for (ushort num = 0; num < content.Length; num++)
				{
					content[num] = os.unmarshal_byte();
				}
			}
		}
	}

	public DropItemInfo itemInfo;

	public UEGSS2CInstanceItemDrop()
		: base(350)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		itemInfo = new DropItemInfo();
		itemInfo.UnMarshal(os);
	}
}
