using GNET.Common;

public class UEGSS2CLEAGUE_FREEWAR_SELF : UEGSCmd
{
	public long league_id;

	public int score;

	public UEGSS2CLEAGUE_FREEWAR_SELF()
		: base(165)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		league_id = os.unmarshal_long();
		score = os.unmarshal_int();
	}
}
