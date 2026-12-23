using GNET.Common;

public class UEGSS2CMilitaryTitleInlayMedalRe : UEGSCmd
{
	public int result;

	public int item_index;

	public int military_big_level;

	public int medal_slot;

	public int medal_id;

	public byte[] content;

	public UEGSS2CMilitaryTitleInlayMedalRe()
		: base(368)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		result = os.unmarshal_int();
		item_index = os.unmarshal_ushort();
		military_big_level = os.unmarshal_int();
		medal_slot = os.unmarshal_int();
		medal_id = os.unmarshal_int();
		content = new byte[os.remain()];
		for (int i = 0; i < content.Length; i++)
		{
			content[i] = os.unmarshal_byte();
		}
	}
}
