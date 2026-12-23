public class DlgChatFriendCell : DlgChatKakaoFriendCell
{
	public enum CellType
	{
		TempFriend = 0,
		NormalFriend = 1,
		OfflineFriend = 2,
		KakaoFriend = 3,
		KakaoFriendInvite = 4,
		Black = 5,
		Foe = 6
	}

	public class ChatCellDataBase
	{
		public CellType type;

		public ChatCellDataBase(CellType type)
		{
			this.type = type;
		}
	}

	public class ChatCellTempFriendData : ChatCellDataBase
	{
		public int tempFriendCount;

		public int newMsgCount;

		public ChatCellTempFriendData()
			: base(CellType.TempFriend)
		{
		}
	}

	public class ChatCellBlackData : ChatCellDataBase
	{
		public int blackCount;

		public ChatCellBlackData()
			: base(CellType.Black)
		{
		}
	}

	public class ChatCellFoeData : ChatCellDataBase
	{
		public int FoeCount;

		public ChatCellFoeData()
			: base(CellType.Foe)
		{
		}
	}

	public class ChatOfflineFriendCellData : ChatCellDataBase
	{
		public int friendCount;

		public ChatOfflineFriendCellData()
			: base(CellType.OfflineFriend)
		{
		}
	}

	public class ChatKakaoFriendCellData : ChatCellDataBase
	{
		public int friendCount;

		public ChatKakaoFriendCellData()
			: base(CellType.KakaoFriend)
		{
		}
	}

	public class ChatKakaoFriendInviteCellData : ChatCellDataBase
	{
		public int friendCount;

		public ChatKakaoFriendInviteCellData()
			: base(CellType.KakaoFriendInvite)
		{
		}
	}

	public class ChatCellFriendData : ChatCellDataBase
	{
		public UEFriendMan.FRIEND friend;

		public ChatCellFriendData()
			: base(CellType.NormalFriend)
		{
		}
	}

	private ChatCellDataBase mCellDataBase;

	public CellType FriendDataType;

	public void Init(ChatCellDataBase cellDataBase)
	{
		mCellDataBase = cellDataBase;
		FriendDataType = cellDataBase.type;
		if (SystemTitle != null)
		{
			SystemTitle.gameObject.SetActive(false);
		}
		if (BlackTitle != null)
		{
			BlackTitle.gameObject.SetActive(false);
		}
		if (TempFriendTitle != null)
		{
			TempFriendTitle.gameObject.SetActive(false);
		}
		if (FoeTitle != null)
		{
			FoeTitle.gameObject.SetActive(false);
		}
		if (FriendObj == null || BlackObj == null || TempFriendObj == null || FoeObj == null)
		{
			return;
		}
		FriendObj.SetActive(false);
		BlackObj.SetActive(false);
		TempFriendObj.SetActive(false);
		FoeObj.SetActive(false);
		if (OfflineFriendObj != null)
		{
			OfflineFriendObj.SetActive(false);
		}
		if (KakaoFriendObj != null)
		{
			KakaoFriendObj.SetActive(false);
		}
		if (FriendDataType == CellType.NormalFriend)
		{
			ChatCellFriendData chatCellFriendData = cellDataBase as ChatCellFriendData;
			Init(chatCellFriendData.friend);
			FriendObj.SetActive(true);
		}
		else if (FriendDataType == CellType.OfflineFriend)
		{
			SetGray(false);
			ChatOfflineFriendCellData chatOfflineFriendCellData = cellDataBase as ChatOfflineFriendCellData;
			if (OfflineFriendTitle != null)
			{
				OfflineFriendTitle.gameObject.SetActive(true);
				OfflineFriendTitle.text = UEGlobal.GetString("FIREND_OFFLINE_FRIEND") + string.Format(UEGlobal.GetString("FIREND_INFO_COUNT"), chatOfflineFriendCellData.friendCount);
			}
			NewMsg.gameObject.SetActive(false);
			OfflineFriendObj.SetActive(true);
		}
		else if (FriendDataType == CellType.KakaoFriend)
		{
			SetGray(false);
			ChatKakaoFriendCellData chatKakaoFriendCellData = cellDataBase as ChatKakaoFriendCellData;
			if (KakaoFriendTitle != null)
			{
				KakaoFriendTitle.gameObject.SetActive(true);
				if (chatKakaoFriendCellData.friendCount == 0 && UEDistrictConf.CanBindThirdPartyAccount())
				{
					KakaoFriendTitle.text = UEGlobal.GetString(UEDistrictConf.GetThirdPartyTextKey(ThirdPartyTextType.THIRD_PARTY_BIND_GUEST));
				}
				else
				{
					KakaoFriendTitle.text = UEGlobal.GetString(UEDistrictConf.GetThirdPartyTextKey(ThirdPartyTextType.THIRD_PARTY_FRIEND)) + string.Format(UEGlobal.GetString("FIREND_INFO_COUNT"), chatKakaoFriendCellData.friendCount);
				}
			}
			NewMsg.gameObject.SetActive(false);
			KakaoFriendObj.SetActive(true);
		}
		else if (FriendDataType == CellType.KakaoFriendInvite)
		{
			SetGray(false);
			ChatKakaoFriendInviteCellData chatKakaoFriendInviteCellData = cellDataBase as ChatKakaoFriendInviteCellData;
			if (KakaoFriendTitle != null)
			{
				KakaoFriendTitle.gameObject.SetActive(true);
				KakaoFriendTitle.text = UEGlobal.GetString(UEDistrictConf.GetThirdPartyTextKey(ThirdPartyTextType.THIRD_PARTY_FRIEND_INVITE)) + string.Format(UEGlobal.GetString("FIREND_INFO_COUNT"), chatKakaoFriendInviteCellData.friendCount);
			}
			NewMsg.gameObject.SetActive(false);
			KakaoFriendObj.SetActive(true);
		}
		else if (FriendDataType == CellType.TempFriend)
		{
			SetGray(false);
			ChatCellTempFriendData chatCellTempFriendData = cellDataBase as ChatCellTempFriendData;
			if (TempFriendTitle != null)
			{
				TempFriendTitle.gameObject.SetActive(true);
				TempFriendTitle.text = UEGlobal.GetString("FIREND_TEMP_FRIEND") + ((chatCellTempFriendData.newMsgCount <= 0) ? string.Empty : string.Format(UEGlobal.GetString("FIREND_INFO_COUNT"), chatCellTempFriendData.newMsgCount));
			}
			NewMsg.gameObject.SetActive(false);
			TempFriendObj.SetActive(true);
		}
		else if (FriendDataType == CellType.Black)
		{
			SetGray(false);
			ChatCellBlackData chatCellBlackData = cellDataBase as ChatCellBlackData;
			if (BlackTitle != null)
			{
				BlackTitle.gameObject.SetActive(true);
				BlackTitle.text = UEGlobal.GetString("FIREND_BLACK") + ((chatCellBlackData.blackCount <= 0) ? string.Empty : string.Format(UEGlobal.GetString("FIREND_INFO_COUNT"), chatCellBlackData.blackCount));
			}
			NewMsg.gameObject.SetActive(false);
			BlackObj.SetActive(true);
		}
		else if (FriendDataType == CellType.Foe)
		{
			SetGray(false);
			ChatCellFoeData chatCellFoeData = cellDataBase as ChatCellFoeData;
			if (FoeTitle != null)
			{
				FoeTitle.gameObject.SetActive(true);
				FoeTitle.text = UEGlobal.GetString("CHAT_FOE") + ((chatCellFoeData.FoeCount <= 0) ? string.Empty : string.Format(UEGlobal.GetString("FIREND_INFO_COUNT"), chatCellFoeData.FoeCount));
			}
			NewMsg.gameObject.SetActive(false);
			FoeObj.SetActive(true);
		}
	}
}
