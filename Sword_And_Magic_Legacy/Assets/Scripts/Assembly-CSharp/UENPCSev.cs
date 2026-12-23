using GNET.Common;

public class UENPCSev
{
	public ushort sevType;

	public UENPCSev(ushort type)
	{
		sevType = type;
	}

	public virtual OctetsStreamLE Marshal(OctetsStreamLE os)
	{
		if (os == null)
		{
			return null;
		}
		os.marshal(sevType);
		return os;
	}
}
