using GNET.Common;

public class UEGSS2CPlayerUnlockSkin : UEGSCmd
{
	public ushort skin_id;

	public long end_time;

	public UEGSS2CPlayerUnlockSkin()
		: base(208)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		skin_id = os.unmarshal_ushort();
		end_time = os.unmarshal_long();
	}
}
