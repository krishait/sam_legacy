using GNET.Common;

public class UEGSC2SLeagueOP : UEGSCmd
{
	public uint leagueCmdID;

	public uint len;

	public byte[] content;

	public UEGSC2SLeagueOP()
		: base(63)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(leagueCmdID);
		octetsStreamLE.marshal(len);
		for (int i = 0; i < len; i++)
		{
			octetsStreamLE.marshal(content[i]);
		}
		return octetsStreamLE;
	}
}
