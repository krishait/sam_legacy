public class UEGrowthyMan
{
	public static void SendGrowthySocialEvent(GROWTHY_SOCIAL_RSN rsn, string mid = "")
	{
	}

	public static void SendGrowthyAchievementEvent(GROWTHY_ACHIEVEMENT_TAG tag, GROWTHY_ACHIEVEMENT_CAT cat, string name, uint id)
	{
	}

	public static void SendGrowthyAuctionEvent(GROWTHY_AUCTION_TAG tag, int itemid = 0, string itemname = "", int itemprice = 0)
	{
	}

	public static void SendGrowthyGuildEvent(GROWTHY_GUILD_TAG tag, long guildid = 0L, short guildlevel = 0)
	{
	}

	public static void SendGrowthyPlayEndEvent(UEPlayEndParam param)
	{
	}

	public static void SendGrowthyItemEvent(UEItemParam param)
	{
	}

	public static void Send3V3DungeonEvent(UEGSS2CArenaResult gs)
	{
		if (gs == null || !UEDistrictConf.IsSouthEastMobileControl())
		{
			return;
		}
		byte b = 0;
		for (int i = 0; i < gs.info.Length; i++)
		{
			if (gs.info[i].roleId == UEGlobal.GetHostPlayerID())
			{
				b = gs.info[i].battle_faction;
				break;
			}
		}
		UEPlayEndParam param = new UEPlayEndParam
		{
			ULV = UEGlobal.GetHostPlayerLevel().ToString(),
			PlayedStage = UEDungeon.DUNGEON_TYPE.ARENA3V3.ToString()
		};
		GROWTHY_PLAYEND_PWIN win = ((b == (byte)gs.win_faction) ? GROWTHY_PLAYEND_PWIN.WIN : GROWTHY_PLAYEND_PWIN.LOSE);
		param.Win = win;
		param.LTG = GROWTHY_PLAYEND_TAG.PLAYEND.ToString();
		param.Mod = GROWTHY_PLAYEND_GMOD.EVENT;
		SendGrowthyPlayEndEvent(param);
	}

	public static void SendSingleDungeonEvent(UEGSS2CInstanceGrade cmd, DYNAMIC_INSTANCE_CONFIG cfg)
	{
		if (cmd != null && cfg != null && UEDistrictConf.IsSouthEastMobileControl())
		{
			UEPlayEndParam param = new UEPlayEndParam
			{
				PTM = cmd.used_time,
				EXPR = (int)cmd.exp,
				GOLD = (int)cmd.first_money,
				ULV = UEGlobal.GetHostPlayerLevel().ToString(),
				SCR = ((cmd.grade > 0) ? cmd.grade : 0)
			};
			if (cfg.type == 2)
			{
				param.LTG = GROWTHY_PLAYEND_TAG.PLAYEND.ToString();
				param.Mod = GROWTHY_PLAYEND_GMOD.TUTORIAL;
				param.PlayedStage = UEDungeon.DUNGEON_TYPE.NEWBIE.ToString();
			}
			else
			{
				GROWTHY_PLAYEND_PWIN_DTL winDtl = ((cmd.grade == 3) ? GROWTHY_PLAYEND_PWIN_DTL.STAR3 : ((cmd.grade != 2) ? GROWTHY_PLAYEND_PWIN_DTL.STAR1 : GROWTHY_PLAYEND_PWIN_DTL.STAR2));
				string playedStage = ((cfg.type != 0) ? UEDungeon.DUNGEON_TYPE.TEAM.ToString() : UEDungeon.DUNGEON_TYPE.SINGLE.ToString());
				GROWTHY_PLAYEND_PWIN win = ((cmd.grade > 0) ? GROWTHY_PLAYEND_PWIN.WIN : GROWTHY_PLAYEND_PWIN.LOSE);
				param.LTG = GROWTHY_PLAYEND_TAG.PLAYEND.ToString();
				param.Mod = GROWTHY_PLAYEND_GMOD.DUNGEUN;
				param.PlayedStage = playedStage;
				param.WinDtl = winDtl;
				param.Win = win;
			}
			SendGrowthyPlayEndEvent(param);
		}
	}

	public static void SendBattleDungeonEvent(UEGSS2CBattleResult cmd)
	{
		if (cmd == null || !UEDistrictConf.IsSouthEastMobileControl())
		{
			return;
		}
		byte b = 0;
		long num = 0L;
		for (int i = 0; i < cmd.info.Length; i++)
		{
			if (cmd.info[i].roleId == UEGlobal.GetHostPlayerID())
			{
				b = cmd.info[i].battle_faction;
				num = cmd.info[i].exp;
				break;
			}
		}
		string text = UEDungeon.DUNGEON_TYPE.BATTLE.ToString();
		GROWTHY_PLAYEND_PWIN win = ((b == (byte)cmd.win_faction) ? GROWTHY_PLAYEND_PWIN.WIN : GROWTHY_PLAYEND_PWIN.LOSE);
		SendGrowthyPlayEndEvent(new UEPlayEndParam
		{
			ULV = UEGlobal.GetHostPlayerLevel().ToString(),
			PlayedStage = UEDungeon.DUNGEON_TYPE.BATTLE.ToString(),
			Win = win,
			EXPR = (int)num,
			LTG = GROWTHY_PLAYEND_TAG.PLAYEND.ToString(),
			Mod = GROWTHY_PLAYEND_GMOD.EVENT
		});
	}

	public static void SendChaosBattleDungeonEvent(GROWTHY_PLAYEND_PWIN win, UEDungeon.DUNGEON_TYPE type)
	{
		if (UEDistrictConf.IsSouthEastMobileControl())
		{
			SendGrowthyPlayEndEvent(new UEPlayEndParam
			{
				ULV = UEGlobal.GetHostPlayerLevel().ToString(),
				PlayedStage = type.ToString(),
				Win = win,
				LTG = GROWTHY_PLAYEND_TAG.PLAYEND.ToString(),
				Mod = GROWTHY_PLAYEND_GMOD.EVENT
			});
		}
	}

	public static void SendUserInfo()
	{
	}

	public static void SendUserCharInfo(GROWTHY_USERCHAR_STAT state)
	{
	}

	public static void SendUserItemInfo(GROWTHY_USERITEM_CLASS itemClass, GROWTHY_USERITEM_STATETYPE itemState, string itemID, string itemLevel)
	{
	}
}
