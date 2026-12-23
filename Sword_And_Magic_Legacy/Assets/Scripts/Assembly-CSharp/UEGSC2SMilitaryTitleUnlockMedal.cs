using GNET.Common;

public class UEGSC2SMilitaryTitleUnlockMedal : UEGSCmd
{
	public int military_big_level;

	public int medal_slot;

	public UEGSC2SMilitaryTitleUnlockMedal()
		: base(226)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(military_big_level);
		octetsStreamLE.marshal(medal_slot);
		return octetsStreamLE;
	}
}
