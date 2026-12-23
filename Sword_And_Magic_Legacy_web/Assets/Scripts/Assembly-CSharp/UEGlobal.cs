using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using GNET;
using GNET.Rpcdata;
using UEEngine;
using UEPlatform;
using UnityEngine;

public class UEGlobal
{
	public const float INVALID_POSVALUE = 9000000f;

	public static readonly Vector3 INVALID_POS;

	public const bool g_bAppActive = true;

	private static List<UIDataBountyTaskFake> bountyFakeData;

	private const string TEXTURES_PATH = "Interface&Atlas&Textures";

	public static UEGame GetGame()
	{
		return (UEMainFrame.Get() != null) ? UEMainFrame.Get().Game : null;
	}

	public static UEGameRun GetGameRun()
	{
		UEGame game = GetGame();
		return (game == null) ? null : game.GameRun;
	}

	public static UESession GetSession()
	{
		UEGame game = GetGame();
		return (game == null) ? null : game.GameSession;
	}

	public static UEHostPlayer GetHostPlayer()
	{
		UEGameRun gameRun = GetGameRun();
		return (gameRun == null) ? null : gameRun.HostPlayer;
	}

	public static string GetHostPlayerName()
	{
		UEHostPlayer hostPlayer = GetHostPlayer();
		return (hostPlayer == null) ? string.Empty : hostPlayer.Name;
	}

	public static long GetHostPlayerID()
	{
		UEHostPlayer hostPlayer = GetHostPlayer();
		return (hostPlayer == null) ? 0 : hostPlayer.CID;
	}

	public static int GetHostPlayerLevel()
	{
		UEHostPlayer hostPlayer = GetHostPlayer();
		return (hostPlayer != null) ? hostPlayer.Level : 0;
	}

	public static float GetHostPlayerExpRatio()
	{
		UEHostPlayer hostPlayer = GetHostPlayer();
		return (hostPlayer == null) ? 0f : hostPlayer.ServerExpRatio;
	}

	public static int GetServerStage()
	{
		UEHostPlayer hostPlayer = GetHostPlayer();
		return (hostPlayer != null) ? hostPlayer.ServerStage : 0;
	}

	public static UEConfig GetConfig()
	{
		UEGame game = GetGame();
		return (game == null) ? null : game.Config;
	}

	public static UEPlayerMan GetPlayerMan()
	{
		UEWorld curWorld = GetCurWorld();
		return (curWorld == null) ? null : curWorld.GetPlayerMan();
	}

	public static UENPCMan GetNPCMan()
	{
		UEWorld curWorld = GetCurWorld();
		return (curWorld == null) ? null : curWorld.GetNPCMan();
	}

	public static UEMatterMan GetMatterMan()
	{
		UEWorld curWorld = GetCurWorld();
		return (curWorld == null) ? null : curWorld.GetMatterMan();
	}

	public static UESubObjMan GetSubObjMan()
	{
		UEWorld curWorld = GetCurWorld();
		return (curWorld == null) ? null : curWorld.GetSubObjMan();
	}

	public static UEWeddingCarMan GetWeddingCarMan()
	{
		UEWorld curWorld = GetCurWorld();
		return (curWorld == null) ? null : curWorld.GetWeddingCarMan();
	}

	public static UEHomeFurnitureMan GetFurnitureMan()
	{
		UEWorld curWorld = GetCurWorld();
		return (curWorld == null) ? null : curWorld.GetHomeFurnitureMan();
	}

	public static UEMaidObjMan GetMaidObjMan()
	{
		UEWorld curWorld = GetCurWorld();
		return (curWorld == null) ? null : curWorld.GetMaidMan();
	}

	public static UEHomeLandObjMan GetHomeLandObjMan()
	{
		UEWorld curWorld = GetCurWorld();
		return (curWorld == null) ? null : curWorld.GetHomeLandObjMan();
	}

	public static UEWorld GetCurWorld()
	{
		UEGameRun gameRun = GetGameRun();
		return (gameRun == null) ? null : gameRun.GameWorld;
	}

	public static UEObject GetObject(long idobj, uint bornStamp = 0u, bool onlyAlive = false)
	{
		UEWorld curWorld = GetCurWorld();
		return (curWorld == null) ? null : curWorld.GetObject(idobj, bornStamp, onlyAlive);
	}

	public static UENPC GetNPC(long nid, uint bornStamp = 0u, bool onlyAlive = false)
	{
		UENPCMan nPCMan = GetNPCMan();
		return (nPCMan == null) ? null : nPCMan.GetNPC(nid, bornStamp, onlyAlive);
	}

	public static UENPC SeekOutNPC(long nid)
	{
		UENPCMan nPCMan = GetNPCMan();
		return (nPCMan == null) ? null : nPCMan.SeekOutNPC(nid);
	}

	public static UEHostUser GetHostUser()
	{
		UEGameRun gameRun = GetGameRun();
		return (gameRun == null) ? null : gameRun.HostUser;
	}

