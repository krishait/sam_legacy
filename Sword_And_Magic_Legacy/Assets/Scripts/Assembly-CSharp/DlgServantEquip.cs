using System.Collections.Generic;
using System.Text;
using UEEngine;
using UEServantDef;
using UnityEngine;

public class DlgServantEquip : DlgPanel
{
	public enum PanelState
	{
		INFO = 0,
		EQUIP = 1,
		BAG = 2
	}

	public DlgServantCell ServantCell;

	public DlgSimpleGridView ServantEquipView;

	public DlgContainer NormalNode;

	public DlgContainer EquipNode;

	public DlgContainer BagNode;

	public DlgButton BackToInfoBtn;

	public DlgContainer NoSkillNode;

	public DlgContainer SkillNode;

	public UILabel SkillName;

	public UILabel SkillDesc;

	public DlgContainer CantAssistNode;

	public DlgGridView AssistParamView;

	public DlgInventoryItem ServantEquip;

	public DlgButton ServantEquipBtn;

	public DlgGridView SuitView;

	public DlgScrollView NowLevelInfoView;

	public UILabel NowLevelPower;

	public UILabel NowLevelDesc;

	public DlgScrollView NextLevelInfoView;

	public DlgContainer NextLevelPropNode;

	public DlgContainer MaxLevelPropNode;

	public UILabel NextLevelPower;

	public UILabel NextLevelDesc;

	public UILabel UpgradeRatio;

	public UILabel FailurePenalty;

	public DlgContainer UpgradeNode;

	public DlgContainer MaxLevelNode;

	public DlgButton UpgradeBtn;

	public DlgInventoryItem UpgradeMaterialItem;

	public DlgButton UpgradeMaterialBtn;

	public UILabel UpgradeMaterialNum;

	public DlgButton InfoDecomposeBtn;

	public DlgButton DecomposeBtn;

	public DlgCheckBox BlessCheckBox;

	public DlgCheckBox ProtectCheckBox;

	public DlgInventoryItem BlessItem;

	public DlgInventoryItem ProtectItem;

	public DlgButton BlessItemBtn;

	public DlgButton ProtectItemBtn;

	public DlgButton BlessGeneralBuy;

	public DlgButton ProtectGeneralBuy;

	public DlgButton BlessItemSubBtn;

	public DlgButton BlessItemAddBtn;

	public UILabel BlessItemLabel;

	public UILabel ProtectItemLabel;

	public DlgScrollView BagEquipView;

	public UITexture SuitBg;

	public DlgButton GetServantEquipBtn;

	public uint GetServantEquipTid = 4510u;

	public DlgInventoryItem TweenItem;

	public TweenTransform TweenTransform;

	private UEHostServant.ServantItem mServantItem;

	private UEIvtrServantEquip mCurSelectEquip;

	private List<UEHostServant.AssistParam> mAssistParamList;

	private int mCurSelectEquipIndex = -1;

	private int mCurUseBlessItemNum;

	private bool mIsUseBlessItem;

	private bool mIsUseProtectItem;

	private int mEquipSuitNum;

	private UEIvtrItem mBlessItem;

	private UEIvtrItem mProtectItem;

	private List<UEHostServant.ServantEquipSelectInfo> mSelectInfos;

	private UECounter mTickCounter;

	private string mSuitBgPath = "Interface&Atlas&Textures&Texture_BG&Main_MLZB00_Tongyong";

	private LoadTexture mLoadTexture = new LoadTexture();

	private int mAssistParamCount = 4;

	private string mEffectPath = "UI_DianJin_Jin_BaoGuang";

	public override void OnInit()
	{
		base.OnInit();
		UpdateSummonView();
		if (BlessCheckBox != null)
		{
			BlessCheckBox.SetOnCheckCallback(OnCheckBless);
		}
		if (ProtectCheckBox != null)
		{
			ProtectCheckBox.SetOnCheckCallback(OnCheckProtect);
		}
		if (BlessItemAddBtn != null)
		{
			BlessItemAddBtn.SetOnClickCallback(OnClickBlessItemAdd);
			BlessItemAddBtn.SetOnLongPressCallback(OnLongPressBlessItemAdd);
		}
		if (BlessItemSubBtn != null)
		{
			BlessItemSubBtn.SetOnClickCallback(OnClickBlessItemSub);
		}
		if (BackToInfoBtn != null)
		{
			BackToInfoBtn.SetOnClickCallback(OnClickBackToInfo);
		}
		if (UpgradeBtn != null)
		{
			UpgradeBtn.SetOnClickCallback(OnClickUpgrade);
		}
		if (InfoDecomposeBtn != null)
		{
			InfoDecomposeBtn.SetOnClickCallback(OnClickDecompose);
		}
		if (DecomposeBtn != null)
		{
			DecomposeBtn.SetOnClickCallback(OnClickDecompose);
		}
		if (BlessGeneralBuy != null)
		{
			BlessGeneralBuy.SetOnClickCallback(OnClickBlessGeneralBuy);
		}
		if (ProtectGeneralBuy != null)
		{
			ProtectGeneralBuy.SetOnClickCallback(OnClickProtectGeneralBuy);
		}
		if (BlessItemBtn != null)
		{
			BlessItemBtn.SetOnClickCallback(OnClickBlessItemBtn);
		}
		if (ProtectItemBtn != null)
		{
			ProtectItemBtn.SetOnClickCallback(OnClickProtectItemBtn);
		}
		if (UpgradeMaterialBtn != null)
		{
			UpgradeMaterialBtn.SetOnClickCallback(OnClickUpgradeItemBtn);
		}
		if (ServantEquipBtn != null)
		{
			ServantEquipBtn.SetOnClickCallback(OnClickServantEquipBtn);
		}
		if (GetServantEquipBtn != null)
		{
			GetServantEquipBtn.SetOnClickCallback(OnClickGetServantEquipBtn);
		}
		mTickCounter = new UECounter();
		mTickCounter.period = 300u;
	}

