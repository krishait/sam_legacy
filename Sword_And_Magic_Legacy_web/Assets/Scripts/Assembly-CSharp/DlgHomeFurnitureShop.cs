using System.Collections.Generic;

public class DlgHomeFurnitureShop : DlgPanel
{
	public enum TabType
	{
		FURNITURE_NORMAL = 0,
		FURNITURE_SPECIAL = 1,
		COUNT = 2
	}

	public DlgTabView tabView;

	public DlgScrollView typeView;

	public DlgScrollView furnitureView;

	private Dictionary<int, Dictionary<int, List<uint>>> shopDic = new Dictionary<int, Dictionary<int, List<uint>>>();

	private int tabSelectIndex;

	private int typeSelectIndex;

	public new void Init()
	{
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		if (homelandMan != null)
		{
			bool isOnlyOwn = false;
			shopDic = homelandMan.GetShopList(isOnlyOwn);
		}
		if (tabView != null)
		{
			string[] array = new string[2];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = UEGlobal.GetString("HOME_FURNITURE_" + i);
			}
			tabView.Init(array, SelectTabBack);
			tabView.UpdateView(0);
		}
	}

	private void SelectTabBack(DlgGridCell cell, int index)
	{
		tabSelectIndex = index;
		if (shopDic != null && shopDic.ContainsKey(tabSelectIndex) && shopDic[tabSelectIndex] != null && typeView != null)
		{
			typeView.Init(shopDic[tabSelectIndex].Keys.Count, OnCreateTypeCell, OnSelectTypeCell);
			typeView.UpdateView(0);
		}
	}

	public void OnCreateTypeCell(DlgGridCell item, int index)
	{
		DlgHomeShopTypeCell dlgHomeShopTypeCell = item as DlgHomeShopTypeCell;
		if (dlgHomeShopTypeCell != null && shopDic.ContainsKey(tabSelectIndex) && shopDic[tabSelectIndex] != null && shopDic[tabSelectIndex].ContainsKey(index) && shopDic[tabSelectIndex][index] != null)
		{
			List<int> list = new List<int>(shopDic[tabSelectIndex].Keys);
			List<uint> valuelst = new List<uint>(shopDic[tabSelectIndex][index]);
			if (list.Count > index)
			{
				dlgHomeShopTypeCell.Init(tabSelectIndex, list[index], valuelst, true);
			}
		}
	}

	public void OnSelectTypeCell(DlgGridCell cell, int index)
	{
		typeSelectIndex = index;
		if (shopDic != null && shopDic.ContainsKey(tabSelectIndex) && shopDic[tabSelectIndex] != null && shopDic[tabSelectIndex].ContainsKey(typeSelectIndex) && shopDic[tabSelectIndex][typeSelectIndex] != null && furnitureView != null)
		{
			furnitureView.Init(shopDic[tabSelectIndex][typeSelectIndex].Count, OnCreatefurnitureCell, OnSelectfurnitureCell);
			furnitureView.UpdateView();
		}
	}

	public void OnCreatefurnitureCell(DlgGridCell item, int index)
	{
		DlgHomeFurnitureCell dlgHomeFurnitureCell = item as DlgHomeFurnitureCell;
		if (shopDic != null && shopDic.ContainsKey(tabSelectIndex) && shopDic[tabSelectIndex] != null && shopDic[tabSelectIndex].ContainsKey(typeSelectIndex) && shopDic[tabSelectIndex][typeSelectIndex] != null && shopDic[tabSelectIndex][typeSelectIndex].Count > index && dlgHomeFurnitureCell != null)
		{
			dlgHomeFurnitureCell.Init(shopDic[tabSelectIndex][typeSelectIndex][index], true);
		}
	}

	public void OnSelectfurnitureCell(DlgGridCell cell, int index)
	{
		if (shopDic != null && shopDic.ContainsKey(tabSelectIndex) && shopDic[tabSelectIndex] != null && shopDic[tabSelectIndex].ContainsKey(typeSelectIndex) && shopDic[tabSelectIndex][typeSelectIndex] != null && shopDic[tabSelectIndex][typeSelectIndex].Count > index)
		{
			uint tid = shopDic[tabSelectIndex][typeSelectIndex][index];
			if (UEGlobal.GetHomeCellMan() != null)
			{
				UEGlobal.GetHomeCellMan().OnSelectFurnitureCell(tid, true);
			}
		}
	}
}
