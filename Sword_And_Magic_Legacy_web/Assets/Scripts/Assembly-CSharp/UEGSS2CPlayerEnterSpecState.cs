using GNET.Common;

public class UEGSS2CPlayerEnterSpecState : UEGSCmd
{
	public long playerId;

	public byte state;

	public int param;

	public UEGSS2CPlayerEnterSpecState()
		: base(205)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		playerId = os.unmarshal_long();
		state = os.unmarshal_byte();
		param = os.unmarshal_int();
	}
}
