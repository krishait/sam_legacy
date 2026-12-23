using GNET.Common;

public class UEGSC2SDecomposeEquip : UEGSCmd
{
	public struct EQUIP
	{
		public short index;

		public uint tid;
	}

	public ushort equip_count;

	public EQUIP[] equips;

	public UEGSC2SDecomposeEquip()
		: base(25)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(equip_count);
		if (equips != null)
		{
			for (int i = 0; i < equips.Length; i++)
			{
				octetsStreamLE.marshal(equips[i].index);
				octetsStreamLE.marshal(equips[i].tid);
			}
		}
		return octetsStreamLE;
	}
}
