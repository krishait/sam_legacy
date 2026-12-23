using System;
using System.Collections.Generic;
using GNET;
using GNET.Common;
using GNET.Rpcdata;
using UEEngine;

public class UEFriendMan
{
	public enum F_GTSTATUS
	{
		OTHER = 0,
		GAME = 1,
		IM = 2,
		WEB = 4
	}

	public class ROLE_BASE
	{
		public long id;

		public int profession;

		public int gender;

		public int line;

		public int level;

		public string name;

		public bool isOnLine;

		public bool isRobot;

		public string newMsg;

		public bool HasNewMsg()
		{
			return !string.IsNullOrEmpty(newMsg);
		}

		public bool IsGameFriend()
		{
			return id > 0;
		}

		public string GetName()
		{
			if (IsGameFriend())
			{
				return name;
			}
			return UEGlobal.GetString(UEDistrictConf.GetThirdPartyTextKey(ThirdPartyTextType.THIRD_PARTY_FRIEND_IN_GAME));
		}

		public bool IsSpouse()
		{
			if (UEGlobal.GetHostPlayer() != null)
			{
				return UEGlobal.GetHostPlayer().SpouseId == id;
			}
			return false;
		}
	}

	public class FRIEND : ROLE_BASE
	{
		public int friendship;

		public string strArea;

		public uint lastUpdate;

		public bool isTwoWay;

		public string serverLongtuID;

		public string providerType;

		public AccountInfo kakaoInfo;

		public FRIEND()
		{
			profession = 0;
			gender = 0;
			line = 0;
			level = 0;
			friendship = 0;
			lastUpdate = 0u;
			isOnLine = false;
		}

		public bool IsKakaoUser()
		{
			if (IsGameFriend())
			{
				if (UEGlobal.IsUseChannelSDK())
				{
					return false;
				}
				return false;
			}
			return true;
		}

		public string GetKakaoName()
		{
			if (kakaoInfo != null)
			{
				return kakaoInfo.Name;
			}
			return string.Empty;
		}

		public string GetKakaoIconURL()
		{
			if (kakaoInfo != null)
			{
				return kakaoInfo.IconURL;
			}
			return string.Empty;
		}

		public bool IsKakaoHasRole()
		{
			if (kakaoInfo != null)
			{
				UEServerMan serverListMan = UEGlobal.GetServerListMan();
				if (serverListMan == null)
				{
					UELogMan.LogError("UEServerMan is null .");
					return false;
				}
				UEServerInfo selectInfo = serverListMan.SelectInfo;
				return kakaoInfo.HasRoleInSameServer(selectInfo);
			}
			return false;
		}

		public bool IsKakaoUnregister()
		{
			return IsKakaoUser() && UEGlobal.GetFriendMan().IsKakaoUnregister(serverLongtuID);
		}

		public bool IsKakaoFriend()
		{
			return IsKakaoUser() && kakaoInfo != null;
		}

		public bool IsInvitedKakaoFriend()
		{
			bool result = false;
			UEFriendMan friendMan = UEGlobal.GetFriendMan();
			if (friendMan == null)
			{
				UELogMan.LogError("UEFriendMan is null .");
				return result;
			}
			List<InvitedInfo> mKakaoInvitedList = friendMan.mKakaoInvitedList;
			if (mKakaoInvitedList == null)
			{
				UELogMan.LogError("IsInvitedKakaoFriend : mKakaoInvitedList == null");
				return result;
			}
			int count = mKakaoInvitedList.Count;
			for (int i = 0; i < count; i++)
			{
				if (GetAccountID() == mKakaoInvitedList[i].accountid)
				{
					result = true;
				}
			}
			return result;
		}

		public string GetAccountID()
		{
			if (kakaoInfo != null)
			{
				return kakaoInfo.GetInviteAccountID();
			}
			return string.Empty;
		}
	}

	public class KakaoRole : IEquatable<KakaoRole>
	{
		public long roleid;

		public string name;

		public byte level;

		public byte prof;

		public byte gender;

		public int cluster_id;

		public override string ToString()
		{
			return "RoleID : " + roleid + ", RoleName : " + name + ", Level : " + level + ", Profession : " + prof + ", Gender : " + gender + ", ClusterID : " + cluster_id + Environment.NewLine;
		}

		public override bool Equals(object value)
		{
			if (value != null)
			{
				if (!object.ReferenceEquals(value.GetType(), typeof(KakaoRole)))
				{
					return false;
				}
				return Equals((KakaoRole)value);
			}
			return false;
		}

		public bool Equals(KakaoRole other)
		{
			return other.roleid == roleid;
		}

		public void UpdateRole(KakaoRole role)
		{
			if (role.roleid == roleid)
			{
				name = role.name;
				level = role.level;
				prof = role.prof;
				gender = role.gender;
				cluster_id = role.cluster_id;
			}
		}

