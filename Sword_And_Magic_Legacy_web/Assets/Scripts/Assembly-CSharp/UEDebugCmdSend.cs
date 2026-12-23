using GNET.Common;

public class UEDebugCmdSend : UEGSCmd
{
	public OctetsStreamLE actualData = new OctetsStreamLE();

	public UEDebugCmdSend()
		: base(0)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		return actualData;
	}
}
