using GNET.Common;

public class UEGSS2CPlayerChangeServantShape : UEGSCmd
{
	public long playerID;

	public uint servantShapeID;

	public UEGSS2CPlayerChangeServantShape()
		: base(210)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		playerID = os.unmarshal_long();
		servantShapeID = os.unmarshal_uint();
	}
}
