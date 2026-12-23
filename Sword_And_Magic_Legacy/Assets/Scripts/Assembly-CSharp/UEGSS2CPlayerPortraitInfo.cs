using GNET.Common;

public class UEGSS2CPlayerPortraitInfo : UEGSCmd
{
	public long npcid;

	public long roleid;

	public float scale;

	public byte prof;

	public byte gender;

	public ushort skin_id;

	public int weapon_tid;

	public UEGSS2CPlayerPortraitInfo()
		: base(239)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		npcid = os.unmarshal_long();
		roleid = os.unmarshal_long();
		scale = os.unmarshal_float();
		prof = os.unmarshal_byte();
		gender = os.unmarshal_byte();
		skin_id = os.unmarshal_ushort();
		weapon_tid = os.unmarshal_int();
	}
}
