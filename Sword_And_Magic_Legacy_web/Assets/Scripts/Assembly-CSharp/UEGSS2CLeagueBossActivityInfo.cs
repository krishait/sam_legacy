using GNET.Common;

public class UEGSS2CLeagueBossActivityInfo : UEGSCmd
{
	public uint boss_id;

	public uint left_time;

	public UEGSS2CLeagueBossActivityInfo()
		: base(182)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		boss_id = os.unmarshal_uint();
		left_time = os.unmarshal_uint();
	}
}
