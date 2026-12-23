using GNET.Common;

public class UEGSS2CMilitaryTitleChange : UEGSCmd
{
	public long playerID;

	public int military_big_level;

	public int military_small_level;

	public UEGSS2CMilitaryTitleChange()
		: base(367)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		playerID = os.unmarshal_long();
		military_big_level = os.unmarshal_int();
		military_small_level = os.unmarshal_int();
	}
}
