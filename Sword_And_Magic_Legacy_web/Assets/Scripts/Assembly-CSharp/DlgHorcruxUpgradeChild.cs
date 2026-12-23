using System.Collections.Generic;
using UnityEngine;

public class DlgHorcruxUpgradeChild : DlgChild
{
	public GameObject ActiveStageTip;

	public GameObject UnActiveStageTip;

	public GameObject MaxStageTip;

	public GameObject UnMaxStageTip;

	public UILabel ActiveStageLabel;

	public UILabel UnActiveStageLabel;

	public UILabel MaxStageLabel;

	public UILabel UnMaxStageLabel;

	public GameObject MaxStageNode;

	public GameObject UpgradeNode;

	public DlgInventoryItem NeedItem;

	public UILabel ItemNumLabel;

	public DlgButton ItemHoverBtn;

	public UILabel MoneyLabel;

	public DlgButton BuyBtn;

	public DlgCheckBox AutoCheck;

	public DlgButton UpgradeBtn;

	public DlgGridView AttrView;

	public GameObject PowerNode;

	public UILabel PowerLabel;

	public UILabel DescLabel;

	public DlgButton ActiveBtn;

	public DlgButton UnActiveBtn;

	public int AutoUpgredateTime = 200;

	public DlgTabView AttributeTabView;

	public DlgFitContentScrollView BreakAttributeView;

	public DlgContainer AttributeTitleNode;

	private UEHostHorcrux mHorMan;

	private UEHostPackSet mPackSet;

	private uint mHorId;

	private HORCRUX_CONFIG mHorConfig;

	private UnlockHorInfo mHorInfo;

	private List<HORCRUX_STAGE_CONFIG.HORCRUX_ATTR_ITEM> AttrLst;

	private List<UEHostHorcrux.ATTR_OPEN_INFO> AttrOpenInfoLst;

	private UEHostHorcrux.HorcruxStageType mCurStageType;

	private List<BreakAttribute> mBreakAttributes;

	private UECounter mAutoUpgradeCounter;

	private bool mAutoUpgrade;

	public override void Init()
	{
		base.Init();
		mHorMan = UEGlobal.GetHostHorcruxMan();
		mPackSet = UEGlobal.GetHostPackSet();
		if (BuyBtn != null)
		{
			BuyBtn.SetOnClickCallback(BuyBtnOnClick);
		}
		if (UpgradeBtn != null)
		{
			UpgradeBtn.SetOnClickCallback(UpgradeBtnOnClick);
		}
		if (ItemHoverBtn != null)
		{
			ItemHoverBtn.SetOnClickCallback(ItemHoverOnClick);
		}
		if (ActiveBtn != null)
		{
			ActiveBtn.SetOnClickCallback(ActiveBtnOnClick);
		}
		if (UnActiveBtn != null)
		{
			UnActiveBtn.SetOnClickCallback(UnActiveBtnOnClick);
		}
		if (AutoCheck != null)
		{
			AutoCheck.SetOnCheckCallback(AutoCheckOnClick);
			AutoCheck.SetChecked(false);
		}
		mAutoUpgradeCounter = new UECounter();
		mAutoUpgradeCounter.period = 200u;
	}

	public override void OnShow()
	{
		base.OnShow();
		RefreshConsumes();
	}

	public void ResetHorcruxInfo(UIDataHorcrux uidata)
	{
		if (uidata == null)
		{
			return;
		}
		mHorId = uidata.tid;
		mHorConfig = UEHostHorcrux.GetHorcruxConfig(mHorId);
		if (mHorMan == null || mHorConfig == null)
		{
			return;
		}
		mHorInfo = mHorMan.GetUnlockHorInfoById(mHorId);
		if (mHorInfo != null)
		{
			AttrLst = mHorMan.GetHorcruxAttrInfo(mHorId, mHorInfo.HorcruxStage);
			AttrOpenInfoLst = mHorInfo.GetAttrOpenInfo();
			if (AttrLst != null && AttrView != null)
			{
				AttrView.Init(AttrOpenInfoLst.Count, AttrCellCreate);
				AttrView.UpdateView();
			}
			mBreakAttributes = mHorMan.GetBreakAttributes(mHorId, mHorInfo.HorcruxStage);
		}
		if (DescLabel != null)
		{
			DescLabel.text = uidata.desc;
		}
		HORCRUX_STAGE_CONFIG stageConfig = mHorInfo.GetStageConfig();
		if (stageConfig != null)
		{
			if (NeedItem != null)
			{
				NeedItem.SetItem(stageConfig.up_need_item_id);
			}
			if (MoneyLabel != null)
			{
				MoneyLabel.text = stageConfig.up_need_glod.ToString();
			}
		}
		RefreshStageInfo();
		RefreshConsumes();
		RefreshAttributeTabView();
		RefreshActive();
	}

