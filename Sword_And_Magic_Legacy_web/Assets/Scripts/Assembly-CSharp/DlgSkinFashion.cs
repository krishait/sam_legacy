using System.Collections.Generic;
using UnityEngine;

internal class DlgSkinFashion : DlgChild
{
	public UILabel NameLabel;

	public DlgGridView ItemGridView;

	public GameObject TimeUnlockRoot;

	public UILabel TimeLabel;

	public GameObject UnLockRoot;

	public GameObject InLockRoot;

	public GameObject InActiveRoot;

	public DlgButton ActiveBtn;

	public DlgSimpleTabView _genderTabView;

	private SKIN_CONFIG mBaseData;

	private UECounter mCntFreshInfo;

	private bool mIsUnlockfover;

	private bool mIsUnlock;

	private uint mTid;

	private List<UEHostUserSkin.UNLOCK_TIME_LIMIT> mUnLockTypes;

	public override void OnInit()
	{
		base.OnInit();
		mCntFreshInfo = new UECounter();
		mCntFreshInfo.Reset();
		if (_genderTabView != null)
		{
			_genderTabView.Init(OnCellSelected);
		}
		if (ActiveBtn != null)
		{
			ActiveBtn.SetOnClickCallback(ActiveBtnOnClick);
		}
	}

	public void Init(uint tid)
	{
		UEHostUserSkin userSkin = UEGlobal.GetUserSkin();
		if (userSkin == null)
		{
			return;
		}
		mBaseData = userSkin.GetConfig(tid);
		mIsUnlockfover = userSkin.IsSkinUnlockFover(tid);
		mIsUnlock = UEGlobal.GetUserSkin().IsSkinUnlock(tid);
		if (mBaseData == null)
		{
			return;
		}
		if (NameLabel != null)
		{
			NameLabel.text = mBaseData.name;
		}
		mTid = tid;
		if (_genderTabView != null)
		{
			_genderTabView.UpdateView();
			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
			if (hostPlayer != null)
			{
				if (UEPlayerUtil.GetProfGenderOpenState(hostPlayer.Profession, 0) != 2)
				{
					DlgGridCell cell = _genderTabView.GetCell(0);
					if (cell != null)
					{
						cell.Hide();
					}
				}
				if (UEPlayerUtil.GetProfGenderOpenState(hostPlayer.Profession, 1) != 2)
				{
					DlgGridCell cell2 = _genderTabView.GetCell(1);
					if (cell2 != null)
					{
						cell2.Hide();
					}
				}
			}
			if (_genderTabView.CurSelectlIndex < 0)
			{
				int index = ((hostPlayer != null) ? UEGlobal.GetHostPlayer().Gender : 0);
				_genderTabView.SelectCell(index);
			}
			else
			{
				_genderTabView.NotSelectIfIndexSame = false;
				_genderTabView.SelectCell(_genderTabView.CurSelectlIndex);
				_genderTabView.NotSelectIfIndexSame = true;
			}
		}
		mUnLockTypes = new List<UEHostUserSkin.UNLOCK_TIME_LIMIT>();
		if (mBaseData.unlock_item_num_seven != 0)
		{
			mUnLockTypes.Add(UEHostUserSkin.UNLOCK_TIME_LIMIT.SEVEN);
		}
		if (mBaseData.unlock_item_num_thirty != 0)
		{
			mUnLockTypes.Add(UEHostUserSkin.UNLOCK_TIME_LIMIT.THIRTY);
		}
		if (mBaseData.unlock_item_num_forever != 0)
		{
			mUnLockTypes.Add(UEHostUserSkin.UNLOCK_TIME_LIMIT.FOREVER);
		}
		if (ItemGridView != null)
		{
			ItemGridView.Init(mUnLockTypes.Count, ItemCellCreate);
			ItemGridView.UpdateView();
		}
		upDataView();
	}

