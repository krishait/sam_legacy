using GNET.Common;

public class UEGSS2CPlayerSwitchEffectLVLRe : UEGSCmd
{
	public long playerID;

	public byte curEffectLV;

	public UEGSS2CPlayerSwitchEffectLVLRe()
		: base(151)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		playerID = os.unmarshal_long();
		curEffectLV = os.unmarshal_byte();
	}
}
