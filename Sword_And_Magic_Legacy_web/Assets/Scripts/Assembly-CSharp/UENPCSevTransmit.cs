using GNET.Common;

public class UENPCSevTransmit : UENPCSev
{
	public ushort idTemp;

	public ushort idLine;

	public UENPCSevTransmit()
		: base(1)
	{
	}

	public override OctetsStreamLE Marshal(OctetsStreamLE os)
	{
		if (os == null)
		{
			return null;
		}
		os.marshal(idTemp);
		os.marshal(idLine);
		return os;
	}
}
