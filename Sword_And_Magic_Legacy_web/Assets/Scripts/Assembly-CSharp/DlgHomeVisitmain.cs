using GNET;
using GNET.Common;
using GNET.Rpcdata;
using UEEngine;
using UnityEngine;

public class DlgHomeVisitmain : DlgPanel
{
	public enum NormalHouseVisitType
	{
		AnyOne = 0,
		Friend = 1,
		League = 2,
		Count = 3
	}

	public DlgTabView tabView;

	private string[] tabNames = new string[3];

	private DlgHomeVisit homevisit_panel;

	private RpcDataVector<HouseItem> totalNormalHouseInfo;

	private RpcDataVector<HouseItem> friendNormalHouseInfo = new RpcDataVector<HouseItem>();

	private RpcDataVector<HouseItem> leagueNormalHouseInfo = new RpcDataVector<HouseItem>();

	private const int CELLS_PER_PAGE = 20;

	private const int REFRESH_PERIOD = 120000;

	private UECounter refresh_Counter;

	private int select_index;

	public override void OnInit()
	{
		base.OnInit();
		refresh_Counter = new UECounter();
		refresh_Counter.period = 120000u;
		refresh_Counter.pause = false;
		for (int i = 0; i < tabNames.Length; i++)
		{
			tabNames[i] = UEGlobal.GetString("HOME_NORMAL_HOUSE_VISIT_TYPE_" + i);
		}
		if (tabView != null)
		{
			tabView.Init(tabNames, OnTabSelectCallBack);
			tabView.UpdateView();
		}
		homevisit_panel = UIManager.Instance.OpenDialog<DlgHomeVisit>();
		AskForData();
	}

	private void OnTabSelectCallBack(DlgGridCell cell, int index)
	{
		switch (index)
		{
		case 0:
			if (homevisit_panel != null && totalNormalHouseInfo != null)
			{
				homevisit_panel.InitVisitList(20, totalNormalHouseInfo);
			}
			select_index = index;
			break;
		case 1:
			if (homevisit_panel != null && friendNormalHouseInfo != null)
			{
				homevisit_panel.InitVisitList(20, friendNormalHouseInfo);
				if (friendNormalHouseInfo == null || friendNormalHouseInfo.Count == 0)
				{
					UEGlobal.ShowNotify(UEGlobal.GetString("HOME_NO_FRIEND_HERE"));
				}
			}
			select_index = index;
			break;
		case 2:
			if (homevisit_panel != null && leagueNormalHouseInfo != null)
			{
				homevisit_panel.InitVisitList(20, leagueNormalHouseInfo);
				if (leagueNormalHouseInfo == null || leagueNormalHouseInfo.Count == 0)
				{
					UEGlobal.ShowNotify(UEGlobal.GetString("HOME_NO_LEAGUE_HERE"));
				}
			}
			select_index = index;
			break;
		}
	}

	private void AskForData()
	{
		UEGameRun gameRun = UEGlobal.GetGameRun();
		if (gameRun != null)
		{
			UEC2SDlv.AskNormalHouseList(gameRun.GameWorld.InstanceID, UEGlobal.GetHostPlayerID());
		}
	}

	public void UpdateData(NormalHouseListGet_Re protocol)
	{
		if (protocol == null)
		{
			return;
		}
		UEGameRun gameRun = UEGlobal.GetGameRun();
		if (gameRun == null)
		{
			return;
		}
		if (gameRun.GameWorld.InstanceID != protocol.world_id)
		{
			UELogMan.LogError("Replay House Data With Wrong world id. Current world is: " + gameRun.GameWorld.InstanceID + " and the cmd replay:" + protocol.world_id);
		}
		else
		{
			if (protocol.house_item_vector == null)
			{
				return;
			}
			totalNormalHouseInfo = protocol.house_item_vector;
			friendNormalHouseInfo.Clear();
			leagueNormalHouseInfo.Clear();
			long hostPlayerID = UEGlobal.GetHostPlayerID();
			for (int i = 0; i < totalNormalHouseInfo.Count; i++)
			{
				HouseItem houseItem = totalNormalHouseInfo[i] as HouseItem;
				if (houseItem != null)
				{
					if (houseItem.is_friend != 0)
					{
						friendNormalHouseInfo.Add(houseItem);
					}
					if (houseItem.is_leaguemate != 0 && houseItem.roleid != hostPlayerID)
					{
						leagueNormalHouseInfo.Add(houseItem);
					}
				}
			}
			if (tabView != null)
			{
				tabView.SelectCell(select_index);
			}
			if (refresh_Counter != null)
			{
				refresh_Counter.pause = false;
			}
		}
	}

	public override void Close()
	{
		base.Close();
		if (homevisit_panel != null)
		{
			homevisit_panel.Close();
		}
	}

	public override void Hide()
	{
		base.Hide();
		if (homevisit_panel != null)
		{
			homevisit_panel.Close();
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (refresh_Counter != null)
		{
			int cnt = (int)(Time.deltaTime * 1000f);
			if (refresh_Counter.IncCounter((uint)cnt))
			{
				AskForData();
				refresh_Counter.Reset();
				refresh_Counter.pause = true;
			}
		}
	}
}
