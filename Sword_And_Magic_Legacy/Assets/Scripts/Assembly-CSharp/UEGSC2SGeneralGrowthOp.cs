using GNET.Common;

public class UEGSC2SGeneralGrowthOp : UEGSCmd
{
	public byte op_type;

	public int lib_id;

	public int pack_id;

	public UEGSC2SGeneralGrowthOp()
		: base(235)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(op_type);
		octetsStreamLE.marshal(lib_id);
		octetsStreamLE.marshal(pack_id);
		return octetsStreamLE;
	}
}
