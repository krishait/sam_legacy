using System;
using System.Collections.Generic;
using UnityEngine;

public class DlgAwakeStar : DlgPanel
{
	private class _CppCeiling
	{
		public static bool is_integer_value(float value)
		{
			return (double)Math.Abs(value - (float)(int)value) < 0.001;
		}

		public static int ceiling(float f)
		{
			int num = 0;
			if (!is_integer_value(f))
			{
				return (int)f + 1;
			}
			return (int)f;
		}
	}

	public DlgGridView CurrentStarView;

	public DlgGridView NextStarView;

	public UILabel CurrentRatio;

	public UILabel NextRatio;

	public UILabel CurrentAttack;

	public UILabel NextAttack;

	public UILabel CurrentDefence;

	public UILabel NextDefence;

	public UILabel CurrentHealth;

	public UILabel NextHealth;

	public DlgGridView GridView;

	public DlgButton StarUpBtn;

	private DlgServantShapeCell mServantCell;

	private List<AWAKE_LUCKY_CONFIG.servant> servantList = new List<AWAKE_LUCKY_CONFIG.servant>();

	private List<AWAKE_LUCKY_CONFIG.advance.star_item> starItemList = new List<AWAKE_LUCKY_CONFIG.advance.star_item>();

	public void SetInfo(DlgServantShapeCell servantCell)
	{
		mServantCell = servantCell;
		if (mServantCell == null)
		{
			return;
		}
		UEHostLuckyAwake luckyAwakeMan = UEGlobal.GetHostUser().LuckyAwakeMan;
		if (luckyAwakeMan == null)
		{
			return;
		}
		AwakeInfo thisInfo = luckyAwakeMan.GetAwakeInfoByID((int)mServantCell.AwakeConf.id);
		if (thisInfo == null)
		{
			return;
		}
		AddServantToList();
		if (thisInfo.star >= mServantCell.AwakeConf.advances[thisInfo.advance - 1].star_num)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("LUCKY_STAR_MAX"), DlgTipMan.MessageType.SPECIAL);
			Close();
		}
		if (CurrentStarView != null)
		{
			CurrentStarView.Init(mServantCell.AwakeConf.advances[thisInfo.advance - 1].star_num, (DlgGridCell cell, int index) =>
			{
				if (cell != null)
				{
					Transform cellComponent = cell.GetCellComponent<Transform>(0);
					if (cellComponent != null)
					{
						cellComponent.gameObject.SetActive(thisInfo.star > index);
					}
				}
			});
			CurrentStarView.UpdateView();
		}
		if (NextStarView != null)
		{
			NextStarView.Init(mServantCell.AwakeConf.advances[thisInfo.advance - 1].star_num, (DlgGridCell cell, int index) =>
			{
				if (cell != null)
				{
					Transform cellComponent = cell.GetCellComponent<Transform>(0);
					UITweener component = cellComponent.GetComponent<UITweener>();
					if (cellComponent != null && component != null)
					{
						cellComponent.gameObject.SetActive(thisInfo.star >= index);
						component.enabled = thisInfo.star == index;
						component.ForceResetToEnd();
					}
				}
			});
			NextStarView.UpdateView();
		}
		if (CurrentRatio != null)
		{
			CurrentRatio.text = GetTotalRatio(thisInfo.advance, thisInfo.star) * 100f + "%";
		}
		if (NextRatio != null && thisInfo.star + 1 <= mServantCell.AwakeConf.advances[thisInfo.advance - 1].star_num)
		{
			NextRatio.text = GetTotalRatio(thisInfo.advance, thisInfo.star + 1) * 100f + "%";
		}
		if (CurrentAttack != null && CurrentDefence != null && CurrentHealth != null)
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			float totalRatio = GetTotalRatio(thisInfo.advance, thisInfo.star);
			foreach (AWAKE_LUCKY_CONFIG.servant servant in servantList)
			{
				UEHostServant.ServantItem servantItem = ((UEGlobal.GetHostServant() == null) ? null : UEGlobal.GetHostServant().GetServantItem((uint)servant.id));
				num += servantItem.Attack;
				num2 += servantItem.Defence;
				num3 += servantItem.HP;
			}
			num = _CppCeiling.ceiling((float)num * totalRatio);
			num2 = _CppCeiling.ceiling((float)num2 * totalRatio);
			num3 = _CppCeiling.ceiling((float)num3 * totalRatio);
			CurrentAttack.text = num.ToString();
			CurrentDefence.text = num2.ToString();
			CurrentHealth.text = num3.ToString();
		}
		if (NextAttack != null && NextDefence != null && NextHealth != null)
		{
			int num4 = 0;
			int num5 = 0;
			int num6 = 0;
			float num7 = 0f;
			if (thisInfo.star + 1 <= mServantCell.AwakeConf.advances[thisInfo.advance - 1].star_num)
			{
				num7 = GetTotalRatio(thisInfo.advance, thisInfo.star + 1);
			}
			foreach (AWAKE_LUCKY_CONFIG.servant servant2 in servantList)
			{
				UEHostServant.ServantItem servantItem2 = ((UEGlobal.GetHostServant() == null) ? null : UEGlobal.GetHostServant().GetServantItem((uint)servant2.id));
				num4 += servantItem2.Attack;
				num5 += servantItem2.Defence;
				num6 += servantItem2.HP;
			}
			num4 = _CppCeiling.ceiling((float)num4 * num7);
			num5 = _CppCeiling.ceiling((float)num5 * num7);
			num6 = _CppCeiling.ceiling((float)num6 * num7);
			NextAttack.text = num4.ToString();
			NextDefence.text = num5.ToString();
			NextHealth.text = num6.ToString();
		}
		AddStarItemToList(thisInfo.advance);
		if (GridView != null)
		{
			GridView.Init(starItemList.Count, OnCellCreate, OnCellSelect);
			GridView.UpdateView();
		}
		if (StarUpBtn != null)
		{
			StarUpBtn.SetOnClickCallback(StarUpBtnOnClick);
		}
	}

	private void OnCellCreate(DlgGridCell cell, int index)
	{
		UEIvtrItem ivrtInfo = UEDataUtil.GetIvrtInfo((uint)starItemList[index].id);
		if (ivrtInfo == null)
		{
			return;
		}
		int count = starItemList[index].count;
		int itemNum = UEGlobal.GetHostPackSet().GetItemNum((uint)starItemList[index].id);
		DlgInventoryItem component = cell.GetComponent<DlgInventoryItem>();
		if (component != null)
		{
			component.SetItem(ivrtInfo);
		}
		if (cell._cellComponents.Length > 0)
		{
			UILabel cellComponent = cell.GetCellComponent<UILabel>(0);
			if (cellComponent != null)
			{
				cellComponent.text = itemNum + "/" + count;
				cellComponent.color = ((itemNum < count) ? Color.red : Color.green);
			}
		}
		if (cell._cellComponents.Length > 1)
		{
			DlgButton cellComponent2 = cell.GetCellComponent<DlgButton>(1);
			if (cellComponent2 != null)
			{
				uint ItemId = (uint)starItemList[index].id;
				cellComponent2.SetOnClickCallback(() =>
				{
					DlgGeneralItemBuy dlgGeneralItemBuy = UEGlobal.GetUIMan().OpenDialog<DlgGeneralItemBuy>();
					if (dlgGeneralItemBuy != null && ItemId != 0)
					{
						dlgGeneralItemBuy.InitData(ItemId);
					}
				});
				cellComponent2.Show(itemNum < count);
			}
		}
		if (cell._cellComponents.Length > 2)
		{
			UILabel cellComponent3 = cell.GetCellComponent<UILabel>(2);
			if (cellComponent3 != null)
			{
				cellComponent3.text = count.ToString();
			}
		}
	}

	private void OnCellSelect(DlgGridCell cell, int index)
	{
		uint id = (uint)starItemList[index].id;
		UIUtility.ShowIvtrItemHover(id);
	}

	public void UpdateView()
	{
		SetInfo(mServantCell);
	}

	private void StarUpBtnOnClick()
	{
		if (mServantCell != null && mServantCell.AwakeConf != null)
		{
			UEC2SCmd.AwakeStar((int)mServantCell.AwakeConf.id);
		}
	}

	private float GetTotalRatio(int advance, int star)
	{
		return (float)mServantCell.AwakeConf.advances[advance - 1].percent[star] / 1000f;
	}

	private void AddServantToList()
	{
		servantList.Clear();
		if (!(mServantCell != null) || mServantCell.AwakeConf == null)
		{
			return;
		}
		AWAKE_LUCKY_CONFIG.servant[] servants = mServantCell.AwakeConf.servants;
		foreach (AWAKE_LUCKY_CONFIG.servant servant in servants)
		{
			if (servant.id > 0)
			{
				servantList.Add(servant);
			}
		}
	}

	private void AddStarItemToList(int advanceDegree)
	{
		starItemList.Clear();
		if (!(mServantCell != null) || mServantCell.AwakeConf == null)
		{
			return;
		}
		AWAKE_LUCKY_CONFIG.advance.star_item[] starItems = mServantCell.AwakeConf.advances[advanceDegree - 1].starItems;
		foreach (AWAKE_LUCKY_CONFIG.advance.star_item star_item in starItems)
		{
			if (star_item.id > 0)
			{
				starItemList.Add(star_item);
			}
		}
	}

	public override void Close()
	{
		base.Close();
		DlgAwakeInfo dialog = UEGlobal.GetUIMan().GetDialog<DlgAwakeInfo>();
		if (dialog != null)
		{
			dialog.UpdateView();
		}
	}

	public string GetLuckyName()
	{
		if (mServantCell != null && mServantCell.ShapeConf != null && mServantCell.ShapeConf.name != null)
		{
			return mServantCell.ShapeConf.name;
		}
		return string.Empty;
	}

	public int GetLuckyLevel()
	{
		UEHostLuckyAwake luckyAwakeMan = UEGlobal.GetHostUser().LuckyAwakeMan;
		if (luckyAwakeMan != null && mServantCell != null && mServantCell.AwakeConf != null)
		{
			AwakeInfo awakeInfoByID = luckyAwakeMan.GetAwakeInfoByID((int)mServantCell.AwakeConf.id);
			if (awakeInfoByID != null)
			{
				return awakeInfoByID.advance;
			}
		}
		return 0;
	}

	public override void OnShow()
	{
		base.OnShow();
		if (mServantCell != null)
		{
			SetInfo(mServantCell);
		}
	}
}
