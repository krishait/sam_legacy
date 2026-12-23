using UEEngine;
using UnityEngine;

public class DlgCommonCultivateInfo : DlgChild
{
	public DlgObject[] ViewPorts = new DlgObject[6];

	public DlgChild LockNode;

	public DlgChild UpgradeNode;

	public DlgChild BreakNode;

	public DlgContainer BreakEffectNode;

	private UECultivateInfo mCultivateInfo;

	private UECultivateInfo.CultivateState mCurState;

	private int mBreakFailTweenGroup = 11;

	// Claude: Animus activation button (as in v240). The dialog prefab has no such button, so when these
	// are not assigned a copy of the upgrade button is created at runtime under the model preview.
	public DlgButton ActiveBtn;

	public UILabel ActiveLabel;

	private bool mActiveBtnCreated;


	public void SetInfo(UECultivateInfo info)
	{
		mCultivateInfo = info;
		if (info != null)
		{
			RefreshView();
		}
	}

	private void RefreshView()
	{
		UECultivateInfo.VIEWPORTTYPE viewPortType = mCultivateInfo.GetViewPortType();
		ShowViewPort(viewPortType);
		RefreshPanelState(mCultivateInfo.StateType);
		RefreshActiveBtnState();
	}

	private static bool IsAnimus(UECultivateInfo info)
	{
		UECommonCultivateMan commonCultivateMan = UEGlobal.GetCommonCultivateMan();
		return info != null && commonCultivateMan != null && info.GetWeaponID() != 0 && commonCultivateMan.GetCommonCultivateStorageId(info.Storage) == UECommonCultivateMan.ANIMUS_STORAGE_ID;
	}

	private static bool CanActive(UECultivateInfo info)
	{
		return info.StateType != UECultivateInfo.CultivateState.Lock && info.CultivateStage >= Mathf.Max(1, info.ActiveStage);
	}

	public void RefreshActiveBtnState()
	{
		if (!IsAnimus(mCultivateInfo))
		{
			if (ActiveBtn != null)
			{
				ActiveBtn.Show(false);
			}
			return;
		}
		EnsureActiveBtn();
		if (ActiveBtn == null)
		{
			return;
		}
		if (!CanActive(mCultivateInfo))
		{
			ActiveBtn.Show(false);
			return;
		}
		UECommonCultivateMan commonCultivateMan = UEGlobal.GetCommonCultivateMan();
		bool flag = commonCultivateMan != null && commonCultivateMan.HostActivePack == mCultivateInfo.CultivateId;
		ActiveBtn.Show(true);
		if (ActiveLabel != null)
		{
			string equipText = UEGlobal.GetString("ANIMUS_BTN_EQUIP");
			if (string.IsNullOrEmpty(equipText) || equipText == "ANIMUS_BTN_EQUIP")
			{
				equipText = "Надеть";
			}
			string unequipText = UEGlobal.GetString("ANIMUS_BTN_UNEQUIP");
			if (string.IsNullOrEmpty(unequipText) || unequipText == "ANIMUS_BTN_UNEQUIP")
			{
				unequipText = "Снять";
			}
			ActiveLabel.text = (flag ? unequipText : equipText);
		}
	}

	private void EnsureActiveBtn()
	{
		if (ActiveBtn != null)
		{
			if (!mActiveBtnCreated)
			{
				mActiveBtnCreated = true;
				ActiveBtn.SetOnClickCallback(OnClickActiveBtn);
			}
			return;
		}
		if (mActiveBtnCreated)
		{
			return;
		}
		DlgCommonCultivateUpgradeChild dialog = UEGlobal.GetUIMan().GetDialog<DlgCommonCultivateUpgradeChild>();
		if (dialog == null)
		{
			return;
		}
		// the upgrade child prefab has an unused "unActive_btn" (button with label) in the bottom bar,
		// right of the upgrade controls; use a copy of it at the same place
		Transform src = UEGameObjectUtil.GetGameObjectTransform(dialog.gameObject, "unActive_btn");
		if (src == null)
		{
			return;
		}
		mActiveBtnCreated = true;
		GameObject btnObj = NGUITools.AddChild(base.gameObject, src.gameObject);
		if (btnObj == null)
		{
			return;
		}
		btnObj.name = "ActiveBtn";
		btnObj.transform.position = src.position;
		ActiveBtn = btnObj.GetComponent<DlgButton>();
		if (ActiveBtn == null)
		{
			Object.Destroy(btnObj);
			return;
		}
		ActiveBtn.SetOnClickCallback(OnClickActiveBtn);
		ActiveLabel = btnObj.GetComponentInChildren<UILabel>(true);
		if (ActiveLabel != null)
		{
			ActiveLabel.overflowMethod = UILabel.Overflow.ResizeFreely;
			ActiveLabel.gameObject.SetActive(true);
		}
		NGUITools.MarkParentAsChanged(btnObj);
	}

