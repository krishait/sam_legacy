using System;

public class ChatMsg
{
	public long time;

	public UENetDef.ChatChannel channel;

	public long playerID;

	public string playerName;

	public string msg;

	public UEIvtrItem item;

	public int msgIndex;

	public int pack;

	public int slot;

	public bool isFromSelf;

	public bool isNewMsg;

	public DlgVoiceItem uiCell;

	public VoiceItem voiceItem;

	public byte flag;

	public LEAGUE_CASTES caste;

	public int vip;

	public int ChatSkin_ID;

	public ChatMsg()
	{
		time = 0L;
		channel = UENetDef.ChatChannel.LOCAL;
		playerName = string.Empty;
		msg = string.Empty;
		item = null;
		msgIndex = 0;
		pack = 0;
		slot = 0;
		isNewMsg = true;
		uiCell = null;
		voiceItem = null;
		flag = 0;
		caste = LEAGUE_CASTES.CASTE_RESERVE;
		vip = 0;
		ChatSkin_ID = -1;
	}

	public ChatMsg(ChatMsg orig)
	{
		time = orig.time;
		channel = orig.channel;
		msg = orig.msg;
		item = orig.item;
		msgIndex = orig.msgIndex;
		pack = orig.pack;
		slot = orig.slot;
		isNewMsg = true;
		uiCell = orig.uiCell;
		voiceItem = orig.voiceItem;
		flag = orig.flag;
		caste = orig.caste;
		vip = orig.vip;
		isFromSelf = orig.isFromSelf;
		playerName = orig.playerName;
		playerID = orig.playerID;
		ChatSkin_ID = orig.ChatSkin_ID;
	}

	public bool CanShowInChatMini()
	{
		return channel != UENetDef.ChatChannel.FIGHT && channel != UENetDef.ChatChannel.CROSS && flag != 1;
	}

	public bool IsPlayerMsg()
	{
		return UENetDef.IsPlayerID(playerID);
	}

	public bool IsFriendChat()
	{
		if (!IsPlayerMsg())
		{
			return false;
		}
		if (UEGlobal.GetFriendMan() != null)
		{
			if (UEGlobal.GetFriendMan().GetFriendByID(playerID) != null)
			{
				return true;
			}
			if (UEGlobal.GetFriendMan().GetTempFriendByID(playerID) != null)
			{
				return true;
			}
		}
		return false;
	}

	public long GetSenderID()
	{
		if (isFromSelf)
		{
			return UEGlobal.GetHostPlayerID();
		}
		return playerID;
	}

	public string GetTimeStr()
	{
		DateTime servDateTime = UEGlobal.GetGame().GetServDateTime((int)time);
		return string.Format(UEGlobal.GetString("STRING_TIME_HMS_TIME"), servDateTime.Hour, servDateTime.Minute, servDateTime.Second);
	}

	public override string ToString()
	{
		return "[" + GetTimeStr() + "]" + msg;
	}

	public string GetShowPlayerName(bool isShowMeIfSelf = false, bool isServerNameWithColor = true)
	{
		string text = null;
		text = ((UEGlobal.GetHostPlayerID() != GetSenderID()) ? playerName : ((!isShowMeIfSelf) ? UEGlobal.GetHostPlayerName() : UEGlobal.GetString("CHAT_SELF")));
		if (channel == UENetDef.ChatChannel.CROSS)
		{
			string serverNameColor = ((!isServerNameWithColor) ? null : UEGlobal.GetString(UEChatMan.msChannelColorSign[(int)channel]));
			text = UEChatMan.GetPlayerNameWithServer(playerID, text, serverNameColor);
		}
		return text;
	}
}
