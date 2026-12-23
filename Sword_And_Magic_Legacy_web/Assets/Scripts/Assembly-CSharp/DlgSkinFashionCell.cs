using UnityEngine;

public class DlgSkinFashionCell : DlgGridCell
{
	public DlgInventoryItem InventoryItem;

	public UILabel numLabel;

	public DlgButton ItemHoverBtn;

	public UILabel UnlockLabel;

	public DlgButton UnlockBtn;

	public UILabel UnlockTypeLabel;

	public UISprite CashSp;

	private SKIN_CONFIG mConfig;

	private uint mUnlockTid;

	private uint mNeedTid;

	private int mNeedNum;

	private UEHostUserSkin.UNLOCK_TIME_LIMIT mLimitType;

	private UEHostPackSet mHostPackSet;

	public void SetInit(uint unlockTid, SKIN_CONFIG baseConfig, UEHostUserSkin.UNLOCK_TIME_LIMIT limitType)
	{
		mUnlockTid = unlockTid;
		mConfig = baseConfig;
		if (mConfig != null)
		{
			mNeedTid = mConfig.unlock_item_id;
			if (limitType == UEHostUserSkin.UNLOCK_TIME_LIMIT.SEVEN)
			{
				mNeedNum = (int)mConfig.unlock_item_num_seven;
				if (UnlockTypeLabel != null)
				{
					UnlockTypeLabel.text = UEGlobal.GetString("SKIN_UNLOCK_SEVEN");
				}
			}
			if (limitType == UEHostUserSkin.UNLOCK_TIME_LIMIT.THIRTY)
			{
				mNeedNum = (int)mConfig.unlock_item_num_thirty;
				if (UnlockTypeLabel != null)
				{
					UnlockTypeLabel.text = UEGlobal.GetString("SKIN_UNLOCK_THIRTY");
				}
			}
			if (limitType == UEHostUserSkin.UNLOCK_TIME_LIMIT.FOREVER)
			{
				mNeedNum = (int)mConfig.unlock_item_num_forever;
				if (UnlockTypeLabel != null)
				{
					UnlockTypeLabel.text = UEGlobal.GetString("SKIN_UNLOCK_FOREVER");
				}
			}
			if (CashSp != null)
			{
				if (mConfig.unlock_type == 3)
				{
					CashSp.gameObject.SetActive(true);
					CashSp.spriteName = "common_ico_diamond_blue";
				}
				else if (mConfig.unlock_type == 4)
				{
					CashSp.gameObject.SetActive(true);
					CashSp.spriteName = "common_ico_diamond_gold";
				}
				else
				{
					CashSp.gameObject.SetActive(false);
				}
			}
		}
		mLimitType = limitType;
		if (InventoryItem != null)
		{
			InventoryItem.SetItem(mNeedTid);
		}
		if (ItemHoverBtn != null)
		{
			ItemHoverBtn.SetOnClickCallback(OnItemHoverClick);
		}
		if (UnlockBtn != null)
		{
			UnlockBtn.SetOnClickCallback(OnUnlockClick);
		}
		mHostPackSet = UEGlobal.GetHostPackSet();
	}

	public void Refresh(bool mIsUnlockfover)
	{
		if (mHostPackSet == null || mConfig == null)
		{
			return;
		}
		int itemNum = mHostPackSet.GetItemNum(mNeedTid);
		if (numLabel != null)
		{
			numLabel.text = itemNum + "/" + mNeedNum;
		}
		if (itemNum >= mNeedNum)
		{
			if (numLabel != null)
			{
				numLabel.color = Color.green;
			}
		}
		else if (numLabel != null)
		{
			numLabel.color = Color.red;
		}
		if (mIsUnlockfover)
		{
			if (UnlockLabel != null)
			{
				UnlockLabel.text = UEGlobal.GetString("SKIN_LOCK_STATE_1");
				UnlockLabel.color = Color.green;
			}
			if (UnlockBtn != null)
			{
				UnlockBtn.SetEnable(false);
				UnlockBtn.SetGray(true);
			}
		}
		else if (itemNum >= mNeedNum)
		{
			if (UnlockLabel != null)
			{
				UnlockLabel.text = UEGlobal.GetString("SKIN_LOCK_STATE_2");
				UnlockLabel.color = Color.green;
			}
			if (UnlockBtn != null)
			{
				UnlockBtn.SetEnable(true);
				UnlockBtn.SetGray(false);
			}
		}
		else if (mConfig.unlock_type == 2)
		{
			if (UnlockLabel != null)
			{
				UnlockLabel.text = UEGlobal.GetString("SKIN_LOCK_STATE_3");
				UnlockLabel.color = Color.red;
			}
			if (UnlockBtn != null)
			{
				UnlockBtn.SetEnable(false);
				UnlockBtn.SetGray(true);
			}
		}
		else if (mConfig.unlock_type == 3)
		{
			long totalCash = 0L;
			long unbindCash = 0L;
			if (CashEnough(mNeedNum - itemNum, true, ref totalCash, ref unbindCash))
			{
				if (UnlockLabel != null)
				{
					UnlockLabel.color = Color.green;
				}
				if (UnlockBtn != null)
				{
					UnlockBtn.SetEnable(true);
					UnlockBtn.SetGray(false);
				}
			}
			else
			{
				if (UnlockLabel != null)
				{
					UnlockLabel.color = Color.red;
				}
				if (UnlockBtn != null)
				{
					UnlockBtn.SetEnable(false);
					UnlockBtn.SetGray(true);
				}
			}
			if (UnlockLabel != null)
			{
				UnlockLabel.text = string.Format(UEGlobal.GetString("SKIN_LOCK_STATE_4"), totalCash);
			}
		}
		else
		{
			if (mConfig.unlock_type != 4)
			{
				return;
			}
			long totalCash2 = 0L;
			long unbindCash2 = 0L;
			if (CashEnough(mNeedNum - itemNum, false, ref totalCash2, ref unbindCash2))
			{
				if (UnlockLabel != null)
				{
					UnlockLabel.color = Color.green;
				}
				if (UnlockBtn != null)
				{
					UnlockBtn.SetEnable(true);
					UnlockBtn.SetGray(false);
				}
			}
			else
			{
				if (UnlockLabel != null)
				{
					UnlockLabel.color = Color.red;
				}
				if (UnlockBtn != null)
				{
					UnlockBtn.SetEnable(false);
					UnlockBtn.SetGray(true);
				}
			}
			if (UnlockLabel != null)
			{
				UnlockLabel.text = string.Format(UEGlobal.GetString("SKIN_LOCK_STATE_5"), totalCash2);
			}
		}
	}

