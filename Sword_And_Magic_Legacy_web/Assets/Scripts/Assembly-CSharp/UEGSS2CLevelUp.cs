using GNET.Common;

public class UEGSS2CLevelUp : UEGSCmd
{
	public long idPlayer;

	public ushort LV;

	public UEGSS2CLevelUp()
		: base(33)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		idPlayer = os.unmarshal_long();
		LV = os.unmarshal_ushort();
	}
}
