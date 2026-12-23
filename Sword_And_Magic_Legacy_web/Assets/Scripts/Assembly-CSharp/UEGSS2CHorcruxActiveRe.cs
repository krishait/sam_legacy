using GNET.Common;

public class UEGSS2CHorcruxActiveRe : UEGSCmd
{
	public long playerId;

	public uint horcruxId;

	public byte activeType;

	public UEGSS2CHorcruxActiveRe()
		: base(320)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		playerId = os.unmarshal_long();
		horcruxId = os.unmarshal_uint();
		activeType = os.unmarshal_byte();
	}
}
