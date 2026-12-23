using System.Collections.Generic;
using UnityEngine;

public class DlgChatSkin : DlgPanel
{
	private enum ChatSkinState
	{
		ITEM_UNLOCK = 0,
		RANK_UNLOCK = 1,
		IN_USE = 2,
		TO_USE = 3,
		COUNT = 4
	}

	public DlgScrollView chatSkinView;

	public DlgButton useButton;

	public UILabel timeLimit;

	public UILabel rankLimit;

	public UILabel ItemUnLockAmount;

	public UILabel RankUnlockDesc;

	public UISprite itemIcon;

	public DlgButton ItemTipsBtn;

	public DlgButton UnLockBtn;

	public DlgButton ToUseBtn;

	public DlgButton InUseBtn;

	public GameObject UnLockedObj_InUse;

	public GameObject UnLockedObj_ToUse;

	public GameObject LockedObj_ItemUnlock;

	public GameObject LockedObj_RankUnLock;

	public GameObject RankLimitHint;

	public GameObject TimeLimitHint;

	private List<UIDataChatSkin> mDatas;

	private int mSelectedSkinID;

	private ChatSkinState _formatState = ChatSkinState.COUNT;

	public override void OnInit()
	{
		base.OnInit();
		mDatas = ((UEGlobal.GetUserChatSkin() == null) ? null : UEGlobal.GetUserChatSkin().GetHostChatSkins());
		mSelectedSkinID = -1;
		if (chatSkinView != null && mDatas != null)
		{
			chatSkinView.NotSelectIfIndexSame = false;
			chatSkinView.Init(mDatas.Count, OnCreateScrollCell, OnSelectScrollCell);
			chatSkinView.UpdateView(GetHostChatSkinIndex());
			chatSkinView.ScrollToCell(GetHostChatSkinIndex());
		}
		if (UnLockBtn != null)
		{
			UnLockBtn.SetOnClickCallback(_OnlockSkin);
		}
		if (ToUseBtn != null)
		{
			ToUseBtn.SetOnClickCallback(_ToUseSkin);
		}
		if (InUseBtn != null)
		{
			InUseBtn.SetEnable(false);
		}
	}

	private int GetHostChatSkinIndex()
	{
		UEHostUserChatSkin userChatSkin = UEGlobal.GetUserChatSkin();
		if (userChatSkin == null)
		{
			return 0;
		}
		if (mDatas != null)
		{
			for (int i = 0; i < mDatas.Count; i++)
			{
				if (mDatas[i] != null && mDatas[i].tid == userChatSkin.CurSelectedSkinID())
				{
					return i;
				}
			}
		}
		return 0;
	}

	public void UpdateView()
	{
		if (chatSkinView != null)
		{
			chatSkinView.UpdateView(chatSkinView.CurSelectlIndex);
		}
	}

	private void OnCreateScrollCell(DlgGridCell cell, int index)
	{
		DlgChatSkinCell dlgChatSkinCell = cell as DlgChatSkinCell;
		if (dlgChatSkinCell != null && mDatas != null && mDatas.Count > index)
		{
			dlgChatSkinCell.Init(mDatas[index]);
		}
	}

