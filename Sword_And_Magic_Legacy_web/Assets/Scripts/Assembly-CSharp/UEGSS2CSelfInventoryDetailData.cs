using GNET.Common;

public class UEGSS2CSelfInventoryDetailData : UEGSCmd
{
	public byte location;

	public ushort inv_size;

	public byte effectLvl;

	public byte max_active_effectLvl;

	public byte max_effectLvl;

	public uint content_length;

	public byte[] content;

	public UEGSS2CSelfInventoryDetailData()
		: base(76)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		location = os.unmarshal_byte();
		inv_size = os.unmarshal_ushort();
		effectLvl = os.unmarshal_byte();
		max_active_effectLvl = os.unmarshal_byte();
		max_effectLvl = os.unmarshal_byte();
		content_length = os.unmarshal_uint();
		content = new byte[content_length];
		for (int i = 0; i < content.Length; i++)
		{
			content[i] = os.unmarshal_byte();
		}
	}
}
