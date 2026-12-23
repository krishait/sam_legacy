using GNET.Common;

public class UEGSC2SPlayerSwitchEffectLv : UEGSCmd
{
	public byte effectLv;

	public UEGSC2SPlayerSwitchEffectLv()
		: base(70)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(effectLv);
		return octetsStreamLE;
	}
}
