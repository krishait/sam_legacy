using GNET.Common;

public class UEGSS2CPlayerPathmoveStart : UEGSCmd
{
	public long pid;

	public uint path_tid;

	public int path_segment;

	public UEGSS2CPlayerPathmoveStart()
		: base(97)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		pid = os.unmarshal_long();
		path_tid = os.unmarshal_uint();
		path_segment = os.unmarshal_int();
	}
}
