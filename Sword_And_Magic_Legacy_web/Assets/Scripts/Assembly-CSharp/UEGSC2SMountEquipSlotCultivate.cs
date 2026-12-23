using GNET.Common;

public class UEGSC2SMountEquipSlotCultivate : UEGSCmd
{
	public int mountID;

	public int slot;

	public UEGSC2SMountEquipSlotCultivate()
		: base(188)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(mountID);
		octetsStreamLE.marshal(slot);
		return octetsStreamLE;
	}
}