	private void ItemCellCreate(DlgGridCell cell, int index)
	{
		DlgSkinFashionCell dlgSkinFashionCell = cell as DlgSkinFashionCell;
		if (dlgSkinFashionCell != null && index < mUnLockTypes.Count)
		{
			dlgSkinFashionCell.SetInit(mTid, mBaseData, mUnLockTypes[index]);
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (mCntFreshInfo != null)
		{
			int cnt = (int)(Time.deltaTime * 1000f);
			mCntFreshInfo.IncCounter((uint)cnt);
			if (mCntFreshInfo.counter > 500)
			{
				upDataView();
				mCntFreshInfo.Reset();
			}
		}
	}

	private bool isSkinActive()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null && hostPlayer.SkinID == mBaseData.id)
		{
			return true;
		}
		return false;
	}

	public void upDataView()
	{
		UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_NORMAL_PACK);
		UEHostUserSkin userSkin = UEGlobal.GetUserSkin();
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (userSkin == null || hostPack == null || mBaseData == null || hostPlayer == null)
		{
			return;
		}
		mIsUnlock = UEGlobal.GetUserSkin().IsSkinUnlock(mTid);
		mIsUnlockfover = userSkin.IsSkinUnlockFover(mTid);
		if (ItemGridView != null)
		{
			for (int i = 0; i < ItemGridView.GetCellCount(); i++)
			{
				DlgSkinFashionCell dlgSkinFashionCell = ItemGridView.GetCell(i) as DlgSkinFashionCell;
				if (dlgSkinFashionCell != null)
				{
					dlgSkinFashionCell.Refresh(mIsUnlockfover);
				}
			}
		}
		if (UEGlobal.GetUserSkin() != null && mIsUnlock)
		{
			if (hostPlayer.SkinID == mBaseData.id)
			{
				if (InActiveRoot != null)
				{
					InActiveRoot.SetActive(true);
				}
				if (ActiveBtn != null)
				{
					ActiveBtn.Show(false);
				}
			}
			else
			{
				if (InActiveRoot != null)
				{
					InActiveRoot.SetActive(false);
				}
				if (ActiveBtn != null)
				{
					ActiveBtn.Show(true);
					ActiveBtn.SetGray(false);
				}
			}
			if (InLockRoot != null)
			{
				InLockRoot.SetActive(false);
			}
			if (mIsUnlockfover)
			{
				if (TimeUnlockRoot != null)
				{
					TimeUnlockRoot.SetActive(false);
				}
				if (UnLockRoot != null)
				{
					UnLockRoot.SetActive(true);
				}
				return;
			}
			if (TimeUnlockRoot != null)
			{
				TimeUnlockRoot.SetActive(true);
			}
			if (UnLockRoot != null)
			{
				UnLockRoot.SetActive(false);
			}
			long value;
			UEGlobal.GetUserSkin().UnlockedFashon.TryGetValue(mBaseData.id, out value);
			TimeLabel.text = UIUtility.FormatCounterTime((int)value, 0);
			TimeLabel.color = Color.green;
		}
		else
		{
			if (InActiveRoot != null)
			{
				InActiveRoot.SetActive(false);
			}
			if (ActiveBtn != null)
			{
				ActiveBtn.Show(true);
				ActiveBtn.SetGray(true);
			}
			if (UnLockRoot != null)
			{
				UnLockRoot.SetActive(false);
			}
			if (TimeUnlockRoot != null)
			{
				TimeUnlockRoot.SetActive(false);
			}
		}
	}

	private void ActiveBtnOnClick()
	{
		if (!mIsUnlock)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("SKIN_ACTIVE_UNLOCK"));
		}
		else
		{
			UEC2SCmd.CmdPlayerSwitchSkin((ushort)mTid);
		}
	}

	private void OnCellSelected(DlgGridCell cell, int index)
	{
		DlgSkinDemoPlayer dialog = UEGlobal.GetUIMan().GetDialog<DlgSkinDemoPlayer>();
		if (dialog != null)
		{
			dialog.ChangeGender(index);
		}
	}
}
