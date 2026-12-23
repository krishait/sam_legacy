public class UESubObjStateStand : UESubObjState
{
	public UESubObjStateStand(UESubObjFSM fsm)
		: base(fsm)
	{
		base.idState = STATE_ID.STATE_STAND;
	}

	public override bool Tick(uint deltime)
	{
		if (mSubObj.IsDead())
		{
			mSubObj.SetDead(true);
		}
		return base.Tick(deltime);
	}

	public override EVENT_RET OnEvent_Stand()
	{
		return base.OnEvent_Stand();
	}
}
