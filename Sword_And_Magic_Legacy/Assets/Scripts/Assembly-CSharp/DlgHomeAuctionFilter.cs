using System.Collections.Generic;
using System.Linq;
using GNET;
using UnityEngine;

public class DlgHomeAuctionFilter : DlgPanel
{
	public DlgButton help_Btn;

	public UILabel homeCash_Label;

	public DlgButton homeCash_Button;

	public UISprite homeCash_Sprite;

	private UECounter fresh_counter;

	private const int FRESH_PERIOD = 1000;

	public DlgFoldingScrollView homeList;

	public GameObject LockNode;

	public DlgButton world_Btn;

	public DlgScrollView homeTypeList;

	private int worldTypeListStartIndex;

	private int worldTypeListCount;

	private int homeTypeListStartIndex;

	private int homeTypeListCount;

	private int[] homeworld_ids;

	private int[] home_types;

	private string[] homeTypeStr;

	private List<int> homeWorldOpenList = new List<int>();

	private bool[] homeworld_isOpen;

	private List<UEGSS2CHomeGetAllHouseInfoRe.House_Info> homeInfoList = new List<UEGSS2CHomeGetAllHouseInfoRe.House_Info>();

	private List<UEGSS2CHomeGetAllHouseInfoRe.House_Info> resultList = new List<UEGSS2CHomeGetAllHouseInfoRe.House_Info>();

	private List<UEGSS2CHomeGetAllHouseInfoRe.House_Info> displayList = new List<UEGSS2CHomeGetAllHouseInfoRe.House_Info>();

	private int selected_hometype_index;

	private bool isneedrefresh;

	private int maxPage = 1;

	private int curPage = 1;

	private const int CellPerPage = 8;

	public DlgButton prePage_Btn;

	public DlgButton nextPage_Btn;

	public UILabel pageInfo_Label;

	private UECounter refreshCounter;

	private const int DATA_FRESH_PERIOD = 30000;

	public UILabel worldOpen_Label;

	public UILabel worldOpenStatic_Label;

	public UIProgressBar worldOpen_Bar;

	private int worldOpenIndex;

