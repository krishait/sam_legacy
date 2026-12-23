using GNET.Common;

public class UEGSS2CPlayerUnlockEffectLVLRe : UEGSCmd
{
	public byte maxActiveEffectLV;

	public UEGSS2CPlayerUnlockEffectLVLRe()
		: base(150)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		maxActiveEffectLV = os.unmarshal_byte();
	}
}
