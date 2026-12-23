using System.Collections.Generic;
using UnityEngine;

public class DlgLeagueWarPush : DlgLeagueActivityPush
{
	public GameObject LstObj;

	public DlgScrollView MapView;

	private List<InstanceInfo> mInstnaceInfos;

	public override void OnInit()
	{
		base.OnInit();
		UEC2SDlv.GetLeagueWarMapList();
		ShowMapList(false);
	}

	public override void Init(bool isReady, int line, int mapID, Vector3 pos)
	{
		base.Init(isReady, line, mapID, pos);
		RefreshMapView();
	}

	protected override void ChooseTarget()
	{
		ShowMapList(true);
	}

	protected override void ShowNotify()
	{
		UEGlobal.ShowNotify(UEGlobal.GetString("LEAGUE_WAR_NOT_READY"));
	}

	protected override void ReadyBtnOnClick()
	{
		if (HasAuthority())
		{
			ToggleShowMapList();
		}
		else
		{
			base.ReadyBtnOnClick();
		}
	}

	private void ToggleShowMapList()
	{
		if (LstObj != null)
		{
			ShowMapList(!LstObj.activeSelf);
		}
	}

	public void ShowMapList(bool isShow)
	{
		if (LstObj != null)
		{
			LstObj.SetActive(isShow);
		}
		if (isShow)
		{
			RefreshMapView();
		}
	}

	public void RefreshMapView()
	{
		if (UEGlobal.GetLeagueActivityMan() == null || !(MapView != null))
		{
			return;
		}
		mInstnaceInfos = UEGlobal.GetLeagueActivityMan().GetActivedWarInstanceInfos();
		if (mInstnaceInfos == null)
		{
			return;
		}
		if (mInstnaceInfos != null || mInstnaceInfos.Count > 0)
		{
			if (MapView.GetCellCount() > 0 && MapView.GetCellCount() == mInstnaceInfos.Count)
			{
				MapView.UpdateViewOnly();
				return;
			}
			MapView.Init(mInstnaceInfos.Count, OnCreateCell);
			MapView.UpdateView();
		}
		else
		{
			MapView.Init(0, OnCreateCell);
			MapView.UpdateView();
		}
	}

	private void OnCreateCell(DlgGridCell cell, int index)
	{
		DlgLeagueWarPushCell dlgLeagueWarPushCell = cell as DlgLeagueWarPushCell;
		if (dlgLeagueWarPushCell != null)
		{
			bool flag = false;
			dlgLeagueWarPushCell.Init(isSelected: mIsReady && mMapID == mInstnaceInfos[index].InstID, info: mInstnaceInfos[index]);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mInstnaceInfos = null;
	}

	protected override bool HasAuthority()
	{
		return UELeagueUtils.DoHostHaveRight(LEAGUE_RIGHTS.LEAGUE_PR_FREEWAR_APPLY);
	}
}
