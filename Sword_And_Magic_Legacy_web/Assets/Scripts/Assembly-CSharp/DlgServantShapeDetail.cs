using UnityEngine;

public class DlgServantShapeDetail : DlgChild
{
	private enum TabType
	{
		Tab_ServantInfo = 0,
		Tab_ServantAwake = 1,
		Tab_Count = 2
	}

	public DlgGridView RequireServantView;

	public DlgGridView ServantInfoView;

	public UILabel Name;

	public GameObject LockRoot;

	public GameObject UnlockRoot;

	public GameObject LockStateObj;

	public DlgButton UnlockBtn;

	public UILabel Progress;

	public DlgSimpleTabView SkillTabView;

	public DlgServantSkillCell SkillCell;

	public DlgServantSkillCell PassiveSkillCell;

	public GameObject SkillObj;

	public GameObject PassiveSkillObj;

	public DlgButton ActiveSkillBtn;

	public GameObject beforeUnlock;

	public GameObject afterUnlock;

	public DlgTabView ServantShapeDetailTab;

	private SERVANT_SHAPE_CONFIG mServantConf;

	private DlgServantShapeCell mShapeCell;

	private SERVANT_SHAPE_CONFIG.SERVANT_REQ[] mUnlockServants;

	private int mCurMeetServantCount;

	private bool mCanUnlockShape;

	private int _CurTabIndex;

