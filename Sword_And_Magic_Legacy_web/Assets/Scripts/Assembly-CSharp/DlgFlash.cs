using System.Collections.Generic;
using UnityEngine;

public class DlgFlash : DlgPanel
{
	public DlgScrollView _scrollView;

	public UILabel _flashName;

	public UILabel _equipDes1;

	public UILabel _equipDes2;

	public GameObject GemConditionNode;

	public UILabel _gemDes1;

	public UILabel _gemDes2;

	public GameObject _equipCheckMark;

	public GameObject _gemCheckMark;

	public UILabel _progressEquip;

	public UISlider _equipSlider;

	public UILabel _progressGem;

	public UISlider _gemSlider;

	public DlgButton _enhanceEquipBtn;

	public DlgButton _enhanceGemBtn;

	public GameObject _forgeRoot;

	public DlgButton _unlockBtn;

	public DlgButton _useBtn;

	public GameObject _usingObj;

	public DlgWeaponPreivew _weaponPreview;

	public static bool IsQuickAction;

	private List<UEWeaponEnhanceConf.WeaponEnhanceSetting> _data;

	private int curIndex = -1;

	private int curReinforceLv;

	private int curGemLv;

	public override void OnInit()
	{
		base.OnInit();
		ResetContent();
		_data = UEGlobal.GetProfWeaponEnhanceSetting(UEGlobal.GetHostPlayer().Profession);
		if (_data == null || _data.Count < 1)
		{
			return;
		}
		SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
		if (specialIDConfig == null)
		{
			return;
		}
		int hostPlayerLevel = UEGlobal.GetHostPlayerLevel();
		for (int num = _data.Count - 1; num >= 0; num--)
		{
			if (num >= specialIDConfig.unlock_effect_required_player_lvl.Length || hostPlayerLevel < specialIDConfig.unlock_effect_required_player_lvl[num])
			{
				_data.RemoveAt(num);
			}
		}
		curReinforceLv = GetCurEquipmentEnhanceLv();
		curGemLv = GetCurEquipmentGemLv();
		if (_enhanceEquipBtn != null)
		{
			_enhanceEquipBtn.SetOnClickCallback(OpenReinforceUI);
		}
		if (_enhanceGemBtn != null)
		{
			_enhanceGemBtn.SetOnClickCallback(OpenGemUI);
		}
		if (_useBtn != null)
		{
			_useBtn.SetOnClickCallback(OnClickUseBtn);
		}
		if (_unlockBtn != null)
		{
			_unlockBtn.SetOnClickCallback(OnClickUnlockBtn);
		}
		if (_scrollView != null)
		{
			_scrollView.Init(_data.Count, OnCreateScrollCell, OnSelectScrollCell);
		}
		int num2 = -1;
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			int num3 = hostPlayer.MaxEffectLvl;
			if (hostPlayer.MaxEffectLvl == hostPlayer.MaxActiveEffectLvl)
			{
				num3++;
			}
			for (int i = 0; i < _data.Count; i++)
			{
				if (_data[i].lv == num3)
				{
					num2 = i;
					break;
				}
			}
			if (num2 == -1)
			{
				num2 = _data.Count - 1;
			}
		}
		if (_scrollView != null)
		{
			_scrollView.UpdateView(num2);
			_scrollView.SelectAndScrollToCell(num2);
		}
	}

	private void OpenGemUI()
	{
		List<UIDataRedPointLevel> lstRedPointLevel = UIDataUtil.GetLstRedPointLevel();
		if (lstRedPointLevel != null && lstRedPointLevel.Count > 0)
		{
			UIDataGeneralLimit generalLimit = UIDataUtil.GetGeneralLimit(lstRedPointLevel[0].gem_inlay);
			if (generalLimit != null && UEGlobal.GetHostPlayerLevel() < generalLimit.limitLv)
			{
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("WEAPON_FLASH_GEM_OPEN_LEVEL_HINT"), generalLimit.limitLv));
				return;
			}
		}
		DlgEquipMain dlgEquipMain = UEGlobal.GetUIMan().OpenDialog<DlgEquipMain>();
		if (dlgEquipMain != null)
		{
			dlgEquipMain.OpenChild(DlgEquipMain.ChildPanelEnum.gem);
		}
	}

	private void OpenReinforceUI()
	{
		DlgEquipMain dlgEquipMain = UEGlobal.GetUIMan().OpenDialog<DlgEquipMain>();
		if (dlgEquipMain != null)
		{
			dlgEquipMain.OpenChild(DlgEquipMain.ChildPanelEnum.reinfore);
		}
	}

	private void OnClickUnlockBtn()
	{
		if (_data != null && curIndex < _data.Count)
		{
			if (_unlockBtn != null)
			{
				_unlockBtn.Hide();
			}
			UEC2SCmd.CmdPlayerUnlockEffectLv(_data[curIndex].lv);
		}
	}

	public void FocusOnFlash(int lv)
	{
		if (_scrollView != null)
		{
			_scrollView.SelectAndScrollToCell(lv - 1);
		}
	}

	private void OnClickUseBtn()
	{
		if (_data == null || curIndex >= _data.Count)
		{
			return;
		}
		if (_scrollView != null)
		{
			for (int i = 0; i < _scrollView.GetCellCount(); i++)
			{
				DlgFlashCell dlgFlashCell = _scrollView.GetCell(i) as DlgFlashCell;
			}
		}
		if (_useBtn != null)
		{
			_useBtn.Hide();
		}
		UEC2SCmd.CmdPlayerSwitchEffectLv(_data[curIndex].lv);
	}

	public void RefreshUI()
	{
		if (_data != null && curIndex < _data.Count)
		{
			OnSelectScrollCell(null, curIndex);
		}
	}

	public void UpdateScrollCellState()
	{
		if (!(_scrollView == null))
		{
			for (int i = 0; i < _scrollView.GetCellCount(); i++)
			{
				UpdateScrollViewCell(_scrollView.GetCell(i), i);
			}
		}
	}

	public void OnCreateScrollCell(DlgGridCell item, int index)
	{
		if (_data != null && !(item == null))
		{
			UpdateScrollViewCell(item, index);
		}
	}

	public void UpdateScrollViewCell(DlgGridCell item, int index)
	{
		DlgFlashCell dlgFlashCell = item as DlgFlashCell;
		item.Index = index;
		if (!(dlgFlashCell._locked != null))
		{
			return;
		}
		if (_data[index].RightWeapon != null)
		{
			dlgFlashCell._unLockFont.text = _data[index].RightWeapon.uiShowName;
			dlgFlashCell._lockedFont.text = _data[index].RightWeapon.uiShowName;
			dlgFlashCell._usingFont.text = _data[index].RightWeapon.uiShowName;
		}
		else if (_data[index].LeftWeapon != null)
		{
			dlgFlashCell._unLockFont.text = _data[index].LeftWeapon.uiShowName;
			dlgFlashCell._lockedFont.text = _data[index].LeftWeapon.uiShowName;
			dlgFlashCell._usingFont.text = _data[index].LeftWeapon.uiShowName;
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return;
		}
		if (hostPlayer.MaxActiveEffectLvl >= _data[index].lv)
		{
			dlgFlashCell._locked.SetActive(false);
			dlgFlashCell._lockedFont.gameObject.SetActive(false);
			dlgFlashCell._unLockFont.gameObject.SetActive(true);
		}
		else
		{
			dlgFlashCell._locked.SetActive(true);
			dlgFlashCell._lockedFont.gameObject.SetActive(true);
			dlgFlashCell._unLockFont.gameObject.SetActive(false);
		}
		if (hostPlayer.ServerEffectLvl == _data[index].lv)
		{
			if (dlgFlashCell != null)
			{
				dlgFlashCell._beingUsed.SetActive(true);
				dlgFlashCell._unLockFont.gameObject.SetActive(false);
			}
		}
		else if (dlgFlashCell != null)
		{
			dlgFlashCell._beingUsed.SetActive(false);
		}
		dlgFlashCell.ShowRedPoint(_data[index].lv > hostPlayer.MaxActiveEffectLvl && _data[index].lv <= hostPlayer.MaxEffectLvl, DlgButton.RedPointType.Yellow);
	}

	public void OnSelectScrollCell(DlgGridCell item, int index)
	{
		if (_data == null || index >= _data.Count)
		{
			return;
		}
		ResetContent();
		curIndex = index;
		if (_weaponPreview != null)
		{
			if (UEGlobal.GetHostPlayer().HorcruxId != 0)
			{
				_weaponPreview.RefreshUIByHorcrux(UEGlobal.GetHostPlayer().HorcruxId, _data[index].lv);
			}
			else
			{
				_weaponPreview.RefreshUIByWeapon(UEGlobal.GetHostPlayer().GetWeaponID(), _data[index].lv);
			}
		}
		if (_flashName != null)
		{
			if (_data[index].RightWeapon != null)
			{
				_flashName.text = _data[index].RightWeapon.uiShowName;
			}
			else if (_data[index].LeftWeapon != null)
			{
				_flashName.text = _data[index].LeftWeapon.uiShowName;
			}
		}
		int num = 0;
		SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
		if (specialIDConfig != null)
		{
			int num2 = specialIDConfig.effect_require_enhance_lvl[_data[index].lv - 1];
			if (_equipDes1 != null)
			{
				_equipDes1.text = string.Format(UEGlobal.GetString("WEAPON_FLASH_EQUIP_REQUIREMENT"), num2);
			}
			if (_equipDes2 != null)
			{
				_equipDes2.text = string.Format(UEGlobal.GetString("WEAPON_FLASH_EQUIP_REQUIREMENT"), num2);
			}
			if (_progressEquip != null)
			{
				_progressEquip.text = "(" + curReinforceLv + "/" + num2 + ")";
			}
			if (_equipSlider != null)
			{
				_equipSlider.value = (float)curReinforceLv / (float)num2;
			}
			num = specialIDConfig.effect_require_gem_lvl[_data[index].lv - 1];
			if (num > 0)
			{
				if (GemConditionNode != null)
				{
					GemConditionNode.SetActive(true);
				}
				if (_gemDes1 != null)
				{
					_gemDes1.text = string.Format(UEGlobal.GetString("WEAPON_FLASH_GEM_REQUIREMENT"), num);
				}
				if (_gemDes2 != null)
				{
					_gemDes2.text = string.Format(UEGlobal.GetString("WEAPON_FLASH_GEM_REQUIREMENT"), num);
				}
				if (_progressGem != null)
				{
					_progressGem.text = "(" + curGemLv + "/" + num + ")";
				}
				if (_gemSlider != null)
				{
					_gemSlider.value = (float)curGemLv / (float)num;
				}
			}
			else if (GemConditionNode != null)
			{
				GemConditionNode.SetActive(false);
			}
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return;
		}
		if (hostPlayer.ServerEffectLvl == _data[index].lv)
		{
			if (_equipCheckMark != null)
			{
				_equipCheckMark.SetActive(true);
			}
			if (_gemCheckMark != null)
			{
				_gemCheckMark.SetActive(num > 0);
			}
			if (_usingObj != null)
			{
				_usingObj.SetActive(true);
			}
		}
		else if (hostPlayer.MaxActiveEffectLvl >= _data[index].lv)
		{
			if (_equipCheckMark != null)
			{
				_equipCheckMark.SetActive(true);
			}
			if (_gemCheckMark != null)
			{
				_gemCheckMark.SetActive(num > 0);
			}
			if (_useBtn != null)
			{
				_useBtn.Show();
			}
		}
		else if (hostPlayer.MaxEffectLvl >= _data[index].lv)
		{
			if (_equipCheckMark != null)
			{
				_equipCheckMark.SetActive(true);
			}
			if (_gemCheckMark != null)
			{
				_gemCheckMark.SetActive(num > 0);
			}
			if (_unlockBtn != null)
			{
				_unlockBtn.Show();
			}
		}
		else if (hostPlayer.MaxEffectLvl <= _data[index].lv)
		{
			if (_forgeRoot != null)
			{
				_forgeRoot.SetActive(true);
			}
			if ((bool)_enhanceGemBtn)
			{
				if (num > 0)
				{
					_enhanceGemBtn.Show();
				}
				else
				{
					_enhanceGemBtn.Hide();
				}
			}
		}
		if (hostPlayer.MaxEffectLvl >= _data[index].lv)
		{
			if (_equipDes1 != null)
			{
				_equipDes1.gameObject.SetActive(false);
			}
			if (_gemDes1 != null)
			{
				_gemDes1.gameObject.SetActive(false);
			}
			if (_equipDes2 != null)
			{
				_equipDes2.gameObject.SetActive(true);
			}
			if (_gemDes2 != null)
			{
				_gemDes2.gameObject.SetActive(num > 0);
			}
		}
		else
		{
			if (_equipDes1 != null)
			{
				_equipDes1.gameObject.SetActive(true);
			}
			if (_gemDes1 != null)
			{
				_gemDes1.gameObject.SetActive(num > 0);
			}
			if (_equipDes2 != null)
			{
				_equipDes2.gameObject.SetActive(false);
			}
			if (_gemDes2 != null)
			{
				_gemDes2.gameObject.SetActive(false);
			}
		}
	}

	private void ResetContent()
	{
		if (_flashName != null)
		{
			_flashName.text = string.Empty;
		}
		if (_equipDes1 != null)
		{
			_equipDes1.text = string.Empty;
		}
		if (_equipDes2 != null)
		{
			_equipDes2.text = string.Empty;
		}
		if (_gemDes1 != null)
		{
			_gemDes1.text = string.Empty;
		}
		if (_gemDes2 != null)
		{
			_gemDes2.text = string.Empty;
		}
		if (_progressEquip != null)
		{
			_progressEquip.text = string.Empty;
		}
		if (_progressGem != null)
		{
			_progressGem.text = string.Empty;
		}
		if (_equipCheckMark != null)
		{
			_equipCheckMark.SetActive(false);
		}
		if (_gemCheckMark != null)
		{
			_gemCheckMark.SetActive(false);
		}
		if (_unlockBtn != null)
		{
			_unlockBtn.Hide();
		}
		if (_useBtn != null)
		{
			_useBtn.Hide();
		}
		if (_usingObj != null)
		{
			_usingObj.SetActive(false);
		}
		if (_equipSlider != null)
		{
			_equipSlider.value = 0f;
		}
		if (_gemSlider != null)
		{
			_gemSlider.value = 0f;
		}
		if (_forgeRoot != null)
		{
			_forgeRoot.SetActive(false);
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		if (UEGlobal.GetQuickActionMan() != null)
		{
			UEGlobal.GetQuickActionMan().StopCurAction(UEQuickActionMan.ActionType.ACTIVE_FLASH);
		}
		curReinforceLv = GetCurEquipmentEnhanceLv();
		curGemLv = GetCurEquipmentGemLv();
		RefreshUI();
	}

	private int GetCurEquipmentEnhanceLv()
	{
		UEInventory hostEquipment = UEGlobal.GetHostEquipment();
		if (hostEquipment != null)
		{
			return hostEquipment.GetAllEquipmentReinforceLv();
		}
		return 0;
	}

	private int GetCurEquipmentGemLv()
	{
		UEInventory hostEquipment = UEGlobal.GetHostEquipment();
		if (hostEquipment != null)
		{
			return hostEquipment.GetAllEquipGemLv();
		}
		return 0;
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		_data = null;
	}
}
