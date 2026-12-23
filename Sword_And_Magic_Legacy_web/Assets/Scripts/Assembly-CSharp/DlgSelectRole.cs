using System.Collections.Generic;
using GNET.Rpcdata;
using UEEngine;
using UEPlatform;
using UnityEngine;

public class DlgSelectRole : DlgPanel
{
	public GameObject _tip;

	public DlgButton _enterGame;

	public DlgButton _deleteRole;

	public DlgButton BtnRestoreRole;

	public UILabel _roleDesc;

	public UISprite _roleName;

	public DlgGridView _gridView;

	public GameObject PageNode;

	public DlgButton PrePageBtn;

	public DlgButton NextPageBtn;

	public UILabel PageLabel;

	private List<NetRoleInfo> mCharInfoMap;

	private bool sentEnterGame;

	private int mCurPageNum;

	private int mMaxPageNum;

	private int mShowRoleNum = 4;

	public override void OnInit()
	{
		base.OnInit();
		if (_enterGame != null)
		{
			_enterGame.SetOnClickCallback(EnterGameBtnOnClick);
		}
		if (_deleteRole != null)
		{
			_deleteRole.SetOnClickCallback(DeleteRoleBtnOnClick);
		}
		if (BtnRestoreRole != null)
		{
			BtnRestoreRole.SetOnClickCallback(RestoreRoleOnClick);
		}
		if (PrePageBtn != null)
		{
			PrePageBtn.SetOnClickCallback(PrePageOnClick);
		}
		if (NextPageBtn != null)
		{
			NextPageBtn.SetOnClickCallback(NextPageOnClick);
		}
		mCharInfoMap = UELogin.Get().GetRoleInfos();
		if (_tip != null)
		{
			_tip.SetActive(mCharInfoMap.Count == 0);
		}
		int num = Mathf.Max(mCharInfoMap.Count, 4);
		mMaxPageNum = ((num % mShowRoleNum != 0) ? (num / mShowRoleNum + 1) : (num / mShowRoleNum));
		if (PageNode != null)
		{
			PageNode.SetActive(mMaxPageNum > 1);
		}
	}

	private void PrePageOnClick()
	{
		if (mCurPageNum > 1)
		{
			mCurPageNum--;
			ResetRoleList(0);
		}
	}

	private void NextPageOnClick()
	{
		if (mCurPageNum < mMaxPageNum)
		{
			mCurPageNum++;
			ResetRoleList(0);
		}
	}