	private void AttrCellCreate(DlgGridCell cell, int index)
	{
		DlgHorcruxAttrCell dlgHorcruxAttrCell = cell as DlgHorcruxAttrCell;
		if (!(dlgHorcruxAttrCell != null))
		{
			return;
		}
		if (AttrOpenInfoLst[index].OpenStage <= mHorInfo.HorcruxStage)
		{
			for (int i = 0; i < AttrLst.Count; i++)
			{
				if (AttrLst[i].attrType == AttrOpenInfoLst[index].AttrType)
				{
					dlgHorcruxAttrCell.InitAttr(AttrLst[i]);
				}
			}
		}
		else
		{
			dlgHorcruxAttrCell.InitLockAttr(AttrOpenInfoLst[index]);
		}
	}

	private void RefreshStageInfo()
	{
		if (mHorInfo != null)
		{
			mCurStageType = mHorInfo.GetStageType();
			if (ActiveStageTip != null)
			{
				ActiveStageTip.SetActive(mHorInfo.HorcruxStage >= mHorConfig.activeStage);
			}
			if (UnActiveStageTip != null)
			{
				UnActiveStageTip.SetActive(mHorInfo.HorcruxStage < mHorConfig.activeStage);
			}
			if (MaxStageTip != null)
			{
				MaxStageTip.SetActive(mHorInfo.HorcruxStage >= mHorConfig.maxStage);
			}
			if (UnMaxStageTip != null)
			{
				UnMaxStageTip.SetActive(mHorInfo.HorcruxStage < mHorConfig.maxStage);
			}
			if (ActiveStageLabel != null)
			{
				ActiveStageLabel.text = mHorConfig.activeStage.ToString();
			}
			if (MaxStageLabel != null)
			{
				MaxStageLabel.text = mHorConfig.maxStage.ToString();
			}
			if (UnActiveStageLabel != null)
			{
				UnActiveStageLabel.text = mHorConfig.activeStage.ToString();
			}
			if (UnMaxStageLabel != null)
			{
				UnMaxStageLabel.text = mHorConfig.maxStage.ToString();
			}
			if (MaxStageNode != null)
			{
				MaxStageNode.SetActive(mCurStageType == UEHostHorcrux.HorcruxStageType.Max);
			}
			if (UpgradeNode != null)
			{
				UpgradeNode.SetActive(mCurStageType == UEHostHorcrux.HorcruxStageType.Upgrade);
			}
		}
	}

	public void RefreshActive()
	{
		if (mHorMan == null || mHorConfig == null)
		{
			return;
		}
		if (mHorInfo.HorcruxStage < mHorConfig.activeStage)
		{
			if (ActiveBtn != null)
			{
				ActiveBtn.Hide();
			}
			if (UnActiveBtn != null)
			{
				UnActiveBtn.Hide();
			}
		}
		else if (mHorMan.GetActiveHorcruxId() == mHorId)
		{
			if (ActiveBtn != null)
			{
				ActiveBtn.Hide();
			}
			if (UnActiveBtn != null)
			{
				UnActiveBtn.Show();
			}
		}
		else
		{
			if (ActiveBtn != null)
			{
				ActiveBtn.Show();
			}
			if (UnActiveBtn != null)
			{
				UnActiveBtn.Hide();
			}
		}
	}

