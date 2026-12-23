public class UEElsePlayerStateEnchant : UEElsePlayerState
{
	public UEElsePlayerStateEnchant(UEElsePlayerFSM fsm)
		: base(fsm)
	{
		base.idState = STATE_ID.STATE_ENCHANT;
	}

	public override bool Tick(uint deltime)
	{
		return true;
	}

	public override EVENT_RET OnEvent_InterruptSkill()
	{
		base.OnEvent_InterruptSkill();
		ChangeToStand();
		return EVENT_RET.PROCESSED;
	}
}