	private bool CashEnough(int itemNum, bool bindCash, ref long totalCash, ref long unbindCash)
	{
		if (mConfig == null)
		{
			return false;
		}
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		UEItemPriceConf itemPriceConf = UEGlobal.GetItemPriceConf();
		if (hostTreasure == null || itemPriceConf == null)
		{
			return false;
		}
		int price = itemPriceConf.GetPrice((int)mNeedTid);
		if (price == 0)
		{
			return false;
		}
		totalCash = price * itemNum;
		if (hostTreasure.CheckCash(totalCash, ref unbindCash, bindCash))
		{
			return true;
		}
		return false;
	}

	private void OnItemHoverClick()
	{
		UIUtility.ShowIvtrItemHover(mNeedTid);
	}

	private void OnUnlockClick()
	{
		if (mHostPackSet == null || mUnlockTid == 0)
		{
			return;
		}
		int itemNum = mHostPackSet.GetItemNum(mNeedTid);
		if (itemNum >= mNeedNum)
		{
			string itemName = UEDataUtil.GetItemName(mUnlockTid);
			string text = string.Empty;
			switch (mLimitType)
			{
			case UEHostUserSkin.UNLOCK_TIME_LIMIT.SEVEN:
				text = string.Format(UEGlobal.GetString("SKIN_BUY7"), itemName);
				break;
			case UEHostUserSkin.UNLOCK_TIME_LIMIT.THIRTY:
				text = string.Format(UEGlobal.GetString("SKIN_BUY30"), itemName);
				break;
			case UEHostUserSkin.UNLOCK_TIME_LIMIT.FOREVER:
				text = string.Format(UEGlobal.GetString("SKIN_BUY_FOVER"), itemName);
				break;
			}
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, text, UEGlobal.GetString("SKIN_BUY_TITLE"), UnLockByItem, mUnlockTid, mNeedTid, mNeedNum);
		}
		else
		{
			if (mConfig == null)
			{
				return;
			}
			if (mConfig.unlock_type == 4 || mConfig.unlock_type == 3)
			{
				bool flag = mConfig.unlock_type == 3;
				long totalCash = 0L;
				long unbindCash = 0L;
				if (CashEnough(mNeedNum - itemNum, flag, ref totalCash, ref unbindCash))
				{
					string empty = string.Empty;
					empty = ((!flag || unbindCash == totalCash) ? string.Format(UEGlobal.GetString("SKIN_UNLOCK_UNBIND_CASH"), totalCash) : ((unbindCash <= 0) ? string.Format(UEGlobal.GetString("SKIN_UNLOCK_CASH"), totalCash) : string.Format(UEGlobal.GetString("SKIN_UNLOCK_MIX_CASH"), unbindCash, totalCash - unbindCash)));
					UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, empty, UEGlobal.GetString("SKIN_BUY_TITLE"), UnLockByCash, mUnlockTid, mNeedTid, mNeedNum);
				}
				else
				{
					UEGlobal.ShowNotify(UEGlobal.GetString("SKIN_BUY_ERROR"));
				}
			}
			else
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("SKIN_BUY_ERROR"));
			}
		}
	}

	public void UnLockByItem(DlgMsgBox.MB_BUTTON btn, object UnLockTid = null, object NeedTid = null, object needNum = null)
	{
		if (btn == DlgMsgBox.MB_BUTTON.OK && mHostPackSet != null)
		{
			uint num = (uint)UnLockTid;
			uint tid = (uint)NeedTid;
			int num2 = (int)needNum;
			int itemNum = mHostPackSet.GetItemNum(tid);
			if (num2 <= itemNum)
			{
				UEC2SCmd.CmdPlayerUnlockSkin((ushort)num, (byte)mConfig.unlock_type, (byte)mLimitType);
			}
		}
	}

	public void UnLockByCash(DlgMsgBox.MB_BUTTON btn, object UnLockTid = null, object NeedTid = null, object needNum = null)
	{
		if (btn == DlgMsgBox.MB_BUTTON.OK && mHostPackSet != null)
		{
			uint num = (uint)UnLockTid;
			UEC2SCmd.CmdPlayerUnlockSkin((ushort)num, (byte)mConfig.unlock_type, (byte)mLimitType);
		}
	}
}