		public bool IsInSameServer(UEServerInfo server)
		{
			if (server != null && server.OrigClusterId == cluster_id)
			{
				return server.OrigClusterId == cluster_id;
			}
			return false;
		}
	}

	public struct InvitedInfo
	{
		public string accountid;

		public int invitedTime;
	}

	public class AccountInfo
	{
		public string LongtuID;

		public string KakaoID;

		public string LineUserKey;

		public string LineProviderKey;

		public string Name;

		public string IconURL;

		public List<KakaoRole> KakaoRoleLst;

		public string GetInviteAccountID()
		{
			return LineProviderKey;
		}

		public string GetServerAccountID()
		{
			return LineUserKey;
		}

		public override string ToString()
		{
			string text = null;
			if (KakaoRoleLst != null)
			{
				int count = KakaoRoleLst.Count;
				for (int i = 0; i < count; i++)
				{
					string text2 = text;
					text = text2 + "\tRole" + i + " : " + KakaoRoleLst[i].ToString();
				}
			}
			string text3 = "LineUserKey : " + LineUserKey + ", LineProviderKey : " + LineProviderKey + ", KakaoID : " + KakaoID + ", LongtuID : " + LongtuID + ", KakaoName : " + Name + ", KakaoIconURL : " + IconURL;
			if (string.IsNullOrEmpty(text))
			{
				return text3 + ", No roles in JYMF ." + Environment.NewLine;
			}
			return text3 + Environment.NewLine + text;
		}

		public bool HasRoleInSameServer(UEServerInfo server)
		{
			if (server != null && KakaoRoleLst != null)
			{
				int count = KakaoRoleLst.Count;
				for (int i = 0; i < count; i++)
				{
					if (KakaoRoleLst[i] != null && KakaoRoleLst[i].IsInSameServer(server))
					{
						return true;
					}
				}
			}
			return false;
		}
	}

	public class BLACK : ROLE_BASE
	{
	}

	public class TEMP_FRIEND : ROLE_BASE
	{
		public int time;

		public uint worldTid;
	}

	public class ENEMY : ROLE_BASE
	{
		public int pktime;

		public int worldId;
	}

	public delegate void UpdateDelegate(int index);

	public const int FRIENDSHIP_MAX = 40;

	public const bool SHOW_KAKAO_LOG = false;

	public int FriendDataVersion = -1;

	public int TempFriendCount;

	public int BlackCount;

	private List<long> mLstRecentlyChatFriendID = new List<long>();

	private long mLastChatFriendID = -1L;

	protected Dictionary<long, FRIEND> mFriendDic;

	protected List<BLACK> mBlackList;

	protected List<TEMP_FRIEND> mTempFriendList;

	protected Dictionary<long, ENEMY> mEnemies;

	private List<AccountInfo> mKakaoInfos = new List<AccountInfo>();

	private List<AccountInfo> mKakaoInviteInfos = new List<AccountInfo>();

	private List<InvitedInfo> mKakaoInvitedList = new List<InvitedInfo>();

	private List<string> mRightLongtuIDs = new List<string>();

	private List<FRIEND> mKakaoInviteFriends = new List<FRIEND>();

	private RpcDataVector<AccountClusterInfo> mServerAccountClusterInfos;

	private int mThirdPartyFriendTodayInvitedCount;

	public UpdateDelegate updateInvitedCell;

	private bool mIsAlreadyGetKakaoRole;

	public UEFriendMan()
	{
		mFriendDic = new Dictionary<long, FRIEND>();
		mBlackList = new List<BLACK>();
		mTempFriendList = new List<TEMP_FRIEND>();
		mEnemies = new Dictionary<long, ENEMY>();
	}

	public int GetFriendsMaxNum()
	{
		VIP_CONFIG vipConfig = UEDataUtil.GetVipConfig();
		if (UEGlobal.GetVipInfo() != null && vipConfig != null)
		{
			return vipConfig.level_conf[UEGlobal.GetVipInfo().VipLevel].friends_max;
		}
		return 40;
	}

	public void AddRecentlyChatFriend(long friendID)
	{
		mLastChatFriendID = friendID;
		if (mLstRecentlyChatFriendID != null && !mLstRecentlyChatFriendID.Contains(friendID))
		{
			mLstRecentlyChatFriendID.Add(friendID);
		}
	}

	private bool IsLastChatFriend(long friendID)
	{
		return mLastChatFriendID == friendID;
	}

	private bool IsRecentlyChatFriend(long friendID)
	{
		if (mLstRecentlyChatFriendID != null)
		{
			return mLstRecentlyChatFriendID.Contains(friendID);
		}
		return false;
	}

	public List<FRIEND> GetFriendList()
	{
		List<FRIEND> list = new List<FRIEND>();
		list.AddRange(mFriendDic.Values);
		return list;
	}

	public int GetThirdPartyFriendCount()
	{
		return mKakaoInfos.Count;
	}

