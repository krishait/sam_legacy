using System.Collections.Generic;
using UnityEngine;

public class DlgVisionRewardCell : DlgGridCell
{
	private enum BloodArenaAwardType
	{
		Item = 0,
		Money = 1,
		Count = 2
	}

	public UILabel sectionLabel;

	public DlgGridView itemView;

	private List<BLOOD_ARENA_SECTION_CONFIG.award_infos> itemList;

	private int sectionIndex;

	public GameObject getAward_Node;

	public GameObject notGetAward_Node;

	public override void OnInit()
	{
		if (itemList == null)
		{
			itemList = new List<BLOOD_ARENA_SECTION_CONFIG.award_infos>();
		}
		if (sectionLabel != null)
		{
			sectionLabel.gameObject.SetActive(true);
		}
		sectionIndex = 0;
		if (getAward_Node != null)
		{
			getAward_Node.gameObject.SetActive(false);
		}
		if (notGetAward_Node != null)
		{
			notGetAward_Node.gameObject.SetActive(false);
		}
	}

	public void SetReward(List<BLOOD_ARENA_SECTION_CONFIG.award_infos> itemids, int index)
	{
		if (index >= 0)
		{
			sectionIndex = index;
		}
		else
		{
			sectionIndex = 0;
		}
		if (itemids == null)
		{
			return;
		}
		if (itemids.Count > 3)
		{
			itemList.Clear();
			for (int i = 0; i < 3; i++)
			{
				itemList.Add(itemids[i]);
			}
		}
		else
		{
			itemList = itemids;
		}
		if (itemView != null)
		{
			itemView.Init(itemList.Count, OnCreatePrizeItem, OnSelectPrizeItem);
			itemView.UpdateView();
		}
		if (sectionLabel != null)
		{
			sectionLabel.text = string.Format(UEGlobal.GetString("BLOOD_REWARDSECTION"), (sectionIndex + 1).ToString());
		}
	}

	public void SetIsHostGetAward(bool isget)
	{
		if (getAward_Node != null)
		{
			getAward_Node.gameObject.SetActive(isget);
		}
		if (notGetAward_Node != null)
		{
			notGetAward_Node.gameObject.SetActive(!isget);
		}
	}

	private void OnCreatePrizeItem(DlgGridCell cell, int index)
	{
		DlgInventoryItem component = cell.GetComponent<DlgInventoryItem>();
		if (component != null && itemList != null && index >= 0 && index <= itemList.Count)
		{
			component.SetItem((uint)itemList[index].award_item_tid);
		}
	}

	public void OnSelectPrizeItem(DlgGridCell cell, int index)
	{
		DlgInventoryItem component = cell.GetComponent<DlgInventoryItem>();
		if (component != null)
		{
			UIUtility.ShowIvtrItemHover(component.IvtrItem);
		}
	}
}
