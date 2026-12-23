using UEEngine;

public class UEHostUser
{
	private bool mHasDone;

	public UEHostUserSkill UserSkillMan { get; set; }

	public UEHostCoolTime CoolTimeMan { get; set; }

	public UEHostPackSet PackSet { get; set; }

	public UEHostUserSkin UserSkin { get; set; }

	public UEDungeon Dungeon { get; set; }

	public UESkillRuneMan SkillRuneMan { get; set; }

	public UEPassiveSkillMan PassiveSkillMan { get; set; }

	public UEHostTask UserTask { get; set; }

	public UETaskUIMan UITask { get; set; }

	public UEChatMan ChatMan { get; private set; }

	public UEFriendMan FriendMan { get; private set; }

	public UEMailMan MailMan { get; private set; }

	public UEHostServant HostServant { get; private set; }

	public UELottery LuckyDraw { get; private set; }

	public UEHelpHintMan HelpHintMan { get; private set; }

	public UEAutoMoveAgent AutoMoveAgent { get; set; }

	public UERobot Robot { get; set; }

	public UEHangUpTick HangupTick { get; set; }

	public UEHostMount HostMount { get; private set; }

	public UEHostUserChatSkin HostChatSkin { get; private set; }

	public UEMountMan MountMan { get; private set; }

	public UEMountSealMan MountSealMan { get; private set; }

	public UEHostInteratorMan InteratorMan { get; private set; }

	public UELeagueMan LeagueMan { get; private set; }

	public UETeamMan TeamMan { get; private set; }

	public UEHostTreasure HostTreasure { get; private set; }

	public UEArenaMan ArenaMan { get; private set; }

	public UETeamDungeonMan TeamDungeonMan { get; private set; }

	public UEBattleMan BattleMan { get; private set; }

	public UEChaorsWarMan ChaorsWarMan { get; private set; }

	public UEBloodArenaMan BloodArenaMan { get; private set; }

	public UEPlayerTransformMan PlayerTransformMan { get; private set; }

	public UERedPointMan RedPointMan { get; private set; }

	public UEQuickActionMan QuickActionMan { get; private set; }

	public UELinkOperateMan LinkOperateMan { get; private set; }

	public UETipTweenMan TipTweenMan { get; private set; }

	public UEHostWing HostWing { get; private set; }

	public UEWelfareMan WelfareMan { get; private set; }

	public UEActivityMan ActivityMan { get; private set; }

	public UELeagueActivityMan LeagueActivityMan { get; private set; }

	public UESceneInfoMan SceneInfoMan { get; private set; }

	public UEHostVip VipInfo { get; private set; }

	public UEFightPowerMan FightPower { get; private set; }

	public UEPlayerInfoCache PlayerInfoCache { get; private set; }

	public UEDemoPlayerMan DemoPlayerMan { get; private set; }

	public UEMessageCenterMan MessageCenterMan { get; private set; }

	public UETimeEvent TimeEvent { get; private set; }

	public UEAuctionMan AuctionMan { get; private set; }

	public UEExpCompensationMan ExpCompensation { get; private set; }

	public UELeagueBossMan LeagueBossMan { get; private set; }

	public UeHostSpread HostSpread { get; private set; }

	public UESkillBloodMan SkillBloodMan { get; private set; }

	public UESacrificeMan SacrificeMan { get; private set; }

	public UEHostMarry HostMarry { get; private set; }

	public UELatestGame LatestGame { get; private set; }

	public UEExchangeRandomMan ExchangeRandomMan { get; private set; }

	public UESkillLeagueMan SkillLeagueMan { get; private set; }

	public UEHostDuel HostDuel { get; set; }

	public UECampBattleMan CampBattle { get; set; }

	public UEQuickGoto QuickGoto { get; set; }

	public UEDailyExchangeLimitMan ExchangeLimitMan { get; set; }

	public UEHomeLandMan HomeLandMan { get; set; }

	public UEHomeSuitMan HomeSuitMan { get; set; }

	public UEHomeFunitureUpgradeMan HomeFunitureUpgradeMan { get; set; }