	public override void OnInit()
	{
		OnPostInit();
		fresh_counter = new UECounter();
		fresh_counter.period = 1000u;
		fresh_counter.Reset();
		fresh_counter.pause = false;
		if (homeCash_Button != null)
		{
			homeCash_Button.SetOnClickCallback(OnHomeCashButtionClick);
		}
		DATA_TYPE dt;
		DATA_ESSENCE dATA_ESSENCE = (DATA_ESSENCE)UEGlobal.GetDataMan().GetData(2523u, ID_SPACE.ID_SPACE_ESSENCE, out dt);
		if (dATA_ESSENCE != null && homeCash_Sprite != null)
		{
			UEUITools.SetSpriteName(homeCash_Sprite, UIUtility.GetIconName(dATA_ESSENCE.item_prop.icon_path));
		}
		UpdateHomeCashInfo();
		homeInfoList.Clear();
		resultList.Clear();
		displayList.Clear();
		homeTypeListCount = 0;
		worldTypeListCount = 0;
		homeworld_ids = null;
		home_types = null;
		UEClientSpecialConf clientSpecialConf = UEGlobal.GetClientSpecialConf();
		if (clientSpecialConf != null)
		{
			int[] indoorTypeTids = clientSpecialConf.indoorTypeTids;
			homeworld_ids = clientSpecialConf.homeLandInstanceIds;
		}
		if (homeworld_ids != null)
		{
			worldTypeListCount = homeworld_ids.Length;
			homeworld_isOpen = new bool[homeworld_ids.Length];
		}
		homeTypeListCount = 0;
		if (worldTypeListCount + homeTypeListCount >= 0)
		{
			homeTypeStr = new string[worldTypeListCount + homeTypeListCount];
		}
		if (homeworld_ids != null)
		{
			for (int i = 0; i < homeworld_ids.Length; i++)
			{
				InstanceInfo instanceInfo = UEGlobal.GetInstanceInfo(homeworld_ids[i]);
				if (instanceInfo != null)
				{
					homeTypeStr[i + worldTypeListStartIndex] = instanceInfo.Name;
				}
			}
		}
		if (home_types != null)
		{
			for (int j = 0; j < home_types.Length; j++)
			{
				string text = UEGlobal.GetString("HOME_LANDMARK_TYPE_" + home_types[j]);
				homeTypeStr[j + homeTypeListStartIndex] = text;
			}
		}
		if (homeList != null)
		{
			homeList.gameObject.SetActive(true);
			homeList.Init(0, null);
			homeList.UpdateView();
		}
		isneedrefresh = true;
		refreshCounter = new UECounter();
		refreshCounter.pause = false;
		refreshCounter.period = 30000u;
		refreshCounter.Reset();
		selected_hometype_index = 0;
		if (world_Btn != null)
		{
			world_Btn.SetOnClickCallback(OnWorldBtnClick);
		}
		if (prePage_Btn != null)
		{
			prePage_Btn.SetOnClickCallback(OnPreBtnClick);
		}
		if (nextPage_Btn != null)
		{
			nextPage_Btn.SetOnClickCallback(OnNextBtnClick);
		}
		if (worldOpen_Label != null)
		{
			worldOpen_Label.gameObject.SetActive(false);
		}
		if (worldOpenStatic_Label != null)
		{
			worldOpenStatic_Label.gameObject.SetActive(false);
		}
		if (worldOpen_Bar != null)
		{
			worldOpen_Bar.gameObject.SetActive(false);
		}
		if (help_Btn != null)
		{
			help_Btn.SetOnClickCallback(OnHelpBtnClickCallBack);
		}
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		if (homelandMan != null)
		{
			homelandMan.ClearOnBidHouseInfo();
		}
		ReFreshPage();
	}

	public void ReFreshPage()
	{
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		homeWorldOpenList.Clear();
		if (homelandMan != null)
		{
			homeWorldOpenList.AddRange(homelandMan.GetOpenHomeWorldList());
		}
		if (homeworld_ids != null && homeworld_isOpen != null)
		{
			for (int i = 0; i < homeworld_ids.Length; i++)
			{
				if (homeWorldOpenList.Contains(homeworld_ids[i]))
				{
					homeworld_isOpen[i] = true;
				}
				else
				{
					homeworld_isOpen[i] = false;
				}
			}
		}
		if (homeTypeList != null && homeTypeStr != null)
		{
			homeTypeList.Init(homeTypeStr.Length, OnCreateHomeTypeCell, OnSelectHomeTypeCell);
			homeTypeList.UpdateView();
		}
		AskRreshAllHouseInfo();
	}

	public void AskRreshAllHouseInfo()
	{
		UEC2SDlv.QueryOpenWorldCountDown();
		UEC2SCmd.GetAllHouseInfo();
	}

	public void SetHomeAllHouseData(UEGSS2CHomeGetAllHouseInfoRe cmd)
	{
		if (cmd != null && cmd.infos != null && cmd.infos.Length != 0)
		{
			if (homeInfoList == null)
			{
				homeInfoList = new List<UEGSS2CHomeGetAllHouseInfoRe.House_Info>();
			}
			homeInfoList.Clear();
			homeInfoList.AddRange(cmd.infos);
			isneedrefresh = true;
			if (refreshCounter != null)
			{
				refreshCounter.pause = false;
			}
		}
	}