	public void GetFriendSortList(out List<FRIEND> importantFriends, out List<FRIEND> offlineFriends, out List<FRIEND> kakaoFriends)
	{
		importantFriends = new List<FRIEND>();
		offlineFriends = new List<FRIEND>();
		kakaoFriends = new List<FRIEND>();
		List<FRIEND> friendList = GetFriendList();
		List<string> list = new List<string>();
		if (friendList != null)
		{
			for (int i = 0; i < friendList.Count; i++)
			{
				if (friendList[i] == null || (friendList[i].IsKakaoUser() && friendList[i].IsKakaoUnregister()))
				{
					continue;
				}
				if (friendList[i].HasNewMsg() || IsRecentlyChatFriend(friendList[i].id))
				{
					importantFriends.Add(friendList[i]);
					if (friendList[i].IsKakaoFriend())
					{
						kakaoFriends.Add(friendList[i]);
						list.Add(friendList[i].serverLongtuID);
					}
				}
				else if (friendList[i].IsKakaoFriend())
				{
					kakaoFriends.Add(friendList[i]);
					list.Add(friendList[i].serverLongtuID);
				}
				else if (friendList[i].isOnLine)
				{
					importantFriends.Add(friendList[i]);
				}
				else
				{
					offlineFriends.Add(friendList[i]);
				}
			}
		}
		kakaoFriends.Sort(FriendCompare);
		offlineFriends.Sort(FriendCompare);
		importantFriends.Sort(FriendCompare);
		if (mKakaoInfos == null || list == null)
		{
			return;
		}
		for (int j = 0; j < mKakaoInfos.Count; j++)
		{
			if (mKakaoInfos[j] != null && !list.Contains(mKakaoInfos[j].GetServerAccountID()))
			{
				FRIEND fRIEND = new FRIEND();
				fRIEND.kakaoInfo = mKakaoInfos[j];
				fRIEND.id = -1L;
				kakaoFriends.Add(fRIEND);
			}
		}
	}

	private void OnKakoFriendReceive(List<AccountFriendInfo> infos)
	{
		if (mKakaoInfos != null)
		{
			if (infos != null)
			{
				mKakaoInfos.Clear();
				for (int i = 0; i < infos.Count; i++)
				{
					AccountInfo accountInfo = new AccountInfo();
					accountInfo.IconURL = infos[i].imgpath;
					accountInfo.Name = infos[i].nickname;
					accountInfo.LongtuID = infos[i].longtuid;
					accountInfo.KakaoID = infos[i].kakaouuid;
					accountInfo.LineUserKey = infos[i].lineUserKey;
					accountInfo.LineProviderKey = infos[i].lineProviderKey;
					mKakaoInfos.Add(accountInfo);
				}
				FillKaKaoRoleListData(mServerAccountClusterInfos);
			}
			GetKaKaoRoleInfoData();
		}
		OnUpdateKakaoInfo();
	}

	private void OnUpdateKakaoInfo()
	{
		List<FRIEND> friendList = GetFriendList();
		for (int i = 0; i < friendList.Count; i++)
		{
			if (friendList[i] != null && !string.IsNullOrEmpty(friendList[i].serverLongtuID))
			{
				friendList[i].kakaoInfo = GetKakaoInfo(friendList[i].serverLongtuID);
			}
		}
	}

	private void OnKakoInviteFriendsReceive(List<AccountFriendInfo> infos)
	{
		if (mKakaoInviteInfos == null)
		{
			return;
		}
		if (infos != null)
		{
			mKakaoInviteInfos.Clear();
			for (int i = 0; i < infos.Count; i++)
			{
				AccountInfo accountInfo = new AccountInfo();
				accountInfo.IconURL = infos[i].imgpath;
				accountInfo.Name = infos[i].nickname;
				accountInfo.LongtuID = infos[i].longtuid;
				accountInfo.KakaoID = infos[i].kakaouuid;
				accountInfo.LineUserKey = infos[i].lineUserKey;
				accountInfo.LineProviderKey = infos[i].lineProviderKey;
				mKakaoInviteInfos.Add(accountInfo);
			}
		}
		mKakaoInviteFriends.Clear();
		for (int j = 0; j < mKakaoInviteInfos.Count; j++)
		{
			if (mKakaoInviteInfos[j] != null)
			{
				FRIEND fRIEND = new FRIEND();
				fRIEND.kakaoInfo = mKakaoInviteInfos[j];
				fRIEND.id = -1L;
				mKakaoInviteFriends.Add(fRIEND);
			}
		}
	}

	public List<FRIEND> GetKakaoInvitedFriends()
	{
		return mKakaoInviteFriends;
	}

