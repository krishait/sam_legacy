using GNET.Common;

public class UEGSC2SSendInvitation : UEGSCmd
{
	public byte isFirst;

	public byte wedding_index;

	public uint len;

	public byte[] content;

	public UEGSC2SSendInvitation()
		: base(138)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(isFirst);
		octetsStreamLE.marshal(wedding_index);
		octetsStreamLE.marshal(len);
		octetsStreamLE.marshal(content);
		return octetsStreamLE;
	}
}