	public static UEHostInteratorMan GetHostInteratorMan()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.InteratorMan;
	}

	public static UEHostCoolTime GetCoolTimeMan()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.CoolTimeMan;
	}

	public static SkillsMan GetSkillMan()
	{
		UEGame game = GetGame();
		return (game == null) ? null : game.SkillDataMan;
	}

	public static SkillExpressionMan GetSkillExpMan()
	{
		return SkillExpressionMan.Instance;
	}

	public static DataMan GetDataMan()
	{
		UEGame game = GetGame();
		return (game == null) ? null : game.DataMan;
	}

	public static UIDataMan GetUIDataMan()
	{
		UEGame game = GetGame();
		return (game == null) ? null : game.UIDataMan;
	}

	public static UEPlayer GetPlayer(long cid, uint bornStamp = 0u, bool onlyAlive = false)
	{
		UEPlayerMan playerMan = GetPlayerMan();
		return (playerMan == null) ? null : playerMan.GetPlayer(cid, bornStamp, onlyAlive);
	}

	public static UEElsePlayer GetElsePlayer(long cid, uint bornStamp = 0u, bool onlyAlive = false)
	{
		UEPlayerMan playerMan = GetPlayerMan();
		return (playerMan == null) ? null : playerMan.GetElsePlayer(cid, bornStamp, onlyAlive);
	}

	public static UEElsePlayer SeekOutElsePlayer(long cid)
	{
		UEPlayerMan playerMan = GetPlayerMan();
		return (playerMan == null) ? null : playerMan.SeekOutElsePlayer(cid);
	}

	public static UEHostUserSkill GetHostUserSkill()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.UserSkillMan;
	}

	public static UEMatter GetMatter(long mid, uint bornStamp = 0u)
	{
		UEMatterMan matterMan = GetMatterMan();
		return (matterMan == null) ? null : matterMan.GetMatter(mid, bornStamp);
	}

	public static UEMessageCenterMan GetMessageCenter()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.MessageCenterMan;
	}

	public static UEProgressMan GetProgerssMan()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.ProgressMan;
	}

	public static UESubObj GetSubObj(long sid, uint bornStamp = 0u)
	{
		UESubObjMan subObjMan = GetSubObjMan();
		return (subObjMan == null) ? null : subObjMan.GetSubObj(sid, bornStamp);
	}

	public static UEObject GetObj(long id, uint bornStamp = 0u)
	{
		UEObject result = null;
		if (UENetDef.IsPlayerID(id))
		{
			result = GetPlayer(id);
		}
		else if (UENetDef.IsNPCID(id))
		{
			result = GetNPC(id);
		}
		else if (UENetDef.IsMatterID(id))
		{
			result = GetMatter(id);
		}
		else if (UENetDef.IsSubObjID(id))
		{
			result = GetSubObj(id);
		}
		return result;
	}

	public static UEObject GetHostPlayerTarget()
	{
		UEHostPlayer hostPlayer = GetHostPlayer();
		UEObject result = null;
		if (hostPlayer != null)
		{
			long selTarget = hostPlayer.GetSelTarget();
			if (selTarget > 0)
			{
				result = GetObject(selTarget);
			}
		}
		return result;
	}

	public static bool ApplySkillShortcut(int idSkill, bool showHint)
	{
		UEHostUserSkill hostUserSkill = GetHostUserSkill();
		if (hostUserSkill == null)
		{
			return false;
		}
		return hostUserSkill.ApplySkillShortcut(idSkill, showHint);
	}

	public static UEInventory GetHostEquipPack()
	{
		UEHostPackSet hostPackSet = GetHostPackSet();
		return (hostPackSet == null) ? null : hostPackSet.EquipPack;
	}

	public static string GetString(string str)
	{
		string text = null;
		if (GetConfig().DebugSet.changeText)
		{
			return str;
		}
		UEGame game = GetGame();
		if (game != null && game.GlobalStrMap != null)
		{
			text = game.GlobalStrMap.GetString(str);
		}
		if (text == null)
		{
			text = str;
		}
		return text;
	}

	public static string GetLuaTableString(string str)
	{
		string text = null;
		UEGame game = GetGame();
		if (game != null && game.LuaTableMap != null)
		{
			text = game.LuaTableMap.GetString(str);
		}
		if (text == null)
		{
			text = str;
		}
		return text;
	}

	public static string GetNetErrorMsg(NET_ERROR error)
	{
		string text = null;
		UEGame game = GetGame();
		if (game != null && game.NetErrorMsgMap != null)
		{
			text = game.NetErrorMsgMap.GetString(error.ToString());
		}
		if (text == null)
		{
			text = error.ToString();
		}
		return text;
	}

	public static string GetGSErrorMsg(GS_ERROR error)
	{
		string text = null;
		UEGame game = GetGame();
		if (game != null && game.GSErrorMsgMap != null)
		{
			text = game.GSErrorMsgMap.GetString(error.ToString());
		}
		if (text == null)
		{
			text = error.ToString();
		}
		return text;
	}

	public static void ShowNotify(string msg, DlgTipMan.MessageType tyep = DlgTipMan.MessageType.ERROR, bool showImmediately = false)
	{
		UETipMan.Instance.ShowNotify(msg, tyep, showImmediately);
	}

	public static void NotifyGetStrength(long amount)
	{
		DlgTipMan dlgTipMan = GetUIMan().OpenDialog<DlgTipMan>();
		if (dlgTipMan != null)
		{
			dlgTipMan.ShowStrengthTip(amount);
		}
	}

	public static void NotifyGetItem(UEIvtrItem item, int count = 1)
	{
		DlgTipMan dlgTipMan = GetUIMan().OpenDialog<DlgTipMan>();
		if (dlgTipMan != null)
		{
			dlgTipMan.ShowItemTip(item, count);
		}
	}

	public static void NotifyNetError(NET_ERROR error, bool popup = false)
	{
		if (!popup)
		{
			ShowNotify(GetNetErrorMsg(error));
			return;
		}
		UELogin.Get().EndLoginWait();
		string text = GetNetErrorMsg(error) + GetString("COMMA") + GetString("CLICK_BACK_TO_LOGIN");
		PopupMsgBox(DlgMsgBox.MB_STYLE.OK, text, string.Empty, (DlgMsgBox.MB_BUTTON whichBtn, object info1, object info2, object info3) =>
		{
			UESession session = GetSession();
			if (session != null)
			{
				session.DoBackToLogin();
			}
		});
	}

	public static void NotifyGSError(GS_ERROR error, int[] arrParam = null, bool popup = false, DlgMsgBox.MB_STYLE style = DlgMsgBox.MB_STYLE.OK, DlgMsgBox.DelegateMsgBox callback = null, object info1 = null, object info2 = null, object info3 = null)
	{
		string text = GetGSErrorMsg(error);
		if (arrParam != null && arrParam.Length > 0)
		{
			try
			{
				object[] array = new object[arrParam.Length];
				for (int i = 0; i < arrParam.Length; i++)
				{
					array[i] = new object();
					array[i] = arrParam[i];
				}
				text = string.Format(text, array);
			}
			catch (Exception ex)
			{
				text = GetGSErrorMsg(error);
				UELogMan.LogError("NotifyGSError error, " + ex.ToString());
			}
		}
		if (!popup)
		{
			ShowNotify(text);
		}
		else
		{
			PopupMsgBox(style, text, string.Empty, callback, info1, info2, info3);
		}
	}

	public static UEIvtrItem GetPackItem(IVTR_TYPE packType, int slot)
	{
		UEInventory hostPack = GetHostPack(packType);
		return (hostPack == null) ? null : hostPack.GetItem(slot);
	}

	public static UEInventory GetHostEquipment()
	{
		UEHostPackSet hostPackSet = GetHostPackSet();
		return (hostPackSet == null) ? null : hostPackSet.Equipment;
	}

	public static UEHostPackSet GetHostPackSet()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.PackSet;
	}

	public static UEInventory GetHostPack(IVTR_TYPE packType)
	{
		UEHostPackSet hostPackSet = GetHostPackSet();
		return (hostPackSet == null) ? null : hostPackSet.GetPack(packType);
	}

	public static UEDungeon GetDungeon()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.Dungeon;
	}

	public static UESkillRuneMan GetSkillRuneMan()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.SkillRuneMan;
	}

	public static UEPassiveSkillMan GetPassiveSkillMan()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.PassiveSkillMan;
	}

	public static UEHostServant GetHostServant()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.HostServant;
	}

	public static UEHostMount GetHostMount()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.HostMount;
	}

	public static UEMountMan GetMountMan()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.MountMan;
	}

	public static UEMountSealMan GetMountSealMan()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.MountSealMan;
	}

	public static UEHelpHintMan GetHelpMan()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.HelpHintMan;
	}

	public static UECampBattleMan GetCampBattleMan()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.CampBattle;
	}

	public static UEHomeLandMan GetHomelandMan()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.HomeLandMan;
	}

	public static UEHomeCellMan GetHomeCellMan()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.HomeCellMan;
	}

	public static UEHomeMaidMan GetHomeMaidMan()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.HomeMaidMan;
	}

	public static UEHomeSuitMan GetHomeSuitMan()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.HomeSuitMan;
	}

	public static UEHomeFunitureUpgradeMan GetHomeFunitureUpgradeMan()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.HomeFunitureUpgradeMan;
	}

	public static UIManager GetUIMan()
	{
		return UIManager.Instance;
	}

	public static uint GetTickTime()
	{
		UEGame game = GetGame();
		return (game != null) ? game.TickTime : 0u;
	}

	public static uint GetRealTickTime()
	{
		UEGame game = GetGame();
		return (game != null) ? game.RealTickTime : 0u;
	}

	public static UEHostUserSkin GetUserSkin()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.UserSkin;
	}

	public static UEHostUserChatSkin GetUserChatSkin()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.HostChatSkin;
	}

	public static UEHostHorcrux GetHostHorcruxMan()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.HorcruxMan;
	}

	public static UEHostHorcruxLattice GetHostHorcruxLatticeMan()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.HorcruxLatticeMan;
	}

	public static UEPreviewPush GetPreviewPush()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.PreviewPush;
	}

	public static UEImageEffect GetCurImageEffect()
	{
		if (UEEngineRoot.Scene != null && UEEngineRoot.UECamera != null && UEEngineRoot.UECamera.Camera != null)
		{
			UEImageEffect uEImageEffect = UEEngineRoot.UECamera.Camera.gameObject.GetComponent<UEImageEffect>();
			if (uEImageEffect == null)
			{
				uEImageEffect = UEEngineRoot.UECamera.Camera.gameObject.AddComponent<UEImageEffect>();
			}
			return uEImageEffect;
		}
		return null;
	}

	public static void PopupMsgBox(DlgMsgBox.MB_STYLE type, string text, string tittle, DlgMsgBox.DelegateMsgBox msgBoxCallBack = null, object info1 = null, object info2 = null, object info3 = null, bool btnPosChange = false, bool isTopest = false, bool showImmediately = false)
	{
		UEMsgBoxMan.Instance.PopupMsgBox(type, text, tittle, msgBoxCallBack, info1, info2, info3, btnPosChange, isTopest, showImmediately);
	}

	public static UEAutoMoveAgent GetAutoMoveAgent()
	{
		UEHostUser hostUser = GetHostUser();
		if (hostUser == null)
		{
			return null;
		}
		return hostUser.AutoMoveAgent;
	}

	public static UEHostTask GetHostTaskMan()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.UserTask;
	}

	public static UETaskUIMan GetTaskUIMan()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.UITask;
	}

	public static UETaskMan GetTaskMan()
	{
		UEGame game = GetGame();
		return (game == null) ? null : game.TaskMan;
	}

	public static UEXmlConfigMan GetXmlConfigMan()
	{
		return UEXmlConfigMan.GetInstance();
	}

	public static UEClientSpecialConf GetClientSpecialConf()
	{
		if (GetXmlConfigMan() != null)
		{
			return GetXmlConfigMan().GetConfig<UEClientSpecialConf>(UEXmlConfigMan.ConfigType.UEClientSpecialConf);
		}
		return null;
	}

	public static UEUIMiscConf GetUIMiscConf()
	{
		if (GetXmlConfigMan() != null)
		{
			return GetXmlConfigMan().GetConfig<UEUIMiscConf>(UEXmlConfigMan.ConfigType.UIMiscConf);
		}
		return null;
	}

	public static UEActionNames GetActionNames()
	{
		UEGame game = GetGame();
		return (game == null) ? null : game.ActionNames;
	}

	public static UEDialogMan GetDialogMan()
	{
		UEGameRun gameRun = GetGameRun();
		return (gameRun == null) ? null : gameRun.DialogMan;
	}

	public static UECamera GetCamera()
	{
		return UEEngineRoot.UECamera;
	}

	public static UESkill GetActiveSkillID(int btnID, int skillSetType = 0)
	{
		UESkill result = null;
		UEShortcutSet uEShortcutSet = null;
		switch (skillSetType)
		{
		case 0:
			uEShortcutSet = UEShortcutMan.Get().GetNormalSCSet();
			break;
		case 1:
			uEShortcutSet = UEShortcutMan.Get().GetChangedSCSet();
			break;
		}
		UEShortcutSkill uEShortcutSkill = ((uEShortcutSet == null) ? null : (uEShortcutSet.GetShortcut(btnID) as UEShortcutSkill));
		if (uEShortcutSkill != null)
		{
			return uEShortcutSkill.GetSkill();
		}
		return result;
	}

	public static void SetShadowLv(int lv)
	{
		UEWorld curWorld = GetCurWorld();
		UEConfig config = GetConfig();
		if (config != null)
		{
			config.SysSet.ShadowLevel = lv;
		}
		if (curWorld != null)
		{
			curWorld.SetShadowLv(lv);
		}
	}

	public static UECamCtrlMan GetCamCtrlMan()
	{
		UEGameRun gameRun = GetGameRun();
		return (gameRun == null) ? null : gameRun.CamCtrlMan;
	}

	public static UEChatMan GetChatMan()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.ChatMan;
	}

	public static UEFriendMan GetFriendMan()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.FriendMan;
	}

	public static UEMailMan GetMailMan()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.MailMan;
	}

	public static UEDemoPlayerMan GetDemoPlayerMan()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.DemoPlayerMan;
	}

	public static UELottery GetLottery()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.LuckyDraw;
	}

	public static UELeagueMan GetLeagueMan()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.LeagueMan;
	}

	public static UEHostTreasure GetHostTreasure()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.HostTreasure;
	}

	public static UETeamMan GetTeamMan()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.TeamMan;
	}

	public static UEQuickGoto GetQuickGoto()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.QuickGoto;
	}

	public static UEArenaMan GetArenaMan()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.ArenaMan;
	}

	public static UEBattleMan GetBattleMan()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.BattleMan;
	}

	public static UEChaorsWarMan GetChaorsWarMan()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.ChaorsWarMan;
	}

	public static UEPlayerTransformMan GetPlayerTransformMan()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.PlayerTransformMan;
	}

	public static UETeamDungeonMan GetTeamDungeonMan()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.TeamDungeonMan;
	}

	public static UEBloodArenaMan GetBloodArenaMan()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.BloodArenaMan;
	}

	public static int GetHostVipLevel()
	{
		UEHostVip vipInfo = GetVipInfo();
		return (vipInfo != null) ? vipInfo.VipLevel : 0;
	}

	public static UEHostVip GetVipInfo()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.VipInfo;
	}

	public static UeHostSpread GetSpreadInfo()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.HostSpread;
	}

	public static UEServerMan GetServerListMan()
	{
		UELogin uELogin = UELogin.Get();
		return (uELogin == null) ? null : uELogin.ServerListMan;
	}

	public static string GetCurServerName()
	{
		string result = string.Empty;
		UEServerMan serverListMan = GetServerListMan();
		if (serverListMan != null && serverListMan.SelectInfo != null)
		{
			result = serverListMan.SelectInfo.ServerName;
		}
		return result;
	}

	public static string GetPlayerName(long cid, bool autoGen)
	{
		if (cid == GetHostPlayerID())
		{
			return GetHostPlayerName();
		}
		if (GetPlayerInfoCache() != null)
		{
			return GetPlayerInfoCache().GetPlayerName(cid, autoGen);
		}
		return null;
	}

	public static void AddChannelMsgByKey(UENetDef.ChatChannel channel, string key, params object[] args)
	{
		if (!string.IsNullOrEmpty(key))
		{
			string msg = string.Format(GetString(key), args);
			AddChatMessage(msg, channel, -1L, null, 0, 0, null, -1L);
		}
	}

	public static void AddChatMessage(string msg, UENetDef.ChatChannel channel, long idPlayer = -1L, string playerName = null, byte flag = 0, byte caste = 0, UEIvtrItem item = null, long time = -1L, int vip = 0, int chatSkinID = -1)
	{
		if (string.IsNullOrEmpty(msg) || (!GetConfig().DebugSet.showLocalChat && channel == UENetDef.ChatChannel.LOCAL))
		{
			return;
		}
		if (idPlayer == GetHostPlayerID())
		{
			string url = UEEditItemBase.GetUrl(msg);
			if (!string.IsNullOrEmpty(url))
			{
				UEEditItemType uEEditItemType = UEEditItemBase.UnserializeItemType(url);
				if (uEEditItemType == UEEditItemType.Voice)
				{
					return;
				}
			}
		}
		UEChatMan.AddChatMessage(msg, channel, idPlayer, playerName, flag, caste, item, time, vip, chatSkinID);
	}

	public static ChatMsg AddFriendChatMessage(string msg, MsgOrientation dir, long idPlayer = -1L, bool isLastSavedMsg = false, byte emotion = 0, UEIvtrItem item = null, long time = -1L, int vip = 0, int chatSkinID = -1)
	{
		if (string.IsNullOrEmpty(msg))
		{
			return null;
		}
		return UEChatMan.AddFriendChatMessage(msg, dir, idPlayer, isLastSavedMsg, emotion, item, time, vip, chatSkinID);
	}

	public static UEInstance GetInsanceConf()
	{
		return GetXmlConfigMan().GetConfig<UEInstance>(UEXmlConfigMan.ConfigType.Instance);
	}

	public static InstanceInfo GetInstanceInfo(int instanceId)
	{
		UEInstance insanceConf = GetInsanceConf();
		return (insanceConf == null) ? null : insanceConf.GetInstanceInfo(instanceId);
	}

	public static UEItemPriceConf GetItemPriceConf()
	{
		return GetXmlConfigMan().GetConfig<UEItemPriceConf>(UEXmlConfigMan.ConfigType.ItemPrice);
	}

	public static int GetItemPrice(int itemID)
	{
		int result = 0;
		UEItemPriceConf itemPriceConf = GetItemPriceConf();
		if (itemPriceConf != null)
		{
			result = itemPriceConf.GetPrice(itemID);
		}
		return result;
	}

	public static UEItemPriceConf.CostType GetItemCostType(int itemID)
	{
		UEItemPriceConf.CostType result = UEItemPriceConf.CostType.BIND_CASH;
		UEItemPriceConf itemPriceConf = GetItemPriceConf();
		if (itemPriceConf != null)
		{
			result = itemPriceConf.GetCostType(itemID);
		}
		return result;
	}

	public static int GetItemMaxCount(int itemID)
	{
		int result = 0;
		UEItemPriceConf itemPriceConf = GetItemPriceConf();
		if (itemPriceConf != null)
		{
			result = itemPriceConf.GetMaxCount(itemID);
		}
		return result;
	}

	public static UEWeaponEnhanceConf.WeaponEnhanceSetting GetWeaponEnhanceSetting(int prof, int lv)
	{
		UEWeaponEnhanceConf config = GetXmlConfigMan().GetConfig<UEWeaponEnhanceConf>(UEXmlConfigMan.ConfigType.WeaponEnhance);
		if (config != null)
		{
			return config.GetSettingByProfAndLv(prof, lv);
		}
		return null;
	}

	public static List<UEWeaponEnhanceConf.WeaponEnhanceSetting> GetProfWeaponEnhanceSetting(int prof)
	{
		UEWeaponEnhanceConf config = GetXmlConfigMan().GetConfig<UEWeaponEnhanceConf>(UEXmlConfigMan.ConfigType.WeaponEnhance);
		if (config != null)
		{
			return config.GetProfEnhanceSettings(prof);
		}
		return null;
	}

	public static bool CheckNameBadWords(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return false;
		}
		for (int k = 0; k < name.Length; k++)
		{
			char c = name[k];
			if (char.IsWhiteSpace(c) || c == ' ')
			{
				ShowNotify(GetString("INVALID_NAME_BLANK"));
				return false;
			}
			if (char.IsControl(c) || char.IsSurrogate(c) || c == '[' || c == ']')
			{
				return false;
			}
			// Allowed characters:
			// Only standard ASCII alphanumeric and underscore: '0'..'9', 'A'..'Z', 'a'..'z', '_'
			bool isAsciiAlnum = (c >= '0' && c <= '9') || (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || c == '_';
			if (!isAsciiAlnum)
			{
				return false;
			}
		}
		List<string> list = ((GetGame() == null) ? null : GetGame().LstBadNames);
		if (list != null && list.Count > 0)
		{
			for (int i = 0; i < list.Count; i++)
			{
				if (!string.IsNullOrEmpty(list[i]) && name.Contains(list[i]))
				{
					return false;
				}
			}
		}
		list = ((GetGame() == null) ? null : GetGame().LstBadWords);
		if (list != null && list.Count > 0)
		{
			for (int j = 0; j < list.Count; j++)
			{
				if (!string.IsNullOrEmpty(list[j]) && name.Contains(list[j]))
				{
					return false;
				}
			}
		}
		return true;
	}

	public static string FilterBadWords(string input)
	{
		if (string.IsNullOrEmpty(input))
		{
			return null;
		}
		input = UEUITools.RemoveNewLine(input);
		if (string.IsNullOrEmpty(input))
		{
			return null;
		}
		List<string> list = ((GetGame() == null) ? null : GetGame().LstBadWords);
		if (list == null || list.Count <= 0)
		{
			return input;
		}
		char[] array = input.ToCharArray();
		string empty = string.Empty;
		for (int i = 0; i < list.Count; i++)
		{
			if (string.IsNullOrEmpty(list[i]) || !input.Contains(list[i]))
			{
				continue;
			}
			empty = string.Empty;
			for (int j = 0; j < list[i].Length; j++)
			{
				empty += "*";
			}
			empty = input.Replace(list[i], empty);
			for (int k = 0; k < empty.Length; k++)
			{
				if (empty[k] == '*')
				{
					array[k] = '*';
				}
			}
		}
		return new string(array);
	}

	public static bool IsFakeBountyTask(uint taskID)
	{
		if (bountyFakeData == null)
		{
			bountyFakeData = UIDataUtil.GetLstBountyTaskFake();
		}
		if (bountyFakeData != null)
		{
			for (int i = 0; i < bountyFakeData.Count; i++)
			{
				if (bountyFakeData[i].taskId == (int)taskID)
				{
					return true;
				}
			}
		}
		return false;
	}

	public static UERobot GetRobot()
	{
		UEHostUser hostUser = GetHostUser();
		if (hostUser != null)
		{
			return hostUser.Robot;
		}
		return null;
	}

	public static bool IsRobotRunning()
	{
		UERobot robot = GetRobot();
		if (robot != null)
		{
			return robot.IsRunning();
		}
		return false;
	}

	public static UELatestGame GetLatestGame()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.LatestGame;
	}

	public static UELeague GetHostLeague()
	{
		UEHostPlayer hostPlayer = GetHostPlayer();
		return (hostPlayer == null) ? null : hostPlayer.GetLeague();
	}

	public static bool IsCamGame2DMode()
	{
		UEGameCamCtrl uEGameCamCtrl = ((GetCamCtrlMan() == null) ? null : GetCamCtrlMan().GetCurCtrlAsGame());
		if (uEGameCamCtrl != null)
		{
			return GetGame().Config.GameSet.isGameCam2DMode;
		}
		return false;
	}

	public static int GetPlayerLevel()
	{
		UEHostPlayer hostPlayer = GetHostPlayer();
		if (hostPlayer == null)
		{
			return -1;
		}
		return hostPlayer.Level;
	}

	public static UEHostDef.HostProp GetHostProp()
	{
		UEHostPlayer hostPlayer = GetHostPlayer();
		return (hostPlayer == null) ? null : hostPlayer.ExtProp;
	}

	public static UEQuickActionMan GetQuickActionMan()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.QuickActionMan;
	}

	public static UERedPointMan GetRedPointMan()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.RedPointMan;
	}

	public static UERedPacketMan GetRedPacketMan()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.RedPacketMan;
	}

	public static UELinkOperateMan GetLinkOperateMan()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.LinkOperateMan;
	}

	public static UEExpCompensationMan GetExpCompensation()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.ExpCompensation;
	}

	public static int GetHostAdventureLv()
	{
		UEHostPlayer hostPlayer = GetHostPlayer();
		if (hostPlayer != null)
		{
			return hostPlayer.GetReputaionByIndex(UEHostDef.ReputationIndex.PLAYER_REPU_ADVENTURE_LEVEL);
		}
		return 0;
	}

	public static int GetHostUsingContribute()
	{
		UEHostPlayer hostPlayer = GetHostPlayer();
		if (hostPlayer != null)
		{
			return hostPlayer.GetReputaionByIndex(UEHostDef.ReputationIndex.PLAYER_REPU_CONTRIBUTION);
		}
		return 0;
	}

	public static string GetBountyTaskFinishState()
	{
		List<uint> list = new List<uint>();
		int hostAdventureLv = GetHostAdventureLv();
		List<UIDataBountyTaskFake> lstBountyTaskFake = UIDataUtil.GetLstBountyTaskFake();
		if (lstBountyTaskFake != null)
		{
			for (int i = 0; i < lstBountyTaskFake.Count; i++)
			{
				if (lstBountyTaskFake[i].adventureLV == hostAdventureLv)
				{
					list.Add((uint)lstBountyTaskFake[i].taskId);
				}
			}
		}
		if (list.Count < 1)
		{
			List<UIDataBountyTask> lstBountyTask = UIDataUtil.GetLstBountyTask();
			if (lstBountyTask != null)
			{
				for (int j = 0; j < lstBountyTask.Count; j++)
				{
					list.Add((uint)lstBountyTask[j].taskID);
				}
			}
		}
		UEHostTask hostTaskMan = GetHostTaskMan();
		if (hostTaskMan != null)
		{
			int num = 0;
			for (int k = 0; k < list.Count; k++)
			{
				if (hostTaskMan.IsTaskComplete(list[k]))
				{
					num++;
				}
			}
			return num + "/" + list.Count;
		}
		return string.Empty;
	}

	public static bool IsBountyTaskFinished()
	{
		List<uint> list = new List<uint>();
		int hostAdventureLv = GetHostAdventureLv();
		List<UIDataBountyTaskFake> lstBountyTaskFake = UIDataUtil.GetLstBountyTaskFake();
		if (lstBountyTaskFake != null)
		{
			for (int i = 0; i < lstBountyTaskFake.Count; i++)
			{
				if (lstBountyTaskFake[i].adventureLV == hostAdventureLv)
				{
					list.Add((uint)lstBountyTaskFake[i].taskId);
				}
			}
		}
		if (list.Count < 1)
		{
			List<UIDataBountyTask> lstBountyTask = UIDataUtil.GetLstBountyTask();
			if (lstBountyTask != null)
			{
				for (int j = 0; j < lstBountyTask.Count; j++)
				{
					list.Add((uint)lstBountyTask[j].taskID);
				}
			}
		}
		UEHostTask hostTaskMan = GetHostTaskMan();
		if (hostTaskMan != null)
		{
			int num = 0;
			for (int k = 0; k < list.Count; k++)
			{
				if (hostTaskMan.IsTaskComplete(list[k]))
				{
					num++;
				}
			}
			return num >= list.Count;
		}
		return false;
	}

	public static int[] GetAdventureLVFinishedStates()
	{
		int[] array = new int[3];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = 0;
		}
		List<UIDataAdventure> lstAdventure = UIDataUtil.GetLstAdventure();
		if (lstAdventure == null)
		{
			return array;
		}
		UEHostTask hostTaskMan = GetHostTaskMan();
		if (hostTaskMan == null)
		{
			return array;
		}
		for (int j = 0; j < lstAdventure.Count; j++)
		{
			bool flag = hostTaskMan.IsTaskComplete((uint)lstAdventure[j].simple_id);
			if (hostTaskMan.IsTaskComplete((uint)lstAdventure[j].hard_id))
			{
				array[0]++;
			}
			else if (flag)
			{
				array[1]++;
			}
			else
			{
				array[2]++;
			}
		}
		return array;
	}

	public static UIAtlasMan GetAtlasMan()
	{
		return UIAtlasMan.Instance;
	}

	public static string GetHostMatsterStr(int branch)
	{
		string empty = string.Empty;
		UEHostPlayer hostPlayer = GetHostPlayer();
		if (hostPlayer != null && hostPlayer.ExtProp != null && hostPlayer.ExtProp.master != null && branch < hostPlayer.ExtProp.master.Length && branch >= 0)
		{
			return GetMasterOrResistString(hostPlayer.ExtProp.master[branch]);
		}
		return empty;
	}

	public static string GetHostResistStr(int branch)
	{
		string empty = string.Empty;
		UEHostPlayer hostPlayer = GetHostPlayer();
		if (hostPlayer != null && hostPlayer.ExtProp != null && hostPlayer.ExtProp.resist != null && branch < hostPlayer.ExtProp.resist.Length && branch >= 0)
		{
			return GetMasterOrResistString(hostPlayer.ExtProp.resist[branch]);
		}
		return empty;
	}

	public static string GetMasterOrResistString(int val)
	{
		return GetMasterOrResistFloat(val) + "%";
	}

	public static float GetMasterOrResistFloat(int val)
	{
		val *= 100;
		float num = (float)val * 0.0005f;
		return (float)Math.Round(num, 4);
	}

	public static bool IsMasterOrResist(int index)
	{
		if (index >= 20 && index <= 29)
		{
			return true;
		}
		if (index >= 62 && index <= 63)
		{
			return true;
		}
		if (index >= 74 && index <= 77)
		{
			return true;
		}
		return false;
	}

	public static void ClearAllPlatformInfo()
	{
		UETeamDungeonMan teamDungeonMan = GetTeamDungeonMan();
		if (teamDungeonMan != null)
		{
			teamDungeonMan.ClearAllInfo();
		}
		UEArenaMan arenaMan = GetArenaMan();
		if (arenaMan != null)
		{
			arenaMan.ClearAllInfo();
		}
		UEBloodArenaMan bloodArenaMan = GetBloodArenaMan();
		if (bloodArenaMan != null)
		{
			bloodArenaMan.ClearAllInfo();
		}
		UEPlayerTransformMan playerTransformMan = GetPlayerTransformMan();
		if (playerTransformMan != null)
		{
			playerTransformMan.ClearAllInfo();
		}
	}

	public static DlgTarget GetCurTargetUI()
	{
		if (GetUIMan() != null)
		{
			DlgTargetMain dialog = GetUIMan().GetDialog<DlgTargetMain>();
			if (dialog != null)
			{
				return dialog.GetCurTarget();
			}
		}
		return null;
	}

	public static UETipTweenMan GetTipTweenMan()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.TipTweenMan;
	}

	public static bool IsSessionGameState()
	{
		UESession session = GetSession();
		if (session != null)
		{
			return session.IsSessionGameState();
		}
		return false;
	}

	public static bool IsInBlackList(long playerID)
	{
		if (UENetDef.IsPlayerID(playerID))
		{
			UEFriendMan friendMan = GetFriendMan();
			return friendMan != null && friendMan.IsInBlackList(playerID);
		}
		return false;
	}

	public static UEAuctionMan GetAuctionMan()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.AuctionMan;
	}

	public static UEWelfareMan GetWelfareMan()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.WelfareMan;
	}

	public static UEActivityMan GetActivityMan()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.ActivityMan;
	}

	public static UELeagueActivityMan GetLeagueActivityMan()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.LeagueActivityMan;
	}

	public static UESceneInfoMan GetSceneInfoMan()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.SceneInfoMan;
	}

	public static UEPlayerInfoCache GetPlayerInfoCache()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.PlayerInfoCache;
	}

	public static UEHelpHintMan GetHelpHintMan()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.HelpHintMan;
	}

	public static UEHangUpTick GetUEHangUpTick()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.HangupTick;
	}

	public static UETitleMan GetTitleMan()
	{
		return UETitleMan.Get();
	}

	public static UEFightPowerMan GetFightPowerMan()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.FightPower;
	}

	public static void ExitGame()
	{
		UELogMan.LogMsg("ExitGame!!!!");
		try
		{
			if (UEGlobal.GetConfig() != null)
			{
				UEGlobal.GetConfig().SaveSystemSetting();
			}
			PlayerPrefs.Save();
		}
		catch {}

		GameObject gameObject = GameObject.Find("MainFramework");
		if (gameObject != null)
		{
			try { UnityEngine.Object.Destroy(gameObject); } catch {}
		}

#if UNITY_EDITOR
		UnityEditor.EditorApplication.isPlaying = false;
#else
		Application.Quit();
#if UNITY_ANDROID
		try
		{
			using (AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
			{
				using (AndroidJavaObject activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
				{
					if (activity != null)
					{
						activity.Call("finish");
					}
				}
			}
		}
		catch {}
#endif
#endif
	}

	public static bool IsUseChannelSDK()
	{
		if (Platform.ForceNoSDK)
		{
			return false;
		}
		return true;
	}

	public static bool IsSelfSDKLogin()
	{
		SDKSouthEast sDKSouthEast = SDKMan.GetInstance() as SDKSouthEast;
		if (sDKSouthEast != null)
		{
			return sDKSouthEast.IsSelfSDKLogin();
		}
		return false;
	}

	public static bool UseUDP()
	{
		return Platform.UseUDP;
	}

	public static void BackToLogin()
	{
		UELogin.Get().SetLoginState(3);
		UEC2SDlv.ReLogin(false);
	}

	public static bool IsLimited(int limitId)
	{
		UIDataGeneralLimit generalLimit = UIDataUtil.GetGeneralLimit(limitId);
		if (generalLimit == null)
		{
			return false;
		}
		return IsLimited(generalLimit);
	}

	public static bool IsLimited(UIDataGeneralLimit limitConfig)
	{
		if (limitConfig == null)
		{
			return false;
		}
		if (limitConfig.limitLv > GetHostPlayerLevel())
		{
			return true;
		}
		if (limitConfig.limitTask != 0 && GetHostTaskMan() != null && !GetHostTaskMan().IsTaskComplete((uint)limitConfig.limitTask))
		{
			return true;
		}
		if (GetHostPlayer() != null && limitConfig.limitAdventureLevel > 0)
		{
			int reputaionByIndex = GetHostPlayer().GetReputaionByIndex(UEHostDef.ReputationIndex.PLAYER_REPU_ADVENTURE_LEVEL);
			if (limitConfig.limitAdventureLevel > reputaionByIndex)
			{
				return true;
			}
		}
		return false;
	}

	public static string GetLimitedErrorTip(int limitId)
	{
		string result = string.Empty;
		List<UIDataUnLock> lstUnLock = UIDataUtil.GetLstUnLock();
		for (int i = 0; i < lstUnLock.Count; i++)
		{
			if (lstUnLock[i].limitId == limitId)
			{
				result = lstUnLock[i].errorTip;
			}
		}
		return result;
	}

	public static void BuyItem(string itemId)
	{
		UEWelfareMan welfareMan = GetWelfareMan();
		if (welfareMan == null)
		{
			return;
		}
		UEChargeConf.ItemConf itemConf = null;
		UEChargeConf config = GetXmlConfigMan().GetConfig<UEChargeConf>(UEXmlConfigMan.ConfigType.Charge);
		if (config != null)
		{
			itemConf = config.GetChargeItemData(itemId);
		}
		if (itemConf == null)
		{
			return;
		}
		UEWelfareActivity uEWelfareActivity = welfareMan.GetActivityByID(itemConf.activityID) as UEWelfareActivity;
		if (uEWelfareActivity != null && uEWelfareActivity.GetState() == UEWelfareBase.ActivityState.Doing)
		{
			int cardLeftDays = uEWelfareActivity.GetCardLeftDays();
			if (cardLeftDays >= 0)
			{
				return;
			}
		}
		if (GetSession() != null && GetHostPlayer() != null && GetHostTreasure() != null)
		{
			if (GetConfig().DebugSet.showID)
			{
				ShowNotify("try to buy " + itemId);
			}
			string zoneID = GetSession().curSever.ServerClusterId.ToString();
			string roleID = GetSession().CharacterID.ToString();
			if (UseUDP() || IsUseChannelSDK())
			{
				string curCash = GetHostTreasure().Cash.ToString();
				string currency = GetString("CASH");
				SDKMan.GetInstance().Purchase(roleID, zoneID, itemConf.itemID, itemConf.itemName, itemConf.itemDes, itemConf.itemPrice, itemConf.cashAdd, currency, itemConf.priceRate, curCash, (int)itemConf.itemType);
			}
		}
	}

	public static bool IsServerCentral()
	{
		UEGame game = GetGame();
		if (game != null)
		{
			if (game.OnlineType == UEGame.ONLINE_TYPE.CS_TO_CENTRALCS || game.OnlineType == UEGame.ONLINE_TYPE.DIRECT_TO_CENTRAILCS)
			{
				return true;
			}
			return false;
		}
		return false;
	}

	public static bool DoLeagueOwnMap(long leagueID)
	{
		UEGameRun gameRun = GetGameRun();
		if (gameRun != null)
		{
			Dictionary<int, MapOwnerLeague>.Enumerator enumerator = gameRun.MapIDLeagugeOccupationID.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.Value.league_id == leagueID)
				{
					return true;
				}
			}
		}
		return false;
	}

	public static void StopRecordVoice()
	{
		DlgMainSendVoice dialog = GetUIMan().GetDialog<DlgMainSendVoice>();
		if (dialog != null)
		{
			dialog.StopRecording();
		}
		DlgChatInput dialog2 = GetUIMan().GetDialog<DlgChatInput>();
		if (dialog2 != null)
		{
			dialog2.StopRecording();
		}
	}

	public static string GetOccupationLeagueName(int MapId)
	{
		UEGameRun gameRun = GetGameRun();
		MapOwnerLeague value;
		if (gameRun != null && gameRun.MapIDLeagugeOccupationID != null && gameRun.MapIDLeagugeOccupationID.TryGetValue(MapId, out value) && value != null)
		{
			return value.league_name.getString("UNICODE");
		}
		return null;
	}

	public static long GetOccupationLeagueID(int MapId)
	{
		UEGameRun gameRun = GetGameRun();
		MapOwnerLeague value;
		if (gameRun != null && gameRun.MapIDLeagugeOccupationID != null && gameRun.MapIDLeagugeOccupationID.TryGetValue(MapId, out value) && value != null)
		{
			return value.league_id;
		}
		return 0L;
	}

	public static bool IsLeagueOccupation(long leagueId)
	{
		UEGameRun gameRun = GetGameRun();
		if (gameRun != null && gameRun.MapIDLeagugeOccupationID != null)
		{
			Dictionary<int, MapOwnerLeague>.Enumerator enumerator = gameRun.MapIDLeagugeOccupationID.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.Value != null && enumerator.Current.Value.league_id == leagueId)
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool IsLowLevelDevice()
	{
		if (UEMainFrame.GetResourceLoadLevel() == RESOURCE_LOADING_LEVEL.FASTEST)
		{
			return false;
		}
		return true;
	}

	public static bool CanChangeBranch()
	{
		return GetHostAdventureLv() >= 3;
	}

	public static bool GetUIAsset(string resPath, Action<string, object> callback, bool ignoreSetting = false)
	{
		if (!CanLoadAsset(resPath, ignoreSetting))
		{
			if (callback != null)
			{
				callback(resPath, null);
			}
			return false;
		}
		string localizeFilePath = UELanguage.Get().GetLocalizeFilePath(resPath);
		if (UEEngineRoot.ResMgr.HasAsset(localizeFilePath))
		{
			return UEUITools.GetAsset(localizeFilePath, callback);
		}
		return UEUITools.GetAsset(resPath, callback);
	}

	private static bool CanLoadAsset(string resPath, bool ignoreSetting = false)
	{
		if (!string.IsNullOrEmpty(resPath) && resPath.StartsWith("Interface&Atlas&Textures") && !ignoreSetting && GetConfig() != null && !GetConfig().SysSet.IsLoadUITexture && DetailSetting.ConstTextures != null)
		{
			for (int i = 0; i < DetailSetting.ConstTextures.Count; i++)
			{
				if (!string.IsNullOrEmpty(DetailSetting.ConstTextures[i]) && DetailSetting.ConstTextures[i].Contains(resPath))
				{
					return true;
				}
			}
			return false;
		}
		return true;
	}

	public static bool CanLoadUIModel(UEConfig.UIModelID modelID)
	{
		if (GetConfig() != null && modelID >= UEConfig.UIModelID.MISC_NORMAL_DIALOG && GetConfig().SysSet.IsLoadUIModels != null && (int)modelID < GetConfig().SysSet.IsLoadUIModels.Length && !GetConfig().SysSet.IsLoadUIModels[(int)modelID])
		{
			return false;
		}
		return true;
	}

	public static bool AddUIEffect(string name, Transform parent, DelegateAddEffect callback = null, object param = null, int depth = -1)
	{
		if (CanLoadEffect(name))
		{
			GetUIMan().AddEffect(name, parent, callback, null, depth);
			return true;
		}
		if (callback != null)
		{
			callback(new UIEffect(name, parent, callback, param, depth));
		}
		return false;
	}

	public static UEEffect AddSceneEffect(EffectParam param)
	{
		if (param != null && CanLoadEffect(param.Name))
		{
			return UEScene.AddSceneEffect(param);
		}
		return null;
	}

	public static long AddEntityEffect(UEActorEntity entity, EffectParam param)
	{
		if (entity != null && CanLoadEffect(param.Name))
		{
			return entity.AddEffect(param);
		}
		return -1L;
	}

	private static bool CanLoadEffect(string name)
	{
		int effectIndex = GetEffectIndex(name);
		if (effectIndex >= 0 && !CanLoadEffectByIndex(effectIndex))
		{
			return false;
		}
		return true;
	}

	private static int GetEffectIndex(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return -1;
		}
		if (DetailSetting.EffectList != null)
		{
			for (int i = 0; i < DetailSetting.EffectList.Count; i++)
			{
				if (!string.IsNullOrEmpty(DetailSetting.EffectList[i]) && DetailSetting.EffectList[i].Contains(name))
				{
					return i;
				}
			}
		}
		return -1;
	}

	private static bool CanLoadEffectByIndex(int effectIndex)
	{
		if (GetConfig() != null && effectIndex >= 0 && GetConfig().SysSet.IsLoadEffects != null && effectIndex < GetConfig().SysSet.IsLoadEffects.Length && !GetConfig().SysSet.IsLoadEffects[effectIndex])
		{
			return false;
		}
		return true;
	}

	public static Color32 GetLeagueNameColor(long LeagueId)
	{
		if (IsLeagueOccupation(LeagueId))
		{
			if (GetOccupationLeagueID(9) == LeagueId)
			{
				return UEUtility.GetLeagueNameColor(1);
			}
			return UEUtility.GetLeagueNameColor(2);
		}
		return UEUtility.GetLeagueNameColor(0);
	}

	public static UELeagueBossMan GetLeagueBossMan()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.LeagueBossMan;
	}

	public static UESacrificeMan GetSacrificeMan()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.SacrificeMan;
	}

	public static UESkillBloodMan GetSkillBloodMan()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.SkillBloodMan;
	}

	public static UESkillLeagueMan GetSkillLeagueMan()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.SkillLeagueMan;
	}

	public static UEHostMarry GetHostMerry()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.HostMarry;
	}

	public static UEPKWatchMan GetPKWatchMan()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.PKWatchMan;
	}

	public static void LogOut(UENetDef.LOGOUT_TYPE type, bool offlineRobot = false)
	{
		UEC2SCmd.GetCmdCache().RemoveAllCmds();
		UEMainFrame.LOGOUT_TYPE type2 = UEMainFrame.LOGOUT_TYPE.BACKLOGIN;
		switch (type)
		{
		case UENetDef.LOGOUT_TYPE.LOGOUT_CLIENT_FORCE:
		{
			UESession session2 = GetSession();
			if (session2 != null)
			{
				session2.Close();
			}
			type2 = UEMainFrame.LOGOUT_TYPE.EXIT;
			break;
		}
		case UENetDef.LOGOUT_TYPE.LOGOUT_HALF:
			if (GetServerListMan().ChangeLine)
			{
				return;
			}
			type2 = UEMainFrame.LOGOUT_TYPE.RESELROLE;
			break;
		case UENetDef.LOGOUT_TYPE.LOGOUT_FULL:
		{
			UESession session = GetSession();
			if (session != null)
			{
				session.Close();
			}
			type2 = ((UEDistrictConf.CanBindThirdPartyAccount() && !offlineRobot) ? UEMainFrame.LOGOUT_TYPE.DATAMIGRATE : UEMainFrame.LOGOUT_TYPE.BACKLOGIN);
			break;
		}
		}
		UEMainFrame.Get().LogoutGame(type2);
		GetServerListMan().ResetChangeLineInfo();
		UEGameRun gameRun = GetGameRun();
		if (gameRun != null && gameRun.MapIDLeagugeOccupationID != null)
		{
			gameRun.MapIDLeagugeOccupationID.Clear();
		}
	}

	public static UEExchangeRandomMan GetExchangeRandomMan()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.ExchangeRandomMan;
	}

	public static List<AddonProp> GetAddonPropsByAddonPackID(uint addonPackID)
	{
		return UEPropUtil.GetAddonPropsByAddonPackID(addonPackID);
	}

	public static List<string> GetAddonPropsDescByAddonPackID(uint addonPackID)
	{
		return UEPropUtil.GetAddonPropsDescByAddonPackID(addonPackID);
	}

	public static int GetFightPowerByAddonPackIDs(List<uint> addonPackIDs)
	{
		return UEPropUtil.GetFightPowerByAddonPackIDs(addonPackIDs);
	}

	public static int GetFightPowerByAddonPackID(uint addonPackID)
	{
		return UEPropUtil.GetFightPowerByAddonPackID(addonPackID);
	}

	public static List<AddonProp> GetAddonPropsMergedByAddonPackIDs(List<uint> addonPackIDs)
	{
		return UEPropUtil.GetAddonPropsMergedByAddonPackIDs(addonPackIDs);
	}

	public static int GetPlayerMaxLevelLimit()
	{
		int num = 0;
		UEClientSpecialConf clientSpecialConf = GetClientSpecialConf();
		if (clientSpecialConf != null)
		{
			return clientSpecialConf.PlayerMaxLevel;
		}
		return 100;
	}

	public static bool CheckChangeScene(int sceneId)
	{
		UEInstance insanceConf = GetInsanceConf();
		if (insanceConf == null)
		{
			return false;
		}
		InstanceInfo instanceInfo = ((insanceConf == null) ? null : insanceConf.GetInstanceInfo(sceneId));
		if (instanceInfo == null)
		{
			return false;
		}
		UEHostPlayer hostPlayer = GetHostPlayer();
		if (hostPlayer == null)
		{
			return false;
		}
		if (hostPlayer.Fighting)
		{
			ShowNotify(GetString("FIGHTING_NOT_JUMP_MAP"));
			return false;
		}
		if (hostPlayer.Level < instanceInfo.needLv)
		{
			ShowNotify(string.Format(GetString("JUMP_MAP_LV_LESS"), instanceInfo.needLv.ToString()));
			return false;
		}
		if (hostPlayer.FSM != null && hostPlayer.FSM.curState != null && hostPlayer.FSM.curState.idState == STATE_ID.STATE_WEDDINGPARADE)
		{
			ShowNotify(GetString("MARRY_PARADE_FORBIT"));
			return false;
		}
		UECampBattleMan campBattleMan = GetCampBattleMan();
		if (campBattleMan.IsInCampBattleMap())
		{
			UEClientSpecialConf clientSpecialConf = GetClientSpecialConf();
			if (clientSpecialConf != null && clientSpecialConf.CampSceneId == sceneId)
			{
				ShowNotify(GetString("CAMP_MAP_JUMP_ERRO"));
				return false;
			}
		}
		UEHomeLandMan homelandMan = GetHomelandMan();
		if (homelandMan != null && homelandMan.IsInHomeMap(sceneId))
		{
			List<int> openHomeWorldList = homelandMan.GetOpenHomeWorldList();
			if (!openHomeWorldList.Contains(sceneId))
			{
				InstanceInfo instanceInfo2 = GetInstanceInfo(sceneId);
				string arg = null;
				if (instanceInfo2 != null)
				{
					arg = instanceInfo2.Name;
				}
				ShowNotify(string.Format(GetString("HOME_NOT_OPEN"), arg));
				return false;
			}
		}
		return true;
	}

	public static UEServerInfo GetServerInfoByPlayerID(long roleID, bool includeHide = false)
	{
		UEServerInfo result = null;
		if (GetServerListMan() != null)
		{
			int origclusterid = (int)(roleID & 0xFFFF);
			result = GetServerListMan().GetServerInfoByOriginalClusterID(origclusterid, includeHide);
		}
		return result;
	}

	public static string GetServerNameByPlayerID(long roleID)
	{
		UEServerInfo serverInfoByPlayerID = GetServerInfoByPlayerID(roleID, true);
		if (serverInfoByPlayerID != null)
		{
			return serverInfoByPlayerID.ServerName;
		}
		return null;
	}

	public static UEServerInfo GetHostPlayerServerInfo()
	{
		return GetServerInfoByPlayerID(GetHostPlayerID());
	}

	public static string GetHostPlayerServerName()
	{
		return GetServerNameByPlayerID(GetHostPlayerID());
	}

	public static int GetHostPlayerClusterId()
	{
		UEServerInfo hostPlayerServerInfo = GetHostPlayerServerInfo();
		if (hostPlayerServerInfo != null)
		{
			return hostPlayerServerInfo.ServerClusterId;
		}
		return -1;
	}

	public static bool isInHomeLand()
	{
		UEClientSpecialConf clientSpecialConf = GetClientSpecialConf();
		if (clientSpecialConf == null || clientSpecialConf.homeLandInstanceIds == null)
		{
			return false;
		}
		if (GetCurWorld() != null)
		{
			for (int i = 0; i < clientSpecialConf.homeLandInstanceIds.Length; i++)
			{
				if (GetCurWorld().InstanceID == clientSpecialConf.homeLandInstanceIds[i])
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool isInHomeHouseInstance()
	{
		UEClientSpecialConf clientSpecialConf = GetClientSpecialConf();
		if (clientSpecialConf == null || clientSpecialConf.houseInstanceIds == null)
		{
			return false;
		}
		if (GetCurWorld() != null)
		{
			for (int i = 0; i < clientSpecialConf.houseInstanceIds.Length; i++)
			{
				if (GetCurWorld().InstanceID == clientSpecialConf.houseInstanceIds[i])
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool isAnyTeamDungeonRegistered()
	{
		return UETeamPlatformBaseMan.IsHaveAnyTeamDungeonMatchRegistered();
	}

	public static UESpecialMapMan GetSpecialMapMan()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.SpecialMapMan;
	}

	public static DateTime GetHostReturnTime()
	{
		return default(DateTime);
	}

	public static UEMilitaryTitleMan GetMilitaryTitleMan()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.MilitaryTitleMan;
	}

	public static int GetHostExploit()
	{
		UEHostPlayer hostPlayer = GetHostPlayer();
		if (hostPlayer != null)
		{
			return hostPlayer.GetReputaionByIndex(UEHostDef.ReputationIndex.PLAYER_MILITARY_EXPLOIT);
		}
		return 0;
	}

	public static int GetHostMeritorious()
	{
		UEHostPlayer hostPlayer = GetHostPlayer();
		if (hostPlayer != null)
		{
			return hostPlayer.GetReputaionByIndex(UEHostDef.ReputationIndex.PLAYER_FEATS);
		}
		return 0;
	}

	public static string GetMilitaryTitleIconName(int bigLevel, int smallLevel)
	{
		UEMilitaryTitleMan militaryTitleMan = GetMilitaryTitleMan();
		if (militaryTitleMan != null)
		{
			return militaryTitleMan.GetIconName(bigLevel, smallLevel);
		}
		return string.Empty;
	}

	public static string GetMilitaryTitleStageLevelDesc(int bigLevel, int smallLevel)
	{
		UEMilitaryTitleMan militaryTitleMan = GetMilitaryTitleMan();
		if (militaryTitleMan != null)
		{
			return militaryTitleMan.GetStageLevelDesc(bigLevel, smallLevel);
		}
		return string.Empty;
	}

	public static UEHostApocalypseMaze GetApocalypseMazeMan()
	{
		UEHostUser hostUser = GetHostUser();
		return (hostUser == null) ? null : hostUser.ApocalypseMazeMan;
	}

	public static UECommonCultivateMan GetCommonCultivateMan()
	{
		UEHostUser hostUser = GetHostUser();
		if (hostUser != null)
		{
			return hostUser.CommonCultivateMan;
		}
		return null;
	}

	static UEGlobal()
	{
		INVALID_POS = new Vector3(9000000f, 9000000f, 9000000f);
		bountyFakeData = null;
	}
}