	public bool OnReceiveFriendsData(GetMailAndFriend_Re netData)
	{
		if (UEDistrictConf.IsAccountFriendFuncOpen())
		{
			SDKMan.GetInstance().GetKaKaoFriends(OnKakoFriendReceive);
			SDKMan.GetInstance().GetKaKaoInviteFriends(OnKakoInviteFriendsReceive);
		}
		if (netData.friend_ver != FriendDataVersion)
		{
			FriendDataVersion = netData.friend_ver;
			ResetFriends(netData.friends);
		}
		TempFriendCount = netData.temp_friend_count;
		BlackCount = netData.black_count;
		if (UEGlobal.GetMailMan() != null)
		{
			UEGlobal.GetMailMan().SetNewMailNum(netData.unread_mail_count);
		}
		ResetFriendsNewMsgs(netData.messages);
		DlgChatFriend dialog = UEGlobal.GetUIMan().GetDialog<DlgChatFriend>();
		if (dialog != null)
		{
			dialog.UpdateView();
		}
		if (UEGlobal.IsServerCentral())
		{
			UELogMan.LogError("GetAccountInviteInfo : IsServerCentral or in SpecialMap .");
		}
		else
		{
			UEC2SDlv.GetAccountInviteInfo();
		}
		return false;
	}

	public void OnGetAccountInvitedInfo(GetAccountInviteInfo_Re netData)
	{
		if (mKakaoInvitedList == null)
		{
			UELogMan.LogError("mKakaoInvitedList == null");
		}
		else
		{
			if (netData == null || netData.invites == null)
			{
				return;
			}
			mThirdPartyFriendTodayInvitedCount = 0;
			int count = netData.invites.Count;
			for (int i = 0; i < count; i++)
			{
				HestiaAccountInviteInfo hestiaAccountInviteInfo = netData.invites[i] as HestiaAccountInviteInfo;
				if (hestiaAccountInviteInfo != null)
				{
					InvitedInfo item = new InvitedInfo
					{
						accountid = hestiaAccountInviteInfo.accountid.ToString(),
						invitedTime = hestiaAccountInviteInfo.time
					};
					mKakaoInvitedList.Add(item);
					if (UETimeUtil.IsSameDayWithNow(hestiaAccountInviteInfo.time, true))
					{
						mThirdPartyFriendTodayInvitedCount++;
					}
				}
			}
		}
	}

	public void SendInviteKakaoFriend(string kakaoid)
	{
		if (UEGlobal.IsServerCentral())
		{
			UELogMan.LogError("SendInviteKakaoFriend : IsServerCentral or in SpecialMap.");
			return;
		}
		if (mKakaoInvitedList == null)
		{
			UELogMan.LogError("mKakaoInvitedList == null .");
			return;
		}
		bool flag = false;
		int count = mKakaoInvitedList.Count;
		for (int i = 0; i < count; i++)
		{
			if (kakaoid == mKakaoInvitedList[i].accountid)
			{
				flag = true;
			}
		}
		if (!flag)
		{
			UEC2SDlv.SendInviteKakaoFriend(kakaoid);
		}
	}

	public void SetUpdateIncitedCallBack(UpdateDelegate callback)
	{
		updateInvitedCell = callback;
	}

	public void OnReceiveInviteKakaoFriend(InviteAccountFriend_Re netData)
	{
		if (mKakaoInvitedList == null)
		{
			UELogMan.LogError("mKakaoInvitedList == null .");
		}
		else if (mKakaoInviteInfos == null)
		{
			UELogMan.LogError("mKakaoInviteInfos is null .");
		}
		else
		{
			if (netData == null || netData.dest_aid == null)
			{
				return;
			}
			mThirdPartyFriendTodayInvitedCount++;
			string text = netData.dest_aid.ToString();
			bool flag = false;
			int count = mKakaoInvitedList.Count;
			for (int i = 0; i < count; i++)
			{
				if (text == mKakaoInvitedList[i].accountid)
				{
					flag = true;
				}
			}
			if (flag)
			{
				return;
			}
			InvitedInfo item = new InvitedInfo
			{
				accountid = text,
				invitedTime = 0
			};
			mKakaoInvitedList.Add(item);
			int index = -1;
			int count2 = mKakaoInviteInfos.Count;
			for (int j = 0; j < count2; j++)
			{
				if (mKakaoInviteInfos[j] != null && text == mKakaoInviteInfos[j].GetInviteAccountID())
				{
					index = j;
					break;
				}
				if (mKakaoInviteInfos[j] == null)
				{
					UELogMan.LogError("mKakaoInviteInfos[i] is null .");
				}
			}
			if (updateInvitedCell != null)
			{
				updateInvitedCell(index);
			}
		}
	}

