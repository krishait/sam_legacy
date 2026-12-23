using GNET.Common;

public class UEGSS2CServerStageChange : UEGSCmd
{
	public byte new_server_stage;

	public float exp_enhance_ratio;

	public byte online_change;

	public UEGSS2CServerStageChange()
		: base(274)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		new_server_stage = os.unmarshal_byte();
		exp_enhance_ratio = os.unmarshal_float();
		online_change = os.unmarshal_byte();
	}
}
