using System.Collections.Generic;
using GNET.Common;
using GNET.Rpcdata;

public class DlgHomeVisit : DlgPanel
{
	public DlgScrollView scrollview1;

	public UILabel worldName_Label;

	public UILabel pageinfo_Label;

	public DlgButton nextPage_Btn;

	public DlgButton prePage_Btn;

	private int pageTotalNum = 1;

	private string totalpage_Str;

	private RpcDataVector<HouseItem> housedata;

	private Dictionary<int, List<HouseItem>> sortedHouseData = new Dictionary<int, List<HouseItem>>();

	private List<HouseItem> resultdata = new List<HouseItem>();

	private int cell_Per_Page;

	private int LastPageCellNum;

	private int curPageIndex = 1;

	private int startIndex = -1;

	private int splitIndex = -1;

	public override void OnInit()
	{
		base.OnInit();
		if (scrollview1 != null)
		{
			scrollview1.Init(0, null);
			scrollview1.UpdateView();
		}
		if (nextPage_Btn != null)
		{
			nextPage_Btn.SetOnClickCallback(OnNextPageBtnClickCallBack);
		}
		if (prePage_Btn != null)
		{
			prePage_Btn.SetOnClickCallback(OnPrePageBtnClickCallBack);
		}
		if (worldName_Label != null)
		{
			UEWorld curWorld = UEGlobal.GetCurWorld();
			if (curWorld != null)
			{
				InstanceInfo instInfo = curWorld.InstInfo;
				if (instInfo != null)
				{
					worldName_Label.text = instInfo.Name;
				}
			}
		}
		UEClientSpecialConf clientSpecialConf = UEGlobal.GetClientSpecialConf();
		if (clientSpecialConf == null)
		{
			return;
		}
		int[] indoorTypeTids = clientSpecialConf.indoorTypeTids;
		if (indoorTypeTids != null)
		{
			for (int num = indoorTypeTids.Length - 1; num >= 0; num--)
			{
				sortedHouseData.Add(indoorTypeTids[num], new List<HouseItem>());
			}
		}
	}

	public void InitVisitList(int cellperpage, RpcDataVector<HouseItem> data)
	{
		if (data == null || cellperpage <= 0)
		{
			if (pageinfo_Label != null)
			{
				pageinfo_Label.gameObject.SetActive(false);
			}
			if (scrollview1 != null)
			{
				scrollview1.Init(0, null);
				scrollview1.UpdateView();
			}
			return;
		}
		cell_Per_Page = cellperpage;
		housedata = data;
		if (housedata.Count <= cell_Per_Page)
		{
			pageTotalNum = 1;
			LastPageCellNum = housedata.Count;
		}
		else
		{
			pageTotalNum = housedata.Count / cell_Per_Page + 1;
			LastPageCellNum = housedata.Count % cell_Per_Page;
		}
		curPageIndex = 1;
		totalpage_Str = "/" + pageTotalNum;
		if (housedata.Count == 0)
		{
			if (pageinfo_Label != null)
			{
				pageinfo_Label.gameObject.SetActive(false);
			}
			if (prePage_Btn != null)
			{
				prePage_Btn.gameObject.SetActive(false);
			}
			if (nextPage_Btn != null)
			{
				nextPage_Btn.gameObject.SetActive(false);
			}
			if (scrollview1 != null)
			{
				scrollview1.Init(0, null);
				scrollview1.UpdateView();
			}
			return;
		}
		if (pageTotalNum == 1)
		{
			if (prePage_Btn != null)
			{
				prePage_Btn.gameObject.SetActive(false);
			}
			if (nextPage_Btn != null)
			{
				nextPage_Btn.gameObject.SetActive(false);
			}
		}
		else
		{
			if (prePage_Btn != null)
			{
				prePage_Btn.gameObject.SetActive(true);
			}
			if (nextPage_Btn != null)
			{
				nextPage_Btn.gameObject.SetActive(true);
			}
		}
		if (pageinfo_Label != null)
		{
			pageinfo_Label.gameObject.SetActive(true);
			pageinfo_Label.text = curPageIndex + totalpage_Str;
		}
		SortData();
		ReFresh();
	}

	private void OnNextPageBtnClickCallBack()
	{
		if (pageTotalNum > 1 && curPageIndex < pageTotalNum)
		{
			if (curPageIndex == 1)
			{
				prePage_Btn.SetGray(false);
			}
			if (curPageIndex == pageTotalNum - 1)
			{
				nextPage_Btn.SetGray(true);
			}
			curPageIndex++;
			if (pageinfo_Label != null)
			{
				pageinfo_Label.text = curPageIndex + totalpage_Str;
			}
			ReFresh();
		}
	}

