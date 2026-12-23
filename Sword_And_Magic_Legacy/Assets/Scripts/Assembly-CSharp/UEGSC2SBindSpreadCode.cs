using GNET.Common;

public class UEGSC2SBindSpreadCode : UEGSCmd
{
	public uint size;

	public byte[] num;

	public UEGSC2SBindSpreadCode()
		: base(84)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(size);
		for (int i = 0; i < num.Length; i++)
		{
			octetsStreamLE.marshal(num[i]);
		}
		return octetsStreamLE;
	}
}
