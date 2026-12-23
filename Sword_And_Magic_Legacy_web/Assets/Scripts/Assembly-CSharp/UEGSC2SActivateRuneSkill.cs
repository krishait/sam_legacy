using GNET.Common;

public class UEGSC2SActivateRuneSkill : UEGSCmd
{
	public byte rune_type;

	public byte skill_type;

	public ushort rune_skill_id;

	public UEGSC2SActivateRuneSkill()
		: base(52)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(rune_type);
		octetsStreamLE.marshal(skill_type);
		octetsStreamLE.marshal(rune_skill_id);
		return octetsStreamLE;
	}
}
