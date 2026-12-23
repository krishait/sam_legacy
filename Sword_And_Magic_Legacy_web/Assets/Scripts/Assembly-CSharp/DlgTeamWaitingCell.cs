public class DlgTeamWaitingCell : DlgChild
{
	public UILabel NameLabel;

	public UILabel TimeLabel;

	public DlgButton CancelBtn;

	public UISprite Icon;

	private UETeamPlatformBaseMan.RegisterInfo mDungeonInfo;

	private int mCacheTime = -1;

	private DYNAMIC_INSTANCE_CONFIG config;

	public void UpdataInfo(UETeamPlatformBaseMan.RegisterInfo dungeonInfo)
	{
		CancelBtn.SetOnClickCallback(CancelMatchHandler);
		mDungeonInfo = dungeonInfo;
		config = UEDataUtil.GetDungeonConfig(dungeonInfo.instanceId);
		if (config == null)
		{
			return;
		}
		if (Icon != null)
		{
			if (mDungeonInfo.type == UETeamPlatformBaseMan.ClientPlatformType.RANDOM_INSTANCE)
			{
				UEUITools.SetSpriteName(Icon, UEDungeon.GetDungeonIcon((UEDungeon.DUNGEON_TYPE)config.type, true));
			}
			else
			{
				UEUITools.SetSpriteName(Icon, UEDungeon.GetDungeonIcon((UEDungeon.DUNGEON_TYPE)config.type, false));
			}
		}
		if (config.type == 3 || config.type == 1)
		{
			if (NameLabel != null)
			{
				if (mDungeonInfo.type == UETeamPlatformBaseMan.ClientPlatformType.RANDOM_INSTANCE)
				{
					NameLabel.text = UEGlobal.GetString("DUNGEON_RANDOM");
				}
				else
				{
					NameLabel.text = ((UEGlobal.GetDungeon() == null) ? string.Empty : UEGlobal.GetDungeon().GetNameWithDiffculty(config));
				}
			}
		}
		else if (config.type == 6)
		{
			if (NameLabel != null)
			{
				NameLabel.text = UEGlobal.GetString("ARENA_3V3");
			}
		}
		else if (config.type == 7)
		{
			if (NameLabel != null)
			{
				NameLabel.text = ((UEGlobal.GetDungeon() == null) ? string.Empty : UEGlobal.GetDungeon().GetNameWithDiffculty(config));
			}
		}
		else if (config.type == 8)
		{
			if (NameLabel != null)
			{
				NameLabel.text = UEGlobal.GetString("CHAOS_WAR");
			}
		}
		else if (config.type == 10)
		{
			if (NameLabel != null)
			{
				NameLabel.text = UEGlobal.GetString("BLOOD_WAR");
			}
		}
		else if (config.type == 13 && NameLabel != null)
		{
			NameLabel.text = UEGlobal.GetString("PLAYER_TRANSFORM");
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (TimeLabel != null)
		{
			int num = UETimeUtil.GetTime() - mDungeonInfo.BeginTime;
			if (mCacheTime != num)
			{
				TimeLabel.text = UIUtility.TimeToString(UETimeUtil.GetTime() - mDungeonInfo.BeginTime);
				mCacheTime = num;
			}
		}
	}

	private void CancelMatchHandler()
	{
		if (config == null)
		{
			return;
		}
		if (config.type == 3 || config.type == 1)
		{
			UETeamDungeonMan teamDungeonMan = UEGlobal.GetTeamDungeonMan();
			if (teamDungeonMan != null)
			{
				if (mDungeonInfo.type == UETeamPlatformBaseMan.ClientPlatformType.RANDOM_INSTANCE)
				{
					teamDungeonMan.DoRegisterCancel(0u);
				}
				else
				{
					teamDungeonMan.DoRegisterCancel(mDungeonInfo.instanceId);
				}
			}
		}
		else if (config.type == 6)
		{
			UEArenaMan arenaMan = UEGlobal.GetArenaMan();
			if (arenaMan != null)
			{
				arenaMan.DoRegisterCancel(0u);
			}
		}
		else if (config.type == 7)
		{
			UEBattleMan battleMan = UEGlobal.GetBattleMan();
			if (battleMan != null)
			{
				battleMan.DoRegisterCancel(mDungeonInfo.instanceId);
			}
		}
		else if (config.type == 8)
		{
			UEChaorsWarMan chaorsWarMan = UEGlobal.GetChaorsWarMan();
			if (chaorsWarMan != null)
			{
				chaorsWarMan.DoRegisterCancel(mDungeonInfo.instanceId);
			}
		}
		else if (config.type == 10)
		{
			UEBloodArenaMan bloodArenaMan = UEGlobal.GetBloodArenaMan();
			if (bloodArenaMan != null)
			{
				bloodArenaMan.DoRegisterCancel(mDungeonInfo.instanceId);
			}
		}
		else if (config.type == 13)
		{
			UEPlayerTransformMan playerTransformMan = UEGlobal.GetPlayerTransformMan();
			if (playerTransformMan != null)
			{
				playerTransformMan.CancelRegister();
			}
		}
	}
}
