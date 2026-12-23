using GNET.Common;

public class UEGSC2SPlayerUnlockEffectLv : UEGSCmd
{
	public byte effectLv;

	public UEGSC2SPlayerUnlockEffectLv()
		: base(69)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(effectLv);
		return octetsStreamLE;
	}
}
