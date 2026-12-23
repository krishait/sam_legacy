using GNET.Common;

public class UEGSC2SQueryObjectInfo : UEGSCmd
{
	public long[] lstID;

	public UEGSC2SQueryObjectInfo()
		: base(14)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		int num = ((lstID != null) ? lstID.Length : 0);
		octetsStreamLE.marshal((ushort)num);
		for (int i = 0; i < num; i++)
		{
			octetsStreamLE.marshal(lstID[i]);
		}
		return octetsStreamLE;
	}
}
