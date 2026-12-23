using System.Collections.Generic;
using UnityEngine;

public class DlgAwakeAdvance : DlgPanel
{
	public UISprite CurrentAdvanceIcon;

	public UISprite NextAdvanceIcon;

	public UILabel CurrentAdvanceName;

	public UILabel NextAdvanceName;

	public UILabel CurrentSkillDesc;

	public UILabel NextSkillDesc;

	public DlgButton AdvanceBtn;

	public DlgGridView GridView;

	public DlgServantShapeCell mServantCell;

	private List<AWAKE_LUCKY_CONFIG.servant> servantList = new List<AWAKE_LUCKY_CONFIG.servant>();

	private List<AWAKE_LUCKY_CONFIG.advance.advance_item> advanceItemList = new List<AWAKE_LUCKY_CONFIG.advance.advance_item>();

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
		AwakeInfo awakeInfoByID = luckyAwakeMan.GetAwakeInfoByID((int)mServantCell.AwakeConf.id);
		if (awakeInfoByID != null)
		{
			if (awakeInfoByID.advance >= mServantCell.AwakeConf.advance_num)
			{
				Close();
			}
			AddServantToList();
			if (CurrentAdvanceIcon != null)
			{
				string luckyLevelIconNameByLevel = UEHostLuckyAwake.GetLuckyLevelIconNameByLevel(awakeInfoByID.advance);
				UEUITools.SetSpriteName(CurrentAdvanceIcon, luckyLevelIconNameByLevel);
			}
			if (NextAdvanceIcon != null && awakeInfoByID.advance <= mServantCell.AwakeConf.advance_num)
			{
				string luckyLevelIconNameByLevel2 = UEHostLuckyAwake.GetLuckyLevelIconNameByLevel(awakeInfoByID.advance + 1);
				UEUITools.SetSpriteName(NextAdvanceIcon, luckyLevelIconNameByLevel2);
			}
			if (CurrentAdvanceName != null)
			{
				string luckyLevelNameByLevel = UEHostLuckyAwake.GetLuckyLevelNameByLevel(awakeInfoByID.advance);
				CurrentAdvanceName.text = luckyLevelNameByLevel;
			}
			if (NextAdvanceName != null)
			{
				string luckyLevelNameByLevel2 = UEHostLuckyAwake.GetLuckyLevelNameByLevel(awakeInfoByID.advance + 1);
				NextAdvanceName.text = luckyLevelNameByLevel2;
			}
			if (CurrentSkillDesc != null)
			{
				string useDesc;
				string compDesc;
				string text;
				UEServantUitl.GetDesc(mServantCell.AwakeConf.advance_skill_id, awakeInfoByID.advance, out useDesc, out compDesc, out text);
				CurrentSkillDesc.text = useDesc.Replace("Color", "FF0000");
			}
			if (NextSkillDesc != null)
			{
				string useDesc2;
				string compDesc2;
				string text2;
				UEServantUitl.GetDesc(mServantCell.AwakeConf.advance_skill_id, awakeInfoByID.advance + 1, out useDesc2, out compDesc2, out text2);
				NextSkillDesc.text = useDesc2.Replace("Color", "00FF00");
			}
			AddAdvanceItemToList(awakeInfoByID.advance);
			if (GridView != null)
			{
				GridView.Init(advanceItemList.Count, OnCellCreate, OnCellSelect);
				GridView.UpdateView();
			}
			if (AdvanceBtn != null)
			{
				AdvanceBtn.SetOnClickCallback(AdvanceBtnOnClick);
			}
		}
	}

	public void UpdateView()
	{
		SetInfo(mServantCell);
	}

	private void AdvanceBtnOnClick()
	{
		if (mServantCell != null && mServantCell.AwakeConf != null)
		{
			UEC2SCmd.AwakeAdvance((int)mServantCell.AwakeConf.id);
		}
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

	private void AddAdvanceItemToList(int advanceDegree)
	{
		advanceItemList.Clear();
		if (!(mServantCell != null) || mServantCell.AwakeConf == null)
		{
			return;
		}
		AWAKE_LUCKY_CONFIG.advance.advance_item[] advanceItems = mServantCell.AwakeConf.advances[advanceDegree - 1].advanceItems;
		foreach (AWAKE_LUCKY_CONFIG.advance.advance_item advance_item in advanceItems)
		{
			if (advance_item.id > 0)
			{
				advanceItemList.Add(advance_item);
			}
		}
	}

	private void OnCellCreate(DlgGridCell cell, int index)
	{
		UEIvtrItem ivrtInfo = UEDataUtil.GetIvrtInfo((uint)advanceItemList[index].id);
		if (ivrtInfo == null)
		{
			return;
		}
		DlgInventoryItem component = cell.GetComponent<DlgInventoryItem>();
		if (component != null)
		{
			component.SetItem(ivrtInfo);
		}
		if (cell._cellComponents.Length > 0)
		{
			int count = advanceItemList[index].count;
			int itemNum = UEGlobal.GetHostPackSet().GetItemNum((uint)advanceItemList[index].id);
			UILabel cellComponent = cell.GetCellComponent<UILabel>(0);
			if (cellComponent != null)
			{
				cellComponent.text = itemNum + "/" + count;
				cellComponent.color = ((itemNum < count) ? Color.red : Color.green);
			}
		}
	}

	private void OnCellSelect(DlgGridCell cell, int index)
	{
		uint id = (uint)advanceItemList[index].id;
		UIUtility.ShowIvtrItemHover(id);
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
}
