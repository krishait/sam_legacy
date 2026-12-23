public class UEShortcutSkillServant : UEShortcutSkill
{
	public override int GetSlot()
	{
		return 5;
	}

	public override void Tick()
	{
		base.Tick();
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null || hostPlayer.Servant == null)
		{
			return;
		}
		if (hostPlayer.ChangedShapeConf != null && hostPlayer.ChangedShapeConf.is_unsummon_pet != 0)
		{
			mSkillID = 0;
			return;
		}
		int activeSkillID = (int)hostPlayer.Servant.GetActiveSkillID();
		if (activeSkillID > 0 && mSkillID != activeSkillID)
		{
			mShortcutCellDic.Clear();
			mShortcutCellDic.Add(activeSkillID, new ShortcutCellData());
		}
		mSkillID = activeSkillID;
	}
}
