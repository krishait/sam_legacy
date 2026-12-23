using System.Collections.Generic;

public class UEHostUserChatSkin
{
	public enum UnlockType
	{
		INVALID = 0,
		ITEM = 1,
		RANK = 2,
		LEVEL = 3
	}

	public List<int> UnlockedChatSkinId = new List<int>();

	public Dictionary<int, int> UnlockedTimedSkin = new Dictionary<int, int>();

	private List<UIDataChatSkin> mHostChatSkins;

	private int mCurSelectedChatSkinID = -1;

	private bool mFirstReceive = true;

	private List<int> mNewSkinID = new List<int>();

	private uint thetime;

	public bool Init()
	{
		return true;
	}

	public void SetChatSkinData(UEGSS2CChatSkin_RE cmd)
	{
		List<int> list = new List<int>(UnlockedChatSkinId);
		UnlockedChatSkinId.Clear();
		UnlockedTimedSkin.Clear();
		for (int i = 0; i < cmd.size; i++)
		{
			int lose_timestamp = cmd.infos[i].lose_timestamp;
			int skin_id = cmd.infos[i].skin_id;
			if (lose_timestamp == 0)
			{
				UnlockedChatSkinId.Add(skin_id);
			}
			else
			{
				int servGMTTime = UEGlobal.GetGame().GetServGMTTime();
				if (lose_timestamp - servGMTTime > 0)
				{
					UnlockedChatSkinId.Add(skin_id);
					UnlockedTimedSkin.Add(skin_id, lose_timestamp - servGMTTime);
				}
				else
				{
					UnlockedTimedSkin.Remove(skin_id);
					UnlockedChatSkinId.Remove(skin_id);
				}
			}
			if (!mFirstReceive && IsChatSkinUnlockByItem(skin_id) && !list.Contains(skin_id))
			{
				NotifyUnlock(skin_id);
			}
			if (!mFirstReceive && IsChatSkiUnlockByRank(skin_id) && !list.Contains(skin_id))
			{
				mNewSkinID.Add(skin_id);
			}
		}
		mCurSelectedChatSkinID = cmd.cur_skin_id;
		mFirstReceive = false;
	}

	public int CurSelectedSkinID()
	{
		return mCurSelectedChatSkinID;
	}

	public void SetCurSelectedSkinID(int newID)
	{
		mCurSelectedChatSkinID = newID;
	}

	public bool IsChatSkinUnlock(int skinId)
	{
		return UnlockedChatSkinId.Contains(skinId);
	}

	public bool IsChatSkinTimeLimitAndUnlocked(int skinId)
	{
		int value;
		return UnlockedTimedSkin.TryGetValue(skinId, out value);
	}

	public bool IsChatSkinTimed(int skinId)
	{
		CHAT_SKIN_CONFIG config = GetConfig(skinId);
		return config.dayLimit > 0;
	}

	public bool IsChatSkinInUse(int skinID)
	{
		return mCurSelectedChatSkinID == skinID;
	}