	private void OnClickActiveBtn()
	{
		if (!IsAnimus(mCultivateInfo))
		{
			return;
		}
		UECommonCultivateMan commonCultivateMan = UEGlobal.GetCommonCultivateMan();
		if (commonCultivateMan != null)
		{
			int libId = (int)commonCultivateMan.GetCommonCultivateStorageId(mCultivateInfo.Storage);
			if (commonCultivateMan.HostActivePack == mCultivateInfo.CultivateId)
			{
				UEC2SCmd.ActiveGeneralGrowth(0, libId, (int)mCultivateInfo.CultivateId);
			}
			else if (CanActive(mCultivateInfo))
			{
				UEC2SCmd.ActiveGeneralGrowth(1, libId, (int)mCultivateInfo.CultivateId);
			}
		}
	}

	private void RefreshPanelState(UECultivateInfo.CultivateState state)
	{
		if (LockNode != null)
		{
			LockNode.Show(state == UECultivateInfo.CultivateState.Lock);
		}
		if (UpgradeNode != null)
		{
			UpgradeNode.Show(state == UECultivateInfo.CultivateState.Upgrade || state == UECultivateInfo.CultivateState.Max);
		}
		if (BreakNode != null)
		{
			BreakNode.Show(state == UECultivateInfo.CultivateState.Break);
		}
		switch (state)
		{
		case UECultivateInfo.CultivateState.Lock:
			RefreshLockView();
			break;
		case UECultivateInfo.CultivateState.Upgrade:
		case UECultivateInfo.CultivateState.Max:
			RefreshUpgradeView();
			break;
		case UECultivateInfo.CultivateState.Break:
			RefreshBreakView();
			break;
		}
		if (mCurState != state)
		{
			if (mCurState == UECultivateInfo.CultivateState.Break)
			{
				PlayerEffect(false);
			}
			if (state == UECultivateInfo.CultivateState.Break)
			{
				PlayerEffect(true);
			}
			mCurState = state;
		}
	}

	private void RefreshLockView()
	{
		DlgCommonCultivateLockChild dialog = UEGlobal.GetUIMan().GetDialog<DlgCommonCultivateLockChild>();
		if (dialog != null)
		{
			dialog.ResetCultivateInfo(mCultivateInfo);
		}
	}

	private void RefreshUpgradeView()
	{
		DlgCommonCultivateUpgradeChild dialog = UEGlobal.GetUIMan().GetDialog<DlgCommonCultivateUpgradeChild>();
		if (dialog != null)
		{
			dialog.ResetCultivateInfo(mCultivateInfo);
		}
	}

	private void RefreshBreakView()
	{
		DlgCommonCultivateBreakChild dialog = UEGlobal.GetUIMan().GetDialog<DlgCommonCultivateBreakChild>();
		if (dialog != null)
		{
			dialog.ResetCultivateInfo(mCultivateInfo);
		}
	}

	private void PlayerEffect(bool forward)
	{
		UEUITools.PlayTween(this, 9, forward);
		if (BreakEffectNode != null)
		{
			BreakEffectNode.Show(forward);
		}
	}

