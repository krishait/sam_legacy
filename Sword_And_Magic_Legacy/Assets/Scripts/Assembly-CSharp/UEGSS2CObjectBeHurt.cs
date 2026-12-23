using GNET.Common;

public class UEGSS2CObjectBeHurt : UEGSCmd
{
	public long attackerId;

	public int damage;

	public bool self_is_attacker;

	public UEGSS2CObjectBeHurt()
		: base(46)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		attackerId = os.unmarshal_long();
		damage = os.unmarshal_int();
		self_is_attacker = os.unmarshal_byte() == 1;
	}
}
