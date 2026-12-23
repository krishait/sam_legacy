using GNET.Common;

public class UEGSC2SRename : UEGSCmd
{
	public bool isRandom;

	public string newName;

	public UEGSC2SRename()
		: base(57)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE os = base.Marshal();
		os.marshal(isRandom);
		UEDataUtil.MarshalString(newName, ref os);
		return os;
	}
}
