using System;
using System.Collections.Generic;
using System.IO;
using GNET;
using GNET.Common;
using GNET.Rpcdata;
using UEEngine;
using UEPlayerDef;
using UnityEngine;

public class UEChatMan
{
	public const int CHAT_MAX_HISTORY = 10;

	public const int CHAT_MAX_MSGS = 200;

	private readonly int[] DEFAULT_MAX_SHOW_COUNTS = new int[6] { 50, 50, 50, 30, 30, 30 };

	public static string[] msChannelSign = new string[17]
	{
		"CHAT_INVALID", "CHAT_WORLD", "CHAT_TEAM", "CHAT_BATTLE", "CHAT_LEAGUE", "CHAT_FIGHT", "CHAT_BROADCAST", "CHAT_SYSTEM", "CHAT_LOCAL", "CHAT_CHAOS_WAR",
		"CHAT_CHAOS_CROSS", "CHAT_WHISPER", "CHAT_TRADE", "CHAT_VIP_WORLD", "CHAT_VIP", "CHAT_FRIEND", "CHAT_TEMP_FRIEND"
	};

	public static string[] msChannelColorSign = new string[17]
	{
		"CHAT_COLOR_INVALID", "CHAT_COLOR_WORLD", "CHAT_COLOR_TEAM", "CHAT_COLOR_BATTLE", "CHAT_COLOR_LEAGUE", "CHAT_COLOR_FIGHT", "CHAT_COLOR_BROADCAST", "CHAT_COLOR_SYSTEM", "CHAT_COLOR_LOCAL", "CHAT_CHAOS_WAR",
		"CHAT_COLOR_CROSS", "CHAT_COLOR_WHISPER", "CHAT_COLOR_TRADE", "CHAT_COLOR_VIP_WORLD", "CHAT_COLOR_VIP", "CHAT_COLOR_FRIEND", "CHAT_COLOR_TEMP_FRIEND"
	};

	public static byte[,] CHANNEL_MASK_ARRAY = new byte[6, 12]
	{
		{
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0
		},
		{
			1, 0, 1, 0, 0, 1, 0, 0, 1, 0,
			1, 1
		},
		{
			0, 0, 0, 1, 0, 0, 0, 0, 1, 0,
			1, 1
		},
		{
			0, 1, 0, 0, 0, 0, 0, 0, 1, 0,
			1, 1
		},
		{
			0, 0, 0, 0, 1, 0, 1, 1, 1, 0,
			1, 1
		},
		{
			0, 0, 0, 0, 0, 0, 0, 0, 0, 1,
			1, 1
		}
	};

	public static bool isVoiceInputText = false;

	public bool HaveNewMsg;

	protected USER_CHANNEL_TYPE mCurUserChannel = USER_CHANNEL_TYPE.COMPLEX;

	protected List<ChatMsg> mMsgList;

	protected Dictionary<long, List<ChatMsg>> mFriendMsgDic;

	protected List<long> mSavedFreindNewMsgs;

	protected Dictionary<long, string> mCachedFriendNewMsgs;

	public long WaitToPrivateChatRoleID;

	private int mLeftTime;

	private UECounter mWorldLeftTimeCounter;

	private UECounter mCrossLeftTimeCounter;

	public string LastWorldChatMsg;

	private USER_CHANNEL_TYPE mLastChannel = USER_CHANNEL_TYPE.NUM;

	private USER_CHANNEL_TYPE mPreLastChannel;

	private int[] mUserChanelNewMsgNums = new int[6];

	private static RpcDataVector<TopItem> msTopFlowerItems;

	public UEChatMan()
	{
		mMsgList = new List<ChatMsg>();
		mFriendMsgDic = new Dictionary<long, List<ChatMsg>>();
		mSavedFreindNewMsgs = new List<long>();
		mCachedFriendNewMsgs = new Dictionary<long, string>();
		DlgChatInput.ClearInputInfo();
		RebuildChatContent();
	}

	public static bool CanShowMsg(USER_CHANNEL_TYPE userChannel, UENetDef.ChatChannel netChannel)
	{
		return CHANNEL_MASK_ARRAY[(int)userChannel, (int)(netChannel - 1)] == 1;
	}

	public static bool CanAddNewMsg(USER_CHANNEL_TYPE userChannel)
	{
		int num = 1;
		if (UEGlobal.GetClientSpecialConf() != null)
		{
			switch (userChannel)
			{
			case USER_CHANNEL_TYPE.COMPLEX:
				num = UEGlobal.GetClientSpecialConf().SysMsgNewWorld;
				break;
			case USER_CHANNEL_TYPE.LEAGUE:
				num = UEGlobal.GetClientSpecialConf().SysMsgNewLeague;
				break;
			case USER_CHANNEL_TYPE.TEAM:
				num = UEGlobal.GetClientSpecialConf().SysMsgNewTeam;
				break;
			case USER_CHANNEL_TYPE.SYSTEM:
				num = UEGlobal.GetClientSpecialConf().SysMsgNewSystem;
				break;
			case USER_CHANNEL_TYPE.CROSS:
				num = UEGlobal.GetClientSpecialConf().SysMsgNewCross;
				break;
			}
		}
		return num == 1;
	}

	public static string GetPlayerNameWithServer(long playerID, string playerName, string serverNameColor = null)
	{
		string serverNameByPlayerID = UEGlobal.GetServerNameByPlayerID(playerID);
		if (string.IsNullOrEmpty(serverNameColor))
		{
			return string.Format(UEGlobal.GetString("CHAT_SERVER_AND_PLAYER_NAME"), serverNameByPlayerID, playerName);
		}
		return string.Format(UEGlobal.GetString("CHAT_SERVER_AND_PLAYER_NAME_WITH_COLOR"), serverNameColor, serverNameByPlayerID, playerName);
	}

