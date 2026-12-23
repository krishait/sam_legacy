using System.Collections.Generic;
using UnityEngine;

public class DlgHomeShoppingCart : DlgPanel
{
	public UILabel homeCoinLabel;

	public UILabel cashLabel;

	public DlgButton buyAllBtn;

	public DlgScrollView ScrollView;

	private List<int> infos;

	public override void OnInit()
	{
		base.OnInit();
		if (buyAllBtn != null)
		{
			buyAllBtn.SetOnClickCallback(buyAllBtnOnclick);
		}
		Refresh();
	}

	public void buyAllBtnOnclick()
	{
		UEHomeFurnitureMan furnitureMan = UEGlobal.GetFurnitureMan();
		if (furnitureMan != null)
		{
			List<int> preivewLst;
			List<UEGSC2SBuyFurniture.BuyInfo> buyAllCmdInfo = furnitureMan.GetBuyAllCmdInfo(out preivewLst);
			UEC2SCmd.BuyFurniture(1, buyAllCmdInfo);
			for (int i = 0; i < preivewLst.Count; i++)
			{
				furnitureMan.DeleteFurnitureByIndex(preivewLst[i]);
			}
		}
	}

	public void Refresh()
	{
		if (UEGlobal.GetFurnitureMan() != null)
		{
			infos = UEGlobal.GetFurnitureMan().GetPreviewHomeFurnitureList();
		}
		if (ScrollView != null && UEGlobal.GetFurnitureMan() != null)
		{
			ScrollView.Init(UEGlobal.GetFurnitureMan().GetmPreviewHomeFurnitureDicNum(), CellCreate);
			ScrollView.UpdateView(0);
		}
		if (!(homeCoinLabel != null) || !(cashLabel != null))
		{
			return;
		}
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		if (homelandMan == null)
		{
			return;
		}
		int OnlyHomeCoin = 0;
		int OnlyCash = 0;
		int HomeCoinFirst = 0;
		homelandMan.GetFurnitureListCost(infos, out OnlyHomeCoin, out OnlyCash, out HomeCoinFirst);
		UEHomeCellMan homeCellMan = UEGlobal.GetHomeCellMan();
		UEHomeFurnitureMan furnitureMan = UEGlobal.GetFurnitureMan();
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (homeCellMan == null || furnitureMan == null || hostTreasure == null)
		{
			return;
		}
		int num = 0;
		if (UEGlobal.GetHostPackSet() != null)
		{
			num = UEGlobal.GetHostPackSet().GetItemNum(2523u);
		}
		long unbindcost = 0L;
		if (num >= OnlyHomeCoin + HomeCoinFirst)
		{
			homeCoinLabel.text = (OnlyHomeCoin + HomeCoinFirst).ToString();
			cashLabel.text = OnlyCash.ToString();
			homeCoinLabel.color = Color.green;
			cashLabel.color = ((!hostTreasure.CheckCash(OnlyCash, ref unbindcost, false)) ? Color.red : Color.green);
			return;
		}
		homeCoinLabel.text = num.ToString();
		cashLabel.text = (OnlyCash + HomeCoinFirst - num).ToString();
		if (num >= OnlyHomeCoin)
		{
			homeCoinLabel.color = Color.green;
			cashLabel.color = ((!hostTreasure.CheckCash(OnlyCash + HomeCoinFirst - num, ref unbindcost, false)) ? Color.red : Color.green);
		}
		else
		{
			homeCoinLabel.color = Color.red;
			cashLabel.color = Color.red;
		}
	}

	private void CellCreate(DlgGridCell cell, int index)
	{
		DlgHomeShoppingCartCell dlgHomeShoppingCartCell = cell as DlgHomeShoppingCartCell;
		if (dlgHomeShoppingCartCell != null && infos != null && infos.Count > index)
		{
			dlgHomeShoppingCartCell.Init(infos[index]);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		infos = null;
	}

	public DlgHomeShoppingCartCell GetCellByFurnitureMid(int id)
	{
		if (ScrollView != null)
		{
			List<DlgGridCell> cellList = ScrollView.GetCellList();
			for (int i = 0; i < cellList.Count; i++)
			{
				DlgHomeShoppingCartCell dlgHomeShoppingCartCell = cellList[i] as DlgHomeShoppingCartCell;
				if (dlgHomeShoppingCartCell != null && dlgHomeShoppingCartCell.Mid == id)
				{
					return dlgHomeShoppingCartCell;
				}
			}
		}
		return null;
	}

	public void PlayTweenByMid(int id)
	{
		DlgHomeShoppingCartCell cellByFurnitureMid = GetCellByFurnitureMid(id);
		if (cellByFurnitureMid != null)
		{
			cellByFurnitureMid.PlayTween();
		}
	}
}