	public void UpdateHouseInfo(UEGSS2CHomeAcutionRe cmd)
	{
		if (cmd == null || homeInfoList == null || cmd.info == null)
		{
			return;
		}
		for (int i = 0; i < homeInfoList.Count; i++)
		{
			if (homeInfoList[i] != null && homeInfoList[i].house_id == cmd.info.house_id && homeInfoList[i].world_id == cmd.world_id)
			{
				homeInfoList[i].house_state = cmd.info.statu;
				homeInfoList[i].owner_name = cmd.info.owner_name;
				homeInfoList[i].price = cmd.info.price;
				homeInfoList[i].role_id = cmd.info.owner_id;
				homeInfoList[i].auction_over_time = cmd.info.auction_over_time;
				break;
			}
		}
		if (!(homeList != null))
		{
			return;
		}
		List<DlgGridCell> cellList = homeList.GetCellList();
		if (cellList == null)
		{
			return;
		}
		for (int j = 0; j < cellList.Count; j++)
		{
			if (!(cellList[j] != null))
			{
				continue;
			}
			DlgHomeAuctionFilterCell dlgHomeAuctionFilterCell = cellList[j] as DlgHomeAuctionFilterCell;
			if (dlgHomeAuctionFilterCell != null)
			{
				UEGSS2CHomeGetAllHouseInfoRe.House_Info cellHouseInfo = dlgHomeAuctionFilterCell.GetCellHouseInfo();
				if (cellHouseInfo != null && cellHouseInfo.house_id == cmd.info.house_id && cellHouseInfo.world_id == cmd.world_id)
				{
					dlgHomeAuctionFilterCell.ReFreshPage();
					break;
				}
			}
		}
	}

	public void UpdateHouseInfo(UEGSS2CHomeGetHouseInfoRE cmd)
	{
		if (cmd == null || homeInfoList == null || cmd.info == null)
		{
			return;
		}
		for (int i = 0; i < homeInfoList.Count; i++)
		{
			if (homeInfoList[i] != null && homeInfoList[i].house_id == cmd.info.house_id && homeInfoList[i].world_id == cmd.info.world_id)
			{
				homeInfoList[i].house_state = cmd.info.house_state;
				homeInfoList[i].owner_name = cmd.info.owner_name;
				homeInfoList[i].role_id = cmd.info.role_id;
				homeInfoList[i].price = cmd.info.price;
				homeInfoList[i].auction_over_time = cmd.info.auction_over_time;
				break;
			}
		}
		if (!(homeList != null))
		{
			return;
		}
		List<DlgGridCell> cellList = homeList.GetCellList();
		if (cellList == null)
		{
			return;
		}
		for (int j = 0; j < cellList.Count; j++)
		{
			if (!(cellList[j] != null))
			{
				continue;
			}
			DlgHomeAuctionFilterCell dlgHomeAuctionFilterCell = cellList[j] as DlgHomeAuctionFilterCell;
			if (dlgHomeAuctionFilterCell != null)
			{
				UEGSS2CHomeGetAllHouseInfoRe.House_Info cellHouseInfo = dlgHomeAuctionFilterCell.GetCellHouseInfo();
				if (cellHouseInfo != null && cellHouseInfo.house_id == cmd.info.house_id && cellHouseInfo.world_id == cmd.info.world_id)
				{
					dlgHomeAuctionFilterCell.ReFreshPage();
					break;
				}
			}
		}
	}

	private void OnCreateHomeTypeCell(DlgGridCell cell, int index)
	{
		if (homeTypeStr == null)
		{
			return;
		}
		DlgHomeAuctionTypeCell dlgHomeAuctionTypeCell = cell as DlgHomeAuctionTypeCell;
		if (!(dlgHomeAuctionTypeCell == null) && homeworld_isOpen != null && index < homeTypeStr.Length)
		{
			if (index >= worldTypeListStartIndex && index <= worldTypeListStartIndex + worldTypeListCount - 1)
			{
				dlgHomeAuctionTypeCell.SetHomeType(homeTypeStr[index], homeworld_isOpen[index]);
			}
			else if (index >= homeTypeListStartIndex && index <= homeTypeListStartIndex + homeTypeListCount - 1)
			{
				dlgHomeAuctionTypeCell.SetHomeType(homeTypeStr[index], true);
			}
		}
	}