	public void RefreshConsumes()
	{
		if (mHorInfo == null || mHorConfig == null)
		{
			return;
		}
		HORCRUX_STAGE_CONFIG stageConfig = mHorInfo.GetStageConfig();
		if (stageConfig != null)
		{
			UEHostHorcrux.HorcruxStageType stageType = mHorInfo.GetStageType();
			int num = 0;
			if (mPackSet != null)
			{
				num = mPackSet.GetItemNum(stageConfig.up_need_item_id);
			}
			if (ItemNumLabel != null)
			{
				ItemNumLabel.text = num + "/" + stageConfig.up_need_item_num;
			}
			if (BuyBtn != null)
			{
				BuyBtn.Show(false);
			}
		}
	}

	private void RefreshAttributeTabView()
	{
		RefreshAttr();
		bool flag = RefreshBreakAttributeCells();
		if (!(AttributeTabView != null))
		{
			return;
		}
		if (flag)
		{
			AttributeTabView.Show();
			AttributeTitleNode.Show(false);
			string[] array = new string[2];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = UEGlobal.GetString("COMMON_CULTIVATE_ATTRIBUTE_TAB" + i);
			}
			AttributeTabView.Init(array, OnSelectAttributeCell);
			int defaultSelectedIndex = ((AttributeTabView.CurSelectlIndex != -1) ? AttributeTabView.CurSelectlIndex : 0);
			AttributeTabView.UpdateView(defaultSelectedIndex);
		}
		else
		{
			AttributeTabView.Show(false);
			AttributeTitleNode.Show(true);
			SetAttributeTitleText();
		}
	}

	private void SetAttributeTitleText()
	{
		// Claude: the title label in the prefab has a hardcoded Chinese text and no localization key
		UILabel label = AttributeTitleNode.GetComponentInChildren<UILabel>(true);
		string text = UEGlobal.GetString("COMMON_CULTIVATE_ATTRIBUTE_TAB0");
		if (label != null && !string.IsNullOrEmpty(text) && text != "COMMON_CULTIVATE_ATTRIBUTE_TAB0")
		{
			label.text = text;
		}
	}

	public void RefreshAttr()
	{
		if (mHorInfo == null)
		{
			return;
		}
		if (AttrView != null)
		{
			int cellCount = AttrView.GetCellCount();
			for (int i = 0; i < cellCount; i++)
			{
				DlgHorcruxAttrCell dlgHorcruxAttrCell = AttrView.GetCell(i) as DlgHorcruxAttrCell;
				if (dlgHorcruxAttrCell != null && dlgHorcruxAttrCell.IsOpen)
				{
					int typeIndex = dlgHorcruxAttrCell.GetTypeIndex();
					if (typeIndex >= 0 && typeIndex < mHorInfo.HorcruxStars.Length)
					{
						int attrStar = mHorInfo.HorcruxStars[typeIndex];
						dlgHorcruxAttrCell.SetAttrStar(attrStar);
					}
				}
			}
		}
		if (AttrLst == null || !(PowerLabel != null))
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		for (int j = 0; j < AttrLst.Count; j++)
		{
			num2 = AttrLst[j].attrType;
			if (num2 >= 0 && num2 < mHorInfo.HorcruxStars.Length)
			{
				num += AttrLst[j].fight_power_base + mHorInfo.HorcruxStars[num2] * AttrLst[j].power_each_up;
			}
		}
		for (int k = 0; k < mBreakAttributes.Count; k++)
		{
			num += mBreakAttributes[k].GetFightPower();
		}
		if (num > 0)
		{
			if (PowerNode != null)
			{
				PowerNode.SetActive(true);
			}
			PowerLabel.text = "+" + num;
		}
		else if (PowerNode != null)
		{
			PowerNode.SetActive(false);
		}
	}

	public bool RefreshBreakAttributeCells()
	{
		if (mBreakAttributes != null && BreakAttributeView != null)
		{
			BreakAttributeView.Clear();
			BreakAttributeView.Init(mBreakAttributes.Count, OnCreateBreakAttributeCell);
			BreakAttributeView.UpdateView();
			return mBreakAttributes.Count != 0;
		}
		return false;
	}

	private void OnSelectAttributeCell(DlgGridCell cell, int index)
	{
		if (AttrView != null)
		{
			AttrView.Show(index == 0);
		}
		if (BreakAttributeView != null)
		{
			BreakAttributeView.Show(index == 1);
		}
	}

	public void OnCreateBreakAttributeCell(DlgGridCell cell, int index)
	{
		DlgBreakAttributeCell dlgBreakAttributeCell = cell as DlgBreakAttributeCell;
		if (dlgBreakAttributeCell != null && mBreakAttributes != null)
		{
			dlgBreakAttributeCell.Init(mBreakAttributes[index]);
		}
	}

	protected override void Tick()
	{
		base.Tick();
		uint cnt = (uint)(Time.deltaTime * 1000f);
		if (!mAutoUpgrade || mAutoUpgradeCounter == null || !mAutoUpgradeCounter.IncCounter(cnt))
		{
			return;
		}
		mAutoUpgradeCounter.Reset();
		if (mHorInfo == null || !mHorInfo.CheckUpgrade(true))
		{
			mAutoUpgrade = false;
			if (AutoCheck != null)
			{
				AutoCheck.SetChecked(false, false);
			}
		}
		else
		{
			HorcruxUpgrade();
		}
	}

	public override void OnHide()
	{
		base.OnHide();
		mAutoUpgrade = false;
		if (AutoCheck != null)
		{
			AutoCheck.SetChecked(false, false);
		}
	}

	private void BuyBtnOnClick()
	{
		DlgGeneralItemBuy dlgGeneralItemBuy = UEGlobal.GetUIMan().OpenDialog<DlgGeneralItemBuy>();
		if (dlgGeneralItemBuy != null && mHorInfo != null)
		{
			HORCRUX_STAGE_CONFIG stageConfig = mHorInfo.GetStageConfig();
			if (stageConfig != null)
			{
				dlgGeneralItemBuy.InitData(stageConfig.up_need_item_id);
			}
		}
	}

	private void UpgradeBtnOnClick()
	{
		HorcruxUpgrade();
	}

	private void BreakBuyBtnOnClick()
	{
		DlgGeneralItemBuy dlgGeneralItemBuy = UEGlobal.GetUIMan().OpenDialog<DlgGeneralItemBuy>();
		if (dlgGeneralItemBuy != null && mHorInfo != null)
		{
			HORCRUX_STAGE_CONFIG stageConfig = mHorInfo.GetStageConfig();
			if (stageConfig != null)
			{
				dlgGeneralItemBuy.InitData(stageConfig.break_next_need_item_id);
			}
		}
	}

	private void ItemHoverOnClick()
	{
		HORCRUX_STAGE_CONFIG stageConfig = mHorInfo.GetStageConfig();
		if (stageConfig != null)
		{
			UIUtility.ShowIvtrItemHover(stageConfig.up_need_item_id);
		}
	}

	private void AutoCheckOnClick(bool check)
	{
		mAutoUpgrade = check;
	}

	private void HorcruxUpgrade()
	{
		if (mHorInfo != null && mHorInfo.CheckUpgrade(true))
		{
			UEC2SCmd.HorcruxUpgrade(mHorId);
		}
	}

	private void ActiveBtnOnClick()
	{
		UEC2SCmd.HorcruxActive(mHorId, true);
	}

	private void UnActiveBtnOnClick()
	{
		UEC2SCmd.HorcruxActive(mHorId, false);
	}

	public void HorcruxUpgradeRe(uint horcruxId, int attrIndex)
	{
		if (mHorInfo == null)
		{
			return;
		}
		if (horcruxId == mHorId)
		{
			if (mHorInfo.GetStageType() == UEHostHorcrux.HorcruxStageType.Max)
			{
				RefreshStageInfo();
			}
			RefreshAttr();
			if (AttrView != null)
			{
				int cellCount = AttrView.GetCellCount();
				for (int i = 0; i < cellCount; i++)
				{
					DlgHorcruxAttrCell dlgHorcruxAttrCell = AttrView.GetCell(i) as DlgHorcruxAttrCell;
					if (dlgHorcruxAttrCell != null && dlgHorcruxAttrCell.IsOpen)
					{
						int typeIndex = dlgHorcruxAttrCell.GetTypeIndex();
						if (typeIndex == attrIndex)
						{
							dlgHorcruxAttrCell.PlayEffect();
						}
					}
				}
			}
		}
		RefreshConsumes();
	}
}
