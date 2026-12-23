using System;
using System.Collections.Generic;
using UnityEngine;

public class DlgFightPowerCompareCell : DlgFoldingScrollCell
{
	[Serializable]
	public class FightPowerInfo
	{
		public UILabel TypeLabel;

		public UILabel PowerLabel;

		public UISlider Slider;
	}

	public DlgGridView SubScrollView;

	public FightPowerInfo MyFightPower;

	public FightPowerInfo OtherFightPower;

	public GameObject FoldingFlag;

	public GameObject NotFoldingFlag;

	public GameObject OtherFoldingFlag;

	public GameObject OtherNotFoldingFlag;

	private UIDataFightPowerCompare mData;

	private List<UIDataFightPowerCompare> mDataList = new List<UIDataFightPowerCompare>();

	public void Init(int index, UIDataFightPowerCompare data, List<UIDataFightPowerCompare> subDataList)
	{
		mDataList = subDataList;
		mData = data;
		base.IsHaveChildContent = mDataList != null;
		RefreshUI();
		if (SubScrollView != null)
		{
			int cellCount = ((mDataList != null) ? mDataList.Count : 0);
			SubScrollView.Init(cellCount, OnCreatCell);
			SubScrollView.UpdateView(0);
		}
	}

	public void RefreshUI()
	{
		if (mData != null)
		{
			UEObserveMan.CompareInfo compareInfoByCompareType = UEObserveMan.Get().GetCompareInfoByCompareType((UEObserveMan.FightPowerCompareType)mData.fightPowerType);
			if (compareInfoByCompareType != null)
			{
				SetInfo(MyFightPower, compareInfoByCompareType.MyFightPower, compareInfoByCompareType.OtherFightPower);
				SetInfo(OtherFightPower, compareInfoByCompareType.OtherFightPower, compareInfoByCompareType.MyFightPower);
			}
		}
	}

	public void SetInfo(FightPowerInfo info, int power1, int power2)
	{
		if (info != null)
		{
			float num = ((power1 <= power2) ? ((float)power2) : ((float)power1));
			float value = 0f;
			if (num > 0f)
			{
				value = (float)power1 / num;
			}
			if (info.TypeLabel != null)
			{
				info.TypeLabel.text = mData.name;
			}
			if (info.PowerLabel != null)
			{
				info.PowerLabel.text = power1.ToString();
			}
			if (info.Slider != null)
			{
				info.Slider.value = value;
			}
		}
	}

	public void OnCreatCell(DlgGridCell cell, int index)
	{
		if (cell != null)
		{
			DlgFightPowerCompareCell dlgFightPowerCompareCell = cell as DlgFightPowerCompareCell;
			if (dlgFightPowerCompareCell != null)
			{
				dlgFightPowerCompareCell.Init(index, mDataList[index], null);
			}
		}
	}

	public void SetSelect(bool isSelect)
	{
		if (FoldingFlag != null)
		{
			FoldingFlag.SetActive(!isSelect);
		}
		if (NotFoldingFlag != null)
		{
			NotFoldingFlag.SetActive(isSelect);
		}
		if (OtherFoldingFlag != null)
		{
			OtherFoldingFlag.SetActive(!isSelect);
		}
		if (OtherNotFoldingFlag != null)
		{
			OtherNotFoldingFlag.SetActive(isSelect);
		}
	}
}
