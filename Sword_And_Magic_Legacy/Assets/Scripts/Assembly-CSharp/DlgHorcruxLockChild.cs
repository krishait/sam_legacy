using System.Collections.Generic;
using UnityEngine;

public class DlgHorcruxLockChild : DlgChild
{
	public DlgSimpleTabView TabView;

	public GameObject ConditionNode;

	public DlgGridView ConditionView;

	public GameObject AttrNode;

	public DlgScrollView AttrView;

	public GameObject PowerNode;

	public UILabel PowerLabel;

	public DlgButton UnlockBtn;

	public UILabel DescLabel;

	private UEHostHorcrux mHorMan;

	private uint mCurSelectHorId;

	private List<UnLockCondition> UnlockConditionLst;

	private List<HORCRUX_STAGE_CONFIG.HORCRUX_ATTR_ITEM> AttrLst;

	private List<BreakAttribute> mBreakAttributeLst;

	private List<AddonProp> mAddons;

	public override void Init()
	{
		base.Init();
		mHorMan = UEGlobal.GetHostHorcruxMan();
		if (UnlockBtn != null)
		{
			UnlockBtn.SetOnClickCallback(UnlockClickHandler);
		}
	}

	public void ResetHorcruxInfo(UIDataHorcrux uiData)
	{
		if (uiData == null)
		{
			return;
		}
		mCurSelectHorId = uiData.tid;
		if (mHorMan != null)
		{
			UnlockConditionLst = mHorMan.GetUnlockCondition(mCurSelectHorId);
			if (UnlockConditionLst != null)
			{
				if (ConditionView != null)
				{
					ConditionView.Init(UnlockConditionLst.Count, UnlockConditonCellCreate);
					ConditionView.UpdateView();
				}
				bool isShow = true;
				for (int i = 0; i < UnlockConditionLst.Count; i++)
				{
					if (!UnlockConditionLst[i].CanActive())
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
			HORCRUX_CONFIG horcruxConfig = UEHostHorcrux.GetHorcruxConfig(mCurSelectHorId);
			if (horcruxConfig == null)
			{
				return;
			}
			AttrLst = mHorMan.GetHorcruxAttrInfo(mCurSelectHorId, horcruxConfig.maxStage);
			mBreakAttributeLst = mHorMan.GetBreakAttributes(mCurSelectHorId, horcruxConfig.maxStage);
			mAddons = new List<AddonProp>();
			for (int j = 0; j < mBreakAttributeLst.Count; j++)
			{
				mAddons.AddRange(mBreakAttributeLst[j].Addons);
			}
			int num = 0;
			if (AttrLst != null)
			{
				num += AttrLst.Count;
			}
			if (mAddons != null)
			{
				num += mAddons.Count;
			}
			if (AttrLst != null && AttrView != null)
			{
				AttrView.Init(num, AttrCellCreate);
				AttrView.UpdateView();
			}
			int num2 = 0;
			for (int k = 0; k < AttrLst.Count; k++)
			{
				num2 += AttrLst[k].fight_power_base + AttrLst[k].power_each_up * AttrLst[k].upper_limit;
			}
			for (int l = 0; l < mBreakAttributeLst.Count; l++)
			{
				num2 += mBreakAttributeLst[l].GetFightPower();
			}
			if (num2 > 0)
			{
				if (PowerNode != null)
				{
					PowerNode.SetActive(true);
				}
				if (PowerLabel != null)
				{
					PowerLabel.text = "+" + num2;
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
		if (DescLabel != null)
		{
			DescLabel.text = uiData.desc;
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
		DlgHorcruxCondtionCell dlgHorcruxCondtionCell = cell as DlgHorcruxCondtionCell;
		if (dlgHorcruxCondtionCell != null)
		{
			dlgHorcruxCondtionCell.SetInfo(UnlockConditionLst[index]);
		}
	}

	private void AttrCellCreate(DlgGridCell cell, int index)
	{
		UILabel cellComponent = cell.GetCellComponent<UILabel>(0);
		UILabel cellComponent2 = cell.GetCellComponent<UILabel>(1);
		if (cellComponent != null)
		{
			if (index < AttrLst.Count)
			{
				cellComponent.text = UEGlobal.GetString("MOUNT_ATTR" + (AttrLst[index].attrType + 1));
			}
			else
			{
				cellComponent.text = mAddons[index - AttrLst.Count].GetPropTypeDesc();
			}
		}
		if (cellComponent2 != null)
		{
			if (index < AttrLst.Count)
			{
				cellComponent2.text = "+" + (AttrLst[index].attr_max + AttrLst[index].attr_base);
			}
			else
			{
				cellComponent2.text = mAddons[index - AttrLst.Count].GetValueToString();
			}
		}
	}

	private void UnlockClickHandler()
	{
		bool flag = true;
		if (UnlockConditionLst != null)
		{
			for (int i = 0; i < UnlockConditionLst.Count; i++)
			{
				if (!UnlockConditionLst[i].CanActive())
				{
					flag = false;
					break;
				}
			}
		}
		if (flag)
		{
			UEC2SCmd.HorcruxUnlock(mCurSelectHorId);
		}
	}
}
