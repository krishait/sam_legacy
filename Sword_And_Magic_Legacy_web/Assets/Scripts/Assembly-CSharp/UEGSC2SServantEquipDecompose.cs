using GNET.Common;

public class UEGSC2SServantEquipDecompose : UEGSCmd
{
	public int equip_count;

	public ushort[] slots;

	public UEGSC2SServantEquipDecompose()
		: base(234)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(equip_count);
		if (slots != null)
		{
			for (int i = 0; i < slots.Length; i++)
			{
				octetsStreamLE.marshal(slots[i]);
			}
		}
		return octetsStreamLE;
	}
}