	public UEHomeCellMan HomeCellMan { get; set; }

	public UEHomeMaidMan HomeMaidMan { get; set; }

	public UEPKWatchMan PKWatchMan { get; set; }

	public UEHostHorcrux HorcruxMan { get; set; }

	public UEProgressMan ProgressMan { get; set; }

	public UEPreviewPush PreviewPush { get; set; }

	public UERedPacketMan RedPacketMan { get; set; }

	public UEHostLuckyAwake LuckyAwakeMan { get; set; }

	public UEHostHorcruxLattice HorcruxLatticeMan { get; set; }

	public UESpecialMapMan SpecialMapMan { get; set; }

	public UEMilitaryTitleMan MilitaryTitleMan { get; set; }

	public UEHostApocalypseMaze ApocalypseMazeMan { get; set; }

	public UECommonCultivateMan CommonCultivateMan { get; set; }

	public UEHostUser()
	{
		UserSkillMan = new UEHostUserSkill();
		CoolTimeMan = new UEHostCoolTime();
		PackSet = new UEHostPackSet();
		UserSkin = new UEHostUserSkin();
		Dungeon = new UEDungeon();
		SkillRuneMan = new UESkillRuneMan();
		PassiveSkillMan = new UEPassiveSkillMan();
		UserTask = new UEHostTask();
		UITask = new UETaskUIMan();
		ChatMan = new UEChatMan();
		FriendMan = new UEFriendMan();
		MailMan = new UEMailMan();
		HostServant = new UEHostServant();
		LuckyDraw = new UELottery();
		HelpHintMan = new UEHelpHintMan();
		AutoMoveAgent = new UEAutoMoveAgent();
		Robot = new UERobot();
		HangupTick = new UEHangUpTick();
		HostMount = new UEHostMount();
		MountMan = new UEMountMan();
		MountSealMan = new UEMountSealMan();
		InteratorMan = new UEHostInteratorMan();
		LeagueMan = new UELeagueMan();
		TeamMan = new UETeamMan();
		HostTreasure = new UEHostTreasure();
		ArenaMan = new UEArenaMan();
		BloodArenaMan = new UEBloodArenaMan();
		PlayerTransformMan = new UEPlayerTransformMan();
		BattleMan = new UEBattleMan();
		ChaorsWarMan = new UEChaorsWarMan();
		TeamDungeonMan = new UETeamDungeonMan();
		RedPointMan = new UERedPointMan();
		QuickActionMan = new UEQuickActionMan();
		LinkOperateMan = new UELinkOperateMan();
		TipTweenMan = new UETipTweenMan();
		HostWing = new UEHostWing();
		WelfareMan = new UEWelfareMan();
		ActivityMan = new UEActivityMan();
		LeagueActivityMan = new UELeagueActivityMan();
		SceneInfoMan = new UESceneInfoMan();
		VipInfo = new UEHostVip();
		FightPower = new UEFightPowerMan();
		PlayerInfoCache = new UEPlayerInfoCache();
		DemoPlayerMan = new UEDemoPlayerMan();
		MessageCenterMan = new UEMessageCenterMan();
		TimeEvent = new UETimeEvent();
		AuctionMan = new UEAuctionMan();
		ExpCompensation = new UEExpCompensationMan();
		LeagueBossMan = new UELeagueBossMan();
		HostSpread = new UeHostSpread();
		SkillBloodMan = new UESkillBloodMan();
		SacrificeMan = new UESacrificeMan();
		HostMarry = new UEHostMarry();
		LatestGame = new UELatestGame();
		ExchangeRandomMan = new UEExchangeRandomMan();
		SkillLeagueMan = new UESkillLeagueMan();
		HostDuel = new UEHostDuel();
		CampBattle = new UECampBattleMan();
		QuickGoto = new UEQuickGoto();
		ExchangeLimitMan = new UEDailyExchangeLimitMan();
		HomeLandMan = new UEHomeLandMan();
		HomeCellMan = new UEHomeCellMan();
		HomeMaidMan = new UEHomeMaidMan();
		PKWatchMan = new UEPKWatchMan();
		HorcruxMan = new UEHostHorcrux();
		ProgressMan = new UEProgressMan();
		HomeSuitMan = new UEHomeSuitMan();
		HomeFunitureUpgradeMan = new UEHomeFunitureUpgradeMan();
		PreviewPush = new UEPreviewPush();
		RedPacketMan = new UERedPacketMan();
		HostChatSkin = new UEHostUserChatSkin();
		LuckyAwakeMan = new UEHostLuckyAwake();
		HorcruxLatticeMan = new UEHostHorcruxLattice();
		SpecialMapMan = new UESpecialMapMan();
		MilitaryTitleMan = new UEMilitaryTitleMan();
		ApocalypseMazeMan = new UEHostApocalypseMaze();
		CommonCultivateMan = new UECommonCultivateMan();
	}