	private void OnSelectHomeTypeCell(DlgGridCell cell, int index)
	{
		if (selected_hometype_index == index && !isneedrefresh)
		{
			return;
		}
		selected_hometype_index = index;
		isneedrefresh = false;
		if (homeworld_isOpen == null || homeList == null || LockNode == null)
		{
			return;
		}
		if (homeInfoList == null || resultList == null)
		{
			homeList.Init(0, null);
			homeList.UpdateView();
			return;
		}
		if (homeInfoList.Count == 0)
		{
			homeList.Init(0, null);
			homeList.UpdateView();
			return;
		}
		resultList.Clear();
		if (index >= worldTypeListStartIndex && index <= worldTypeListStartIndex + worldTypeListCount - 1)
		{
			if (index < homeworld_isOpen.Length && !homeworld_isOpen[index])
			{
				selected_hometype_index = index;
				homeList.gameObject.SetActive(false);
				LockNode.gameObject.SetActive(true);
				if (prePage_Btn != null)
				{
					prePage_Btn.SetEnable(false);
				}
				if (nextPage_Btn != null)
				{
					nextPage_Btn.SetEnable(false);
				}
				if (pageInfo_Label != null)
				{
					pageInfo_Label.text = 0 + "/" + 0;
				}
				ShowWorldOpenCountDown();
				return;
			}
			if (prePage_Btn != null)
			{
				prePage_Btn.SetEnable(true);
			}
			if (nextPage_Btn != null)
			{
				nextPage_Btn.SetEnable(true);
			}
			homeList.gameObject.SetActive(true);
			LockNode.gameObject.SetActive(false);
			for (int i = 0; i < homeInfoList.Count; i++)
			{
				if (homeInfoList[i] != null && homeInfoList[i].world_id == homeworld_ids[index - worldTypeListStartIndex])
				{
					resultList.Add(homeInfoList[i]);
				}
			}
		}
		else if (index >= homeTypeListStartIndex && index <= homeTypeListStartIndex + homeTypeListCount - 1)
		{
			homeList.gameObject.SetActive(true);
			LockNode.gameObject.SetActive(false);
			for (int j = 0; j < homeInfoList.Count; j++)
			{
				if (homeInfoList[j] != null && homeInfoList[j].house_type == home_types[index - homeTypeListStartIndex] && homeWorldOpenList.Contains(homeInfoList[j].world_id))
				{
					resultList.Add(homeInfoList[j]);
				}
			}
		}
		if (resultList.Count == 0)
		{
			if (prePage_Btn != null)
			{
				prePage_Btn.SetEnable(false);
			}
			if (nextPage_Btn != null)
			{
				nextPage_Btn.SetEnable(false);
			}
			if (pageInfo_Label != null)
			{
				pageInfo_Label.text = 0 + "/" + 0;
			}
		}
		SortResultList();
		List<DlgGridCell> cellList = homeList.GetCellList();
		if (selected_hometype_index != index)
		{
			selected_hometype_index = index;
			maxPage = ((resultList.Count % 8 != 0) ? (resultList.Count / 8 + 1) : (resultList.Count / 8));
			curPage = 1;
			displayList.Clear();
			if (maxPage == 1)
			{
				displayList.AddRange(resultList);
			}
			else if (resultList != null)
			{
				for (int k = 0; k < 8; k++)
				{
					if (k < resultList.Count)
					{
						displayList.Add(resultList[k]);
					}
				}
			}
		}
		else
		{
			maxPage = ((resultList.Count % 8 != 0) ? (resultList.Count / 8 + 1) : (resultList.Count / 8));
			displayList.Clear();
			int num = 8 * (curPage - 1);
			if (curPage == maxPage)
			{
				if (num >= 0)
				{
					for (int l = num; l < resultList.Count; l++)
					{
						displayList.Add(resultList[l]);
					}
				}
			}
			else if (curPage < maxPage)
			{
				if (num >= 0)
				{
					for (int m = num; m < num + 8; m++)
					{
						displayList.Add(resultList[m]);
					}
				}
			}
			else
			{
				curPage = 1;
				if (maxPage == 1)
				{
					displayList = resultList;
				}
				else
				{
					for (int n = 0; n < 8; n++)
					{
						displayList.Add(resultList[n]);
					}
				}
			}
		}
		if (cellList == null || displayList.Count != cellList.Count)
		{
			homeList.Init(displayList.Count, OnCreateHomeAuctionFilterCell, OnSelectHomeAuctionFilterCell);
			homeList.UpdateView(0);
		}
		else if (cellList.Count == displayList.Count && cellList != null)
		{
			DlgGridCell selectedCell = homeList.GetSelectedCell();
			DlgHomeAuctionFilterCell dlgHomeAuctionFilterCell = selectedCell as DlgHomeAuctionFilterCell;
			for (int num2 = 0; num2 < cellList.Count; num2++)
			{
				OnCreateHomeAuctionFilterCell(cellList[num2], num2);
				if (dlgHomeAuctionFilterCell != null && dlgHomeAuctionFilterCell == cellList[num2])
				{
					dlgHomeAuctionFilterCell.SetHomeProperty();
				}
			}
		}
		if (curPage == 1)
		{
			if (prePage_Btn != null)
			{
				prePage_Btn.SetEnable(false);
			}
		}
		else if (prePage_Btn != null)
		{
			prePage_Btn.SetEnable(true);
		}
		if (curPage == maxPage)
		{
			if (nextPage_Btn != null)
			{
				nextPage_Btn.SetEnable(false);
			}
		}
		else if (nextPage_Btn != null)
		{
			nextPage_Btn.SetEnable(true);
		}
		if (pageInfo_Label != null)
		{
			pageInfo_Label.text = curPage + "/" + maxPage;
		}
	}

