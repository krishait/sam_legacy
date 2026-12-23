using UnityEngine;

public class DlgChangeName : DlgPanel
{
	public UIInput _newName;

	public DlgButton _btnOK;

	public DlgButton _randomName;

	public GameObject card;

	public UILabel cardNum;

	public DlgInventoryItem carditem;

	public DlgButton cardBtn;

	public GameObject gold;

	public UILabel goldNum;

	public UISprite goldSprite;

	public UITexture TopBg;

	public string TopBgPath = "Interface&Atlas&Textures&Texture_BG&Rename_Bg";

	private const int CARDCOST = 1;

	public override void OnInit()
	{
		base.OnInit();
		if (_btnOK != null)
		{
			_btnOK.SetOnClickCallback(OnClickOK);
		}
		if (_newName != null)
		{
			_newName.characterLimit = UEDistrictConf.GetMaxNameLen();
		}
		if (_randomName != null)
		{
			if (UEDistrictConf.IsEnableRadomName())
			{
				_randomName.SetOnClickCallback(OnCommandRandomName);
			}
			else
			{
				_randomName.gameObject.SetActive(false);
			}
		}
		if (cardBtn != null)
		{
			cardBtn.SetOnClickCallback(ItemBtnOnClick);
		}
		if (carditem != null)
		{
			SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
			if (specialIDConfig != null)
			{
				carditem.SetItem((uint)specialIDConfig.rename_role_item_tid);
			}
		}
		if (null != TopBg && null == TopBg.mainTexture)
		{
			UEGlobal.GetUIAsset(TopBgPath, MapTextureLoaded);
		}
		updateView();
	}

	public bool CheckItemEnough(out int haveNum)
	{
		haveNum = 0;
		SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
		if (specialIDConfig != null)
		{
			haveNum = ((UEGlobal.GetHostPackSet() != null) ? UEGlobal.GetHostPackSet().GetItemNum((uint)specialIDConfig.rename_role_item_tid) : 0);
			return haveNum >= 1;
		}
		return false;
	}

	public void updateView()
	{
		SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
		if (specialIDConfig == null)
		{
			return;
		}
		int haveNum;
		bool flag = CheckItemEnough(out haveNum);
		if (card != null)
		{
			card.SetActive(flag);
		}
		if (gold != null)
		{
			gold.SetActive(!flag);
		}
		if (cardNum != null)
		{
			cardNum.color = ((!flag) ? Color.red : Color.white);
			cardNum.text = 1 + "/" + haveNum;
		}
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (hostTreasure != null)
		{
			if (goldSprite != null)
			{
				UEUITools.SetSpriteName(goldSprite, "common_ico_diamond_gold");
			}
			if (goldNum != null)
			{
				long unbindcost = 0L;
				goldNum.color = ((!hostTreasure.CheckCash(specialIDConfig.rename_role_cash, ref unbindcost, false)) ? Color.red : Color.white);
				goldNum.text = specialIDConfig.rename_role_cash + "/" + hostTreasure.GetCashStr();
			}
		}
	}

	private void ItemBtnOnClick()
	{
		SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
		if (specialIDConfig != null)
		{
			UIUtility.ShowIvtrItemHover((uint)specialIDConfig.rename_role_item_tid);
		}
	}

	private void OnCommandRandomName()
	{
		if (_newName != null)
		{
			string randomName = UIRandomname.GetRandomName();
			_newName.value = randomName;
		}
	}

	private void OnClickOK()
	{
		if (_newName != null)
		{
			_newName.value = UEUITools.RemoveNewLine(_newName.value);
			string value = _newName.value;
			if (string.IsNullOrEmpty(value))
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("EMPTY_NAME"));
			}
			else if (_newName.label != null && _newName.label.printedSize.x <= 0.01f)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("INVALID_NAME_INVISIBLE"));
			}
			else if (value.Length <= 1)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("TOLITTLE_NAME"));
			}
			else if (value.Length > UEDistrictConf.GetMaxNameLen())
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("TOLONG_NAME"));
			}
			else if (UEGlobal.CheckNameBadWords(value))
			{
				RenameCostJuagement();
			}
			else
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("INVALID_NAME"));
			}
		}
	}

	private void RenameCostJuagement()
	{
		string info = UEUITools.RemoveNewLine(_newName.value);
		SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
		if (specialIDConfig == null)
		{
			return;
		}
		int haveNum;
		if (CheckItemEnough(out haveNum))
		{
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, string.Format(UEGlobal.GetString("RENAME_UES_ITEM"), 1), string.Empty, BuyCallback, info);
			return;
		}
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (hostTreasure != null)
		{
			long num = specialIDConfig.rename_role_cash;
			long unbindcost = 0L;
			if (hostTreasure.CheckCash(num, ref unbindcost, false, true))
			{
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, string.Format(UEGlobal.GetString("RENAME_UES_BINDCASH"), num), string.Empty, BuyCallback, info);
			}
			else
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("RENAME_ERROR_NOT_ENOUGH"));
			}
		}
	}

	public void BuyCallback(DlgMsgBox.MB_BUTTON btn, object newName = null, object info2 = null, object info3 = null)
	{
		if (btn != DlgMsgBox.MB_BUTTON.OK)
		{
			return;
		}
		if (newName.ToString() == string.Empty)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("EMPTY_NAME"));
		}
		else if (newName.ToString().Length <= 1)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("TOLITTLE_NAME"));
		}
		else if (newName.ToString().Length > UEDistrictConf.GetMaxNameLen())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("TOLONG_NAME"));
		}
		else if (UEGlobal.CheckNameBadWords(newName.ToString()))
		{
			SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
			if (specialIDConfig == null)
			{
				return;
			}
			int haveNum;
			if (CheckItemEnough(out haveNum))
			{
				UEC2SCmd.UEGSC2SRename(newName.ToString());
				return;
			}
			UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
			if (hostTreasure != null)
			{
				long unbindcost = 0L;
				if (hostTreasure.CheckCash(specialIDConfig.rename_role_cash, ref unbindcost, false, true))
				{
					UEC2SCmd.UEGSC2SRename(newName.ToString());
				}
				else
				{
					UEGlobal.ShowNotify(UEGlobal.GetString("RENAME_ERROR_NOT_ENOUGH"));
				}
			}
		}
		else
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("INVALID_NAME"));
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		if (TopBg != null)
		{
			TopBg.mainTexture = null;
			UEUITools.ReleaseAsset(TopBgPath, MapTextureLoaded);
		}
	}

	private void MapTextureLoaded(string str, object obj)
	{
		if (obj != null)
		{
			TopBg.mainTexture = obj as Texture;
		}
	}
}
