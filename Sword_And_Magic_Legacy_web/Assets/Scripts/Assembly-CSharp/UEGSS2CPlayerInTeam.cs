using GNET.Common;

public class UEGSS2CPlayerInTeam : UEGSCmd
{
	public long id;

	public byte state;

	public UEGSS2CPlayerInTeam()
		: base(112)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		id = os.unmarshal_long();
		state = os.unmarshal_byte();
	}
}