	public void GetKaKaoRoleInfoData()
	{
		if (mIsAlreadyGetKakaoRole || UEGlobal.IsServerCentral())
		{
			UELogMan.LogError("GetKaKaoRoleInfoData : IsAlreadyGetKakaoRole or IsServerCentral or in Special Map");
			return;
		}
		if (mKakaoInfos == null)
		{
			UELogMan.LogError("UEFriendMan : mKakaoInfos is null .");
			return;
		}
		RpcDataVector<AccountClusterInfo> rpcDataVector = new RpcDataVector<AccountClusterInfo>();
		int count = mKakaoInfos.Count;
		for (int i = 0; i < count; i++)
		{
			if (mKakaoInfos[i] != null)
			{
				AccountClusterInfo accountClusterInfo = new AccountClusterInfo();
				accountClusterInfo.accountid = new Octets(mKakaoInfos[i].GetServerAccountID());
				rpcDataVector.Add(accountClusterInfo);
			}
		}
		UEC2SDlv.GetKaKaoRoleInfoData(rpcDataVector);
	}

	public bool OnReceiveKaKaoRoleListData(GetClusterRoleList_Re netData)
	{
		if (mKakaoInfos == null)
		{
			UELogMan.LogError("UEFriendMan : mKakaoInfos is null .");
			return false;
		}
		if (netData != null && netData.accounts != null)
		{
			RpcDataVector<AccountClusterInfo> accounts = netData.accounts;
			if (!CheckAccountsDataMatch(netData.accounts))
			{
				return false;
			}
			mServerAccountClusterInfos = accounts;
			OnUpdateKakaoInfo();
			mIsAlreadyGetKakaoRole = true;
			return true;
		}
		return false;
	}

	private bool CheckAccountsDataMatch(RpcDataVector<AccountClusterInfo> accounts)
	{
		bool result = true;
		int count = accounts.Count;
		if (count != mKakaoInfos.Count)
		{
			result = false;
		}
		for (int i = 0; i < count; i++)
		{
			AccountClusterInfo accountClusterInfo = accounts[i] as AccountClusterInfo;
			if (accountClusterInfo != null && accountClusterInfo.accountid != null && accountClusterInfo.accountid.ToString() != mKakaoInfos[i].GetServerAccountID())
			{
				result = false;
				break;
			}
		}
		return result;
	}

	private bool FillKaKaoRoleListData(RpcDataVector<AccountClusterInfo> accounts)
	{
		if (accounts == null)
		{
			UELogMan.LogError("FillKaKaoRoleListData : accounts is null .");
			return false;
		}
		int count = accounts.Count;
		for (int i = 0; i < count; i++)
		{
			AccountClusterInfo accountClusterInfo = accounts[i] as AccountClusterInfo;
			if (accountClusterInfo == null)
			{
				UELogMan.LogError("FillKaKaoRoleListData : accounts[i] is null");
				continue;
			}
			RpcDataVector<RoleClusterInfo> rolelist = accountClusterInfo.rolelist;
			if (rolelist != null && rolelist.Count > 0 && mKakaoInfos[i] != null)
			{
				mKakaoInfos[i].KakaoRoleLst = new List<KakaoRole>();
				int count2 = rolelist.Count;
				for (int j = 0; j < count2; j++)
				{
					KakaoRole kakaoRole = new KakaoRole();
					RoleClusterInfo roleClusterInfo = rolelist[j] as RoleClusterInfo;
					if (roleClusterInfo == null)
					{
						UELogMan.LogError("roleInfo == null, It's a logic error.");
						continue;
					}
					kakaoRole.roleid = roleClusterInfo.roleid;
					kakaoRole.name = UEDataUtil.UnmarshalString(roleClusterInfo.name);
					kakaoRole.level = roleClusterInfo.level;
					kakaoRole.prof = roleClusterInfo.prof;
					kakaoRole.gender = roleClusterInfo.gender;
					kakaoRole.cluster_id = roleClusterInfo.cluster_id;
					if (!mKakaoInfos[i].KakaoRoleLst.Contains(kakaoRole))
					{
						mKakaoInfos[i].KakaoRoleLst.Add(kakaoRole);
						continue;
					}
					int count3 = mKakaoInfos[i].KakaoRoleLst.Count;
					for (int k = 0; k < count3; k++)
					{
						if (mKakaoInfos[i].KakaoRoleLst[k] != null)
						{
							mKakaoInfos[i].KakaoRoleLst[k].UpdateRole(kakaoRole);
						}
					}
				}
			}
			else if (mKakaoInfos[i] == null)
			{
				UELogMan.LogError("FillKaKaoRoleListData : mKakaoInfos[i] is null");
			}
		}
		return true;
	}

	private void OnKakoRightFriendReceive(List<string> obj)
	{
		if (obj != null)
		{
			mRightLongtuIDs = new List<string>(obj);
		}
		if (mRightLongtuIDs != null && mRightLongtuIDs.Count > 0)
		{
			DlgChatFriend dialog = UEGlobal.GetUIMan().GetDialog<DlgChatFriend>();
			if (dialog != null)
			{
				dialog.UpdateView();
			}
		}
	}

	public bool ResetFriends(RpcDataVector<FriendInfo> friends)
	{
		RemoveAllFriends();
		for (int i = 0; i < friends.Count; i++)
		{
			FriendInfo friendInfo = friends[i] as FriendInfo;
			AddFriend(friendInfo);
			if (UEGlobal.GetPlayerInfoCache() != null)
			{
				UEGlobal.GetPlayerInfoCache().CachePlayerInfo(friendInfo);
			}
		}
		return false;
	}

