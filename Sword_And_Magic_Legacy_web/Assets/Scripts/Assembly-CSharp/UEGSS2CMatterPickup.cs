using GNET.Common;

public class UEGSS2CMatterPickup : UEGSCmd
{
	public long idMatter;

	public long idPlayer;

	public UEGSS2CMatterPickup()
		: base(25)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		idMatter = os.unmarshal_long();
		idPlayer = os.unmarshal_long();
	}
}
