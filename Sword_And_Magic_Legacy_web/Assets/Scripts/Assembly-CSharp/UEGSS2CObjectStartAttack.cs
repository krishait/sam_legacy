using GNET.Common;

public class UEGSS2CObjectStartAttack : UEGSCmd
{
	public long idAttacker;

	public long idTarget;

	public int skillId;

	public int skillLv;

	public byte attackStamp;

	public UEGSS2CObjectStartAttack()
		: base(17)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		idAttacker = os.unmarshal_long();
		idTarget = os.unmarshal_long();
		skillId = os.unmarshal_int();
		skillLv = os.unmarshal_int();
		attackStamp = os.unmarshal_byte();
	}
}
