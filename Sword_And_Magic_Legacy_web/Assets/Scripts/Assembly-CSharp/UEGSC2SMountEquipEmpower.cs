using GNET.Common;

public class UEGSC2SMountEquipEmpower : UEGSCmd
{
	public byte location;

	public int num;

	public ushort[] slot;

	public UEGSC2SMountEquipEmpower()
		: base(142)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(location);
		octetsStreamLE.marshal(num);
		for (int i = 0; i < slot.Length; i++)
		{
			octetsStreamLE.marshal(slot[i]);
		}
		return octetsStreamLE;
	}
}
