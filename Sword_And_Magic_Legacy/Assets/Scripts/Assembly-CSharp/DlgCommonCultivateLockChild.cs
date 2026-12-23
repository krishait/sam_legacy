using System.Collections.Generic;
using UnityEngine;

public class DlgCommonCultivateLockChild : DlgChild
{
	public DlgSimpleTabView TabView;

	public GameObject ConditionNode;

	public DlgGridView ConditionView;

	public GameObject AttrNode;

	public DlgGridView AttrView;

	public GameObject PowerNode;

	public UILabel PowerLabel;

	public DlgButton UnlockBtn;

	public UILabel DescLabel;

	private UECultivateInfo mCultivateInfo;

	private List<UECultivateUnlockCondition> mUnlockConditionLst;

	private List<UECultivateInfo.CultivateAttr> mAttrLst;

	private List<BreakAttribute> mBreakAttributeLst;

	private List<AddonProp> mAddons;

	public override void OnInit()
	{
		base.OnInit();
		if (UnlockBtn != null)
		{
			UnlockBtn.SetOnClickCallback(UnlockClickHandler);
		}
	}

	public void ResetCultivateInfo(UECultivateInfo info)
	{
		if (info == null)
		{
			return;
		}
		mCultivateInfo = info;
		if (mCultivateInfo != null)
		{
			mUnlockConditionLst = mCultivateInfo.GetUnlockCondition();
			if (mUnlockConditionLst != null)
			{
				if (ConditionView != null)
				{
					ConditionView.Init(mUnlockConditionLst.Count, UnlockConditonCellCreate);
					ConditionView.UpdateView();
				}
				bool isShow = true;
				for (int i = 0; i < mUnlockConditionLst.Count; i++)
				{
					if (!mUnlockConditionLst[i].CanActive())
					{
						isShow = false;
						break;
					}
				}
				if (UnlockBtn != null)
				{
					UnlockBtn.Show(isShow);
				}
			}
			mAttrLst = mCultivateInfo.GetMaxStageAttr();
			mBreakAttributeLst = mCultivateInfo.GetMaxStageBreakAttributes();
			mAddons = new List<AddonProp>();
			List<AddonProp> list = new List<AddonProp>();
			for (int j = 0; j < mAttrLst.Count; j++)
			{
				AddonProp maxAddon = mAttrLst[j].GetMaxAddon();
				if (maxAddon != null)
				{
					list.Add(maxAddon);
				}
			}
			for (int k = 0; k < mBreakAttributeLst.Count; k++)
			{
				List<AddonProp> addons = mBreakAttributeLst[k].Addons;
				if (addons != null)
				{
					list.AddRange(addons);
				}
			}
			mAddons = UEPropUtil.MergeAddons(list);
			if (mAddons != null && AttrView != null)
			{
				AttrView.Init(mAddons.Count, AttrCellCreate);
				AttrView.UpdateView();
			}
			int num = 0;
			for (int l = 0; l < mAttrLst.Count; l++)
			{
				num += mAttrLst[l].GetPower();
			}
			for (int m = 0; m < mBreakAttributeLst.Count; m++)
			{
				num += mBreakAttributeLst[m].GetFightPower();
			}
			if (num > 0)
			{
				if (PowerNode != null)
				{
					PowerNode.SetActive(true);
				}
				if (PowerLabel != null)
				{
					PowerLabel.text = "+" + num;
				}
			}
			else if (PowerNode != null)
			{
				PowerNode.SetActive(false);
			}
		}
		if (TabView != null)
		{
			TabView.Init(TabCellSelect);
			TabView.UpdateView(0);
		}
		if (!(DescLabel != null))
		{
		}
	}

	private void TabCellSelect(DlgGridCell cell, int index)
	{
		if (ConditionNode != null)
		{
			ConditionNode.SetActive(index == 0);
		}
		if (AttrNode != null)
		{
			AttrNode.SetActive(index == 1);
		}
	}

	private void UnlockConditonCellCreate(DlgGridCell cell, int index)
	{
		DlgCommonCultivateConditionCell dlgCommonCultivateConditionCell = cell as DlgCommonCultivateConditionCell;
		if (dlgCommonCultivateConditionCell != null)
		{
			dlgCommonCultivateConditionCell.SetInfo(mUnlockConditionLst[index]);
		}
	}

	private void AttrCellCreate(DlgGridCell cell, int index)
	{
		UILabel cellComponent = cell.GetCellComponent<UILabel>(0);
		UILabel cellComponent2 = cell.GetCellComponent<UILabel>(1);
		if (cellComponent != null)
		{
			cellComponent.text = mAddons[index].GetPropTypeDesc();
		}
		if (cellComponent2 != null)
		{
			cellComponent2.text = mAddons[index].GetValueToString();
		}
	}

	private void UnlockClickHandler()
	{
		bool flag = true;
		if (mUnlockConditionLst != null)
		{
			for (int i = 0; i < mUnlockConditionLst.Count; i++)
			{
				if (!mUnlockConditionLst[i].CanActive())
				{
					flag = false;
					break;
				}
			}
		}
		if (flag)
		{
			uint commonCultivateStorageId = UEGlobal.GetCommonCultivateMan().GetCommonCultivateStorageId(mCultivateInfo.Storage);
			UEC2SCmd.GeneralGrowthOp(UECommonCultivateDef.OpType.UNLOCK, (int)commonCultivateStorageId, (int)mCultivateInfo.CultivateId);
		}
	}
}
