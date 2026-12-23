using GNET.Common;

public class UEGSC2SBindPartner : UEGSCmd
{
	public long bound_rid;

	public int act_id;

	public UEGSC2SBindPartner()
		: base(221)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(bound_rid);
		octetsStreamLE.marshal(act_id);
		return octetsStreamLE;
	}
}