	public bool ResetFriendsNewMsgs(RpcDataVector<MessageInfo> newMsgs)
	{
		List<long> list = new List<long>(mFriendDic.Keys);
		for (int i = 0; i < list.Count; i++)
		{
			FRIEND value;
			if (!mFriendDic.TryGetValue(list[i], out value) || value == null)
			{
				continue;
			}
			value.newMsg = null;
			if (value.isTwoWay)
			{
				for (int j = 0; j < newMsgs.Count; j++)
				{
					MessageInfo messageInfo = newMsgs[j] as MessageInfo;
					if (messageInfo != null && value.id == messageInfo.roleid && messageInfo.msg != null)
					{
						value.newMsg = UEDataUtil.UnmarshalString(messageInfo.msg);
						if (UEGlobal.GetChatMan() != null)
						{
							UEGlobal.GetChatMan().AddSavedFriendNewMsg(value.id);
						}
					}
				}
			}
			else
			{
				value.newMsg = ((UEGlobal.GetChatMan() == null) ? string.Empty : UEGlobal.GetChatMan().GetCachedNewMsg(value.id));
			}
		}
		return false;
	}

	public int GetFriendCount()
	{
		List<FRIEND> friendList = GetFriendList();
		if (friendList != null)
		{
			return friendList.Count;
		}
		return 0;
	}

	public FRIEND AddFriend(FriendInfo fi)
	{
		FRIEND friendByID = GetFriendByID(fi.roleid);
		if (friendByID != null)
		{
			RemoveFriend(fi.roleid);
		}
		friendByID = new FRIEND();
		friendByID.id = fi.roleid;
		friendByID.line = fi.line_id;
		friendByID.lastUpdate = 0u;
		friendByID.profession = fi.prof;
		friendByID.gender = fi.gender;
		friendByID.level = fi.level;
		friendByID.isOnLine = fi.blonline != 0;
		friendByID.isTwoWay = fi.bltwoway != 0;
		friendByID.isRobot = fi.line_id == -1;
		if (fi.accountid != null)
		{
			friendByID.serverLongtuID = fi.accountid.getString();
			friendByID.providerType = fi.provider_type.getString();
		}
		if (!string.IsNullOrEmpty(friendByID.serverLongtuID))
		{
			friendByID.kakaoInfo = GetKakaoInfo(friendByID.serverLongtuID);
		}
		if (fi.name != null && fi.name.buffer.Length != 0)
		{
			string text = (friendByID.name = UEDataUtil.UnmarshalString(fi.name));
			if (!string.IsNullOrEmpty(text) && UEGlobal.GetPlayerInfoCache() != null)
			{
				UEGlobal.GetPlayerInfoCache().CachePlayerName(fi.roleid, text);
			}
		}
		mFriendDic.Add(fi.roleid, friendByID);
		DelFromBlackList(fi.roleid);
		if (UEGlobal.GetChatMan() != null)
		{
			if (friendByID.isTwoWay)
			{
				UEGlobal.GetChatMan().RemoveCachedFreindNewMsgs(fi.roleid);
			}
			else
			{
				UEGlobal.GetChatMan().RemoveSavedFreindNewMsgs(fi.roleid);
			}
		}
		return friendByID;
	}

	public void RemoveFriend(long idFriend)
	{
		if (mFriendDic != null && mFriendDic.ContainsKey(idFriend))
		{
			mFriendDic.Remove(idFriend);
		}
	}

	public void RemoveAllFriends()
	{
		if (mFriendDic != null)
		{
			mFriendDic.Clear();
		}
	}

	public void ChangeFriendGroup(long idFriend, int idGroup)
	{
	}

	public FRIEND GetFriendByID(long idFriend)
	{
		FRIEND value;
		mFriendDic.TryGetValue(idFriend, out value);
		return value;
	}

	public ROLE_BASE GetRoleBaseByID(long idFriend)
	{
		ROLE_BASE friendByID = GetFriendByID(idFriend);
		if (friendByID != null)
		{
			return friendByID;
		}
		friendByID = GetTempFriendByID(idFriend);
		if (friendByID != null)
		{
			return friendByID;
		}
		return null;
	}

	public FRIEND GetFriendByName(string name)
	{
		List<FRIEND> friendList = GetFriendList();
		if (friendList != null)
		{
			for (int i = 0; i < friendList.Count; i++)
			{
				if (friendList != null && friendList[i].GetName() == name)
				{
					return friendList[i];
				}
			}
		}
		return null;
	}

	public void SetFriendLevel(long idFriend, int nLevel)
	{
	}

	public void SetFriendArea(long idFriend, string strArea)
	{
	}

	public void ReloadFriendInfo(long idFriend)
	{
	}

