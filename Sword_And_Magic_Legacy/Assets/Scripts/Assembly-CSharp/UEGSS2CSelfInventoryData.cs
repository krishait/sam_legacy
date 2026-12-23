using GNET.Common;

public class UEGSS2CSelfInventoryData : UEGSCmd
{
	public byte location;

	public byte inv_size;

	public byte effectLvl;

	public byte max_active_effectLvl;

	public byte max_effectLvl;

	public int content_length;

	public byte[] content;

	public UEGSS2CSelfInventoryData()
		: base(75)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		location = os.unmarshal_byte();
		inv_size = os.unmarshal_byte();
		effectLvl = os.unmarshal_byte();
		max_active_effectLvl = os.unmarshal_byte();
		max_effectLvl = os.unmarshal_byte();
		content_length = os.unmarshal_int();
		content = new byte[content_length];
		for (int i = 0; i < content.Length; i++)
		{
			content[i] = os.unmarshal_byte();
		}
	}
}
