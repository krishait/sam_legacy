using GNET.Common;

public class UEGSC2SPlayerUnlockSkin : UEGSCmd
{
	public ushort skinId;

	public byte unlock_type;

	public byte limit_type;

	public UEGSC2SPlayerUnlockSkin()
		: base(67)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(skinId);
		octetsStreamLE.marshal(unlock_type);
		octetsStreamLE.marshal(limit_type);
		return octetsStreamLE;
	}
}