	public int GetFriendTableSize()
	{
		return mFriendDic.Count;
	}

	public void ResetBlackList(GetBlackList_Re p)
	{
		mBlackList.Clear();
		BlackCount = 0;
		for (int i = 0; i < p.value.Count; i++)
		{
			BlackInfo blackInfo = p.value[i] as BlackInfo;
			AddToBlackList(blackInfo);
			if (UEGlobal.GetPlayerInfoCache() != null)
			{
				UEGlobal.GetPlayerInfoCache().CachePlayerInfo(blackInfo);
			}
		}
		DlgChatBlack dialog = UEGlobal.GetUIMan().GetDialog<DlgChatBlack>();
		if (dialog != null)
		{
			dialog.UpdateView();
		}
	}

	public List<BLACK> GetBlackList()
	{
		return mBlackList;
	}

	public bool IsInBlackList(long playerId)
	{
		for (int i = 0; i < mBlackList.Count; i++)
		{
			if (playerId == mBlackList[i].id)
			{
				return true;
			}
		}
		return false;
	}

	public void AddToBlackList(BlackInfo blackInfo)
	{
		if (!IsInBlackList(blackInfo.roleid))
		{
			BLACK bLACK = new BLACK();
			bLACK.id = blackInfo.roleid;
			bLACK.name = UEDataUtil.UnmarshalString(blackInfo.name);
			bLACK.isOnLine = blackInfo.blonline != 0;
			bLACK.line = 0;
			bLACK.isRobot = false;
			bLACK.level = blackInfo.level;
			bLACK.profession = blackInfo.prof;
			bLACK.gender = blackInfo.gender;
			mBlackList.Add(bLACK);
			if (UEGlobal.GetChatMan() != null)
			{
				UEGlobal.GetChatMan().RemoveAllNewMsg(bLACK.id);
			}
			BlackCount = mBlackList.Count;
		}
	}

	public void DelFromBlackList(long playerId)
	{
		BLACK bLACK = null;
		for (int i = 0; i < mBlackList.Count; i++)
		{
			if (playerId == mBlackList[i].id)
			{
				bLACK = mBlackList[i];
				break;
			}
		}
		if (bLACK != null)
		{
			mBlackList.Remove(bLACK);
			BlackCount = mBlackList.Count;
			OnBlackListDeleted(playerId);
		}
	}

	public void ResetEnemyList(RpcDataVector<EnemyInfo> infos)
	{
		mEnemies.Clear();
		for (int i = 0; i < infos.Count; i++)
		{
			EnemyInfo enemyInfo = infos[i] as EnemyInfo;
			ENEMY eNEMY = new ENEMY();
			eNEMY.id = enemyInfo.roleid;
			eNEMY.isOnLine = ((enemyInfo.blonline > 0) ? true : false);
			eNEMY.isRobot = enemyInfo.line_id == -1;
			eNEMY.level = enemyInfo.level;
			eNEMY.line = enemyInfo.line_id;
			eNEMY.name = enemyInfo.name.getString("UNICODE");
			eNEMY.pktime = enemyInfo.pktime;
			eNEMY.profession = enemyInfo.prof;
			eNEMY.gender = enemyInfo.gender;
			eNEMY.worldId = enemyInfo.world_tid;
			mEnemies.Add(enemyInfo.roleid, eNEMY);
		}
	}

	public bool IsEnemy(long playerId)
	{
		for (int i = 0; i < mEnemies.Count; i++)
		{
			if (playerId == mEnemies[i].id)
			{
				return true;
			}
		}
		return false;
	}

	public List<ENEMY> GetEnemies()
	{
		List<ENEMY> list = new List<ENEMY>();
		list.AddRange(mEnemies.Values);
		list.Sort(EnemiesCompare);
		return list;
	}

	public int GetEnemiesCount()
	{
		return mEnemies.Count;
	}

	private int EnemiesCompare(ENEMY friend1, ENEMY friend2)
	{
		if (friend1.isOnLine && !friend2.isOnLine)
		{
			return -1;
		}
		if (!friend1.isOnLine && friend2.isOnLine)
		{
			return 1;
		}
		if (friend1.pktime > friend2.pktime)
		{
			return -1;
		}
		if (friend1.pktime < friend2.pktime)
		{
			return 1;
		}
		return 0;
	}

	public void OnBlackListDeleted(long playerId)
	{
	}

	public void ResetTempFriendList(GetTempFriends_Re p)
	{
		mTempFriendList.Clear();
		for (int i = 0; i < p.value.Count; i++)
		{
			TempFriendInfo tempFriendInfo = p.value[i] as TempFriendInfo;
			AddToTempFriendList(tempFriendInfo);
			if (UEGlobal.GetPlayerInfoCache() != null)
			{
				UEGlobal.GetPlayerInfoCache().CachePlayerInfo(tempFriendInfo);
			}
		}
		DlgChatTempFriend dialog = UEGlobal.GetUIMan().GetDialog<DlgChatTempFriend>();
		if (dialog != null)
		{
			dialog.UpdateView();
		}
	}

