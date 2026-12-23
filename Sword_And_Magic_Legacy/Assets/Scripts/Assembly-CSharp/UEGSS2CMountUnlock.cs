using GNET.Common;

public class UEGSS2CMountUnlock : UEGSCmd
{
	public int switch_tid;

	public int tid;

	public byte level;

	public byte[] mountStar;

	public int bless;

	public UEGSS2CMountUnlock()
		: base(258)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		switch_tid = os.unmarshal_int();
		tid = os.unmarshal_int();
		level = os.unmarshal_byte();
		mountStar = new byte[8];
		for (int i = 0; i < 8; i++)
		{
			mountStar[i] = os.unmarshal_byte();
		}
		bless = os.unmarshal_int();
	}
}
