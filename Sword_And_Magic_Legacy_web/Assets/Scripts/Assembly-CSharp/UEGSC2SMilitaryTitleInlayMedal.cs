using GNET.Common;

public class UEGSC2SMilitaryTitleInlayMedal : UEGSCmd
{
	public int index;

	public int military_big_level;

	public int medal_slot;

	public UEGSC2SMilitaryTitleInlayMedal()
		: base(227)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(index);
		octetsStreamLE.marshal(military_big_level);
		octetsStreamLE.marshal(medal_slot);
		return octetsStreamLE;
	}
}