	private void AddToTempFriendList(TempFriendInfo tempFriendInfo)
	{
		if (!IsInTempFriendList(tempFriendInfo.roleid))
		{
			TEMP_FRIEND tEMP_FRIEND = new TEMP_FRIEND();
			tEMP_FRIEND.id = tempFriendInfo.roleid;
			tEMP_FRIEND.name = UEDataUtil.UnmarshalString(tempFriendInfo.name);
			tEMP_FRIEND.isOnLine = tempFriendInfo.blonline != 0;
			tEMP_FRIEND.line = tempFriendInfo.line_id;
			tEMP_FRIEND.level = tempFriendInfo.level;
			tEMP_FRIEND.profession = tempFriendInfo.prof;
			tEMP_FRIEND.gender = tempFriendInfo.gender;
			tEMP_FRIEND.isRobot = tempFriendInfo.line_id == -1;
			tEMP_FRIEND.newMsg = ((UEGlobal.GetChatMan() == null) ? string.Empty : UEGlobal.GetChatMan().GetCachedNewMsg(tEMP_FRIEND.id));
			mTempFriendList.Add(tEMP_FRIEND);
			TempFriendCount = mTempFriendList.Count;
			if (UEGlobal.GetChatMan() != null)
			{
				UEGlobal.GetChatMan().RemoveSavedFreindNewMsgs(tEMP_FRIEND.id);
			}
		}
	}

	private bool IsInTempFriendList(long playerId)
	{
		for (int i = 0; i < mTempFriendList.Count; i++)
		{
			if (playerId == mTempFriendList[i].id)
			{
				return true;
			}
		}
		return false;
	}

	public List<TEMP_FRIEND> GetTempFriendList()
	{
		List<TEMP_FRIEND> list = new List<TEMP_FRIEND>();
		list.AddRange(mTempFriendList);
		return mTempFriendList;
	}

	public List<TEMP_FRIEND> GetTempFriendSortList()
	{
		List<TEMP_FRIEND> tempFriendList = GetTempFriendList();
		tempFriendList.Sort(FriendCompare);
		return tempFriendList;
	}

	public TEMP_FRIEND GetTempFriendByID(long id)
	{
		for (int i = 0; i < mTempFriendList.Count; i++)
		{
			if (mTempFriendList[i].id == id)
			{
				return mTempFriendList[i];
			}
		}
		return null;
	}

	private int FriendCompare(ROLE_BASE friend1, ROLE_BASE friend2)
	{
		if (!friend1.IsSpouse() && friend2.IsSpouse())
		{
			return 1;
		}
		if (friend1.IsSpouse() && !friend2.IsSpouse())
		{
			return -1;
		}
		if (!IsLastChatFriend(friend1.id) && IsLastChatFriend(friend2.id))
		{
			return 1;
		}
		if (IsLastChatFriend(friend1.id) && !IsLastChatFriend(friend2.id))
		{
			return -1;
		}
		if (!IsRecentlyChatFriend(friend1.id) && IsRecentlyChatFriend(friend2.id))
		{
			return 1;
		}
		if (IsRecentlyChatFriend(friend1.id) && !IsRecentlyChatFriend(friend2.id))
		{
			return -1;
		}
		if (!string.IsNullOrEmpty(friend1.newMsg) && string.IsNullOrEmpty(friend2.newMsg))
		{
			return -1;
		}
		if (string.IsNullOrEmpty(friend1.newMsg) && !string.IsNullOrEmpty(friend2.newMsg))
		{
			return 1;
		}
		if (friend1.isOnLine && !friend2.isOnLine)
		{
			return -1;
		}
		if (!friend1.isOnLine && friend2.isOnLine)
		{
			return 1;
		}
		return 0;
	}

	public bool isFriend(long roleId)
	{
		if (mFriendDic != null && mFriendDic.ContainsKey(roleId))
		{
			return true;
		}
		return false;
	}

	public bool IsKakaoUnregister(string longtuID)
	{
		return false;
	}

	public AccountInfo GetKakaoInfo(string longtuID)
	{
		if (mKakaoInfos != null)
		{
			for (int i = 0; i < mKakaoInfos.Count; i++)
			{
				if (mKakaoInfos[i] != null && mKakaoInfos[i].GetServerAccountID() == longtuID)
				{
					return mKakaoInfos[i];
				}
			}
		}
		return null;
	}

	public int GetThirdPartyFriendTodayInvitedCount()
	{
		return mThirdPartyFriendTodayInvitedCount;
	}

	public int GetThirdPartyFriendInvitePerDayLimitNum()
	{
		if (UEGlobal.GetClientSpecialConf() != null)
		{
			return UEGlobal.GetClientSpecialConf().ThirdPartyFriendInvitePerDayLimitNum;
		}
		return 30;
	}
}
