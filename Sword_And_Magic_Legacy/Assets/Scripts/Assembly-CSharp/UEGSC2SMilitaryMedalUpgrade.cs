using GNET.Common;

public class UEGSC2SMilitaryMedalUpgrade : UEGSCmd
{
	public int big_level;

	public int index;

	public int medal_tid;

	public UEGSC2SMilitaryMedalUpgrade()
		: base(229)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(big_level);
		octetsStreamLE.marshal(index);
		octetsStreamLE.marshal(medal_tid);
		return octetsStreamLE;
	}
}
