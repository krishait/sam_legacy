public class DlgChaosBattleKill : DlgPanel
{
	public UILabel killLabel;

	public UILabel rankLabel;

	public UISprite killHead;

	public UISprite victimHead;

	public int openGroupID;

	public int closeGroupID = 1;

	public string attackNameColor = "[c50000][b]{0}[/b][ffffff]";

	public string defenceNameColor = "[52b1e7][b]{0}[/b][ffffff]";

	private bool isCloseStart;

	public int animationClosetime = 400;

	public int playTime = 3000;

	private UECounter mStillConter;

	private UECounter mCloseCounter;

	public override void OnInit()
	{
		base.OnInit();
		mCloseCounter = new UECounter();
		mCloseCounter.period = (uint)animationClosetime;
		mCloseCounter.Reset();
		mStillConter = new UECounter();
		mStillConter.period = (uint)playTime;
		mStillConter.Reset();
	}

	public void CloseStart()
	{
		UEUITools.ResetTween(base.gameObject, openGroupID, true);
		UEUITools.ResetTween(base.gameObject, closeGroupID, true);
		UEUITools.PlayTween(base.gameObject, closeGroupID);
		isCloseStart = true;
	}

	protected override void Tick()
	{
		base.Tick();
		if (mStillConter != null && mStillConter.IncCounter(UEGlobal.GetTickTime()))
		{
			mStillConter.Reset();
			CloseStart();
		}
		if (isCloseStart && mCloseCounter != null && mCloseCounter.IncCounter(UEGlobal.GetTickTime()))
		{
			mCloseCounter.Reset();
			Close();
		}
	}

	public void SetHeadPic(long killid, byte killProf, byte killGender, byte victimProf, byte victimGender)
	{
		if (killHead != null)
		{
			if (killid != 0)
			{
				killHead.active = true;
				UEUITools.SetSpriteName(killHead, UEPlayerUtil.GetHeadIcon(killProf, killGender));
			}
			else
			{
				killHead.active = false;
			}
		}
		if (victimHead != null)
		{
			victimHead.active = true;
			UEUITools.SetSpriteName(victimHead, UEPlayerUtil.GetHeadIcon(victimProf, victimGender));
		}
	}

	public string SetColor(string name, bool isEmeny)
	{
		string empty = string.Empty;
		if (isEmeny)
		{
			return string.Format(attackNameColor, name);
		}
		return string.Format(defenceNameColor, name);
	}

	public void Refresh(UEGSCmd warInfo)
	{
		string empty = string.Empty;
		long killid = 0L;
		byte killProf = 0;
		byte killGender = 0;
		byte victimProf = 0;
		byte victimGender = 0;
		switch (warInfo.idCmd)
		{
		case 184:
		{
			UEGSS2CChaosWarInfo uEGSS2CChaosWarInfo = warInfo as UEGSS2CChaosWarInfo;
			if (uEGSS2CChaosWarInfo == null || uEGSS2CChaosWarInfo.victimInfo == null || uEGSS2CChaosWarInfo.killerInfo == null)
			{
				return;
			}
			killid = uEGSS2CChaosWarInfo.killerInfo.roleId;
			killProf = uEGSS2CChaosWarInfo.killerInfo.prof;
			killGender = uEGSS2CChaosWarInfo.killerInfo.gender;
			victimProf = uEGSS2CChaosWarInfo.victimInfo.prof;
			victimGender = uEGSS2CChaosWarInfo.victimInfo.gender;
			empty = ((uEGSS2CChaosWarInfo.killerInfo.roleId == 0 || uEGSS2CChaosWarInfo.killerInfo.roleId == uEGSS2CChaosWarInfo.victimInfo.roleId || string.IsNullOrEmpty(uEGSS2CChaosWarInfo.killerInfo.name)) ? string.Format(UEGlobal.GetString("CHAOS_WAR_INFO_LOSE_ACCIDENT"), uEGSS2CChaosWarInfo.victimInfo.name) : string.Format(UEGlobal.GetString("CHAOS_WAR_INFO_LOSE"), uEGSS2CChaosWarInfo.killerInfo.name, uEGSS2CChaosWarInfo.victimInfo.name));
			if (rankLabel != null)
			{
				string text = string.Format(UEGlobal.GetString("CHAOS_WAR_INFO_RANK"), uEGSS2CChaosWarInfo.victimInfo.name, uEGSS2CChaosWarInfo.victimInfo.rank);
				rankLabel.active = true;
				rankLabel.text = text;
				UEGlobal.AddChatMessage(text, UENetDef.ChatChannel.WORLD, -1L, null, 0, 0, null, -1L);
			}
			if (killLabel != null)
			{
				killLabel.text = empty;
				UEGlobal.AddChatMessage(empty, UENetDef.ChatChannel.BATTLE, -1L, null, 0, 0, null, -1L);
			}
			break;
		}
		case 190:
		{
			UEGSS2CBattleKillInfo uEGSS2CBattleKillInfo = warInfo as UEGSS2CBattleKillInfo;
			if (uEGSS2CBattleKillInfo == null)
			{
				return;
			}
			killid = uEGSS2CBattleKillInfo.killerInfo.roleId;
			killProf = uEGSS2CBattleKillInfo.killerInfo.prof;
			killGender = uEGSS2CBattleKillInfo.killerInfo.gender;
			victimProf = uEGSS2CBattleKillInfo.victimInfo.prof;
			victimGender = uEGSS2CBattleKillInfo.victimInfo.gender;
			empty = ((uEGSS2CBattleKillInfo.killerInfo.roleId == 0 || uEGSS2CBattleKillInfo.killerInfo.roleId == uEGSS2CBattleKillInfo.victimInfo.roleId || string.IsNullOrEmpty(uEGSS2CBattleKillInfo.killerInfo.name)) ? string.Format(UEGlobal.GetString("ARENA_INFO_LOSE_ACCIDENT"), SetColor(uEGSS2CBattleKillInfo.victimInfo.name, uEGSS2CBattleKillInfo.victimInfo.faction == 0)) : string.Format(UEGlobal.GetString("ARENA_INFO_LOSE"), SetColor(uEGSS2CBattleKillInfo.killerInfo.name, uEGSS2CBattleKillInfo.killerInfo.faction == 0), SetColor(uEGSS2CBattleKillInfo.victimInfo.name, uEGSS2CBattleKillInfo.victimInfo.faction == 0)));
			if (rankLabel != null)
			{
				rankLabel.active = false;
			}
			if (killLabel != null)
			{
				killLabel.text = empty;
				UEGlobal.AddChatMessage(empty, UENetDef.ChatChannel.WORLD, -1L, null, 0, 0, null, -1L);
			}
			break;
		}
		case 355:
		{
			UEGSS2CPlayerTransformKillInfo uEGSS2CPlayerTransformKillInfo = warInfo as UEGSS2CPlayerTransformKillInfo;
			if (uEGSS2CPlayerTransformKillInfo == null)
			{
				return;
			}
			killid = uEGSS2CPlayerTransformKillInfo.killer.roleId;
			killProf = uEGSS2CPlayerTransformKillInfo.killer.prof;
			killGender = uEGSS2CPlayerTransformKillInfo.killer.gender;
			victimProf = uEGSS2CPlayerTransformKillInfo.victim.prof;
			victimGender = uEGSS2CPlayerTransformKillInfo.victim.gender;
			empty = ((uEGSS2CPlayerTransformKillInfo.killer.roleId == 0 || uEGSS2CPlayerTransformKillInfo.killer.roleId == uEGSS2CPlayerTransformKillInfo.victim.roleId || string.IsNullOrEmpty(uEGSS2CPlayerTransformKillInfo.killer.name)) ? string.Format(UEGlobal.GetString("ARENA_INFO_LOSE_ACCIDENT"), uEGSS2CPlayerTransformKillInfo.victim.name) : string.Format(UEGlobal.GetString("ARENA_INFO_LOSE"), uEGSS2CPlayerTransformKillInfo.killer.name, uEGSS2CPlayerTransformKillInfo.victim.name));
			if (rankLabel != null)
			{
				rankLabel.active = false;
			}
			if (killLabel != null)
			{
				killLabel.text = empty;
				UEGlobal.AddChatMessage(empty, UENetDef.ChatChannel.WORLD, -1L, null, 0, 0, null, -1L);
			}
			break;
		}
		case 189:
		{
			UEGSS2CArenaKillInfo uEGSS2CArenaKillInfo = warInfo as UEGSS2CArenaKillInfo;
			if (uEGSS2CArenaKillInfo == null)
			{
				return;
			}
			killid = uEGSS2CArenaKillInfo.killerInfo.roleId;
			killProf = uEGSS2CArenaKillInfo.killerInfo.prof;
			killGender = uEGSS2CArenaKillInfo.killerInfo.gender;
			victimProf = uEGSS2CArenaKillInfo.victimInfo.prof;
			victimGender = uEGSS2CArenaKillInfo.victimInfo.gender;
			empty = ((uEGSS2CArenaKillInfo.killerInfo.roleId == 0 || uEGSS2CArenaKillInfo.killerInfo.roleId == uEGSS2CArenaKillInfo.victimInfo.roleId || string.IsNullOrEmpty(uEGSS2CArenaKillInfo.killerInfo.name)) ? string.Format(UEGlobal.GetString("ARENA_INFO_LOSE_ACCIDENT"), uEGSS2CArenaKillInfo.victimInfo.name) : string.Format(UEGlobal.GetString("ARENA_INFO_LOSE"), SetColor(uEGSS2CArenaKillInfo.killerInfo.name, uEGSS2CArenaKillInfo.killerInfo.faction == 0), SetColor(uEGSS2CArenaKillInfo.victimInfo.name, uEGSS2CArenaKillInfo.victimInfo.faction == 0)));
			if (rankLabel != null)
			{
				rankLabel.active = false;
			}
			if (killLabel != null)
			{
				killLabel.text = empty;
				UEGlobal.AddChatMessage(empty, UENetDef.ChatChannel.WORLD, -1L, null, 0, 0, null, -1L);
			}
			break;
		}
		case 286:
		{
			UEGSS2CBloodArenaKillInfo uEGSS2CBloodArenaKillInfo = warInfo as UEGSS2CBloodArenaKillInfo;
			if (uEGSS2CBloodArenaKillInfo == null)
			{
				return;
			}
			BLOOD_ARENA_CONFIG bloodArenaConfig = UEBloodArenaMan.GetBloodArenaConfig();
			PVPLADDER_CONFIG pVPLadderConfig = UEDataUtil.GetPVPLadderConfig();
			if (bloodArenaConfig == null || pVPLadderConfig == null)
			{
				return;
			}
			int[] pl_NPC_tid = bloodArenaConfig.pl_NPC_tid;
			int[] blood_NPC_tid = bloodArenaConfig.blood_NPC_tid;
			if (pl_NPC_tid == null || blood_NPC_tid == null)
			{
				return;
			}
			byte b = 0;
			int num = 0;
			string value = null;
			byte b2 = 0;
			int num2 = 0;
			string arg = null;
			if (UENetDef.IsNPCID(uEGSS2CBloodArenaKillInfo.killer.roleid))
			{
				int num3 = (int)(uEGSS2CBloodArenaKillInfo.killer.roleid & -72057594037927937L);
				DATA_TYPE dt;
				MONSTER_CONFIG mONSTER_CONFIG = UEGlobal.GetDataMan().GetData((uint)num3, ID_SPACE.ID_SPACE_CONFIG, out dt) as MONSTER_CONFIG;
				if (mONSTER_CONFIG != null)
				{
					value = mONSTER_CONFIG.name;
				}
				if (uEGSS2CBloodArenaKillInfo.killer.name_len == 1)
				{
					b = uEGSS2CBloodArenaKillInfo.killer.prof;
					num = uEGSS2CBloodArenaKillInfo.killer.gender;
				}
				else if (uEGSS2CBloodArenaKillInfo.killer.name_len == 0)
				{
					for (int i = 0; i < blood_NPC_tid.Length; i++)
					{
						if (blood_NPC_tid[i] != num3 || i < 0 || i >= pl_NPC_tid.Length)
						{
							continue;
						}
						int num4 = pl_NPC_tid[i];
						for (int j = 0; j < pVPLadderConfig.dataArray.Length; j++)
						{
							if (pVPLadderConfig.dataArray[j].shadow_id == num4)
							{
								b = (byte)pVPLadderConfig.dataArray[j].prof;
								num = pVPLadderConfig.dataArray[j].gender;
							}
						}
					}
				}
			}
			else
			{
				b = uEGSS2CBloodArenaKillInfo.killer.prof;
				num = uEGSS2CBloodArenaKillInfo.killer.gender;
				value = uEGSS2CBloodArenaKillInfo.killer.name;
			}
			if (UENetDef.IsNPCID(uEGSS2CBloodArenaKillInfo.victimplayer.roleid))
			{
				int num5 = (int)(uEGSS2CBloodArenaKillInfo.victimplayer.roleid & -72057594037927937L);
				DATA_TYPE dt2;
				MONSTER_CONFIG mONSTER_CONFIG2 = UEGlobal.GetDataMan().GetData((uint)num5, ID_SPACE.ID_SPACE_CONFIG, out dt2) as MONSTER_CONFIG;
				if (mONSTER_CONFIG2 != null)
				{
					arg = mONSTER_CONFIG2.name;
				}
				if (uEGSS2CBloodArenaKillInfo.victimplayer.name_len == 1)
				{
					b2 = uEGSS2CBloodArenaKillInfo.victimplayer.prof;
					num2 = uEGSS2CBloodArenaKillInfo.victimplayer.gender;
				}
				else if (uEGSS2CBloodArenaKillInfo.victimplayer.name_len == 0)
				{
					for (int k = 0; k < blood_NPC_tid.Length; k++)
					{
						if (blood_NPC_tid[k] != num5 || k < 0 || k >= pl_NPC_tid.Length)
						{
							continue;
						}
						int num6 = pl_NPC_tid[k];
						for (int l = 0; l < pVPLadderConfig.dataArray.Length; l++)
						{
							if (pVPLadderConfig.dataArray[l].shadow_id == num6)
							{
								b2 = (byte)pVPLadderConfig.dataArray[l].prof;
								num2 = pVPLadderConfig.dataArray[l].gender;
							}
						}
					}
				}
			}
			else
			{
				b2 = uEGSS2CBloodArenaKillInfo.victimplayer.prof;
				num2 = uEGSS2CBloodArenaKillInfo.victimplayer.gender;
				arg = uEGSS2CBloodArenaKillInfo.victimplayer.name;
			}
			killid = uEGSS2CBloodArenaKillInfo.killer.roleid;
			killProf = b;
			killGender = (byte)num;
			victimProf = b2;
			victimGender = (byte)num2;
			empty = ((uEGSS2CBloodArenaKillInfo.killer.roleid == 0 || uEGSS2CBloodArenaKillInfo.killer.roleid == uEGSS2CBloodArenaKillInfo.victimplayer.roleid || string.IsNullOrEmpty(value)) ? string.Format(UEGlobal.GetString("ARENA_INFO_LOSE_ACCIDENT"), arg) : string.Format(UEGlobal.GetString("ARENA_INFO_LOSE"), SetColor(value, uEGSS2CBloodArenaKillInfo.killer.faction == 0), SetColor(arg, uEGSS2CBloodArenaKillInfo.victimplayer.faction == 0)));
			if (rankLabel != null)
			{
				rankLabel.active = false;
			}
			if (killLabel != null)
			{
				killLabel.text = empty;
			}
			break;
		}
		}
		SetHeadPic(killid, killProf, killGender, victimProf, victimGender);
		mCloseCounter.Reset();
		mStillConter.Reset();
		isCloseStart = false;
		UEUITools.ResetTween(base.gameObject, closeGroupID, true);
		UEUITools.ResetTween(base.gameObject, openGroupID, true);
		UEUITools.PlayTween(base.gameObject, openGroupID);
	}
}
