using GNET.Common;

public class UEGSS2CPlayerSwitchSkinRe : UEGSCmd
{
	public long player_id;

	public ushort skin_id;

	public byte ret;

	public UEGSS2CPlayerSwitchSkinRe()
		: base(209)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		player_id = os.unmarshal_long();
		skin_id = os.unmarshal_ushort();
		ret = os.unmarshal_byte();
	}
}
