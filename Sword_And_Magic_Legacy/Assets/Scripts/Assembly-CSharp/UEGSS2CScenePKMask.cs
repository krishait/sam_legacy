using GNET.Common;

public class UEGSS2CScenePKMask : UEGSCmd
{
	public byte pk_mask;

	public uint owner_league_id;

	public UEGSS2CScenePKMask()
		: base(243)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		pk_mask = os.unmarshal_byte();
		owner_league_id = os.unmarshal_uint();
	}
}
