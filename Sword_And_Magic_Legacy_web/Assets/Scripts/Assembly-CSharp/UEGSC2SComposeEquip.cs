using GNET.Common;

public class UEGSC2SComposeEquip : UEGSCmd
{
	public uint equip_tid;

	public byte item_count;

	public uint[] items;

	public UEGSC2SComposeEquip()
		: base(24)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(equip_tid);
		octetsStreamLE.marshal(item_count);
		if (items != null)
		{
			for (int i = 0; i < items.Length; i++)
			{
				octetsStreamLE.marshal(items[i]);
			}
		}
		return octetsStreamLE;
	}
}
