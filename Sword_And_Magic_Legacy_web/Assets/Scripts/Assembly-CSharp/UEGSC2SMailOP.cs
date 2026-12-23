using GNET.Common;

public class UEGSC2SMailOP : UEGSCmd
{
	public uint mailCmdID;

	public uint len;

	public byte[] content;

	public UEGSC2SMailOP()
		: base(58)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(mailCmdID);
		octetsStreamLE.marshal(len);
		for (int i = 0; i < len; i++)
		{
			octetsStreamLE.marshal(content[i]);
		}
		return octetsStreamLE;
	}
}