	public static USER_CHANNEL_TYPE GetUserChannel(UENetDef.ChatChannel netChannel)
	{
		for (USER_CHANNEL_TYPE uSER_CHANNEL_TYPE = USER_CHANNEL_TYPE.COMPLEX; uSER_CHANNEL_TYPE < USER_CHANNEL_TYPE.NUM; uSER_CHANNEL_TYPE++)
		{
			if (CanShowMsg(uSER_CHANNEL_TYPE, netChannel))
			{
				return uSER_CHANNEL_TYPE;
			}
		}
		return USER_CHANNEL_TYPE.COMPLEX;
	}

	public static int GetChatMaxCharCount(USER_CHANNEL_TYPE userChannel)
	{
		if (UEGlobal.GetClientSpecialConf() != null)
		{
			switch (userChannel)
			{
			case USER_CHANNEL_TYPE.FRIEND:
				return UEGlobal.GetClientSpecialConf().ChatMaxCharCountFriend;
			case USER_CHANNEL_TYPE.COMPLEX:
				return UEGlobal.GetClientSpecialConf().ChatMaxCharCountWorld;
			case USER_CHANNEL_TYPE.CROSS:
				return UEGlobal.GetClientSpecialConf().ChatMaxCharCountCross;
			case USER_CHANNEL_TYPE.LEAGUE:
				return UEGlobal.GetClientSpecialConf().ChatMaxCharCountLeague;
			case USER_CHANNEL_TYPE.TEAM:
				return UEGlobal.GetClientSpecialConf().ChatMaxCharCountTeam;
			case USER_CHANNEL_TYPE.SYSTEM:
				return UEGlobal.GetClientSpecialConf().ChatMaxCharCountSystem;
			}
		}
		return 0;
	}

	public static bool IsVoiceMsg(string msg)
	{
		string url = UEEditItemBase.GetUrl(msg);
		if (!string.IsNullOrEmpty(url))
		{
			UEEditItemBase uEEditItemBase = UEEditItemBase.Unserialize(url, true);
			if (uEEditItemBase != null && uEEditItemBase.EditType == UEEditItemType.Voice)
			{
				return true;
			}
		}
		return false;
	}

	public static string ChangeMsgToText(string msg)
	{
		if (IsVoiceMsg(msg))
		{
			return UEGlobal.GetString("CHAT_MSG_VOICE");
		}
		return UEEmotionItem.ReplaceEmotionMark(msg);
	}

	private static void HandleChatVoiceData(ChatMsg chatMsg, bool isLastSavedMsg = false)
	{
		if (chatMsg == null)
		{
			return;
		}
		string url = UEEditItemBase.GetUrl(chatMsg.msg);
		if (string.IsNullOrEmpty(url))
		{
			return;
		}
		UEEditItemBase uEEditItemBase = UEEditItemBase.Unserialize(url, true);
		if (uEEditItemBase == null || uEEditItemBase.EditType != UEEditItemType.Voice)
		{
			return;
		}
		UELinkVoice uELinkVoice = uEEditItemBase as UELinkVoice;
		if (uELinkVoice == null)
		{
			return;
		}
		chatMsg.voiceItem = new VoiceItem(chatMsg);
		chatMsg.voiceItem.duration = uELinkVoice.duration;
		if (isLastSavedMsg)
		{
			chatMsg.voiceItem.url = uELinkVoice.filePath;
			chatMsg.voiceItem.state = VoiceItem.VoiceState.LAST_FRIEND_CHAT;
			return;
		}
		if (chatMsg.isFromSelf)
		{
			chatMsg.voiceItem.filePath = uELinkVoice.filePath;
			chatMsg.voiceItem.state = VoiceItem.VoiceState.PRE_UPLOADING;
			YunvaMan._instance.UploadVoice(chatMsg.voiceItem);
			return;
		}
		chatMsg.voiceItem.url = uELinkVoice.filePath;
		chatMsg.voiceItem.state = VoiceItem.VoiceState.NEW_MSG;
		if (UEGlobal.GetConfig().GameSet.autoPlayTeamVoice && (chatMsg.channel == UENetDef.ChatChannel.TEAM || chatMsg.channel == UENetDef.ChatChannel.BATTLE))
		{
			YunvaMan._instance.DownloadVoice(chatMsg.voiceItem);
		}
		else if (UEGlobal.GetConfig().GameSet.autoPlayLeagueVoice && chatMsg.channel == UENetDef.ChatChannel.LEAGUE)
		{
			YunvaMan._instance.DownloadVoice(chatMsg.voiceItem);
		}
		else if (UEGlobal.GetConfig().GameSet.autoPlayWorldVoice && chatMsg.channel == UENetDef.ChatChannel.WORLD)
		{
			YunvaMan._instance.DownloadVoice(chatMsg.voiceItem);
		}
	}

	public static void AddChatMessage(string msg, UENetDef.ChatChannel channel, long idPlayer = -1L, string playerName = null, byte flag = 0, byte caste = 0, UEIvtrItem item = null, long time = -1L, int vip = 0, int chatSkinID = -1, bool isAddNewMsgCount = true)
	{
		if (string.IsNullOrEmpty(msg) || UEGlobal.IsInBlackList(idPlayer))
		{
			return;
		}
		ChatMsg chatMsg = new ChatMsg();
		chatMsg.msg = msg;
		chatMsg.channel = channel;
		chatMsg.isFromSelf = UEGlobal.GetHostPlayerID() == idPlayer;
		chatMsg.playerID = idPlayer;
		chatMsg.playerName = playerName;
		chatMsg.flag = flag;
		chatMsg.caste = (LEAGUE_CASTES)caste;
		if (time <= 0 && UEGlobal.GetGame() != null)
		{
			chatMsg.time = UEGlobal.GetGame().GetCurServStampTime();
		}
		else
		{
			chatMsg.time = time;
		}
		if (chatMsg.isFromSelf)
		{
			chatMsg.vip = UEGlobal.GetHostVipLevel();
			if (UEGlobal.GetUserChatSkin() != null)
			{
				chatMsg.ChatSkin_ID = UEGlobal.GetUserChatSkin().CurSelectedSkinID();
			}
		}
		else
		{
			chatMsg.vip = vip;
			chatMsg.ChatSkin_ID = chatSkinID;
		}
		if (item != null)
		{
			chatMsg.item = item;
		}
		HandleChatVoiceData(chatMsg);
		UEChatMan chatMan = UEGlobal.GetChatMan();
		if (chatMan != null)
		{
			chatMan.SaveReceiveMessage(chatMsg);
			chatMan.OnMsgReceive(chatMsg);
		}
	}