	public bool IsChatSkinUnlockByItem(int skinID)
	{
		List<UIDataChatSkin> hostChatSkins = GetHostChatSkins();
		foreach (UIDataChatSkin item in hostChatSkins)
		{
			if (item.tid == skinID)
			{
				CHAT_SKIN_CONFIG config = GetConfig(item.tid);
				if (config.unlockType == 1)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool IsChatSkiUnlockByRank(int skinID)
	{
		List<UIDataChatSkin> hostChatSkins = GetHostChatSkins();
		foreach (UIDataChatSkin item in hostChatSkins)
		{
			if (item.tid == skinID)
			{
				CHAT_SKIN_CONFIG config = GetConfig(item.tid);
				if (config.unlockType == 2 || config.unlockType == 3)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool IsChatSkinUnlockByPowerRank(int skinID)
	{
		List<UIDataChatSkin> hostChatSkins = GetHostChatSkins();
		foreach (UIDataChatSkin item in hostChatSkins)
		{
			if (item.tid == skinID)
			{
				CHAT_SKIN_CONFIG config = GetConfig(item.tid);
				if (config.unlockType == 2)
				{
					return true;
				}
			}
		}
		return false;
	}

	public List<UIDataChatSkin> GetHostChatSkins()
	{
		if (mHostChatSkins == null)
		{
			mHostChatSkins = new List<UIDataChatSkin>();
			List<UIDataChatSkin> lstChatSkin = UIDataUtil.GetLstChatSkin();
			for (int i = 0; i < lstChatSkin.Count; i++)
			{
				UIDataChatSkin uIDataChatSkin = lstChatSkin[i];
				CHAT_SKIN_CONFIG config = GetConfig(uIDataChatSkin.tid);
				if (uIDataChatSkin != null && config != null)
				{
					mHostChatSkins.Add(uIDataChatSkin);
				}
			}
		}
		return mHostChatSkins;
	}

	public string GetChatSkinTimeLeftDesc(int skinID)
	{
		int value;
		if (UnlockedTimedSkin.TryGetValue(skinID, out value))
		{
			return UIUtility.TimeToString(value);
		}
		return null;
	}

	public CHAT_SKIN_CONFIG GetConfig(int chatSkinID)
	{
		DATA_TYPE dt;
		return UEGlobal.GetDataMan().GetData((uint)chatSkinID, ID_SPACE.ID_SPACE_CONFIG, out dt) as CHAT_SKIN_CONFIG;
	}

	public CHAT_SKIN_CONFIG defaultSkin()
	{
		List<UIDataChatSkin> hostChatSkins = GetHostChatSkins();
		if (hostChatSkins != null && hostChatSkins.Count > 0 && hostChatSkins[0] != null)
		{
			return GetConfig(hostChatSkins[0].tid);
		}
		return null;
	}

	public void Tick(uint time)
	{
		thetime += time;
		if (thetime < 1000)
		{
			return;
		}
		thetime -= 1000u;
		for (int i = 0; i < UnlockedChatSkinId.Count; i++)
		{
			int value;
			if (!UnlockedTimedSkin.TryGetValue(UnlockedChatSkinId[i], out value))
			{
				continue;
			}
			if (value > 0)
			{
				value--;
				if (value < 0)
				{
					value = 0;
				}
				UnlockedTimedSkin[UnlockedChatSkinId[i]] = value;
			}
			else
			{
				UnlockedTimedSkin.Remove(UnlockedChatSkinId[i]);
				UnlockedChatSkinId.Remove(UnlockedChatSkinId[i]);
			}
		}
		if (mNewSkinID.Count > 0)
		{
			UEGlobal.GetRedPointMan().ShowNewRedPoint(UERedPointMan.RedPointNewType.ChatSkin, true);
		}
		else
		{
			UEGlobal.GetRedPointMan().ShowNewRedPoint(UERedPointMan.RedPointNewType.ChatSkin, false);
		}
	}

	private void NotifyUnlock(int skinID)
	{
		string text = UEGlobal.GetString("CHAT_SKIN_UNLOCK_SUCCESS");
		string tittle = UEGlobal.GetString("CHAT_SKIN_UNLOCK_SUCCESS_TITLE");
		DlgChatSkin chatSkinDlg = UEGlobal.GetUIMan().GetDialog<DlgChatSkin>();
		UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK, text, tittle, (DlgMsgBox.MB_BUTTON btn, object info1, object info2, object info3) =>
		{
			if (chatSkinDlg != null && chatSkinDlg.IsShow())
			{
				chatSkinDlg.chatSkinView.SelectAndScrollToCell(GetCellIndexBySkinID(skinID));
			}
		});
	}

	public bool IsChatSkinUnlockable(int skinID)
	{
		List<UIDataChatSkin> hostChatSkins = GetHostChatSkins();
		UEHostPackSet hostPackSet = UEGlobal.GetHostPackSet();
		if (hostChatSkins == null || hostPackSet == null)
		{
			return false;
		}
		foreach (UIDataChatSkin item in hostChatSkins)
		{
			if (item.tid == (uint)skinID && !IsChatSkinUnlock(skinID))
			{
				CHAT_SKIN_CONFIG config = GetConfig(item.tid);
				if (config.unlockType == 1 && hostPackSet.GetItemNum((uint)config.unlockParam1) >= config.unlockParam2)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool IsChatSkinNew(int skinID)
	{
		return mNewSkinID.Contains(skinID);
	}

	public bool RemoveChatSkinFromNew(int skinID)
	{
		if (mNewSkinID.Contains(skinID))
		{
			mNewSkinID.Remove(skinID);
			return true;
		}
		return false;
	}

	public bool HasAnyUnlockableSkin()
	{
		List<UIDataChatSkin> hostChatSkins = GetHostChatSkins();
		foreach (UIDataChatSkin item in hostChatSkins)
		{
			if (IsChatSkinUnlockable(item.tid))
			{
				return true;
			}
		}
		return false;
	}

	public int GetCellIndexBySkinID(int skinID)
	{
		List<UIDataChatSkin> hostChatSkins = GetHostChatSkins();
		for (int i = 0; i < hostChatSkins.Count; i++)
		{
			if (hostChatSkins[i].tid == skinID)
			{
				return i;
			}
		}
		return -1;
	}
}