	public void Init()
	{
		if (!Dungeon.Init())
		{
			UELogMan.LogError("Failed to create host's dungeon");
		}
		if (!SkillRuneMan.Init())
		{
			UELogMan.LogError("Failed to create host's skillRune");
		}
		if (!PassiveSkillMan.Init())
		{
			UELogMan.LogError("Failed to create host's passiveSkill");
		}
		if (!PackSet.Init())
		{
			UELogMan.LogError("Failed to create host's inventoies");
		}
		if (!HostServant.Init())
		{
			UELogMan.LogError("Failed to create host's servant info");
		}
		if (!HelpHintMan.Init())
		{
			UELogMan.LogError("Failed to create helphint manager");
		}
		if (!WelfareMan.Init())
		{
			UELogMan.LogError("Failed to create Welfare manager");
		}
		if (!ActivityMan.Init())
		{
			UELogMan.LogError("Failed to create Activity manager");
		}
		if (!LeagueActivityMan.Init())
		{
			UELogMan.LogError("Failed to create Activity manager");
		}
		if (!LeagueBossMan.Init())
		{
			UELogMan.LogError("Failed to create LeagueBossMan");
		}
		if (!FightPower.Init())
		{
			UELogMan.LogError("Failed to create FightPower manager");
		}
		if (!PlayerInfoCache.Init())
		{
			UELogMan.LogError("Failed to create PlayerInfoCache");
		}
		if (!TimeEvent.Init())
		{
			UELogMan.LogError("Failed to create TimeEvent");
		}
		if (!ChatMan.Init())
		{
			UELogMan.LogError("Failed to create ChatMan");
		}
		if (!ExpCompensation.Init())
		{
			UELogMan.LogError("Failed to create ExpCompensation");
		}
		if (!SkillBloodMan.Init())
		{
			UELogMan.LogError("Failed to create SkillBloodMan");
		}
		if (!SacrificeMan.Init())
		{
			UELogMan.LogError("Failed to create SacrificeMan");
		}
		if (!LatestGame.Init())
		{
			UELogMan.LogError("Failed to create LatestGame");
		}
		if (!ExchangeRandomMan.Init())
		{
			UELogMan.LogError("Failed to create ExchangeRandomMan");
		}
		if (!SkillLeagueMan.Init())
		{
			UELogMan.LogError("Failed to create SkillLeagueMan");
		}
		if (!MountMan.Init())
		{
			UELogMan.LogError("Failed to create MountMan");
		}
		if (!ExchangeLimitMan.Init())
		{
			UELogMan.LogError("Failed to create ExchangeLimitMan");
		}
		if (!HomeLandMan.Init())
		{
			UELogMan.LogError("Failed to create HomeLandMan");
		}
		if (!HomeSuitMan.Init())
		{
			UELogMan.LogError("Failed to create HomeSuitMan");
		}
		if (!HomeFunitureUpgradeMan.Init())
		{
			UELogMan.LogError("Failed to create HomeFunitureUpgradeMan");
		}
		if (!HomeCellMan.Init())
		{
			UELogMan.LogError("Failed to create HomeCellMan");
		}
		if (!HomeMaidMan.Init())
		{
			UELogMan.LogError("Failed to create HomeMaidMan");
		}
		if (PreviewPush != null)
		{
			PreviewPush.Init();
		}
		if (!RedPacketMan.Init())
		{
			UELogMan.LogError("Failed to create RedPacketMan");
		}
		if (!HostChatSkin.Init())
		{
			UELogMan.LogError("Failed to create HostChatSkin");
		}
		if (!LuckyAwakeMan.Init())
		{
			UELogMan.LogError("Failed to create LuckyAwakeMan");
		}
		if (!HorcruxMan.Init())
		{
			UELogMan.LogError("Failed to create HorcruxMan");
		}
		if (!HorcruxLatticeMan.Init())
		{
			UELogMan.LogError("Failed to create HorcruxLatticeMan");
		}
		if (!SpecialMapMan.Init())
		{
			UELogMan.LogError("Failed to create SpecialMapMan");
		}
		if (!MilitaryTitleMan.Init())
		{
			UELogMan.LogError("Failed to create MilitaryTitleMan");
		}
		if (!ApocalypseMazeMan.Init())
		{
			UELogMan.LogError("Failed to create ApocalypseMazeMan");
		}
		if (!CommonCultivateMan.Init())
		{
			UELogMan.LogError("Failed to create ApocalypseMazeMan");
		}
	}