	public void Init(DlgServantShapeCell shapeCell)
	{
		mShapeCell = shapeCell;
		mServantConf = shapeCell.ShapeConf;
		Refresh();
		if (SkillTabView != null)
		{
			SkillTabView.Init(OnSelectSkillTabCell);
			SkillTabView.UpdateView(0);
		}
		string[] array = new string[2];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = UEGlobal.GetString("ServantShapeDetail_Tab" + (i + 1));
		}
		if (ServantShapeDetailTab != null)
		{
			ServantShapeDetailTab.Init(array, OnSelectTab);
			if (UEGlobal.IsLimited(78))
			{
				ServantShapeDetailTab.UpdateView(0);
				_CurTabIndex = ServantShapeDetailTab.CurSelectlIndex;
			}
			else
			{
				ServantShapeDetailTab.UpdateView(1);
				_CurTabIndex = ServantShapeDetailTab.CurSelectlIndex;
			}
		}
	}

	private void OnSelectTab(DlgGridCell item, int index)
	{
		if (UEGlobal.IsLimited(78))
		{
			_CurTabIndex = 0;
		}
		else
		{
			_CurTabIndex = index;
		}
		if (ServantInfoView != null)
		{
			ServantInfoView.transform.gameObject.SetActive(false);
		}
		DlgAwakeInfo dialog = UEGlobal.GetUIMan().GetDialog<DlgAwakeInfo>();
		if (dialog != null)
		{
			dialog.transform.gameObject.SetActive(false);
		}
		switch (index)
		{
		case 0:
			if (ServantInfoView != null)
			{
				ServantInfoView.transform.gameObject.SetActive(true);
				ServantInfoView.Init(mUnlockServants.Length, OnCreateInfoCell, OnSelectGridCell);
				ServantInfoView.UpdateView();
			}
			break;
		case 1:
			if (dialog != null)
			{
				dialog.transform.gameObject.SetActive(true);
				dialog.SetInfo(mShapeCell);
			}
			break;
		}
	}

	private void RefreshTab()
	{
		if (ServantInfoView != null)
		{
			ServantInfoView.transform.gameObject.SetActive(false);
		}
		DlgAwakeInfo dialog = UEGlobal.GetUIMan().GetDialog<DlgAwakeInfo>();
		if (dialog != null)
		{
			dialog.transform.gameObject.SetActive(false);
		}
		if (_CurTabIndex == 0)
		{
			if (ServantInfoView != null)
			{
				ServantInfoView.transform.gameObject.SetActive(true);
				ServantInfoView.Init(mUnlockServants.Length, OnCreateInfoCell, OnSelectGridCell);
				ServantInfoView.UpdateView();
			}
		}
		else if (_CurTabIndex == 1 && dialog != null)
		{
			dialog.transform.gameObject.SetActive(true);
			dialog.SetInfo(mShapeCell);
		}
		string[] array = new string[2];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = UEGlobal.GetString("ServantShapeDetail_Tab" + (i + 1));
		}
		if (ServantShapeDetailTab != null)
		{
			ServantShapeDetailTab.Init(array, OnSelectTab);
			if (UEGlobal.IsLimited(78))
			{
				ServantShapeDetailTab.UpdateView(0);
			}
			else
			{
				ServantShapeDetailTab.UpdateView(_CurTabIndex);
			}
		}
	}

	private void OnSelectSkillTabCell(DlgGridCell cell, int index)
	{
		ShowSkill(index == 1);
	}

	private void ShowSkill(bool isPassive)
	{
		if (SkillObj != null)
		{
			SkillObj.SetActive(!isPassive);
		}
		if (PassiveSkillObj != null)
		{
			PassiveSkillObj.SetActive(isPassive);
		}
	}

	private void Refresh()
	{
		if (mShapeCell == null)
		{
			return;
		}
		mCurMeetServantCount = 0;
		mUnlockServants = ((UEGlobal.GetHostServant() == null) ? null : UEGlobal.GetHostServant().GetRequireServants(mServantConf.id));
		mCanUnlockShape = UEGlobal.GetHostServant() != null && UEGlobal.GetHostServant().CanUnlockServantShape(mServantConf.id);
		if (Name != null)
		{
			Name.text = mServantConf.name;
		}
		LockRoot.SetActive(!mShapeCell.IsUnlock);
		UnlockRoot.SetActive(mShapeCell.IsUnlock);
		beforeUnlock.SetActive(!mShapeCell.IsUnlock);
		afterUnlock.SetActive(mShapeCell.IsUnlock);
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null && hostPlayer.GetServServantShapeID() == mServantConf.id)
		{
			UnlockRoot.SetActive(false);
		}
		if (beforeUnlock.activeInHierarchy && RequireServantView != null)
		{
			RequireServantView.Init(mUnlockServants.Length, OnCreateGridCell, OnSelectGridCell);
			RequireServantView.UpdateView();
		}
		if (UnlockBtn != null)
		{
			UnlockBtn.Show(mCanUnlockShape);
			UnlockBtn.SetOnClickCallback(UnlockBtnOnClick);
		}
		if (!mShapeCell.IsUnlock && !mCanUnlockShape)
		{
			Progress.text = UIUtility.GetProgressText(mCurMeetServantCount, mUnlockServants.Length);
			if (LockStateObj != null)
			{
				LockStateObj.SetActive(true);
			}
		}
		else
		{
			Progress.text = string.Empty;
			if (LockStateObj != null)
			{
				LockStateObj.SetActive(false);
			}
		}
		if (ActiveSkillBtn != null)
		{
			ActiveSkillBtn.SetOnClickCallback(ActiveSkillBtnOnClick);
			ActiveSkillBtn.Show(mShapeCell.IsUnlock);
		}
		if (SkillCell != null)
		{
			SkillCell.InitSkill(mServantConf.luck_skill_id, GetActiveSkillLevel());
		}
		if (PassiveSkillCell != null)
		{
			PassiveSkillCell.InitSkill(mServantConf.passive_luck_skill_id, GetActiveSkillLevel());
		}
	}

	private void OnSelectGridCell(DlgGridCell cell, int index)
	{
		DlgServantShape dlgServantShape = base.ParentPanel as DlgServantShape;
		if (dlgServantShape != null)
		{
			dlgServantShape.Hide();
		}
		DlgServantCell dlgServantCell = cell as DlgServantCell;
		if (dlgServantCell != null)
		{
			DlgServantInfo dlgServantInfo = UEGlobal.GetUIMan().OpenDialog<DlgServantInfo>();
			if (dlgServantInfo != null)
			{
				dlgServantInfo.UpdateView(dlgServantCell.Item, false, BackCallback);
			}
		}
	}

	private void BackCallback()
	{
		DlgServantShape dlgServantShape = base.ParentPanel as DlgServantShape;
		if (dlgServantShape != null)
		{
			dlgServantShape.Show();
		}
	}

	public int GetActiveSkillLevel()
	{
		int num = 0;
		if (UEGlobal.GetHostServant() != null)
		{
			for (int i = 0; i < mUnlockServants.Length; i++)
			{
				UEHostServant.ServantItem servantItem = UEGlobal.GetHostServant().GetServantItem(mUnlockServants[i].req_unlock_servant_id);
				if (servantItem != null)
				{
					num += ((!servantItem.Actived) ? mUnlockServants[i].req_servant_star : servantItem.GetShowStarNum());
				}
			}
		}
		return num;
	}

	public void OnCreateGridCell(DlgGridCell cell, int index)
	{
		DlgServantCell dlgServantCell = cell as DlgServantCell;
		if (!(dlgServantCell != null))
		{
			return;
		}
		SERVANT_SHAPE_CONFIG.SERVANT_REQ req = mUnlockServants[index];
		UEHostServant.ServantItem servantItem = ((UEGlobal.GetHostServant() == null) ? null : UEGlobal.GetHostServant().GetServantItem(req.req_unlock_servant_id));
		if (servantItem != null)
		{
			dlgServantCell.SetLevel(req.req_servant_level);
			dlgServantCell.SetStarNum(req.req_servant_star);
			bool flag = servantItem.IsMeetUnlockShapeRequire(req);
			Component cellComponent = dlgServantCell.GetCellComponent<Component>(0);
			if (cellComponent != null)
			{
				cellComponent.gameObject.SetActive(flag);
				dlgServantCell.SetShowGray(!flag);
				if (flag)
				{
					mCurMeetServantCount++;
				}
			}
			dlgServantCell.Init(servantItem);
		}
		else
		{
			dlgServantCell.Init(null);
			Component cellComponent2 = dlgServantCell.GetCellComponent<Component>(0);
			if (cellComponent2 != null)
			{
				cellComponent2.gameObject.SetActive(false);
			}
		}
	}

	private void OnCreateInfoCell(DlgGridCell cell, int index)
	{
		DlgServantCell dlgServantCell = cell as DlgServantCell;
		if (dlgServantCell != null)
		{
			SERVANT_SHAPE_CONFIG.SERVANT_REQ sERVANT_REQ = mUnlockServants[index];
			UEHostServant.ServantItem servantItem = ((UEGlobal.GetHostServant() == null) ? null : UEGlobal.GetHostServant().GetServantItem(sERVANT_REQ.req_unlock_servant_id));
			if (servantItem != null)
			{
				dlgServantCell.SetLevel(servantItem.Level);
				dlgServantCell.SetStarNum(servantItem.StarNum);
				dlgServantCell.Init(servantItem);
			}
		}
	}

	private void UnlockBtnOnClick()
	{
		UEC2SCmd.CmdPlayerChangeServantShape((ushort)mShapeCell.ShapeData.tid);
	}

	private void ActiveSkillBtnOnClick()
	{
		if (UEGlobal.GetHostServant() != null && mShapeCell != null && mShapeCell.ShapeData != null)
		{
			UEC2SCmd.CmdActiveServantSkill(mShapeCell.ShapeData.tid);
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		Refresh();
		RefreshTab();
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mUnlockServants = null;
	}
}