	private void OnSelectScrollCell(DlgGridCell cell, int index)
	{
		DlgChatSkinCell dlgChatSkinCell = cell as DlgChatSkinCell;
		UEHostUserChatSkin userChatSkin = UEGlobal.GetUserChatSkin();
		if (dlgChatSkinCell == null || dlgChatSkinCell.BaseConf == null || userChatSkin == null)
		{
			return;
		}
		int num = (mSelectedSkinID = dlgChatSkinCell.BaseConf.tid);
		CHAT_SKIN_CONFIG chatSkinConfig = userChatSkin.GetConfig(num);
		if (chatSkinConfig == null)
		{
			return;
		}
		if (RankLimitHint != null && TimeLimitHint != null)
		{
			RankLimitHint.SetActive(false);
			TimeLimitHint.SetActive(false);
		}
		if (userChatSkin.RemoveChatSkinFromNew(num))
		{
			dlgChatSkinCell.ShowRedPoint(false);
		}
		if (userChatSkin.IsChatSkinInUse(num))
		{
			ShowStates(ChatSkinState.IN_USE);
			if (userChatSkin.IsChatSkinUnlockByPowerRank(num) && rankLimit != null)
			{
				RankLimitHint.SetActive(true);
				rankLimit.text = dlgChatSkinCell.BaseConf.desc2;
			}
			else if (userChatSkin.IsChatSkinTimeLimitAndUnlocked(num) && timeLimit != null)
			{
				TimeLimitHint.SetActive(true);
			}
		}
		else if (userChatSkin.IsChatSkinUnlock(num))
		{
			ShowStates(ChatSkinState.TO_USE);
			if (userChatSkin.IsChatSkinUnlockByPowerRank(num) && rankLimit != null)
			{
				RankLimitHint.SetActive(true);
				rankLimit.text = dlgChatSkinCell.BaseConf.desc2;
			}
			else if (userChatSkin.IsChatSkinTimeLimitAndUnlocked(num) && timeLimit != null)
			{
				TimeLimitHint.SetActive(true);
			}
		}
		else if (userChatSkin.IsChatSkinUnlockByItem(num))
		{
			ShowStates(ChatSkinState.ITEM_UNLOCK);
			if (ItemUnLockAmount != null)
			{
				ItemUnLockAmount.text = chatSkinConfig.unlockParam2.ToString();
			}
			if (itemIcon != null)
			{
				UEUITools.SetSpriteName(itemIcon, UEDataUtil.GetFileIcon((uint)chatSkinConfig.unlockParam1));
			}
			if (ItemTipsBtn != null)
			{
				ItemTipsBtn.SetOnClickCallback(() =>
				{
					UIUtility.ShowIvtrItemHover((uint)chatSkinConfig.unlockParam1);
				});
			}
		}
		else
		{
			ShowStates(ChatSkinState.RANK_UNLOCK);
			if (RankUnlockDesc != null)
			{
				string desc = dlgChatSkinCell.BaseConf.desc;
				RankUnlockDesc.text = desc;
			}
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mDatas = null;
	}

	private void ShowStates(ChatSkinState state)
	{
		if (_formatState != state)
		{
			UnLockedObj_InUse.SetActive(false);
			UnLockedObj_ToUse.SetActive(false);
			LockedObj_ItemUnlock.SetActive(false);
			LockedObj_RankUnLock.SetActive(false);
			switch (state)
			{
			case ChatSkinState.IN_USE:
				UnLockedObj_InUse.SetActive(true);
				break;
			case ChatSkinState.TO_USE:
				UnLockedObj_ToUse.SetActive(true);
				break;
			case ChatSkinState.ITEM_UNLOCK:
				LockedObj_ItemUnlock.SetActive(true);
				break;
			case ChatSkinState.RANK_UNLOCK:
				LockedObj_RankUnLock.SetActive(true);
				break;
			}
			_formatState = state;
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (!(timeLimit != null))
		{
			return;
		}
		UEHostUserChatSkin userChatSkin = UEGlobal.GetUserChatSkin();
		if (userChatSkin != null && userChatSkin.IsChatSkinTimeLimitAndUnlocked(mSelectedSkinID))
		{
			string chatSkinTimeLeftDesc = userChatSkin.GetChatSkinTimeLeftDesc(mSelectedSkinID);
			if (chatSkinTimeLeftDesc != null)
			{
				timeLimit.text = chatSkinTimeLeftDesc;
			}
		}
	}

	private void _OnlockSkin()
	{
		UEC2SCmd.UnlockChatSkinUseItem(mSelectedSkinID);
	}

	private void _ToUseSkin()
	{
		UEC2SCmd.UseChatSkin(mSelectedSkinID);
	}
}
