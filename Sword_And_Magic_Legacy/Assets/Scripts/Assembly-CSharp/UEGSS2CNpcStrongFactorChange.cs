using GNET.Common;

public class UEGSS2CNpcStrongFactorChange : UEGSCmd
{
	public long nid;

	public float strong_factor;

	public uint time_cnt;

	public UEGSS2CNpcStrongFactorChange()
		: base(65)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		nid = os.unmarshal_long();
		strong_factor = os.unmarshal_float();
		time_cnt = os.unmarshal_uint();
	}
}