	private void OnPrePageBtnClickCallBack()
	{
		if (pageTotalNum > 1 && curPageIndex > 1)
		{
			if (curPageIndex == 2)
			{
				prePage_Btn.SetGray(true);
			}
			if (curPageIndex == pageTotalNum)
			{
				nextPage_Btn.SetGray(false);
			}
			curPageIndex--;
			if (pageinfo_Label != null)
			{
				pageinfo_Label.text = curPageIndex + totalpage_Str;
			}
			ReFresh();
		}
	}

	private void ReFresh()
	{
		int num = 0;
		if (curPageIndex == pageTotalNum)
		{
			startIndex = (curPageIndex - 1) * cell_Per_Page;
			num = ((LastPageCellNum == 1) ? 1 : LastPageCellNum);
		}
		else
		{
			startIndex = (curPageIndex - 1) * cell_Per_Page;
			num = ((cell_Per_Page == 1) ? 1 : cell_Per_Page);
		}
		if (scrollview1 != null)
		{
			scrollview1.Init(num, OnHomeVisitCellCreateCallBack1);
			scrollview1.UpdateView();
		}
	}

	private void OnHomeVisitCellCreateCallBack1(DlgGridCell cell, int index)
	{
		DlgHomeVisitCell dlgHomeVisitCell = cell as DlgHomeVisitCell;
		if (startIndex >= 0 && resultdata != null)
		{
			int num = startIndex + index;
			if (num < resultdata.Count && num >= 0 && dlgHomeVisitCell != null && resultdata[num] != null)
			{
				dlgHomeVisitCell.SetCellInfo(resultdata[num]);
			}
		}
	}

	private void SortData()
	{
		if (housedata == null)
		{
			return;
		}
		if (sortedHouseData != null)
		{
			Dictionary<int, List<HouseItem>>.Enumerator enumerator = sortedHouseData.GetEnumerator();
			while (enumerator.MoveNext())
			{
				enumerator.Current.Value.Clear();
			}
		}
		for (int i = 0; i < housedata.Count; i++)
		{
			if (housedata[i] != null)
			{
				HouseItem houseItem = housedata[i] as HouseItem;
				List<HouseItem> value;
				if (houseItem != null && sortedHouseData.TryGetValue(houseItem.indoor_tid, out value))
				{
					value.Add(houseItem);
				}
			}
		}
		resultdata.Clear();
		if (sortedHouseData != null)
		{
			Dictionary<int, List<HouseItem>>.Enumerator enumerator2 = sortedHouseData.GetEnumerator();
			while (enumerator2.MoveNext())
			{
				SortDataByHouseId(enumerator2.Current.Value);
				resultdata.AddRange(enumerator2.Current.Value);
			}
		}
	}

	private void SortDataByHouseId(List<HouseItem> inputList)
	{
		if (inputList == null || inputList.Count <= 1)
		{
			return;
		}
		HouseItem value;
		if (inputList.Count == 2)
		{
			if (inputList[0].house_id > inputList[1].house_id)
			{
				value = inputList[0];
				inputList[0] = inputList[1];
				inputList[1] = value;
			}
			return;
		}
		int num = 0;
		int num2 = inputList.Count - 1;
		int house_id = inputList[0].house_id;
		value = inputList[0];
		while (num2 > num)
		{
			while (inputList[num2].house_id >= house_id)
			{
				num2--;
				if (num2 == num)
				{
					break;
				}
			}
			if (num2 <= num)
			{
				break;
			}
			inputList[num] = inputList[num2];
			num++;
			if (num == num2)
			{
				inputList[num2] = value;
				break;
			}
			while (inputList[num].house_id <= house_id)
			{
				num++;
				if (num == num2)
				{
					break;
				}
			}
			if (num < num2)
			{
				inputList[num2] = inputList[num];
				num2--;
				if (num2 == num)
				{
					inputList[num2] = value;
					break;
				}
				continue;
			}
			break;
		}
		if (num2 == inputList.Count - 1)
		{
			SortDataByHouseId(inputList.GetRange(0, inputList.Count - 2));
			return;
		}
		if (num2 == 0)
		{
			SortDataByHouseId(inputList.GetRange(1, inputList.Count - 1));
			return;
		}
		SortDataByHouseId(inputList.GetRange(0, num2 - 1));
		SortDataByHouseId(inputList.GetRange(num2, inputList.Count - 1));
	}
}
