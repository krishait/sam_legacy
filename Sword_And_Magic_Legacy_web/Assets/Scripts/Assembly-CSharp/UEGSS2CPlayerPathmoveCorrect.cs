using GNET.Common;

public class UEGSS2CPlayerPathmoveCorrect : UEGSCmd
{
	public long pid;

	public uint path_tid;

	public int path_segment;

	public int time_acc;

	public UEGSS2CPlayerPathmoveCorrect()
		: base(99)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		pid = os.unmarshal_long();
		path_tid = os.unmarshal_uint();
		path_segment = os.unmarshal_int();
		time_acc = os.unmarshal_int();
	}
}