	private void OnCreateHomeAuctionFilterCell(DlgGridCell cell, int index)
	{
		DlgHomeAuctionFilterCell dlgHomeAuctionFilterCell = cell as DlgHomeAuctionFilterCell;
		if (!(dlgHomeAuctionFilterCell == null) && displayList != null && index >= 0 && index < displayList.Count && displayList[index] != null)
		{
			dlgHomeAuctionFilterCell.SetCellInfo(displayList[index]);
		}
	}

	private void OnSelectHomeAuctionFilterCell(DlgGridCell cell, int index)
	{
		DlgHomeAuctionFilterCell dlgHomeAuctionFilterCell = cell as DlgHomeAuctionFilterCell;
		if (dlgHomeAuctionFilterCell != null)
		{
			dlgHomeAuctionFilterCell.SetHomeProperty();
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (fresh_counter != null)
		{
			int cnt = (int)(Time.deltaTime * 1000f);
			if (fresh_counter.IncCounter((uint)cnt))
			{
				UpdateHomeCashInfo();
				fresh_counter.Reset();
			}
		}
		if (refreshCounter != null)
		{
			int cnt2 = (int)(Time.deltaTime * 1000f);
			if (refreshCounter.IncCounter((uint)cnt2))
			{
				AskRreshAllHouseInfo();
				refreshCounter.Reset();
				refreshCounter.pause = true;
			}
		}
		if (mShowState == UIShowState.Show && isneedrefresh && homeTypeList != null && homeTypeStr != null)
		{
			homeTypeList.SelectCell(selected_hometype_index);
		}
	}

	private void SortResultList()
	{
		if (resultList == null)
		{
			return;
		}
		int num = 0;
		int num2 = int.MaxValue;
		for (int i = 0; i < resultList.Count; i++)
		{
			num = 0;
			num2 = int.MaxValue;
			for (int j = i; j < resultList.Count; j++)
			{
				if (resultList[j].house_id < num2)
				{
					num = j;
					num2 = resultList[j].house_id;
				}
			}
			UEGSS2CHomeGetAllHouseInfoRe.House_Info value = resultList[i];
			resultList[i] = resultList[num];
			resultList[num] = value;
		}
	}

	private void OnPreBtnClick()
	{
		int num = 0;
		if (maxPage == 1)
		{
			if (prePage_Btn != null)
			{
				prePage_Btn.SetEnable(false);
			}
			if (nextPage_Btn != null)
			{
				nextPage_Btn.SetEnable(false);
			}
			return;
		}
		if (curPage == 2)
		{
			curPage--;
			if (prePage_Btn != null)
			{
				prePage_Btn.SetEnable(false);
			}
			num = 0;
		}
		else
		{
			if (curPage == 1)
			{
				return;
			}
			curPage--;
			num = 8 * (curPage - 1);
		}
		if (curPage == maxPage - 1 && nextPage_Btn != null)
		{
			nextPage_Btn.SetEnable(true);
		}
		displayList.Clear();
		for (int i = num; i < num + 8; i++)
		{
			if (i < resultList.Count)
			{
				displayList.Add(resultList[i]);
			}
		}
		if (!(homeList != null))
		{
			return;
		}
		List<DlgGridCell> cellList = homeList.GetCellList();
		if (cellList == null || displayList.Count != cellList.Count)
		{
			homeList.Init(displayList.Count, OnCreateHomeAuctionFilterCell, OnSelectHomeAuctionFilterCell);
			homeList.UpdateView(0);
		}
		else if (cellList.Count == displayList.Count && cellList != null)
		{
			for (int j = 0; j < cellList.Count; j++)
			{
				OnCreateHomeAuctionFilterCell(cellList[j], j);
				homeList.UpdateView(0);
			}
		}
		if (pageInfo_Label != null)
		{
			pageInfo_Label.text = curPage + "/" + maxPage;
		}
	}

	private void OnNextBtnClick()
	{
		int num = 0;
		if (maxPage == 1)
		{
			if (prePage_Btn != null)
			{
				prePage_Btn.SetEnable(false);
			}
			if (nextPage_Btn != null)
			{
				nextPage_Btn.SetEnable(false);
			}
			return;
		}
		if (curPage == maxPage - 1)
		{
			curPage++;
			if (nextPage_Btn != null)
			{
				nextPage_Btn.SetEnable(false);
			}
			num = 8 * (curPage - 1);
		}
		else
		{
			if (curPage == maxPage)
			{
				return;
			}
			curPage++;
			num = 8 * (curPage - 1);
		}
		if (curPage == 2 && prePage_Btn != null)
		{
			prePage_Btn.SetEnable(true);
		}
		displayList.Clear();
		int num2 = ((num + 8 <= resultList.Count) ? (num + 8) : resultList.Count);
		for (int i = num; i < num2; i++)
		{
			if (i < resultList.Count)
			{
				displayList.Add(resultList[i]);
			}
		}
		if (!(homeList != null))
		{
			return;
		}
		List<DlgGridCell> cellList = homeList.GetCellList();
		if (cellList == null || displayList.Count != cellList.Count)
		{
			homeList.Init(displayList.Count, OnCreateHomeAuctionFilterCell, OnSelectHomeAuctionFilterCell);
			homeList.UpdateView(0);
		}
		else if (cellList.Count == displayList.Count && cellList != null)
		{
			for (int j = 0; j < cellList.Count; j++)
			{
				OnCreateHomeAuctionFilterCell(cellList[j], j);
				homeList.UpdateView(0);
			}
		}
		if (pageInfo_Label != null)
		{
			pageInfo_Label.text = curPage + "/" + maxPage;
		}
	}

	private void OnWorldBtnClick()
	{
		if (homeworld_ids == null)
		{
			return;
		}
		int num = 0;
		if (selected_hometype_index >= worldTypeListStartIndex && selected_hometype_index <= worldTypeListStartIndex + worldTypeListCount - 1)
		{
			if (selected_hometype_index < homeworld_ids.Length)
			{
				num = homeworld_ids[selected_hometype_index];
			}
		}
		else if (selected_hometype_index >= homeTypeListStartIndex && selected_hometype_index <= homeTypeListStartIndex + homeTypeListCount - 1 && homeList != null)
		{
			DlgGridCell selectedCell = homeList.GetSelectedCell();
			DlgHomeAuctionFilterCell dlgHomeAuctionFilterCell = selectedCell as DlgHomeAuctionFilterCell;
			if (dlgHomeAuctionFilterCell != null && dlgHomeAuctionFilterCell.GetCellHouseInfo() != null)
			{
				num = dlgHomeAuctionFilterCell.GetCellHouseInfo().world_id;
			}
		}
		if (!homeworld_ids.Contains(num))
		{
			return;
		}
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		if (homelandMan != null && UEPlayerUtil.IsCanOpenWorldMap())
		{
			DlgMap dlgMap = UIManager.Instance.OpenDialog<DlgMap>();
			if (dlgMap != null && dlgMap._worldBtn != null)
			{
				dlgMap.ClickWorldMap();
				dlgMap.ShowHomeInWorldMap(num);
			}
		}
	}

	private void UpdateHomeCashInfo()
	{
		int itemNum = UEGlobal.GetHostPackSet().GetItemNum(2523u);
		if (homeCash_Label != null)
		{
			homeCash_Label.text = itemNum.ToString();
		}
	}

	private void OnHomeCashButtionClick()
	{
		UEGlobal.GetLinkOperateMan().LinkOperate(UELinkOperateMan.LinkID.HomeWelfare);
	}

	public void ReFreshWorldOpenCountDown(HomeWorldOpenCountDown_Re cmd)
	{
		if (cmd != null && cmd.limit != 0)
		{
			if (worldOpen_Label != null)
			{
				worldOpen_Label.text = cmd.now + "/" + cmd.limit;
			}
			if (worldOpen_Bar != null)
			{
				worldOpen_Bar.value = (float)cmd.now / (float)cmd.limit;
			}
			worldOpenIndex = cmd.index;
		}
	}

	public void ShowWorldOpenCountDown()
	{
		if (homeworld_isOpen == null || homeworld_ids == null)
		{
			return;
		}
		if (selected_hometype_index < homeworld_ids.Length && homeworld_ids[selected_hometype_index] == worldOpenIndex)
		{
			if (!homeworld_isOpen[selected_hometype_index])
			{
				if (worldOpen_Label != null)
				{
					worldOpen_Label.gameObject.SetActive(true);
				}
				if (worldOpen_Bar != null)
				{
					worldOpen_Bar.gameObject.SetActive(true);
				}
				if (worldOpenStatic_Label != null)
				{
					worldOpenStatic_Label.gameObject.SetActive(true);
				}
			}
		}
		else
		{
			if (worldOpen_Label != null)
			{
				worldOpen_Label.gameObject.SetActive(false);
			}
			if (worldOpen_Bar != null)
			{
				worldOpen_Bar.gameObject.SetActive(false);
			}
			if (worldOpenStatic_Label != null)
			{
				worldOpenStatic_Label.gameObject.SetActive(false);
			}
		}
	}

	private void OnHelpBtnClickCallBack()
	{
		UIManager.Instance.OpenDialog<DlgHomeAuctionFilterhelp>();
	}

	public void SelectHomeWorld(int worldId)
	{
		if (homeworld_ids == null || homeTypeList == null)
		{
			return;
		}
		for (int i = 0; i < homeworld_ids.Length; i++)
		{
			if (homeworld_ids[i] == worldId)
			{
				homeTypeList.SelectCell(worldTypeListStartIndex + i);
			}
		}
	}
}