	private void OnMsgReceive(ChatMsg chatMsg)
	{
		if (chatMsg == null)
		{
			return;
		}
		for (USER_CHANNEL_TYPE uSER_CHANNEL_TYPE = USER_CHANNEL_TYPE.COMPLEX; uSER_CHANNEL_TYPE < USER_CHANNEL_TYPE.NUM; uSER_CHANNEL_TYPE++)
		{
			if (CanShowMsg(uSER_CHANNEL_TYPE, chatMsg.channel))
			{
				DlgChatOutput dialog = UEGlobal.GetUIMan().GetDialog<DlgChatOutput>();
				if ((!(dialog != null) || !dialog.IsShow() || mCurUserChannel != uSER_CHANNEL_TYPE) && (chatMsg.IsPlayerMsg() || CanAddNewMsg(uSER_CHANNEL_TYPE)))
				{
					AddNewMsgNum(uSER_CHANNEL_TYPE);
				}
			}
		}
		if (chatMsg.isFromSelf)
		{
			DlgChatInput dialog2 = UEGlobal.GetUIMan().GetDialog<DlgChatInput>();
			if (dialog2 != null)
			{
				dialog2.ClearInput();
			}
			if (chatMsg.channel == UENetDef.ChatChannel.WORLD)
			{
				BeginChatCD(false);
				LastWorldChatMsg = chatMsg.msg;
			}
		}
		if (UENetDef.IsPlayerID(chatMsg.playerID))
		{
			UEPlayer player = UEGlobal.GetPlayer(chatMsg.playerID);
			if (player != null)
			{
				string channelMsgWithColor = GetChannelMsgWithColor(chatMsg.channel, ChangeMsgToText(chatMsg.msg));
				player.PopInfo(channelMsgWithColor, chatMsg.ChatSkin_ID);
			}
		}
	}

	public static ChatMsg AddFriendChatMessage(string msg, MsgOrientation dir, long playerId = -1L, bool isLastSavedMsg = false, byte caste = 0, UEIvtrItem item = null, long time = -1L, int vip = 0, int chatSkinID = -1)
	{
		if (string.IsNullOrEmpty(msg))
		{
			return null;
		}
		if (UEGlobal.IsInBlackList(playerId))
		{
			return null;
		}
		ChatMsg chatMsg = new ChatMsg();
		chatMsg.msg = msg;
		UEFriendMan.ROLE_BASE roleBaseByID = UEGlobal.GetFriendMan().GetRoleBaseByID(playerId);
		if (roleBaseByID != null)
		{
			chatMsg.playerID = roleBaseByID.id;
			chatMsg.playerName = roleBaseByID.GetName();
		}
		chatMsg.isFromSelf = dir == MsgOrientation.OUT;
		if (time <= 0 && UEGlobal.GetGame() != null)
		{
			chatMsg.time = UEGlobal.GetGame().GetCurServStampTime();
		}
		else
		{
			chatMsg.time = time;
		}
		if (chatMsg.isFromSelf)
		{
			chatMsg.vip = UEGlobal.GetHostVipLevel();
			if (UEGlobal.GetUserChatSkin() != null)
			{
				chatMsg.ChatSkin_ID = UEGlobal.GetUserChatSkin().CurSelectedSkinID();
			}
		}
		else
		{
			chatMsg.vip = vip;
			chatMsg.ChatSkin_ID = chatSkinID;
		}
		if (item != null)
		{
			chatMsg.item = item;
		}
		HandleChatVoiceData(chatMsg, isLastSavedMsg);
		UEChatMan chatMan = UEGlobal.GetChatMan();
		if (chatMan != null)
		{
			chatMan.AddFriendMsg(playerId, chatMsg);
		}
		return chatMsg;
	}

	public void SetLastChannel(USER_CHANNEL_TYPE channel)
	{
		mLastChannel = channel;
		mPreLastChannel = channel;
	}

	public USER_CHANNEL_TYPE GetLastChannel()
	{
		return mLastChannel;
	}

	public void SetTeamChannel()
	{
		mLastChannel = USER_CHANNEL_TYPE.TEAM;
	}

	public void RevertLastChannel()
	{
		mLastChannel = mPreLastChannel;
	}

	public void AddNewMsgNum(USER_CHANNEL_TYPE userChannel)
	{
		if (userChannel >= USER_CHANNEL_TYPE.FRIEND && (int)userChannel < mUserChanelNewMsgNums.Length && (userChannel == USER_CHANNEL_TYPE.FRIEND || mUserChanelNewMsgNums[(int)userChannel] < GetMaxShowCount(userChannel)))
		{
			mUserChanelNewMsgNums[(int)userChannel]++;
		}
	}

	public int GetMaxShowCount(USER_CHANNEL_TYPE userChannel)
	{
		int[] array = ((UEGlobal.GetConfig() == null || UEGlobal.GetConfig().SysSet.ChatMsgMaxNums == null || UEGlobal.GetConfig().SysSet.ChatMsgMaxNums.Length < 6) ? DEFAULT_MAX_SHOW_COUNTS : UEGlobal.GetConfig().SysSet.ChatMsgMaxNums);
		if (array != null && userChannel >= USER_CHANNEL_TYPE.FRIEND && (int)userChannel < array.Length)
		{
			return array[(int)userChannel];
		}
		return 0;
	}

