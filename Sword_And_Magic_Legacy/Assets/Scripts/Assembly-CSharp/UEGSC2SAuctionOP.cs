using GNET.Common;

public class UEGSC2SAuctionOP : UEGSCmd
{
	public uint cmdID;

	public uint len;

	public byte[] content;

	public UEGSC2SAuctionOP()
		: base(60)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(cmdID);
		octetsStreamLE.marshal(len);
		for (int i = 0; i < len; i++)
		{
			octetsStreamLE.marshal(content[i]);
		}
		return octetsStreamLE;
	}
}
