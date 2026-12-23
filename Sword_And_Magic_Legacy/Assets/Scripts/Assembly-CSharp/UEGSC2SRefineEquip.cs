using GNET.Common;

public class UEGSC2SRefineEquip : UEGSCmd
{
	public sbyte packType;

	public ushort index;

	public byte refineIndex;

	public byte flag;

	public UEGSC2SRefineEquip()
		: base(125)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(packType);
		octetsStreamLE.marshal(index);
		octetsStreamLE.marshal(refineIndex);
		octetsStreamLE.marshal(flag);
		return octetsStreamLE;
	}
}