	public void ClearNewMsgNum(USER_CHANNEL_TYPE userChannel)
	{
		if (userChannel >= USER_CHANNEL_TYPE.FRIEND && (int)userChannel < mUserChanelNewMsgNums.Length)
		{
			mUserChanelNewMsgNums[(int)userChannel] = 0;
		}
	}

	public void ClearAllChatMsgNum()
	{
		for (USER_CHANNEL_TYPE uSER_CHANNEL_TYPE = USER_CHANNEL_TYPE.COMPLEX; uSER_CHANNEL_TYPE < USER_CHANNEL_TYPE.NUM; uSER_CHANNEL_TYPE++)
		{
			ClearNewMsgNum(uSER_CHANNEL_TYPE);
		}
	}

	public int GetNewMsgNum(USER_CHANNEL_TYPE userChannel)
	{
		if (userChannel >= USER_CHANNEL_TYPE.FRIEND && (int)userChannel < mUserChanelNewMsgNums.Length)
		{
			return mUserChanelNewMsgNums[(int)userChannel];
		}
		return 0;
	}

	public void AddCachedNewMsg(long roleId, string msg)
	{
		if (mCachedFriendNewMsgs.ContainsKey(roleId))
		{
			mCachedFriendNewMsgs.Remove(roleId);
		}
		mCachedFriendNewMsgs.Add(roleId, msg);
	}

	public string GetCachedNewMsg(long roleId)
	{
		if (!mCachedFriendNewMsgs.ContainsKey(roleId))
		{
			return null;
		}
		string value;
		mCachedFriendNewMsgs.TryGetValue(roleId, out value);
		return value;
	}

	public int GetTempNewMsgNum()
	{
		return mCachedFriendNewMsgs.Count;
	}

	public void ClearCachedNewMsg()
	{
		mCachedFriendNewMsgs.Clear();
	}

	public void AddSavedFriendNewMsg(long friendRoleId)
	{
		if (!mSavedFreindNewMsgs.Contains(friendRoleId))
		{
			mSavedFreindNewMsgs.Add(friendRoleId);
		}
	}

	public void RemoveAllNewMsg(long roleID)
	{
		if (mSavedFreindNewMsgs.Contains(roleID))
		{
			mSavedFreindNewMsgs.Remove(roleID);
		}
		if (mCachedFriendNewMsgs.ContainsKey(roleID))
		{
			mCachedFriendNewMsgs.Remove(roleID);
		}
	}

	public void RemoveSavedFreindNewMsgs(long roleID)
	{
		if (mSavedFreindNewMsgs.Contains(roleID))
		{
			mSavedFreindNewMsgs.Remove(roleID);
		}
	}

	public void RemoveCachedFreindNewMsgs(long roleID)
	{
		if (mCachedFriendNewMsgs.ContainsKey(roleID))
		{
			mCachedFriendNewMsgs.Remove(roleID);
		}
	}

	private bool ContainsSavedFriendNewMsg(long friendRoleId)
	{
		return mSavedFreindNewMsgs.Contains(friendRoleId);
	}

	public int GetSavedFriendNewMsgNum()
	{
		if (mSavedFreindNewMsgs != null)
		{
			return mSavedFreindNewMsgs.Count;
		}
		return 0;
	}

	public void RequestFriendMsg(long friendRoleId)
	{
		if (ContainsSavedFriendNewMsg(friendRoleId))
		{
			UEC2SDlv.GetNewMessage(friendRoleId);
		}
		else
		{
			UEC2SDlv.GetMessage(friendRoleId);
		}
	}

	public void AddFriendMsg(long friendRoleId, ChatMsg msg)
	{
		List<ChatMsg> value;
		if (!mFriendMsgDic.TryGetValue(friendRoleId, out value))
		{
			value = new List<ChatMsg>();
			mFriendMsgDic.Add(friendRoleId, value);
		}
		value.Add(msg);
	}