	private void ShowViewPort(UECultivateInfo.VIEWPORTTYPE type)
	{
		for (int i = 0; i < ViewPorts.Length; i++)
		{
			if (ViewPorts[i] != null)
			{
				ViewPorts[i].Show(false);
			}
		}
		if (type >= UECultivateInfo.VIEWPORTTYPE.WING && (int)type < ViewPorts.Length)
		{
			ViewPorts[(int)type].Show(true);
		}
		float scale = mCultivateInfo.GetScale();
		float yOffSet = mCultivateInfo.GetYOffSet();
		switch (type)
		{
		case UECultivateInfo.VIEWPORTTYPE.WING:
		{
			DlgWingViewPort dlgWingViewPort = ViewPorts[(int)type] as DlgWingViewPort;
			if (dlgWingViewPort != null)
			{
				dlgWingViewPort.SetWingID(mCultivateInfo.GetWingID(), scale, yOffSet);
			}
			break;
		}
		case UECultivateInfo.VIEWPORTTYPE.MOUNT:
		{
			DlgMountViewPort dlgMountViewPort = ViewPorts[(int)type] as DlgMountViewPort;
			if (dlgMountViewPort != null)
			{
				dlgMountViewPort.SetMountID(mCultivateInfo.GetMountID(), scale, yOffSet);
			}
			break;
		}
		case UECultivateInfo.VIEWPORTTYPE.SERVANT:
		{
			DlgDemoNPC dlgDemoNPC = ViewPorts[(int)type] as DlgDemoNPC;
			if (dlgDemoNPC != null)
			{
				dlgDemoNPC.SetServantId(mCultivateInfo.GetServantID(), scale, yOffSet);
			}
			break;
		}
		case UECultivateInfo.VIEWPORTTYPE.SKIN:
		{
			DlgSkinDemoPlayer dlgSkinDemoPlayer = ViewPorts[(int)type] as DlgSkinDemoPlayer;
			if (dlgSkinDemoPlayer != null)
			{
				dlgSkinDemoPlayer.SetSkinId((uint)mCultivateInfo.GetSkinID(), scale, yOffSet);
				if (UEGlobal.GetHostPlayer() != null)
				{
					dlgSkinDemoPlayer.ChangeGender(UEGlobal.GetHostPlayer().Gender);
				}
			}
			break;
		}
		case UECultivateInfo.VIEWPORTTYPE.WEAPON:
		{
			DlgWeaponPreivew dlgWeaponPreivew = ViewPorts[(int)type] as DlgWeaponPreivew;
			if (dlgWeaponPreivew != null)
			{
				// Claude: Animus aura models start at the feet; lift them to the middle of the preview
				dlgWeaponPreivew.SetModelYOffset(IsAnimus(mCultivateInfo) ? yOffSet : 0f);
				if (mCultivateInfo.GetHorcruxId() != 0)
				{
					// Claude: horcrux packages (Оберег tab) show the horcrux weapon model
					dlgWeaponPreivew.RefreshUIByHorcrux((uint)mCultivateInfo.GetHorcruxId(), mCultivateInfo.GetWeaponEffectLv());
				}
				else
				{
						dlgWeaponPreivew.RefreshUIByWeapon((uint)mCultivateInfo.GetWeaponID(), mCultivateInfo.GetWeaponEffectLv());
				}
			}
			break;
		}
		case UECultivateInfo.VIEWPORTTYPE.TITLE:
		{
			DlgAdventureNameCell dlgAdventureNameCell = ViewPorts[(int)type] as DlgAdventureNameCell;
			if (dlgAdventureNameCell != null)
			{
				dlgAdventureNameCell.Init(UETitleMan.Get().getTitleInfo(mCultivateInfo.GetTitleId()));
			}
			break;
		}
		}
	}

	public void UpgradeRe(uint stroage, uint cultivateId, int index)
	{
		DlgCommonCultivateUpgradeChild dialog = UEGlobal.GetUIMan().GetDialog<DlgCommonCultivateUpgradeChild>();
		if (dialog != null)
		{
			dialog.CultivateUpgradeRe(stroage, cultivateId, index);
		}
	}

	public void BreakRe(bool success)
	{
		if (!success)
		{
			UEUITools.PlayTween(this, mBreakFailTweenGroup);
		}
	}
}