	public bool Tick(uint delTime)
	{
		if (CoolTimeMan != null)
		{
			CoolTimeMan.Tick(delTime);
		}
		if (Dungeon != null)
		{
			Dungeon.Tick(delTime);
		}
		if (ChatMan != null)
		{
			ChatMan.Tick(delTime);
		}
		if (HelpHintMan != null)
		{
			HelpHintMan.Tick(delTime);
		}
		if (AutoMoveAgent != null)
		{
			AutoMoveAgent.Tick();
		}
		if (InteratorMan != null)
		{
			InteratorMan.Tick(delTime);
		}
		if (Robot != null)
		{
			Robot.Tick(delTime);
		}
		if (HangupTick != null)
		{
			HangupTick.Tick(delTime);
		}
		if (SkillRuneMan != null)
		{
			SkillRuneMan.Tick(delTime);
		}
		if (LuckyDraw != null)
		{
			LuckyDraw.Tick(delTime);
		}
		if (TeamDungeonMan != null)
		{
			TeamDungeonMan.Tick(delTime);
		}
		if (ArenaMan != null)
		{
			ArenaMan.Tick(delTime);
		}
		if (BloodArenaMan != null)
		{
			BloodArenaMan.Tick(delTime);
		}
		if (PlayerTransformMan != null)
		{
			PlayerTransformMan.Tick(delTime);
		}
		if (BattleMan != null)
		{
			BattleMan.Tick(delTime);
		}
		if (ChaorsWarMan != null)
		{
			ChaorsWarMan.Tick(delTime);
		}
		if (RedPointMan != null)
		{
			RedPointMan.Tick(delTime);
		}
		if (QuickActionMan != null)
		{
			QuickActionMan.Tick(delTime);
		}
		if (LinkOperateMan != null)
		{
			LinkOperateMan.Tick(delTime);
		}
		if (TipTweenMan != null)
		{
			TipTweenMan.Tick(delTime);
		}
		if (UserSkin != null)
		{
			UserSkin.Tick(delTime);
		}
		if (LeagueMan != null)
		{
			LeagueMan.Tick(delTime);
		}
		if (LeagueActivityMan != null)
		{
			LeagueActivityMan.Tick(delTime);
		}
		if (LeagueBossMan != null)
		{
			LeagueBossMan.Tick(delTime);
		}
		if (FightPower != null)
		{
			FightPower.Tick(delTime);
		}
		if (PlayerInfoCache != null)
		{
			PlayerInfoCache.Tick(delTime);
		}
		if (DemoPlayerMan != null)
		{
			DemoPlayerMan.Tick(delTime);
		}
		if (MessageCenterMan != null)
		{
			MessageCenterMan.Tick(delTime);
		}
		if (TimeEvent != null)
		{
			TimeEvent.Tick(delTime);
		}
		if (WelfareMan != null)
		{
			WelfareMan.Tick(delTime);
		}
		if (ExpCompensation != null)
		{
			ExpCompensation.Tick(delTime);
		}
		if (SkillBloodMan != null)
		{
			SkillBloodMan.Tick(delTime);
		}
		if (SacrificeMan != null)
		{
			SacrificeMan.Tick(delTime);
		}
		if (LatestGame != null)
		{
			LatestGame.Tick(delTime);
		}
		if (ExchangeRandomMan != null)
		{
			ExchangeRandomMan.Tick(delTime);
		}
		if (SkillLeagueMan != null)
		{
			SkillLeagueMan.Tick(delTime);
		}
		if (HostMarry != null)
		{
			HostMarry.Tick(delTime);
		}
		if (CampBattle != null)
		{
			CampBattle.Tick(delTime);
		}
		if (HomeLandMan != null)
		{
			HomeLandMan.Tick(delTime);
		}
		if (HomeSuitMan != null)
		{
			HomeSuitMan.Tick(delTime);
		}
		if (PreviewPush != null)
		{
			PreviewPush.Tick(delTime);
		}
		if (RedPacketMan != null)
		{
			RedPacketMan.Tick(delTime);
		}
		if (HostChatSkin != null)
		{
			HostChatSkin.Tick(delTime);
		}
		if (LuckyAwakeMan != null)
		{
			LuckyAwakeMan.Tick(delTime);
		}
		if (UserTask != null)
		{
			UserTask.Tick(delTime);
		}
		if (SpecialMapMan != null)
		{
			SpecialMapMan.Tick(delTime);
		}
		if (MilitaryTitleMan != null)
		{
			MilitaryTitleMan.Tick(delTime);
		}
		UEGame game = UEGlobal.GetGame();
		if (ProgressMan != null && game != null)
		{
			ProgressMan.Tick(game.RealTickTime);
		}
		return true;
	}

