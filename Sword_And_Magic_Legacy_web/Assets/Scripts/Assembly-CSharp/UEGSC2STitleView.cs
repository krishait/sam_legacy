using GNET.Common;

public class UEGSC2STitleView : UEGSCmd
{
	public short count;

	public int[] title;

	public UEGSC2STitleView()
		: base(74)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(count);
		for (int i = 0; i < count; i++)
		{
			octetsStreamLE.marshal(title[i]);
		}
		return octetsStreamLE;
	}
}
