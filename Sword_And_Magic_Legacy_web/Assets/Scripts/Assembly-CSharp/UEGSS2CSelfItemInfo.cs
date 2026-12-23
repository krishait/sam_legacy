using GNET.Common;

public class UEGSS2CSelfItemInfo : UEGSCmd
{
	public byte where;

	public ushort index;

	public int tid;

	public byte effectLvl;

	public int expire_date;

	public int state;

	public uint count;

	public ushort crc;

	public ushort content_length;

	public byte[] content;

	public UEGSS2CSelfItemInfo()
		: base(73)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		where = os.unmarshal_byte();
		index = os.unmarshal_ushort();
		tid = os.unmarshal_int();
		effectLvl = os.unmarshal_byte();
		if (tid > 0)
		{
			expire_date = os.unmarshal_int();
			state = os.unmarshal_int();
			count = os.unmarshal_uint();
			crc = os.unmarshal_ushort();
			content_length = os.unmarshal_ushort();
			content = new byte[content_length];
			for (ushort num = 0; num < content.Length; num++)
			{
				content[num] = os.unmarshal_byte();
			}
		}
	}
}