	private void DeleteRoleBtnOnClick()
	{
		if (!(_gridView != null) || _gridView.CurSelectlIndex < 0 || _gridView.CurSelectlIndex >= mCharInfoMap.Count)
		{
			return;
		}
		int index = (mCurPageNum - 1) * mShowRoleNum + _gridView.CurSelectlIndex;
		NetRoleInfo netRoleInfo = mCharInfoMap[index];
		if (netRoleInfo != null)
		{
			UELogMan.LogMsg("DelRole status: " + netRoleInfo.spread_status);
			string text = UEGlobal.GetString("ROLE_DELETE_SURE");
			UEServerMan serverListMan = UEGlobal.GetServerListMan();
			int curServStampTime = UEGlobal.GetGame().GetCurServStampTime();
			if (serverListMan != null && serverListMan.IsReturnServer && ((serverListMan.Createrolebegin > 0 && curServStampTime < serverListMan.Createrolebegin) || (serverListMan.Createroleend > 0 && curServStampTime > serverListMan.Createroleend)))
			{
				text = UEGlobal.GetString("RETURN_SERVER_OUT_TIME");
			}
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, text, null, DeleteRoleCallBack, netRoleInfo.id, (int)netRoleInfo.spread_status);
		}
	}

	private void DeleteRoleCallBack(DlgMsgBox.MB_BUTTON whickBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whickBtn == DlgMsgBox.MB_BUTTON.OK)
		{
			long num = (long)info1;
			int num2 = (int)info2;
			if ((num2 & 1) != 0)
			{
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, UEGlobal.GetString("ROLE_DELETE_SPREAD_LEADER"), null, DeleteRoleCallBack2, num);
				return;
			}
			if ((num2 & 2) != 0)
			{
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, UEGlobal.GetString("ROLE_DELETE_SPREAD_FOLLOWER"), null, DeleteRoleCallBack2, num);
				return;
			}
			JapanDeleteRoleBreakPoint(num);
			UEC2SDlv.DeleteRole(num);
		}
	}

	private void DeleteRoleCallBack2(DlgMsgBox.MB_BUTTON whickBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whickBtn == DlgMsgBox.MB_BUTTON.OK)
		{
			JapanDeleteRoleBreakPoint((long)info1);
			UEC2SDlv.DeleteRole((long)info1);
		}
	}

	private void JapanDeleteRoleBreakPoint(long roleid)
	{
		if (!UEDistrictConf.IsJapanBreakPoint())
		{
			return;
		}
		NetRoleInfo netRoleInfo = null;
		for (int i = 0; i < mCharInfoMap.Count; i++)
		{
			if (mCharInfoMap[i].id == roleid)
			{
				netRoleInfo = mCharInfoMap[i];
			}
		}
		if (netRoleInfo != null)
		{
			UEJapanUtil.ReportRoleEvent(netRoleInfo.prof, netRoleInfo.gender, false);
		}
	}

	private void EnterGameBtnOnClick()
	{
		if (mCharInfoMap == null || mCharInfoMap.Count <= _gridView.CurSelectlIndex || _gridView.CurSelectlIndex < 0)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("ROLE_NONE"));
			return;
		}
		int index = (mCurPageNum - 1) * mShowRoleNum + _gridView.CurSelectlIndex;
		UEGameRun gameRun = UEGlobal.GetGameRun();
		if (gameRun != null)
		{
			if (_enterGame != null)
			{
				_enterGame.Hide();
			}
			gameRun.SelRoleInfo = mCharInfoMap[index];
			if (UEGlobal.IsUseChannelSDK())
			{
				SDKMan.GetInstance().LoginRoleInfo(RoleInfoSendType.LOGIN, gameRun.SelRoleInfo.id, UEDataUtil.UnmarshalString(gameRun.SelRoleInfo.name), gameRun.SelRoleInfo.level, gameRun.SelRoleInfo.league_id, string.Empty, string.Empty);
			}
			PlayerPrefs.SetString("selectedRoleId", gameRun.SelRoleInfo.id.ToString());
			UEC2SDlv.SelectRole(gameRun.SelRoleInfo.id, Platform.DefaultLine, 0);
			if (UEDistrictConf.IsRussiaSelectRole())
			{
				SDKMan.GetInstance().SelectRoleAnalyticsTask();
			}
			if (UEDistrictConf.IsJapanBreakPoint())
			{
				UEJapanUtil.ReportGameJoin5rocks();
			}
			sentEnterGame = true;
		}
	}

	protected override void Tick()
	{
		base.Tick();
		bool flag = false;
		bool flag2 = false;
		DlgSelectRoleCell dlgSelectRoleCell = ((!(_gridView != null)) ? null : (_gridView.GetSelectedCell() as DlgSelectRoleCell));
		if (dlgSelectRoleCell != null && dlgSelectRoleCell.RoleInfo != null)
		{
			flag = UELogin.RoleStatus.IsStatusNormal(dlgSelectRoleCell.RoleInfo.status);
			flag2 = UELogin.RoleStatus.IsStatusDeleting(dlgSelectRoleCell.RoleInfo.status);
		}
		if (_enterGame != null && _enterGame.IsShow() != flag && !sentEnterGame)
		{
			_enterGame.Show(flag);
		}
		if (_deleteRole != null && _deleteRole.IsShow() != flag)
		{
			_deleteRole.Show(flag);
		}
		if (BtnRestoreRole != null && BtnRestoreRole.IsShow() != flag2)
		{
			BtnRestoreRole.Show(flag2);
		}
	}

	public void SelectRole(long roleId)
	{
		int num = -1;
		if (roleId <= 0 && mCharInfoMap != null && mCharInfoMap.Count > 0 && mCharInfoMap[0] != null)
		{
			roleId = mCharInfoMap[0].id;
		}
		if (roleId > 0 && mCharInfoMap != null)
		{
			for (int i = 0; i < mCharInfoMap.Count; i++)
			{
				if (mCharInfoMap[i].id == roleId && UELogin.RoleStatus.IsStatusNormal(mCharInfoMap[i].status))
				{
					num = i;
					break;
				}
			}
			if (num < 0)
			{
				for (int j = 0; j < mCharInfoMap.Count; j++)
				{
					if (UELogin.RoleStatus.IsStatusNormal(mCharInfoMap[j].status))
					{
						num = j;
						break;
					}
				}
			}
			if (num < 0)
			{
				for (int k = 0; k < mCharInfoMap.Count; k++)
				{
					if (UELogin.RoleStatus.IsStatusDeleting(mCharInfoMap[k].status))
					{
						num = k;
						break;
					}
				}
			}
		}
		int num2 = 0;
		if (num < mShowRoleNum)
		{
			mCurPageNum = 1;
			num2 = num;
		}
		else
		{
			mCurPageNum = num / mShowRoleNum + 1;
			num2 = num % mShowRoleNum;
		}
		ResetRoleList(num2);
	}

	public void OnCreateScrollItem(DlgGridCell item, int index)
	{
		DlgSelectRoleCell dlgSelectRoleCell = item as DlgSelectRoleCell;
		if (dlgSelectRoleCell != null)
		{
			int num = (mCurPageNum - 1) * mShowRoleNum + index;
			if (num < mCharInfoMap.Count)
			{
				dlgSelectRoleCell.Init(mCharInfoMap[num]);
			}
			else
			{
				dlgSelectRoleCell.Init(null);
			}
		}
	}

	public void OnSelectScrollItem(DlgGridCell item, int index)
	{
		DlgSelectRoleCell dlgSelectRoleCell = item as DlgSelectRoleCell;
		if (dlgSelectRoleCell != null)
		{
			if (_roleName != null)
			{
				UEUITools.SetSpriteName(_roleName, dlgSelectRoleCell.GetProfNameSprite());
			}
			if (dlgSelectRoleCell.RoleInfo != null)
			{
				DemoPlayerInfo demoPlayerInfo = new DemoPlayerInfo();
				demoPlayerInfo.pid = dlgSelectRoleCell.RoleInfo.id;
				demoPlayerInfo.gender = dlgSelectRoleCell.RoleInfo.gender;
				demoPlayerInfo.profession = dlgSelectRoleCell.RoleInfo.prof;
				demoPlayerInfo.skinId = dlgSelectRoleCell.RoleInfo.skin_id;
				uint weaponId = ((dlgSelectRoleCell.RoleInfo.weapon != null) ? ((uint)dlgSelectRoleCell.RoleInfo.weapon.id) : 0u);
				demoPlayerInfo.weaponId = weaponId;
				demoPlayerInfo.effectLvl = dlgSelectRoleCell.RoleInfo.effect_level;
				int idx = (mCurPageNum - 1) * mShowRoleNum + index;
				UELogin.Get().OnSelectDemoPlayer(idx, demoPlayerInfo);
			}
		}
	}

	private void ResetRoleList(int selectIndex)
	{
		if (PageLabel != null)
		{
			PageLabel.text = mCurPageNum + "/" + mMaxPageNum;
		}
		int num = (mCurPageNum - 1) * mShowRoleNum;
		int num2 = 0;
		num2 = ((mCharInfoMap.Count < 4) ? ((4 - num <= mShowRoleNum) ? (4 - num) : mShowRoleNum) : ((mCharInfoMap.Count - num <= mShowRoleNum) ? (mCharInfoMap.Count - num) : mShowRoleNum));
		_gridView.NotSelectIfIndexSame = true;
		_gridView.Init(num2, OnCreateScrollItem, OnSelectScrollItem);
		_gridView.UpdateView(selectIndex);
	}

	protected override void BackButtonOnClick()
	{
		base.BackButtonOnClick();
		SDKMan.GetInstance().Reset();
		UEGlobal.BackToLogin();
	}

	public void RestoreRoleOnClick()
	{
		if (!(_gridView == null))
		{
			DlgSelectRoleCell dlgSelectRoleCell = _gridView.GetSelectedCell() as DlgSelectRoleCell;
			if (!(dlgSelectRoleCell == null) && dlgSelectRoleCell.RoleInfo != null)
			{
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, UEGlobal.GetString("ROLE_UNDO_DELETE_SURE"), null, UndoRestoreRoleCallBack, dlgSelectRoleCell.RoleInfo.id);
			}
		}
	}

	private void UndoRestoreRoleCallBack(DlgMsgBox.MB_BUTTON whickBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whickBtn == DlgMsgBox.MB_BUTTON.OK)
		{
			long roleid = (long)info1;
			UEC2SDlv.UndoDeleteRole(roleid);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mCharInfoMap = null;
	}
}
