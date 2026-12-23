using GNET.Common;

public class UEGSC2SLuckyDraw : UEGSCmd
{
	public byte fund_type;

	public byte draw_type;

	public UEGSC2SLuckyDraw()
		: base(39)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(fund_type);
		octetsStreamLE.marshal(draw_type);
		return octetsStreamLE;
	}
}