	public bool IsFriendMsg(long friendRoleId, ChatMsg msg)
	{
		List<ChatMsg> value;
		if (mFriendMsgDic.TryGetValue(friendRoleId, out value) && value != null)
		{
			for (int i = 0; i < value.Count; i++)
			{
				if (value[i] == msg)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void ClearFriendMsg(long friendRoleId)
	{
		List<ChatMsg> value;
		if (mFriendMsgDic.TryGetValue(friendRoleId, out value))
		{
			value.Clear();
			mFriendMsgDic.Remove(friendRoleId);
		}
	}

	public bool Init()
	{
		mWorldLeftTimeCounter = new UECounter();
		mCrossLeftTimeCounter = new UECounter();
		return true;
	}

	public void Release()
	{
		mMsgList = null;
		mFriendMsgDic = null;
		mSavedFreindNewMsgs = null;
		mCachedFriendNewMsgs = null;
	}

	public static void TransformItemColorName(UEIvtrItem item, out string strName, out string color)
	{
		if (item == null)
		{
			strName = string.Empty;
			color = "[ffffff]";
		}
		else
		{
			strName = item.GetLinkName();
			color = item.GetNameColorStr();
		}
	}

	public void OpenChatDialog(bool focusInput)
	{
		DlgChatMain dlgChatMain = UEGlobal.GetUIMan().GetDialog<DlgChatMain>();
		if (dlgChatMain == null || !dlgChatMain.IsShow())
		{
			dlgChatMain = UEGlobal.GetUIMan().OpenDialog<DlgChatMain>();
			dlgChatMain.SelectUserChannel(USER_CHANNEL_TYPE.COMPLEX);
		}
		if (dlgChatMain != null)
		{
			SetFocusInput(true);
		}
	}

	public void SetFocusInput(bool focus)
	{
		DlgChatNormal dlgChatNormal = UEGlobal.GetUIMan().OpenDialog<DlgChatNormal>();
		if (dlgChatNormal != null)
		{
			dlgChatNormal.FocusInput(focus);
		}
	}

	public void AddPlayerCoord()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			if (hostPlayer.FSM != null && hostPlayer.FSM.GetCurStateID() == STATE_ID.STATE_PATHMOVE)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("CHAT_POS_ERR_PATHMOVE"));
			}
			else if (hostPlayer.BindMode == BIND_MODE.BIND_HUGGED)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("CHAT_POS_ERR_HUGGED"));
			}
			else if (hostPlayer.isMultiMountTaker())
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("MOUNT_MULTI_CANNOT_TRANSFER"));
			}
			else if (hostPlayer.BindMode == BIND_MODE.BIND_HUGGED)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("HUG_CANNOT_TRANSFER"));
			}
			else if (UEPlayerUtil.IsHostInChaosMazeMap())
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_OP_FORBID"));
			}
			else
			{
				AddInstanceCoord(hostPlayer.GetPos(), UEGlobal.GetGameRun().GameWorld.InstanceID);
			}
		}
	}

	public bool AddInstanceCoord(Vector3 moveDest, int instantId, int line = -1)
	{
		if (UEPlayerUtil.IsHostInInstance())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("CHAT_SEND_COORD_NOT_ALLOWED_IN_INSTANCE"));
			return false;
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			if (hostPlayer.isMultiMountTaker())
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("MOUNT_MULTI_CANNOT_TRANSFER"));
				return false;
			}
			if (hostPlayer.BindMode == BIND_MODE.BIND_HUGGED)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("HUG_CANNOT_TRANSFER"));
				return false;
			}
		}
		if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_OP_FORBID"));
			return false;
		}
		UEInstance insanceConf = UEGlobal.GetInsanceConf();
		if (insanceConf != null)
		{
			OpenChatDialog(true);
			DlgChatInput dialog = UEGlobal.GetUIMan().GetDialog<DlgChatInput>();
			if (dialog != null)
			{
				dialog.AddInstanceCoord(moveDest, instantId, line);
			}
		}
		return true;
	}

	public void AddHomeInstanceCoord()
	{
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		UEHomeLandObjMan homeLandObjMan = UEGlobal.GetHomeLandObjMan();
		if (homelandMan == null || homelandMan.GetHostHomeInfo() == null || homeLandObjMan == null)
		{
			return;
		}
		if (homelandMan.IsInHomeInstance() && homelandMan.CurrentHouseOwnerId != UEGlobal.GetHostPlayerID())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("HOME_ONLY_HOST_CAN_SEND_POS"));
			return;
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			if (hostPlayer.isMultiMountTaker())
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("MOUNT_MULTI_CANNOT_TRANSFER"));
				return;
			}
			if (hostPlayer.BindMode == BIND_MODE.BIND_HUGGED)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("HUG_CANNOT_TRANSFER"));
				return;
			}
		}
		Vector3 homeLandObjPos = homeLandObjMan.GetHomeLandObjPos((uint)homelandMan.GetHostHomeInfo().tid, UEHomeLandObjType.Just_For_Pathfinding);
		UEInstance insanceConf = UEGlobal.GetInsanceConf();
		if (insanceConf != null)
		{
			OpenChatDialog(true);
			DlgChatInput dialog = UEGlobal.GetUIMan().GetDialog<DlgChatInput>();
			if (dialog != null)
			{
				dialog.AddHomeInstanceCoord(homeLandObjPos, homelandMan.GetHostHomeInfo().world_id, 1);
			}
		}
	}

	public void AddIvtrItemInfo(UEIvtrItem pItem, int wSlot, IVTR_TYPE ivrtType)
	{
		DlgChatInput dialog = UEGlobal.GetUIMan().GetDialog<DlgChatInput>();
		if (dialog != null && pItem != null)
		{
			dialog.AddIvtrItemInfo(pItem, wSlot, ivrtType);
		}
	}

	public bool AddEmotionInfo(string emotion, out int emotionCount)
	{
		DlgChatInput dialog = UEGlobal.GetUIMan().GetDialog<DlgChatInput>();
		if (dialog != null && !string.IsNullOrEmpty(emotion))
		{
			return dialog.AddEmotionInfo(emotion, out emotionCount);
		}
		emotionCount = 0;
		return false;
	}

	public void SendMsg(string pszText, UENetDef.ChatChannel channel, int nPack, int nSlot)
	{
		if (!string.IsNullOrEmpty(pszText))
		{
			if (channel == UENetDef.ChatChannel.WORLD && pszText.Equals(LastWorldChatMsg))
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("CHAT_MSG_SAME"));
				return;
			}
			UEC2SDlv.SendChatData((byte)channel, pszText, nPack, nSlot);
			uint milliSecond = UETimeUtil.GetMilliSecond();
			AddMsgHistory(milliSecond, channel, pszText, nPack, nSlot);
		}
	}

	public void SendPrivateMsg(string szMsg, long idPlayer, int nPack, int nSlot)
	{
		UEC2SDlv.SendPrivateChatData(idPlayer, szMsg, nPack, nSlot);
	}

	public void SendTeamConveneMsg(int idInst, Vector3 vPos, int idLine)
	{
	}

	public void AddMsgHistory(uint dwTime, UENetDef.ChatChannel cChannel, string strMsg, int nPack, int nSlot)
	{
	}

	public bool IsMsgLegal(uint dwTime, string strMsg, int nPack, int nSlot, string errMsg)
	{
		return false;
	}

	public bool GetNextHistoryMsg(ChatMsg cm)
	{
		return false;
	}

	public bool GetPrevHistoryMsg(ChatMsg cm)
	{
		return false;
	}

	public void SetCurChannelSet(USER_CHANNEL_TYPE curChannel)
	{
		if (curChannel >= USER_CHANNEL_TYPE.FRIEND && curChannel < USER_CHANNEL_TYPE.NUM)
		{
			mCurUserChannel = curChannel;
		}
	}

	public USER_CHANNEL_TYPE GetCurUserChannel()
	{
		return mCurUserChannel;
	}

	public UENetDef.ChatChannel GetCurSpeakChannel()
	{
		UENetDef.ChatChannel result = UENetDef.ChatChannel.INVALID;
		switch (mCurUserChannel)
		{
		case USER_CHANNEL_TYPE.COMPLEX:
		{
			UECampBattleMan campBattleMan = UEGlobal.GetCampBattleMan();
			if (campBattleMan != null && campBattleMan.IsInCampBattleMap())
			{
				result = UENetDef.ChatChannel.BATTLE;
			}
			else if (UEGlobal.IsServerCentral() && UEGlobal.GetDungeon() != null)
			{
				switch (UEGlobal.GetDungeon().GetDungeonType())
				{
				case UEDungeon.DUNGEON_TYPE.BATTLE:
					result = UENetDef.ChatChannel.BATTLE;
					break;
				case UEDungeon.DUNGEON_TYPE.CHAOS_WAR:
					result = UENetDef.ChatChannel.CHAOS_WAR;
					break;
				default:
					result = UENetDef.ChatChannel.WORLD;
					break;
				}
			}
			else
			{
				result = UENetDef.ChatChannel.WORLD;
			}
			break;
		}
		case USER_CHANNEL_TYPE.LEAGUE:
			result = UENetDef.ChatChannel.LEAGUE;
			break;
		case USER_CHANNEL_TYPE.FRIEND:
			result = UENetDef.ChatChannel.WHISPER;
			break;
		case USER_CHANNEL_TYPE.TEAM:
			result = UENetDef.ChatChannel.TEAM;
			break;
		case USER_CHANNEL_TYPE.SYSTEM:
			result = UENetDef.ChatChannel.FIGHT;
			break;
		case USER_CHANNEL_TYPE.CROSS:
			result = UENetDef.ChatChannel.CROSS;
			break;
		}
		return result;
	}

	public bool CanCannelSendVoice(int nChannel)
	{
		return false;
	}

	public bool SaveReceiveMessage(ChatMsg msg)
	{
		InsertMsgList(msg);
		if (CanShowMsg(mCurUserChannel, msg.channel))
		{
			DlgChatOutput dialog = UEGlobal.GetUIMan().GetDialog<DlgChatOutput>();
			if (dialog != null)
			{
				dialog.AppendNewMsg(msg);
			}
		}
		if (msg.CanShowInChatMini())
		{
			DlgChatOutputMini dialog2 = UEGlobal.GetUIMan().GetDialog<DlgChatOutputMini>();
			if (dialog2 != null)
			{
				dialog2.AppendNewMsg(msg);
			}
			DlgChatTip.ShowMsg(msg);
		}
		string url = UEEditItemBase.GetUrl(msg.msg);
		if (!string.IsNullOrEmpty(url))
		{
			UEEditItemType uEEditItemType = UEEditItemBase.UnserializeItemType(url);
			if (uEEditItemType == UEEditItemType.TeamCoord)
			{
				DlgTeamMate dialog3 = UEGlobal.GetUIMan().GetDialog<DlgTeamMate>();
				if (dialog3 != null)
				{
					dialog3.ReceiveGatherInfo(msg);
				}
			}
		}
		if (msg.channel == UENetDef.ChatChannel.CROSS)
		{
			DlgChatOutput dialog4 = UEGlobal.GetUIMan().GetDialog<DlgChatOutput>();
			if (dialog4 == null || !dialog4.IsShow() || GetCurUserChannel() != USER_CHANNEL_TYPE.CROSS)
			{
				ShowRunMsg(msg);
				DlgChatTip.ShowMsg(msg);
			}
		}
		return true;
	}

	public void ShowRunMsg(ChatMsg msg)
	{
		DlgChatNormal dialog = UEGlobal.GetUIMan().GetDialog<DlgChatNormal>();
		if (dialog != null && dialog.IsShow())
		{
			DlgChatCross dialog2 = dialog.GetDialog<DlgChatCross>();
			if (dialog2 != null)
			{
				if (msg != null)
				{
					dialog2.AddRunMessage(msg);
				}
				else
				{
					dialog2.EndRun();
				}
			}
		}
		DlgChatMain dialog3 = UEGlobal.GetUIMan().GetDialog<DlgChatMain>();
		if (dialog3 != null && dialog3.IsShow())
		{
			DlgChatCross dialog4 = dialog3.GetDialog<DlgChatCross>();
			if (dialog4 != null)
			{
				if (msg != null)
				{
					dialog4.AddRunMessage(msg);
				}
				else
				{
					dialog4.EndRun();
				}
			}
		}
		DlgMain dialog5 = UEGlobal.GetUIMan().GetDialog<DlgMain>();
		if (dialog5 != null && dialog5.GetDialog<DlgChatOutputMini>() != null)
		{
			DlgChatCross dialog6 = dialog5.GetDialog<DlgChatCross>();
			if (msg == null)
			{
				dialog6.EndRun();
			}
			else if ((msg.isFromSelf || dialog5.GetDialog<DlgChatOutputMini>().IsShow()) && dialog6 != null)
			{
				dialog6.AddRunMessage(msg);
			}
		}
	}

	public void RebuildChatContent()
	{
		DlgChatOutput dialog = UEGlobal.GetUIMan().GetDialog<DlgChatOutput>();
		if (dialog != null)
		{
			List<ChatMsg> list = new List<ChatMsg>();
			for (int i = 0; i < mMsgList.Count; i++)
			{
				if (CanShowMsg(mCurUserChannel, mMsgList[i].channel))
				{
					list.Add(mMsgList[i]);
				}
			}
			dialog.ClearMsgContent();
			dialog.UpdateMsgs(list);
		}
		DlgChatOutputMini dialog2 = UEGlobal.GetUIMan().GetDialog<DlgChatOutputMini>();
		if (!(dialog2 != null))
		{
			return;
		}
		List<ChatMsg> list2 = new List<ChatMsg>();
		for (int j = 0; j < mMsgList.Count; j++)
		{
			if (mMsgList[j].CanShowInChatMini())
			{
				list2.Add(mMsgList[j]);
			}
		}
		dialog2.ClearMsgContent();
		dialog2.UpdateMsgs(list2);
	}

	public void RebuildFriendChatContent(long friendRoleId)
	{
		RemoveAllNewMsg(friendRoleId);
		DlgChatOutput dialog = UEGlobal.GetUIMan().GetDialog<DlgChatOutput>();
		if (!(dialog == null))
		{
			dialog.ClearMsgContent();
			List<ChatMsg> value;
			if (mFriendMsgDic.TryGetValue(friendRoleId, out value))
			{
				List<ChatMsg> msgs = new List<ChatMsg>(value);
				dialog.UpdateMsgs(msgs);
			}
			else
			{
				dialog.UpdateMsgs(null);
			}
		}
	}

	public List<ChatMsg> GetMsgList()
	{
		return mMsgList;
	}

	public void ClearChatInfo()
	{
	}

	public void ClearChatPanels()
	{
	}

	public void ApplyChatSetting()
	{
	}

	public bool IsMsgHasMark(string strMsg)
	{
		return false;
	}

	public bool IsMsgHasThisMark(string strMsg, string strMark)
	{
		return false;
	}

	public void PlayChatVoice(string filename, int nType, long team)
	{
	}

	public bool IsChattingWithFriend(long roleid)
	{
		DlgFriendOperation dialog = UEGlobal.GetUIMan().GetDialog<DlgFriendOperation>();
		if (dialog != null && dialog.IsShow() && (dialog.GetOperType() == DlgFriendOperation.OperType.Friend || dialog.GetOperType() == DlgFriendOperation.OperType.TempFriend) && dialog.GetRoleID() == roleid)
		{
			return true;
		}
		return false;
	}

	protected void InsertMsgList(ChatMsg msg)
	{
		if (msg != null)
		{
			if (mMsgList.Count >= 200)
			{
				mMsgList.RemoveAt(0);
			}
			mMsgList.Add(msg);
		}
	}

	public void OpenLastSelectChannel()
	{
		DlgChatMain dlgChatMain = UEGlobal.GetUIMan().OpenDialog<DlgChatMain>();
		if (!(dlgChatMain != null) || UEGlobal.GetChatMan() == null)
		{
			return;
		}
		USER_CHANNEL_TYPE lastChannel = UEGlobal.GetChatMan().GetLastChannel();
		if (UEGlobal.IsServerCentral())
		{
			if (lastChannel == USER_CHANNEL_TYPE.COMPLEX || lastChannel == USER_CHANNEL_TYPE.TEAM || lastChannel == USER_CHANNEL_TYPE.SYSTEM)
			{
				dlgChatMain.SelectUserChannel(lastChannel);
			}
			else
			{
				dlgChatMain.SelectUserChannel(USER_CHANNEL_TYPE.COMPLEX);
			}
		}
		else if (lastChannel != USER_CHANNEL_TYPE.NUM)
		{
			dlgChatMain.SelectUserChannel(UEGlobal.GetChatMan().GetLastChannel());
		}
		else if (UEGlobal.GetTeamMan() != null && UEGlobal.GetTeamMan().GetTeamByPlayId(UEGlobal.GetHostPlayerID()) != null)
		{
			dlgChatMain.SelectUserChannel(USER_CHANNEL_TYPE.TEAM);
		}
		else if (UEGlobal.GetHostLeague() != null)
		{
			dlgChatMain.SelectUserChannel(USER_CHANNEL_TYPE.LEAGUE);
		}
		else
		{
			dlgChatMain.SelectUserChannel(USER_CHANNEL_TYPE.COMPLEX);
		}
	}

	public bool CanSendWorldMsg(bool showNotify = true)
	{
		if (UEGlobal.IsLimited(51))
		{
			UIDataGeneralLimit generalLimit = UIDataUtil.GetGeneralLimit(51);
			if (generalLimit != null)
			{
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("CHAT_MSG_FORBID_LEVEL_LOW"), generalLimit.limitLv));
			}
			return false;
		}
		return true;
	}

	public bool CanOperateFriend(bool showNotify = true)
	{
		if (UEGlobal.IsLimited(52))
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("CHAT_FRIEND_PLAYER_LEVEL_LOW"));
			return false;
		}
		return true;
	}

	public static void SetTopRankData(GetIntimeTop_Re data)
	{
		if (data != null && data.tid == 6013 && data.pageid == 0)
		{
			msTopFlowerItems = data.items;
		}
	}

	public static int GetRankIndex(long roleID)
	{
		if (msTopFlowerItems != null)
		{
			for (int i = 0; i < msTopFlowerItems.Count; i++)
			{
				TopItem topItem = msTopFlowerItems[i] as TopItem;
				if (topItem.roleid == roleID)
				{
					return i;
				}
			}
		}
		return -1;
	}

	public static void RequestRankFlowerTopData()
	{
		UEC2SDlv.RequestRankList(UEGlobal.GetHostPlayerID(), 6013, 0);
	}

	public int GetSendLeftTime()
	{
		if (mCurUserChannel == USER_CHANNEL_TYPE.COMPLEX)
		{
			if (mWorldLeftTimeCounter != null)
			{
				return (int)((float)mWorldLeftTimeCounter.counter * 0.001f);
			}
		}
		else if (mCurUserChannel == USER_CHANNEL_TYPE.CROSS && mCrossLeftTimeCounter != null)
		{
			return (int)((float)mCrossLeftTimeCounter.counter * 0.001f);
		}
		return 0;
	}

	public void BeginChatCD(bool isLogin)
	{
		if (UEGlobal.GetClientSpecialConf() != null)
		{
			if (isLogin)
			{
				SetSendLeftTime(USER_CHANNEL_TYPE.COMPLEX, (uint)UEGlobal.GetClientSpecialConf().LoginWorldChatCdTime);
				SetSendLeftTime(USER_CHANNEL_TYPE.CROSS, (uint)UEGlobal.GetClientSpecialConf().LoginCrossChatCdTime);
			}
			else
			{
				uint second = (uint)Mathf.Max(UEGlobal.GetClientSpecialConf().ChatCDPlayerLevelMin, UEGlobal.GetClientSpecialConf().ChatCDPlayerLevelMax - UEGlobal.GetPlayerLevel());
				SetSendLeftTime(USER_CHANNEL_TYPE.COMPLEX, second);
				SetSendLeftTime(USER_CHANNEL_TYPE.CROSS, second);
			}
		}
	}

	private void SetSendLeftTime(USER_CHANNEL_TYPE userChannel, uint second)
	{
		second++;
		switch (userChannel)
		{
		case USER_CHANNEL_TYPE.COMPLEX:
			if (mWorldLeftTimeCounter != null && mWorldLeftTimeCounter.counter <= second * 1000)
			{
				mWorldLeftTimeCounter.period = second * 1000;
				mWorldLeftTimeCounter.Reset(true);
			}
			break;
		case USER_CHANNEL_TYPE.CROSS:
			if (mCrossLeftTimeCounter != null && mCrossLeftTimeCounter.counter <= second * 1000)
			{
				mCrossLeftTimeCounter.period = second * 1000;
				mCrossLeftTimeCounter.Reset(true);
			}
			break;
		}
	}

	public void Tick(uint deltaTime)
	{
		if (mWorldLeftTimeCounter != null)
		{
			mWorldLeftTimeCounter.DecCounter(deltaTime);
		}
		if (mCrossLeftTimeCounter != null)
		{
			mCrossLeftTimeCounter.DecCounter(deltaTime);
		}
	}

	public static string GetChannelMsgWithColor(UENetDef.ChatChannel channel, string msg)
	{
		return UEGlobal.GetString(msChannelColorSign[(int)channel]) + msg + "[-]";
	}

	public static string GetChannelName(UENetDef.ChatChannel channel)
	{
		return UEGlobal.GetString(msChannelSign[(int)channel]);
	}

	public bool CheckChatChannel(UENetDef.ChatChannel channel)
	{
		if (UEGlobal.IsServerCentral() && UEGlobal.GetDungeon() != null && UEGlobal.GetDungeon().GetDungeonType() == UEDungeon.DUNGEON_TYPE.BATTLE)
		{
			return channel == UENetDef.ChatChannel.BATTLE || channel == UENetDef.ChatChannel.TEAM;
		}
		if (UEGlobal.IsServerCentral() && UEGlobal.GetDungeon() != null && UEGlobal.GetDungeon().GetDungeonType() == UEDungeon.DUNGEON_TYPE.TEAM)
		{
			return channel == UENetDef.ChatChannel.TEAM;
		}
		if (UEGlobal.IsServerCentral() && UEGlobal.GetDungeon() != null && UEGlobal.GetDungeon().GetDungeonType() == UEDungeon.DUNGEON_TYPE.ARENA3V3)
		{
			return channel == UENetDef.ChatChannel.TEAM;
		}
		if (UEGlobal.IsServerCentral() && UEGlobal.GetDungeon() != null && UEGlobal.GetDungeon().GetDungeonType() == UEDungeon.DUNGEON_TYPE.CHAOS_WAR)
		{
			return channel == UENetDef.ChatChannel.CHAOS_WAR;
		}
		UECampBattleMan campBattleMan = UEGlobal.GetCampBattleMan();
		if (campBattleMan != null && campBattleMan.IsInCampBattleMap())
		{
			return channel == UENetDef.ChatChannel.BATTLE || channel == UENetDef.ChatChannel.TEAM;
		}
		if (channel == UENetDef.ChatChannel.BATTLE || channel == UENetDef.ChatChannel.CHAOS_WAR)
		{
			return false;
		}
		return true;
	}

	public string GetMsg(UENetDef.ChatChannel severChannel)
	{
		string text = string.Empty;
		if (mMsgList != null)
		{
			int num = 0;
			for (int i = 0; i < mMsgList.Count; i++)
			{
				if (mMsgList[i].channel == severChannel)
				{
					num++;
					string text2 = text;
					text = text2 + num + " -> " + mMsgList[i].ToString() + "\n";
				}
			}
		}
		return text;
	}

	public void CreateChatMsgFile(string channel)
	{
		UENetDef.ChatChannel severChannel = (UENetDef.ChatChannel)Enum.Parse(typeof(UENetDef.ChatChannel), channel.ToUpper());
		DateTime now = DateTime.Now;
		string text = "UEChatMsg.txt";
		string path = UEEngineRoot.PersistentDataPath + "/UELog";
		path = Path.GetFullPath(path);
		if (!Directory.Exists(path))
		{
			Directory.CreateDirectory(path);
		}
		UETextFile uETextFile = new UETextFile();
		if (!uETextFile.OpenWrite(path + "/" + text, OPEN_MODE.OPEN_WRITE_CREATE))
		{
			uETextFile.Close();
			return;
		}
		uETextFile.Writer.Write("begin chat msg ---------------------------\n");
		uETextFile.Writer.Write(GetMsg(severChannel));
		uETextFile.Writer.Write("end chat msg ---------------------------\n");
		uETextFile.Close();
	}

	public int GetCrossChatCostCash()
	{
		if (UEDataUtil.GetSpecialIDConfig() != null)
		{
			return UEDataUtil.GetSpecialIDConfig().cross_chat_cost_cash;
		}
		return 0;
	}
}
