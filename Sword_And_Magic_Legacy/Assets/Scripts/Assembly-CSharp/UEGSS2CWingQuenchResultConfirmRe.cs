using GNET.Common;

public class UEGSS2CWingQuenchResultConfirmRe : UEGSCmd
{
	public int wing_tid;

	public int pointIndex;

	public bool isSave;

	public int type;

	public int value;

	public UEGSS2CWingQuenchResultConfirmRe()
		: base(330)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		wing_tid = os.unmarshal_int();
		pointIndex = os.unmarshal_int();
		isSave = os.unmarshal_boolean();
		type = os.unmarshal_int();
		value = os.unmarshal_int();
	}
}
