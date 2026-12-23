using GNET.Common;

public class UEGSS2CPlayerRename : UEGSCmd
{
	public long playerID;

	public string newName;

	public UEGSS2CPlayerRename()
		: base(128)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		playerID = os.unmarshal_long();
		newName = os.unmarshal_String("Unicode");
	}
}
