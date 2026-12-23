using System;
using UnityEngine;

public class DlgMilitaryUpgrade : DlgPanel
{
	[Serializable]
	public class PropView
	{
		public UILabel levelDesc;

		public UILabel level;

		public UILabel atk;

		public UILabel def;

		public UILabel hp;

		public UISprite militaryIcon;
	}

	public DlgButton UpgradeBtn;

	public UILabel UpgradeLabel;

	public UILabel TitleLabel;

	public PropView NowPropLabels;

	public PropView NextPropLabels;

	public UISprite MaterialSprite;

	public UILabel MaterialNum;

	private MilitaryUpgradeType mShowType;

	private UEMilitaryTitleMan mMilitaryTitleMan;

	private UEMilitaryTitleMan.MilitaryCellBaseProp nowBaseProp;

	private UEMilitaryTitleMan.MilitaryCellBaseProp nextBaseProp;

	private int mNeedMoney;

	private int mNeedMeritorious;

	private UEHostTreasure mTreasure;

	public override void OnInit()
	{
		base.OnInit();
		mMilitaryTitleMan = UEGlobal.GetMilitaryTitleMan();
		mTreasure = UEGlobal.GetHostTreasure();
		if (UpgradeBtn != null)
		{
			UpgradeBtn.SetOnClickCallback(OnClickUpgrade);
		}
	}

	public void ShowType(MilitaryUpgradeType type)
	{
		if (type != MilitaryUpgradeType.INVALID && mMilitaryTitleMan != null)
		{
			if (NowPropLabels != null && NowPropLabels.level != null)
			{
				NowPropLabels.level.gameObject.SetActive(type == MilitaryUpgradeType.UPGRADE);
			}
			if (NextPropLabels != null && NextPropLabels.level != null)
			{
				NextPropLabels.level.gameObject.SetActive(type == MilitaryUpgradeType.UPGRADE);
			}
			mShowType = type;
			nowBaseProp = mMilitaryTitleMan.GetNowLevelBaseProp();
			nextBaseProp = mMilitaryTitleMan.GetNextLevelBaseProp();
			if (UpgradeLabel != null)
			{
				UpgradeLabel.text = UEGlobal.GetString("MILITARY_UPGRADE");
			}
			if (TitleLabel != null)
			{
				TitleLabel.text = mMilitaryTitleMan.GetUpgradeText();
			}
			UpdateMaterial();
			RefreshProps();
		}
	}

	private void OnClickUpgrade()
	{
		if (CheckCanUpgrade())
		{
			if (mShowType == MilitaryUpgradeType.ADVANCE)
			{
				UEC2SCmd.MilitaryTitleAdvance();
			}
			else if (mShowType == MilitaryUpgradeType.UPGRADE)
			{
				UEC2SCmd.MilitaryTitleUpgrade();
			}
		}
	}

	private bool CheckCanUpgrade()
	{
		if (mShowType == MilitaryUpgradeType.INVALID)
		{
			return false;
		}
		if (mShowType == MilitaryUpgradeType.ADVANCE)
		{
			if (!CanAdvance())
			{
				return false;
			}
		}
		else if (mShowType == MilitaryUpgradeType.UPGRADE && !CanUpgrade())
		{
			return false;
		}
		if (!CheckMaterial())
		{
			return false;
		}
		return true;
	}

	private bool CanAdvance()
	{
		if (mMilitaryTitleMan != null)
		{
			return mMilitaryTitleMan.CanAdvance();
		}
		return false;
	}

	public bool CanUpgrade()
	{
		if (mMilitaryTitleMan != null)
		{
			return mMilitaryTitleMan.CanUpgrade();
		}
		return false;
	}

	private bool CheckMaterial()
	{
		if (mMilitaryTitleMan == null && mTreasure == null)
		{
			return false;
		}
		mNeedMeritorious = mMilitaryTitleMan.GetUpgradeMeritorious();
		mNeedMoney = mMilitaryTitleMan.GetUpgradeMoney();
		if (mNeedMeritorious != 0)
		{
			if (UEGlobal.GetHostMeritorious() >= mNeedMeritorious)
			{
				return true;
			}
			UEGlobal.ShowNotify(UEGlobal.GetString("NOT_ENOUGH_MERITORIOUS"));
			return false;
		}
		if (mTreasure.Money >= mNeedMoney)
		{
			return true;
		}
		UEGlobal.ShowNotify(UEGlobal.GetString("NOT_ENOUGH_MONEY"));
		return false;
	}

	private void UpdateMaterial()
	{
		if (mMilitaryTitleMan == null && mTreasure == null)
		{
			return;
		}
		mNeedMeritorious = mMilitaryTitleMan.GetUpgradeMeritorious();
		mNeedMoney = mMilitaryTitleMan.GetUpgradeMoney();
		Color white = Color.white;
		if (MaterialNum != null)
		{
			if (mNeedMeritorious != 0)
			{
				MaterialNum.text = UEGlobal.GetHostMeritorious() + "/" + mNeedMeritorious;
				white = ((UEGlobal.GetHostMeritorious() < mNeedMeritorious) ? Color.red : Color.green);
			}
			else
			{
				MaterialNum.text = mNeedMoney.ToString();
				white = ((mTreasure.Money < mNeedMoney) ? Color.red : Color.green);
			}
			MaterialNum.color = white;
		}
		if (MaterialSprite != null)
		{
			string spriteName = string.Empty;
			if (mShowType == MilitaryUpgradeType.ADVANCE)
			{
				spriteName = "Item_Gongxun";
			}
			else if (mShowType == MilitaryUpgradeType.UPGRADE)
			{
				spriteName = "common_ico_gold";
			}
			UEUITools.SetSpriteName(MaterialSprite, spriteName);
		}
	}

	private void RefreshProps()
	{
		SetProps(NowPropLabels, nowBaseProp);
		SetProps(NextPropLabels, nextBaseProp);
	}

	private void SetProps(PropView view, UEMilitaryTitleMan.MilitaryCellBaseProp prop)
	{
		if (view != null && prop != null)
		{
			if (view.levelDesc != null)
			{
				view.levelDesc.text = prop.levelDesc.ToString();
			}
			if (view.level != null && mMilitaryTitleMan != null)
			{
				view.level.text = mMilitaryTitleMan.GetLevelText(prop.bigLevel, prop.level);
			}
			if (view.atk != null)
			{
				view.atk.text = prop.GetATKString();
			}
			if (view.def != null)
			{
				view.def.text = prop.GetDefString();
			}
			if (view.hp != null)
			{
				view.hp.text = prop.GetHPString();
			}
			if (view.militaryIcon != null)
			{
				UEUITools.SetSpriteName(view.militaryIcon, prop.spriteName);
			}
		}
	}

	public bool IsUpgrade()
	{
		return mShowType == MilitaryUpgradeType.UPGRADE;
	}

	public bool IsAdvance()
	{
		return mShowType == MilitaryUpgradeType.ADVANCE;
	}
}