	public void Release()
	{
		UserSkillMan = null;
		CoolTimeMan = null;
		PackSet.Release();
		PackSet = null;
		UserSkin = null;
		Dungeon.Release();
		Dungeon = null;
		SkillRuneMan = null;
		PassiveSkillMan = null;
		UserTask.Release();
		UserTask = null;
		UITask = null;
		ChatMan.Release();
		ChatMan = null;
		FriendMan = null;
		MailMan = null;
		HostServant = null;
		LuckyDraw = null;
		HelpHintMan = null;
		AutoMoveAgent = null;
		Robot = null;
		HangupTick = null;
		HostMount = null;
		MountMan = null;
		MountSealMan = null;
		InteratorMan = null;
		LeagueMan = null;
		HostTreasure = null;
		ArenaMan = null;
		BloodArenaMan = null;
		PlayerTransformMan = null;
		BattleMan = null;
		ChaorsWarMan = null;
		TeamDungeonMan = null;
		RedPointMan = null;
		QuickActionMan = null;
		LinkOperateMan = null;
		TipTweenMan = null;
		HostWing = null;
		WelfareMan = null;
		ActivityMan = null;
		LeagueActivityMan = null;
		SceneInfoMan = null;
		VipInfo = null;
		FightPower = null;
		PlayerInfoCache = null;
		MessageCenterMan = null;
		TimeEvent = null;
		AuctionMan = null;
		ExpCompensation = null;
		LeagueBossMan = null;
		HostSpread = null;
		SkillBloodMan = null;
		SacrificeMan = null;
		HostMarry = null;
		LatestGame.Release();
		LatestGame = null;
		SpecialMapMan.Release();
		SpecialMapMan = null;
		ExchangeRandomMan = null;
		if (DemoPlayerMan != null)
		{
			DemoPlayerMan.Release();
			DemoPlayerMan = null;
		}
		if (TeamMan != null)
		{
			TeamMan.Release();
			TeamMan = null;
		}
		RedPacketMan = null;
		HostChatSkin = null;
		LuckyAwakeMan = null;
		MilitaryTitleMan = null;
		ApocalypseMazeMan = null;
		CommonCultivateMan = null;
	}
}
