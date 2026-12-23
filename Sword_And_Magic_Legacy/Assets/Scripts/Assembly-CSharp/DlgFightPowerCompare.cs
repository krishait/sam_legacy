using System;
using System.Collections.Generic;
using UnityEngine;

public class DlgFightPowerCompare : DlgPanel
{
	[Serializable]
	public class FightPowerInfo
	{
		public UISprite ProfSp;

		public UILabel NameLabel;

		public UILabel FightPowerCountLabel;
	}

	public DlgFoldingScrollView FightPowerView;

	public FightPowerInfo MyFightPowerInfo;

	public FightPowerInfo OtherFightPowerInfo;

	public GameObject NoFightPowerNode;

	private UEObserveMan mObserveMan;

	private UEHostPlayer mHostPlayer;

	private List<UIDataFightPowerCompare> mLstFightPowerCompare;

	private List<UIDataFightPowerCompare> mXmlRoot = new List<UIDataFightPowerCompare>();

	private Dictionary<int, List<UIDataFightPowerCompare>> mXmlSub = new Dictionary<int, List<UIDataFightPowerCompare>>();

	private int mCurSelectCellIndex;

	public override void OnInit()
	{
		base.OnInit();
		mObserveMan = UEObserveMan.Get();
		mHostPlayer = UEGlobal.GetHostPlayer();
		mLstFightPowerCompare = UIDataUtil.GetLstFightPowerCompare();
		SetInfo();
		int num = 0;
		if (mLstFightPowerCompare != null)
		{
			for (int i = 0; i < mLstFightPowerCompare.Count; i++)
			{
				if (mLstFightPowerCompare[i].type == 1)
				{
					mXmlRoot.Add(mLstFightPowerCompare[i]);
					num++;
				}
				int fromIndex = mLstFightPowerCompare[i].fromIndex;
				if (fromIndex >= 0)
				{
					List<UIDataFightPowerCompare> value;
					if (mXmlSub.TryGetValue(fromIndex, out value))
					{
						value.Add(mLstFightPowerCompare[i]);
						continue;
					}
					mXmlSub[fromIndex] = new List<UIDataFightPowerCompare>();
					mXmlSub[fromIndex].Add(mLstFightPowerCompare[i]);
				}
			}
		}
		if (NoFightPowerNode != null)
		{
			NoFightPowerNode.SetActive(!mObserveMan.HasElsePlayerFightPower());
		}
		if (FightPowerView != null)
		{
			if (mObserveMan.HasElsePlayerFightPower())
			{
				FightPowerView.Show(true);
				FightPowerView.Init(num, OnCreateScrollCell, OnSelectScrollCell);
				FightPowerView.UpdateView(0);
			}
			else
			{
				FightPowerView.Show(false);
			}
		}
	}

	public void OnCreateScrollCell(DlgGridCell cell, int index)
	{
		DlgFightPowerCompareCell dlgFightPowerCompareCell = cell as DlgFightPowerCompareCell;
		if (dlgFightPowerCompareCell != null)
		{
			if (mXmlSub.ContainsKey(index))
			{
				dlgFightPowerCompareCell.Init(index, mXmlRoot[index], mXmlSub[index]);
			}
			else
			{
				dlgFightPowerCompareCell.Init(index, mXmlRoot[index], null);
			}
		}
	}

	public void OnSelectScrollCell(DlgGridCell cell, int index)
	{
		DlgFightPowerCompareCell dlgFightPowerCompareCell = cell as DlgFightPowerCompareCell;
		if (dlgFightPowerCompareCell != null)
		{
			if (dlgFightPowerCompareCell.IsFolding)
			{
				mCurSelectCellIndex = -1;
			}
			else
			{
				mCurSelectCellIndex = index;
			}
		}
		RefreshScrollCell();
	}

	private void RefreshScrollCell()
	{
		if (!(FightPowerView != null))
		{
			return;
		}
		for (int i = 0; i < FightPowerView.GetCellCount(); i++)
		{
			DlgFightPowerCompareCell dlgFightPowerCompareCell = FightPowerView.GetCell(i) as DlgFightPowerCompareCell;
			if (dlgFightPowerCompareCell != null)
			{
				dlgFightPowerCompareCell.SetSelect(mCurSelectCellIndex == i);
			}
		}
	}

	public void SetInfo()
	{
		UEObserveMan.CompareInfo compareInfoByCompareType = UEObserveMan.Get().GetCompareInfoByCompareType(UEObserveMan.FightPowerCompareType.ALL);
		if (compareInfoByCompareType != null)
		{
			if (mHostPlayer != null && MyFightPowerInfo != null)
			{
				SetFightPowerInfo(MyFightPowerInfo, mHostPlayer.Profession, mHostPlayer.Name, compareInfoByCompareType.MyFightPower);
			}
			if (mObserveMan != null && mObserveMan.Demoinfo != null && OtherFightPowerInfo != null)
			{
				SetFightPowerInfo(OtherFightPowerInfo, mObserveMan.Demoinfo.profession, mObserveMan.Name, compareInfoByCompareType.OtherFightPower);
			}
		}
	}

	public void SetFightPowerInfo(FightPowerInfo info, int prof, string name, int fightPower)
	{
		if (info != null)
		{
			if (info.ProfSp != null)
			{
				UEUITools.SetSpriteName(info.ProfSp, UEPlayerUtil.GetProfIcon(prof));
			}
			if (info.NameLabel != null)
			{
				info.NameLabel.text = name;
			}
			if (info.FightPowerCountLabel != null)
			{
				info.FightPowerCountLabel.text = string.Format(UEGlobal.GetString("OBSERVE_FIGHT_POWER_COUNT"), fightPower);
			}
		}
	}
}
