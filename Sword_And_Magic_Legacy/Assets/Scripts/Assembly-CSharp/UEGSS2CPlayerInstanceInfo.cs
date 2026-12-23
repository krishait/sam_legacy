using GNET.Common;

public class UEGSS2CPlayerInstanceInfo : UEGSCmd
{
	public uint inst_id;

	public byte is_new_player;

	public UEGSS2CPlayerInstanceInfo()
		: base(107)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		inst_id = os.unmarshal_uint();
		is_new_player = os.unmarshal_byte();
	}
}