	private void OnCheckBless(bool isCheck)
	{
		mIsUseBlessItem = isCheck;
		if (mIsUseBlessItem)
		{
			int maxBlessItemNum = GetMaxBlessItemNum();
			SetBlessItemNum(maxBlessItemNum);
		}
		else
		{
			SetBlessItemNum(0);
		}
		RefreshBlessCheckBox();
	}

	private void OnCheckProtect(bool isCheck)
	{
		if (mCurSelectEquip == null)
		{
			return;
		}
		if (!mCurSelectEquip.HaveFailurePenalty() && isCheck)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("SERVANT_EQUIP_NO_FAILURE_PENALTY"));
		}
		else if (isCheck)
		{
			if (UEGlobal.GetHostPackSet() == null)
			{
				return;
			}
			SERVANT_EQUIP_UPGRADE_CONFIG upgradeConfig = mCurSelectEquip.GetUpgradeConfig();
			if (upgradeConfig == null)
			{
				return;
			}
			SERVANT_EQUIP_UPGRADE_CONFIG.UpgradeInfo curUpgradeInfo = mCurSelectEquip.GetCurUpgradeInfo();
			if (curUpgradeInfo == null)
			{
				return;
			}
			int itemNum = UEGlobal.GetHostPackSet().GetItemNum(upgradeConfig.protect_item_id);
			if (curUpgradeInfo.protect_item_num <= itemNum)
			{
				mIsUseProtectItem = true;
			}
			else
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("SERVANT_EQUIP_NOT_ENOUGH_PROTECT_ITEM"));
				mIsUseProtectItem = false;
			}
		}
		else
		{
			mIsUseProtectItem = false;
		}
		RefreshProtectCheckBox();
	}

	private void OnClickBlessItemAdd()
	{
		SetBlessItemNum(mCurUseBlessItemNum + 1, true);
	}

	private void OnLongPressBlessItemAdd()
	{
		int maxBlessItemNum = GetMaxBlessItemNum();
		SetBlessItemNum(maxBlessItemNum);
	}

	private void OnClickBlessItemSub()
	{
		SetBlessItemNum(mCurUseBlessItemNum - 1, true);
	}

	private void OnClickBackToInfo()
	{
		ChangePanelState(PanelState.INFO);
	}

	private void OnClickUpgrade()
	{
		if (mServantItem != null && mServantItem.CheckCanUpgradeEquip(mCurSelectEquipIndex, true))
		{
			UEC2SCmd.ServantEquipOp(SERVANT_OP_TYPE.UPGRADE, (int)mServantItem.GetID(), mCurSelectEquipIndex, 0, mIsUseProtectItem, mCurUseBlessItemNum);
		}
	}

	private void OnClickDecompose()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgServantEquipDecompose>();
	}

	private void OnClickBlessGeneralBuy()
	{
		if (mCurSelectEquip == null)
		{
			return;
		}
		SERVANT_EQUIP_UPGRADE_BLESS_CONFIG upgradeBlessConfig = mCurSelectEquip.GetUpgradeBlessConfig();
		if (upgradeBlessConfig != null)
		{
			DlgGeneralItemBuy dlgGeneralItemBuy = UEGlobal.GetUIMan().OpenDialog<DlgGeneralItemBuy>();
			if (dlgGeneralItemBuy != null)
			{
				dlgGeneralItemBuy.InitData(upgradeBlessConfig.bless_item_id);
			}
		}
	}

	private void OnClickProtectGeneralBuy()
	{
		if (mCurSelectEquip == null)
		{
			return;
		}
		SERVANT_EQUIP_UPGRADE_CONFIG upgradeConfig = mCurSelectEquip.GetUpgradeConfig();
		if (upgradeConfig != null)
		{
			DlgGeneralItemBuy dlgGeneralItemBuy = UEGlobal.GetUIMan().OpenDialog<DlgGeneralItemBuy>();
			if (dlgGeneralItemBuy != null)
			{
				dlgGeneralItemBuy.InitData(upgradeConfig.protect_item_id);
			}
		}
	}

	private void OnClickBlessItemBtn()
	{
		UIUtility.ShowIvtrItemHover(mBlessItem);
	}

	private void OnClickProtectItemBtn()
	{
		UIUtility.ShowIvtrItemHover(mProtectItem);
	}

	private void OnClickUpgradeItemBtn()
	{
		if (mCurSelectEquip != null)
		{
			SERVANT_EQUIP_UPGRADE_CONFIG upgradeConfig = mCurSelectEquip.GetUpgradeConfig();
			if (upgradeConfig != null)
			{
				UIUtility.ShowIvtrItemHover(upgradeConfig.upgrade_item_id);
			}
		}
	}

	private void OnClickServantEquipBtn()
	{
		if (mCurSelectEquip != null)
		{
			DlgServantEquipHover dlgServantEquipHover = UEGlobal.GetUIMan().OpenDialog<DlgServantEquipHover>();
			if (dlgServantEquipHover != null)
			{
				dlgServantEquipHover.Init(mCurSelectEquip, DlgServantEquipHover.From.Other, -1, mServantItem.GetID());
			}
		}
	}

	private void OnClickGetServantEquipBtn()
	{
		UELogMan.LogError("1111111111");
		UIUtility.ShowIvtrItemHover(GetServantEquipTid);
	}

	public void UpdateView(UEHostServant.ServantItem item)
	{
		mServantItem = item;
		mCurSelectEquipIndex = -1;
		mCurSelectEquip = null;
		if (mServantItem != null)
		{
			if (TweenTransform != null)
			{
				TweenTransform.gameObject.SetActive(false);
			}
			mIsUseBlessItem = false;
			RefreshBlessCheckBox();
			mIsUseProtectItem = false;
			RefreshProtectCheckBox();
			RefreshServantCell();
			RefreshLeftView();
			ChangePanelState(PanelState.INFO);
			CheckRedPoint();
		}
	}

	private void RefreshServantCell()
	{
		if (ServantCell != null)
		{
			ServantCell.Init(mServantItem);
		}
	}

	private void RefreshLeftView(int selectIndex = -1)
	{
		if (ServantEquipView != null)
		{
			ServantEquipView.Init(OnCreateEquipCell, OnSelectEquipCell);
			ServantEquipView.UpdateView(selectIndex);
			ServantEquipView.SetOnLongPressCallback(OnLongPressEquipCell);
		}
		string pathByID = mSuitBgPath;
		if (mServantItem.Equips[0] != null)
		{
			uint suitId = mServantItem.Equips[0].SuitId;
			int num = 0;
			for (int i = 0; i < mServantItem.Equips.Length; i++)
			{
				if (mServantItem.Equips[i] != null && mServantItem.Equips[i].SuitId == suitId)
				{
					num++;
				}
			}
			if (num == mServantItem.Equips.Length)
			{
				SERVANT_EQUIP_SUIT_CONFIG servantEquipSuitConfig = UEDataUtil.GetServantEquipSuitConfig(suitId);
				if (servantEquipSuitConfig != null && UEGlobal.GetDataMan() != null)
				{
					pathByID = UEGlobal.GetDataMan().GetPathByID(servantEquipSuitConfig.suit_active_bg_path);
				}
			}
		}
		if (mLoadTexture.Path != pathByID)
		{
			mLoadTexture.Path = pathByID;
			mLoadTexture.TargetTexture = SuitBg;
			mLoadTexture.Load();
		}
	}

	private void OnCreateEquipCell(DlgGridCell cell, int index)
	{
		DlgServantEquipCell dlgServantEquipCell = cell as DlgServantEquipCell;
		if (dlgServantEquipCell != null)
		{
			if (mServantItem.GetInitAssistSkill() != null)
			{
				dlgServantEquipCell.SetItem(mServantItem.Equips[index], index);
				dlgServantEquipCell.SetUnlayHandler(UnlayHandler);
			}
			else
			{
				dlgServantEquipCell.SetLock();
			}
		}
	}

	private void OnSelectEquipCell(DlgGridCell cell, int index)
	{
		DlgServantEquipCell dlgServantEquipCell = cell as DlgServantEquipCell;
		if (dlgServantEquipCell == null)
		{
			return;
		}
		if (dlgServantEquipCell.GetLock())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("SERVANT_EQUIP_CANT_EQUIP"));
			return;
		}
		mCurSelectEquipIndex = index;
		if (mServantItem != null && index <= mServantItem.Equips.Length)
		{
			mCurSelectEquip = mServantItem.Equips[index];
		}
		else
		{
			mCurSelectEquip = null;
			ChangePanelState(PanelState.INFO);
		}
		if (mCurSelectEquip == null)
		{
			ChangePanelState(PanelState.BAG);
		}
		else
		{
			ChangePanelState(PanelState.EQUIP);
		}
	}

	private void OnLongPressEquipCell(DlgGridCell cell, int index)
	{
		if (mServantItem != null && mServantItem.Equips != null && mServantItem.Equips[index] != null)
		{
			DlgServantEquipHover dlgServantEquipHover = UEGlobal.GetUIMan().OpenDialog<DlgServantEquipHover>();
			if (dlgServantEquipHover != null)
			{
				dlgServantEquipHover.Init(mServantItem.Equips[index], DlgServantEquipHover.From.Other, -1, mServantItem.GetID());
			}
		}
	}

	private void UnlayHandler(int slot)
	{
		UEC2SCmd.ServantEquipOp(SERVANT_OP_TYPE.UNLAY, (int)mServantItem.GetID(), slot, 0);
	}

	public void ChangePanelState(PanelState state)
	{
		ShowView(state);
		switch (state)
		{
		case PanelState.INFO:
			mCurSelectEquipIndex = -1;
			mCurSelectEquip = null;
			RefreshNormalView();
			break;
		case PanelState.EQUIP:
			RefreshEquipView();
			break;
		case PanelState.BAG:
			RefreshBagView();
			break;
		}
	}

	private void ShowView(PanelState state)
	{
		if (NormalNode != null)
		{
			NormalNode.Show(state == PanelState.INFO);
		}
		if (EquipNode != null)
		{
			EquipNode.Show(state == PanelState.EQUIP);
		}
		if (BagNode != null)
		{
			BagNode.Show(state == PanelState.BAG);
		}
	}

	private void RefreshNormalView()
	{
		if (mServantItem == null)
		{
			return;
		}
		bool flag = mServantItem.GetInitAssistSkill() != null;
		if (NoSkillNode != null)
		{
			NoSkillNode.Show(!flag);
		}
		if (SkillNode != null)
		{
			SkillNode.Show(flag);
		}
		if (!flag)
		{
			return;
		}
		DlgDemoNPC dialog = GetDialog<DlgDemoNPC>();
		if (dialog != null)
		{
			List<UIDataServantItem> lstServantItem = UIDataUtil.GetLstServantItem();
			for (int i = 0; i < lstServantItem.Count; i++)
			{
				if (lstServantItem[i].tid == mServantItem.BaseConf.id)
				{
					dialog.SetOffset(new Vector3(0f, lstServantItem[i].yOffset, 0f));
					break;
				}
			}
			if (UEGlobal.CanLoadUIModel(UEConfig.UIModelID.NPC_SERVANT_INFO))
			{
				dialog.LoadDemoNpc(mServantItem.BaseConf.model_path);
				dialog.SetScale(mServantItem.BaseConf.model_scale);
			}
		}
		string useDesc = string.Empty;
		string empty = string.Empty;
		if (UEGlobal.GetHostServant() != null)
		{
			UEHostServant.SERVANT_SKILL servantAssistSkill = UEGlobal.GetHostServant().GetServantAssistSkill(mServantItem.GetID());
			if (servantAssistSkill != null)
			{
				string compDesc;
				UEServantUitl.GetDesc((int)servantAssistSkill.SkillID, servantAssistSkill.GetSkillLevel(), out useDesc, out compDesc, out empty);
			}
		}
		if (SkillName != null)
		{
			SkillName.text = empty;
		}
		if (SkillDesc != null)
		{
			SkillDesc.text = useDesc;
		}
		if (CantAssistNode != null)
		{
			CantAssistNode.Show(!mServantItem.CanAssist());
		}
		if (AssistParamView != null)
		{
			AssistParamView.Show(mServantItem.CanAssist());
			if (mServantItem.CanAssist())
			{
				mAssistParamList = mServantItem.GetAssistParam();
				AssistParamView.Init(mAssistParamCount, OnCreateAssistParamCell);
				AssistParamView.UpdateView();
			}
		}
	}

	private void OnCreateAssistParamCell(DlgGridCell cell, int index)
	{
		UILabel cellComponent = cell.GetCellComponent<UILabel>(0);
		if (!(cellComponent != null))
		{
			return;
		}
		UEIvtrServantEquip.ServantAddon servantAddon = new UEIvtrServantEquip.ServantAddon();
		servantAddon.Type = index + 1;
		for (int i = 0; i < mAssistParamList.Count; i++)
		{
			if (mAssistParamList[i].ParamType == (ServantAssistParamType)servantAddon.Type)
			{
				servantAddon = mAssistParamList[i].Addon;
				break;
			}
		}
		cellComponent.text = servantAddon.GetDesc();
	}

	private void RefreshEquipView()
	{
		if (mCurSelectEquip != null)
		{
			if (ServantEquip != null)
			{
				ServantEquip.SetItem(mCurSelectEquip);
			}
			RefreshAddonView();
			RefreshMaterialView();
		}
	}

	private void RefreshBagView()
	{
		UEHostServant hostServant = UEGlobal.GetHostServant();
		if (hostServant != null)
		{
			mSelectInfos = hostServant.GetHostServantEquip(false, (ServantEquipMask)mCurSelectEquipIndex);
			if (BagEquipView != null)
			{
				BagEquipView.Init(mSelectInfos.Count, OnCreateBagEquipCell, OnSelectBagEquipCell);
				BagEquipView.SetOnLongPressCallback(EquipCellLongPress);
				BagEquipView.UpdateView();
			}
			if (GetServantEquipBtn != null)
			{
				GetServantEquipBtn.Show(mSelectInfos.Count == 0);
			}
		}
	}

	private void OnCreateBagEquipCell(DlgGridCell cell, int index)
	{
		DlgServantBagCell dlgServantBagCell = cell as DlgServantBagCell;
		if (dlgServantBagCell != null)
		{
			dlgServantBagCell.SetItem(mSelectInfos[index]);
		}
	}

	private void OnSelectBagEquipCell(DlgGridCell cell, int index)
	{
		if (mServantItem != null && mSelectInfos != null && mSelectInfos[index] != null)
		{
			UEC2SCmd.ServantEquipOp(SERVANT_OP_TYPE.INLAY, (int)mServantItem.GetID(), mCurSelectEquipIndex, (ushort)mSelectInfos[index].Index);
		}
	}

	private void EquipCellLongPress(DlgGridCell cell, int index)
	{
		if (index >= 0 && index < mSelectInfos.Count)
		{
			UIUtility.ShowIvtrItemHover(mSelectInfos[index].ServantEquip);
		}
	}

	private void RefreshAddonView()
	{
		if (mCurSelectEquip == null || mServantItem == null)
		{
			return;
		}
		bool flag = mCurSelectEquip.IsMaxLevel();
		if (NextLevelPropNode != null)
		{
			NextLevelPropNode.Show(!flag);
		}
		if (MaxLevelPropNode != null)
		{
			MaxLevelPropNode.Show(flag);
		}
		if (NowLevelInfoView != null)
		{
			NowLevelInfoView.Init(1, OnCreateNowLevelInfoCell);
			NowLevelInfoView.UpdateView();
		}
		if (NowLevelPower != null)
		{
			NowLevelPower.text = string.Format(UEGlobal.GetString("SERVANT_EQUIP_POWER"), mCurSelectEquip.GetPower());
		}
		if (NowLevelDesc != null)
		{
			NowLevelDesc.text = mCurSelectEquip.GetAddonDesc();
		}
		if (NextLevelInfoView != null)
		{
			NextLevelInfoView.Init(1, OnCreateNextLevelInfoCell);
			NextLevelInfoView.UpdateView();
		}
		if (NextLevelPower != null)
		{
			NextLevelPower.text = string.Format(UEGlobal.GetString("SERVANT_EQUIP_POWER"), mCurSelectEquip.GetNextLevelPower());
		}
		if (NextLevelDesc != null)
		{
			NextLevelDesc.text = mCurSelectEquip.GetNextLevelAddonDesc();
		}
		uint suitId = mCurSelectEquip.SuitId;
		mEquipSuitNum = 0;
		for (int i = 0; i < mServantItem.Equips.Length; i++)
		{
			if (mServantItem.Equips[i] != null && mServantItem.Equips[i].SuitId == suitId)
			{
				mEquipSuitNum++;
			}
		}
		if (SuitView != null)
		{
			int cellCount = ((mCurSelectEquip.SuitAddons != null) ? mCurSelectEquip.SuitAddons.Count : 0);
			SuitView.Init(cellCount, OnCreateSuitCell);
			SuitView.UpdateView();
		}
	}

	private void OnCreateNowLevelInfoCell(DlgGridCell cell, int index)
	{
		if (mCurSelectEquip != null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Format(UEGlobal.GetString("SERVANT_EQUIP_POWER"), mCurSelectEquip.GetPower()));
			stringBuilder.AppendLine();
			stringBuilder.Append(mCurSelectEquip.GetAddonDesc());
			UILabel cellComponent = cell.GetCellComponent<UILabel>(0);
			if (cellComponent != null)
			{
				cellComponent.text = stringBuilder.ToString();
			}
		}
	}

	private void OnCreateNextLevelInfoCell(DlgGridCell cell, int index)
	{
		if (mCurSelectEquip != null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Format(UEGlobal.GetString("SERVANT_EQUIP_POWER"), mCurSelectEquip.GetNextLevelPower()));
			stringBuilder.AppendLine();
			stringBuilder.Append(mCurSelectEquip.GetNextLevelAddonDesc());
			UILabel cellComponent = cell.GetCellComponent<UILabel>(0);
			if (cellComponent != null)
			{
				cellComponent.text = stringBuilder.ToString();
			}
		}
	}

	private void OnCreateSuitCell(DlgGridCell cell, int index)
	{
		if (mCurSelectEquip != null && mCurSelectEquip.SuitAddons[index] != null)
		{
			int activeNeedNum = mCurSelectEquip.SuitAddons[index].ActiveNeedNum;
			cell.SetGray(mEquipSuitNum < activeNeedNum);
			UILabel cellComponent = cell.GetCellComponent<UILabel>(0);
			if (cellComponent != null)
			{
				cellComponent.text = ((mEquipSuitNum < activeNeedNum) ? (mEquipSuitNum + "/" + activeNeedNum) : (activeNeedNum + "/" + activeNeedNum));
				cellComponent.color = ((mEquipSuitNum < activeNeedNum) ? Color.red : Color.white);
			}
			UILabel cellComponent2 = cell.GetCellComponent<UILabel>(1);
			if (cellComponent2 != null)
			{
				cellComponent2.text = mCurSelectEquip.SuitAddons[index].GetDesc();
			}
		}
	}

	private void RefreshMaterialView()
	{
		if (mCurSelectEquip == null || UEGlobal.GetHostPackSet() == null)
		{
			return;
		}
		SERVANT_EQUIP_UPGRADE_CONFIG upgradeConfig = mCurSelectEquip.GetUpgradeConfig();
		if (upgradeConfig == null)
		{
			return;
		}
		SERVANT_EQUIP_UPGRADE_BLESS_CONFIG upgradeBlessConfig = mCurSelectEquip.GetUpgradeBlessConfig();
		if (upgradeBlessConfig == null)
		{
			return;
		}
		SERVANT_EQUIP_UPGRADE_CONFIG.UpgradeInfo curUpgradeInfo = mCurSelectEquip.GetCurUpgradeInfo();
		if (curUpgradeInfo == null)
		{
			return;
		}
		mBlessItem = UEIvtrItem.CreateItem(upgradeBlessConfig.bless_item_id, 0u, 1);
		mProtectItem = UEIvtrItem.CreateItem(upgradeConfig.protect_item_id, 0u, 1);
		if (BlessItem != null)
		{
			BlessItem.SetItem(mBlessItem);
		}
		if (ProtectItem != null)
		{
			ProtectItem.SetItem(mProtectItem);
		}
		bool flag = mCurSelectEquip.IsMaxLevel();
		if (MaxLevelNode != null)
		{
			MaxLevelNode.Show(flag);
		}
		if (UpgradeNode != null)
		{
			UpgradeNode.Show(!flag);
		}
		if (UpgradeMaterialItem != null)
		{
			int num = 0;
			for (IVTR_TYPE iVTR_TYPE = IVTR_TYPE.IVTR_NORMAL_PACK; iVTR_TYPE < IVTR_TYPE.IVTR_NUMBER; iVTR_TYPE++)
			{
				if (iVTR_TYPE == IVTR_TYPE.IVTR_EQUIPMENT)
				{
					continue;
				}
				UEInventory hostPack = UEGlobal.GetHostPack(iVTR_TYPE);
				if (hostPack == null)
				{
					continue;
				}
				for (int i = 0; i < hostPack.GetSize(); i++)
				{
					UEIvtrItem item = hostPack.GetItem(i);
					if (item != null && item.Tid == upgradeConfig.upgrade_item_id && item.GetReinforceLv() == 0)
					{
						num++;
					}
				}
			}
			UpgradeMaterialItem.SetItem(upgradeConfig.upgrade_item_id);
			if (UpgradeMaterialItem._countLabel != null)
			{
				UpgradeMaterialItem._countLabel.text = num + "/" + curUpgradeInfo.upgrade_item_num;
				UpgradeMaterialItem._countLabel.color = ((num < curUpgradeInfo.upgrade_item_num) ? Color.red : Color.white);
			}
		}
		if (UpgradeMaterialNum != null)
		{
			UpgradeMaterialNum.text = curUpgradeInfo.upgrade_item_num.ToString();
		}
		int itemNum = UEGlobal.GetHostPackSet().GetItemNum(upgradeConfig.protect_item_id);
		if (ProtectItemLabel != null)
		{
			ProtectItemLabel.text = itemNum + "/" + curUpgradeInfo.protect_item_num;
			ProtectItemLabel.color = ((curUpgradeInfo.protect_item_num > itemNum) ? Color.red : Color.white);
		}
		RefreshBlessItemNum();
		if (curUpgradeInfo.protect_item_num > itemNum || !mCurSelectEquip.HaveFailurePenalty())
		{
			mIsUseProtectItem = false;
		}
		RefreshBlessCheckBox();
		RefreshProtectCheckBox();
	}

	private void RefreshBlessItemNum()
	{
		if (!mIsUseBlessItem)
		{
			SetBlessItemNum(0);
		}
		else
		{
			SetBlessItemNum(GetMaxBlessItemNum());
		}
	}

	private void SetBlessItemNum(int num, bool showNotify = false)
	{
		if (mCurSelectEquip == null || UEGlobal.GetHostPackSet() == null)
		{
			return;
		}
		SERVANT_EQUIP_UPGRADE_BLESS_CONFIG upgradeBlessConfig = mCurSelectEquip.GetUpgradeBlessConfig();
		if (upgradeBlessConfig == null)
		{
			return;
		}
		int fullRatioBlessItemNum = GetFullRatioBlessItemNum();
		int itemNum = UEGlobal.GetHostPackSet().GetItemNum(upgradeBlessConfig.bless_item_id);
		int num2 = ((itemNum <= upgradeBlessConfig.bless_item_use_max) ? itemNum : upgradeBlessConfig.bless_item_use_max);
		if (showNotify)
		{
			if (num > upgradeBlessConfig.bless_item_use_max)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("SERVANT_EQUIP_UPGRADE_USE_MAX"));
			}
			else if (num > fullRatioBlessItemNum)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("SERVANT_EQUIP_UPGRADE_RATIO_FULL"));
			}
			else if (num > itemNum)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("SERVANT_EQUIP_UPGRADE_CANNOT_USE_MORE"));
			}
		}
		num = Mathf.Clamp(num, 0, fullRatioBlessItemNum);
		num = Mathf.Clamp(num, 0, itemNum);
		mCurUseBlessItemNum = num;
		if (mCurUseBlessItemNum <= 0)
		{
			if (mIsUseBlessItem)
			{
				mIsUseBlessItem = false;
			}
			RefreshBlessCheckBox();
		}
		if (mCurUseBlessItemNum > 0 && !mIsUseBlessItem)
		{
			if (!mIsUseBlessItem)
			{
				mIsUseBlessItem = true;
			}
			RefreshBlessCheckBox();
		}
		if (BlessItemLabel != null)
		{
			BlessItemLabel.text = mCurUseBlessItemNum.ToString();
		}
		RefreshUpgradeRatio();
	}

	private int GetMaxBlessItemNum()
	{
		if (mCurSelectEquip == null)
		{
			return 0;
		}
		SERVANT_EQUIP_UPGRADE_BLESS_CONFIG upgradeBlessConfig = mCurSelectEquip.GetUpgradeBlessConfig();
		if (upgradeBlessConfig == null)
		{
			return 0;
		}
		if (UEGlobal.GetHostPackSet() == null)
		{
			return 0;
		}
		int fullRatioBlessItemNum = GetFullRatioBlessItemNum();
		int itemNum = UEGlobal.GetHostPackSet().GetItemNum(upgradeBlessConfig.bless_item_id);
		if (itemNum < fullRatioBlessItemNum)
		{
			return itemNum;
		}
		return fullRatioBlessItemNum;
	}

	private int GetFullRatioBlessItemNum()
	{
		if (mCurSelectEquip == null)
		{
			return 0;
		}
		SERVANT_EQUIP_UPGRADE_BLESS_CONFIG upgradeBlessConfig = mCurSelectEquip.GetUpgradeBlessConfig();
		if (upgradeBlessConfig == null)
		{
			return 0;
		}
		SERVANT_EQUIP_UPGRADE_CONFIG.UpgradeInfo curUpgradeInfo = mCurSelectEquip.GetCurUpgradeInfo();
		if (curUpgradeInfo == null)
		{
			return 0;
		}
		float ratio = curUpgradeInfo.ratio;
		int result = 0;
		if (ratio < 1f)
		{
			for (int i = 1; i <= upgradeBlessConfig.bless_item_use_max; i++)
			{
				result = i;
				if ((double)(ratio + upgradeBlessConfig.add_success_ratio[i - 1]) >= 0.999)
				{
					break;
				}
			}
		}
		return result;
	}

	private void RefreshBlessCheckBox()
	{
		if (BlessCheckBox != null)
		{
			BlessCheckBox.SetChecked(mIsUseBlessItem, false);
		}
	}

	private void RefreshProtectCheckBox()
	{
		if (ProtectCheckBox != null)
		{
			ProtectCheckBox.SetChecked(mIsUseProtectItem, false);
		}
		RefreshFailurePenalty();
	}

	private void RefreshUpgradeRatio()
	{
		if (!(UpgradeRatio != null))
		{
			return;
		}
		if (mCurSelectEquip != null)
		{
			if (mCurSelectEquip.IsMaxLevel())
			{
				UpgradeRatio.text = string.Empty;
				return;
			}
			float upgradeRatio = GetUpgradeRatio();
			UpgradeRatio.text = string.Format(UEGlobal.GetString("SERVANT_EQUIP_UPGRADE_RATIO"), (upgradeRatio * 100f).ToString("0.##"));
		}
		else
		{
			UpgradeRatio.text = string.Empty;
		}
	}

	private void RefreshFailurePenalty()
	{
		string text = string.Empty;
		if (mCurSelectEquip != null)
		{
			text = ((!mCurSelectEquip.HaveFailurePenalty() || mIsUseProtectItem) ? UEGlobal.GetString("SERVANT_EQUIP_NO_PENALTY") : ((!mCurSelectEquip.IsMaxLevel()) ? UEGlobal.GetString("SERVANT_EQUIP_PENALTY") : string.Empty));
		}
		if (FailurePenalty != null)
		{
			FailurePenalty.text = text;
		}
	}

	private float GetUpgradeRatio()
	{
		if (mCurSelectEquip == null)
		{
			return 0f;
		}
		SERVANT_EQUIP_UPGRADE_CONFIG upgradeConfig = mCurSelectEquip.GetUpgradeConfig();
		if (upgradeConfig == null)
		{
			return 0f;
		}
		SERVANT_EQUIP_UPGRADE_BLESS_CONFIG upgradeBlessConfig = mCurSelectEquip.GetUpgradeBlessConfig();
		if (upgradeBlessConfig == null)
		{
			return 0f;
		}
		SERVANT_EQUIP_UPGRADE_CONFIG.UpgradeInfo curUpgradeInfo = mCurSelectEquip.GetCurUpgradeInfo();
		if (curUpgradeInfo == null)
		{
			return 0f;
		}
		float num = 0f;
		num += curUpgradeInfo.ratio;
		if (mIsUseBlessItem && mCurUseBlessItemNum > 0 && mCurUseBlessItemNum <= upgradeBlessConfig.add_success_ratio.Length)
		{
			num += upgradeBlessConfig.add_success_ratio[mCurUseBlessItemNum - 1];
		}
		return Mathf.Clamp(num, 0f, 1f);
	}

	public void UpdateSummonView()
	{
		DlgServantSummonSlot dialog = GetDialog<DlgServantSummonSlot>();
		if (dialog != null)
		{
			dialog.UpdateView();
			dialog.SelectFirstServant();
		}
	}

	public void UpgradeRe(int servantID, int equipMask, bool success)
	{
		if (servantID != mServantItem.GetID())
		{
			return;
		}
		RefreshServantCell();
		if (equipMask != mCurSelectEquipIndex)
		{
			return;
		}
		if (success)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("SERVANT_EQUIP_UPGRADE_SUCCESS"), DlgTipMan.MessageType.SUCCES);
			UEGlobal.AddUIEffect(mEffectPath, ServantEquipView.GetCell(mCurSelectEquipIndex).transform);
		}
		else
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("SERVANT_EQUIP_UPGRADE_FAIL"));
		}
		if (mCurSelectEquip != null && UEGlobal.GetHostPackSet() != null)
		{
			SERVANT_EQUIP_UPGRADE_BLESS_CONFIG upgradeBlessConfig = mCurSelectEquip.GetUpgradeBlessConfig();
			if (upgradeBlessConfig != null)
			{
				int fullRatioBlessItemNum = GetFullRatioBlessItemNum();
				int itemNum = UEGlobal.GetHostPackSet().GetItemNum(upgradeBlessConfig.bless_item_id);
				if (itemNum < fullRatioBlessItemNum)
				{
					if (mIsUseBlessItem)
					{
						UEGlobal.ShowNotify(UEGlobal.GetString("SERVANT_EQUIP_NOT_ENOUGH_BLESS_ITEM"));
					}
					SetBlessItemNum(0);
				}
			}
		}
		RefreshLeftView(mCurSelectEquipIndex);
	}

	public void InlayRe(int servantID, int equipMask, int packIndex)
	{
		if (servantID != mServantItem.GetID())
		{
			return;
		}
		RefreshServantCell();
		if (equipMask != mCurSelectEquipIndex)
		{
			return;
		}
		if (mSelectInfos != null && TweenTransform != null && BagEquipView != null && ServantEquipView != null)
		{
			for (int i = 0; i < mSelectInfos.Count; i++)
			{
				if (mSelectInfos[i] != null && mSelectInfos[i].Index == packIndex)
				{
					if (TweenItem != null)
					{
						TweenItem.SetItem(mSelectInfos[i].ServantEquip);
					}
					TweenTransform.from = BagEquipView.GetCell(i).transform;
					TweenTransform.to = ServantEquipView.GetCell(mCurSelectEquipIndex).transform;
					TweenTransform.gameObject.SetActive(true);
					TweenTransform.onFinished.Clear();
					TweenTransform.onFinished.Add(new EventDelegate(TweenFinish));
					TweenTransform.ResetToBeginning();
					TweenTransform.PlayForward();
					return;
				}
			}
		}
		TweenFinish();
	}

	public void UnlayRe(int servantID, int equipMask)
	{
		if (servantID == mServantItem.GetID())
		{
			RefreshServantCell();
			RefreshLeftView(mCurSelectEquipIndex);
			if (mCurSelectEquipIndex == -1)
			{
				ChangePanelState(PanelState.INFO);
			}
		}
	}

	private void TweenFinish()
	{
		if (TweenTransform != null)
		{
			TweenTransform.gameObject.SetActive(false);
		}
		RefreshLeftView(mCurSelectEquipIndex);
	}

	protected override void Tick()
	{
		base.Tick();
		if (mTickCounter != null)
		{
			mTickCounter.IncCounter((uint)(Time.deltaTime * 1000f));
			if (mTickCounter.IsFull())
			{
				mTickCounter.Reset();
				CheckRedPoint();
			}
		}
	}

	private void CheckRedPoint()
	{
		if (ServantEquipView == null || mServantItem == null)
		{
			return;
		}
		for (int i = 0; i < mServantItem.Equips.Length; i++)
		{
			DlgGridCell cell = ServantEquipView.GetCell(i);
			if (cell != null)
			{
				bool isShow = false;
				if (mServantItem.CheckCanUpgradeEquip(i) || mServantItem.CheckCanInlay(i))
				{
					isShow = true;
				}
				cell.ShowRedPoint(isShow);
			}
		}
		if (mCurSelectEquip != null)
		{
			bool isShow2 = false;
			if (mServantItem.CheckCanUpgradeEquip(mCurSelectEquipIndex))
			{
				isShow2 = true;
			}
			UpgradeBtn.ShowRedPoint(isShow2);
		}
	}

	public void DecomposeRe()
	{
		RefreshMaterialView();
	}

	public void RefreshBagInfo()
	{
		if (!(BagEquipView != null))
		{
			return;
		}
		for (int i = 0; i < BagEquipView.GetCellCount(); i++)
		{
			DlgServantBagCell dlgServantBagCell = BagEquipView.GetCell(i) as DlgServantBagCell;
			if (dlgServantBagCell != null)
			{
				dlgServantBagCell.Refresh();
			}
		}
	}

	public override void OperateCall(string str)
	{
		base.OperateCall(str);
		int num = int.Parse(str);
		if (!(ServantEquipView == null) && num >= 0 && num < ServantEquipView.GetCellCount())
		{
			ServantEquipView.SelectCell(num);
		}
	}
}
