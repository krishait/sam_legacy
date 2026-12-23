using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class UEHomeCellMan
{
	public const int cellNum = 7;

	public List<List<UEHomeCell>> homeCellsZX = new List<List<UEHomeCell>>();

	public int NeedDeleteFurnitureId = -1;

	public int PullbackFurniture = -1;

	public int CurrrentSelectForUI = -1;

	public int CurrrentSelectFurnitureId = -1;

	private int BeForeSelect_CellX;

	private int BeForeSelect_CellZ;

	private UEHomeFurnitureNormal.TheDirType BeForeSelect_Dir;

	public UEHomeFurnitureObjBase GetCurrentSelectFurnitureForUI()
	{
		if (UEGlobal.GetFurnitureMan() != null)
		{
			return UEGlobal.GetFurnitureMan().GetFurnitureObj(CurrrentSelectForUI);
		}
		return null;
	}

	public UEHomeFurnitureObjBase GetCurrentSelectFurniture()
	{
		if (UEGlobal.GetFurnitureMan() != null)
		{
			return UEGlobal.GetFurnitureMan().GetFurnitureObj(CurrrentSelectFurnitureId);
		}
		return null;
	}

	public void ResetCurrentSelectFurnitureCellPos()
	{
		UEHomeFurnitureNormal uEHomeFurnitureNormal = GetCurrentSelectFurniture() as UEHomeFurnitureNormal;
		if (uEHomeFurnitureNormal != null)
		{
			uEHomeFurnitureNormal.SetCellXZ(uEHomeFurnitureNormal.CellX, uEHomeFurnitureNormal.CellZ);
			uEHomeFurnitureNormal.SetPlaneColor();
		}
	}

	public bool Init()
	{
		return true;
	}

	public void InitHouseBaseCell()
	{
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		if (homelandMan == null)
		{
			return;
		}
		UEHomeInstanceConf.HouseInfo currentHouseXML = homelandMan.GetCurrentHouseXML();
		if (currentHouseXML == null)
		{
			return;
		}
		homeCellsZX.Clear();
		for (int i = 0; i < currentHouseXML.cellZMax; i++)
		{
			List<UEHomeCell> list = new List<UEHomeCell>();
			for (int j = 0; j < currentHouseXML.cellXMax; j++)
			{
				UEHomeCell uEHomeCell = new UEHomeCell();
				uEHomeCell.mask = 13u;
				list.Add(uEHomeCell);
			}
			homeCellsZX.Add(list);
		}
		if (currentHouseXML.forbidCells == null)
		{
			return;
		}
		for (int k = 0; k < currentHouseXML.forbidCells.Count; k++)
		{
			if (currentHouseXML.forbidCells[k].CellXZ != null)
			{
				int num = currentHouseXML.forbidCells[k].CellXZ[0];
				int num2 = currentHouseXML.forbidCells[k].CellXZ[1];
				if (homeCellsZX.Count > num2 && homeCellsZX[num2] != null && homeCellsZX[num2].Count > num && homeCellsZX[num2][num] != null)
				{
					homeCellsZX[num2][num].mask = currentHouseXML.forbidCells[k].Mask;
					continue;
				}
				UELogMan.LogError("HomeInstanceConf.xml ForBidCell Err: X:" + num + "Z:" + num2);
			}
		}
	}

	public Vector3 GetHouseCellPos(int CellX, int CellZ)
	{
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		if (homelandMan == null)
		{
			return Vector3.zero;
		}
		UEHomeInstanceConf.HouseInfo currentHouseXML = homelandMan.GetCurrentHouseXML();
		if (currentHouseXML != null && currentHouseXML.FirstCellPosXZ != null)
		{
			return new Vector3(currentHouseXML.FirstCellPosXZ[0] + currentHouseXML.cellLength * ((float)CellX + 0.5f), currentHouseXML.FloatBaseHight, currentHouseXML.FirstCellPosXZ[1] + currentHouseXML.cellLength * ((float)CellZ + 0.5f));
		}
		return Vector3.zero;
	}

	public int[] GetHouseCellXZ(Vector3 vecPos, UEHomeFurnitureNormal.CellOffSet offSet = null)
	{
		int[] array = new int[2];
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		if (homelandMan == null)
		{
			return array;
		}
		UEHomeInstanceConf.HouseInfo currentHouseXML = homelandMan.GetCurrentHouseXML();
		if (currentHouseXML != null && currentHouseXML.FirstCellPosXZ != null)
		{
			array[0] = Mathf.FloorToInt((vecPos.x - currentHouseXML.FirstCellPosXZ[0]) / currentHouseXML.cellLength);
			array[1] = Mathf.FloorToInt((vecPos.z - currentHouseXML.FirstCellPosXZ[1]) / currentHouseXML.cellLength);
			if (offSet != null)
			{
				array[0] = Mathf.Clamp(array[0], offSet.XminOff, currentHouseXML.cellXMax - 1 - offSet.XmaxOff);
				array[1] = Mathf.Clamp(array[1], offSet.ZminOff, currentHouseXML.cellZMax - 1 - offSet.ZmaxOff);
			}
			else
			{
				array[0] = Mathf.Clamp(array[0], 0, currentHouseXML.cellXMax - 1);
				array[1] = Mathf.Clamp(array[1], 0, currentHouseXML.cellZMax - 1);
			}
		}
		return array;
	}

	public float GetCellHighByPos(Vector3 vecPos)
	{
		float result = 0f;
		int[] houseCellXZ = GetHouseCellXZ(vecPos);
		if (houseCellXZ[1] < homeCellsZX.Count && homeCellsZX[houseCellXZ[1]] != null && houseCellXZ[0] < homeCellsZX[houseCellXZ[1]].Count && homeCellsZX[houseCellXZ[1]][houseCellXZ[0]] != null)
		{
			result = homeCellsZX[houseCellXZ[1]][houseCellXZ[0]].height;
		}
		return result;
	}

	public float GetHomeGiftHighByPos(Vector3 vecPos)
	{
		float num = GetCellHighByPos(vecPos);
		UEClientSpecialConf clientSpecialConf = UEGlobal.GetClientSpecialConf();
		if (clientSpecialConf != null)
		{
			num += clientSpecialConf.GiftHeight;
		}
		return num;
	}

	public int[] GetFurnitureInitCell()
	{
		int[] array = new int[2];
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		if (homelandMan == null)
		{
			return array;
		}
		UEHomeInstanceConf.HouseInfo currentHouseXML = homelandMan.GetCurrentHouseXML();
		if (currentHouseXML != null && currentHouseXML.FirstCellPosXZ != null)
		{
			array[0] = currentHouseXML.FurnitureInitCellXZ[0];
			array[1] = currentHouseXML.FurnitureInitCellXZ[1];
		}
		return array;
	}

	public List<List<bool>> GetCellBoolLstByMask(ulong mask, out Vector3 EnitityOffSet)
	{
		int num = 7;
		int num2 = 0;
		int num3 = 7;
		int num4 = 0;
		List<List<bool>> list = new List<List<bool>>();
		EnitityOffSet = default(Vector3);
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		if (homelandMan == null)
		{
			return list;
		}
		UEHomeInstanceConf.HouseInfo currentHouseXML = homelandMan.GetCurrentHouseXML();
		if (currentHouseXML == null)
		{
			return list;
		}
		for (int i = 0; i < 7; i++)
		{
			List<bool> list2 = new List<bool>();
			for (int j = 0; j < 7; j++)
			{
				if ((mask & (ulong)(1L << i * 7 + j)) != 0)
				{
					num = ((num >= j) ? j : num);
					num2 = ((num2 <= j) ? j : num2);
					num3 = ((num3 >= i) ? i : num3);
					num4 = ((num4 <= i) ? i : num4);
					list2.Add(true);
				}
				else
				{
					list2.Add(false);
				}
			}
			list.Add(list2);
		}
		float x = (0f - (float)(7 - (num + num2 + 1)) * 0.5f) * currentHouseXML.cellLength;
		float z = (0f - (float)(7 - (num3 + num4 + 1)) * 0.5f) * currentHouseXML.cellLength;
		EnitityOffSet = new Vector3(x, 0f, z);
		return list;
	}

	public bool RotateCell(List<List<bool>> oldLst, bool clockwise, out List<List<bool>> newList, UEHomeFurnitureNormal obj, bool judgeLegal)
	{
		newList = new List<List<bool>>();
		for (int i = 0; i < 7; i++)
		{
			List<bool> list = new List<bool>();
			for (int j = 0; j < 7; j++)
			{
				bool flag;
				if (clockwise)
				{
					flag = oldLst[j][6 - i];
					int[] worldCell;
					if (judgeLegal && flag && !GetWorldCellByFurnitureCellZX(j, 6 - i, obj, out worldCell))
					{
						return false;
					}
				}
				else
				{
					flag = oldLst[6 - j][i];
					int[] worldCell2;
					if (judgeLegal && flag && !GetWorldCellByFurnitureCellZX(6 - j, i, obj, out worldCell2))
					{
						return false;
					}
				}
				list.Add(flag);
			}
			newList.Add(list);
		}
		return true;
	}

	public void OnRotateFuriniture()
	{
		if (UEGlobal.GetFurnitureMan() != null)
		{
			UEHomeFurnitureNormal uEHomeFurnitureNormal = UEGlobal.GetFurnitureMan().GetFurnitureObj(CurrrentSelectFurnitureId) as UEHomeFurnitureNormal;
			if (uEHomeFurnitureNormal != null)
			{
				uEHomeFurnitureNormal.Rotate();
				uEHomeFurnitureNormal.SetPlaneColor();
			}
		}
	}

	public void OnDeleteFuriniture()
	{
		DeleteFuriniture(CurrrentSelectForUI);
	}

	public void DeleteFuriniture(int Mid, bool currentBuy = false)
	{
		if (UEGlobal.GetFurnitureMan() == null)
		{
			return;
		}
		UEHomeFurnitureObjBase furnitureObj = UEGlobal.GetFurnitureMan().GetFurnitureObj(Mid);
		if (furnitureObj == null)
		{
			return;
		}
		if (furnitureObj.isBuy)
		{
			if (furnitureObj.isPutFurniture())
			{
				UEC2SCmd.PutFurniture(furnitureObj.MID, 0, 0, 0, false, (int)furnitureObj.TID);
			}
		}
		else if (furnitureObj.isSingleFixed())
		{
			if (!currentBuy)
			{
				UEGlobal.GetFurnitureMan().DeleteFurnitureByIndex(Mid);
				UEGlobal.GetFurnitureMan().ResetSingleFixedFurniture(furnitureObj.type);
			}
		}
		else
		{
			UEGlobal.GetFurnitureMan().DeleteFurnitureByIndex(Mid);
		}
		if (Mid == CurrrentSelectFurnitureId)
		{
			CurrrentSelectFurnitureId = -1;
		}
		if (Mid == CurrrentSelectForUI)
		{
			CurrrentSelectForUI = -1;
		}
	}

	public void OnBuyCurrentFuriniture()
	{
		if (UEGlobal.GetFurnitureMan() == null || UEGlobal.GetHomelandMan() == null || CurrrentSelectForUI <= 0)
		{
			return;
		}
		UEHomeFurnitureObjBase furnitureObj = UEGlobal.GetFurnitureMan().GetFurnitureObj(CurrrentSelectForUI);
		if (furnitureObj == null)
		{
			return;
		}
		bool flag = true;
		if (!UEGlobal.GetHomelandMan().isFurnitureCanBuy(furnitureObj.TID, true))
		{
			return;
		}
		List<UEGSC2SBuyFurniture.BuyInfo> list = new List<UEGSC2SBuyFurniture.BuyInfo>();
		UEGSC2SBuyFurniture.BuyInfo buyInfo = new UEGSC2SBuyFurniture.BuyInfo();
		UEHomeFurnitureNormal uEHomeFurnitureNormal = furnitureObj as UEHomeFurnitureNormal;
		if (uEHomeFurnitureNormal != null)
		{
			flag = uEHomeFurnitureNormal.isLegal();
			buyInfo.statu = (flag ? 1 : 0);
			buyInfo.tid = (int)uEHomeFurnitureNormal.TID;
			buyInfo.cellX = uEHomeFurnitureNormal.CellX;
			buyInfo.cellZ = uEHomeFurnitureNormal.CellZ;
			buyInfo.dir = (int)uEHomeFurnitureNormal.dirType;
			buyInfo.previewId = uEHomeFurnitureNormal.MID;
			list.Add(buyInfo);
		}
		else
		{
			UEHomeFurnitureSingleFixed uEHomeFurnitureSingleFixed = furnitureObj as UEHomeFurnitureSingleFixed;
			if (uEHomeFurnitureSingleFixed != null)
			{
				buyInfo.statu = 1;
				buyInfo.tid = (int)furnitureObj.TID;
				buyInfo.previewId = uEHomeFurnitureSingleFixed.MID;
				list.Add(buyInfo);
			}
		}
		if (list.Count > 0)
		{
			UEC2SCmd.BuyFurniture(0, list);
		}
	}

	public bool CanCurrentFurinitureCompose(bool notify)
	{
		if (UEGlobal.GetFurnitureMan() != null && UEGlobal.GetHomelandMan() != null)
		{
			UEHomeFurnitureObjBase furnitureObj = UEGlobal.GetFurnitureMan().GetFurnitureObj(CurrrentSelectForUI);
			if (furnitureObj != null && UEGlobal.GetHomelandMan().isFurnitureCanCompose(furnitureObj.TID, notify))
			{
				return true;
			}
		}
		return false;
	}

	public void OnComposeCurrentFuriniture()
	{
		ComposeFuriniture(CurrrentSelectForUI);
	}

	public void ComposeFuriniture(int FurnitureId)
	{
		if (UEGlobal.GetFurnitureMan() == null || UEGlobal.GetHomelandMan() == null)
		{
			return;
		}
		UEHomeFurnitureObjBase furnitureObj = UEGlobal.GetFurnitureMan().GetFurnitureObj(FurnitureId);
		if (furnitureObj == null || !UEGlobal.GetHomelandMan().isFurnitureCanCompose(furnitureObj.TID, true))
		{
			return;
		}
		List<UEGSC2SBuyFurniture.BuyInfo> list = new List<UEGSC2SBuyFurniture.BuyInfo>();
		UEGSC2SBuyFurniture.BuyInfo buyInfo = new UEGSC2SBuyFurniture.BuyInfo();
		UEHomeFurnitureNormal uEHomeFurnitureNormal = furnitureObj as UEHomeFurnitureNormal;
		if (uEHomeFurnitureNormal != null)
		{
			buyInfo.statu = (uEHomeFurnitureNormal.isLegal() ? 1 : 0);
			buyInfo.tid = (int)uEHomeFurnitureNormal.TID;
			buyInfo.cellX = uEHomeFurnitureNormal.CellX;
			buyInfo.cellZ = uEHomeFurnitureNormal.CellZ;
			buyInfo.dir = (int)uEHomeFurnitureNormal.dirType;
			buyInfo.previewId = uEHomeFurnitureNormal.MID;
		}
		else
		{
			UEHomeFurnitureSingleFixed uEHomeFurnitureSingleFixed = furnitureObj as UEHomeFurnitureSingleFixed;
			if (uEHomeFurnitureSingleFixed != null)
			{
				buyInfo.statu = 1;
				buyInfo.tid = (int)uEHomeFurnitureSingleFixed.TID;
				buyInfo.previewId = uEHomeFurnitureSingleFixed.MID;
			}
		}
		list.Add(buyInfo);
		UEC2SCmd.BuyFurniture(0, list);
	}

	public void OnUpgradeCurrentFuriniture()
	{
		UpgradeFuriniture(CurrrentSelectForUI);
	}

	public void UpgradeFuriniture(int FurnitureId)
	{
		if (UEGlobal.GetFurnitureMan() == null || UEGlobal.GetHomeFunitureUpgradeMan() == null || UEGlobal.GetHomelandMan() == null)
		{
			return;
		}
		UEHomeFurnitureObjBase furnitureObj = UEGlobal.GetFurnitureMan().GetFurnitureObj(FurnitureId);
		if (furnitureObj == null || !UEGlobal.GetHomeFunitureUpgradeMan().CanUpgrade(furnitureObj.TID, true))
		{
			return;
		}
		FURNITURE_UPGRADE_CONFIG upgradeConfigByFurnitureTid = UEGlobal.GetHomeFunitureUpgradeMan().GetUpgradeConfigByFurnitureTid(furnitureObj.TID);
		if (upgradeConfigByFurnitureTid == null)
		{
			return;
		}
		uint id = upgradeConfigByFurnitureTid.id;
		uint tID = furnitureObj.TID;
		bool isSet = false;
		int cellX = 0;
		int cellZ = 0;
		int dir = 0;
		int previewId = 0;
		uint oldFurnitureId = UEGlobal.GetHomeFunitureUpgradeMan().GetOldFurnitureId(tID);
		int firstUnusedFurniture = UEGlobal.GetHomelandMan().GetFirstUnusedFurniture(oldFurnitureId);
		UEHomeFurnitureNormal uEHomeFurnitureNormal = furnitureObj as UEHomeFurnitureNormal;
		if (uEHomeFurnitureNormal != null)
		{
			isSet = uEHomeFurnitureNormal.isLegal();
			cellX = uEHomeFurnitureNormal.CellX;
			cellZ = uEHomeFurnitureNormal.CellZ;
			dir = (int)uEHomeFurnitureNormal.dirType;
			previewId = uEHomeFurnitureNormal.MID;
		}
		else
		{
			UEHomeFurnitureSingleFixed uEHomeFurnitureSingleFixed = furnitureObj as UEHomeFurnitureSingleFixed;
			if (uEHomeFurnitureSingleFixed != null)
			{
				isSet = true;
				previewId = uEHomeFurnitureSingleFixed.MID;
			}
		}
		UEC2SCmd.UpgradeFurniture(dir, cellX, cellZ, isSet, tID, id, previewId, firstUnusedFurniture);
	}

	public void OnSelectFurnitureCell(uint Tid, bool OpenFormShop)
	{
		DATA_TYPE dt;
		FURNITURE_CONFIG fURNITURE_CONFIG = UEGlobal.GetDataMan().GetData(Tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as FURNITURE_CONFIG;
		if (fURNITURE_CONFIG == null || UEGlobal.GetFurnitureMan() == null || UEGlobal.GetHomelandMan() == null)
		{
			return;
		}
		if (UEGlobal.GetFurnitureMan().isCurrentUsingSingleFixed(Tid))
		{
			UEHomeFurnitureSingleFixed singleFixedFurnitureByType = UEGlobal.GetFurnitureMan().GetSingleFixedFurnitureByType((UEHomeFurnitureType)fURNITURE_CONFIG.furniture_type);
			if (singleFixedFurnitureByType != null && !singleFixedFurnitureByType.isBuy)
			{
				SelectFurnitureInDecorate(singleFixedFurnitureByType.MID);
			}
			return;
		}
		int[] furnitureInitCell = GetFurnitureInitCell();
		FurnitureInitInfo furnitureInitInfo = new FurnitureInitInfo();
		furnitureInitInfo.tid = Tid;
		furnitureInitInfo.cellX = furnitureInitCell[0];
		furnitureInitInfo.cellZ = furnitureInitCell[1];
		FurnitureMoveEnd();
		UEHomeFurnitureNormal uEHomeFurnitureNormal = UEGlobal.GetFurnitureMan().GetFurnitureObj(PullbackFurniture) as UEHomeFurnitureNormal;
		if (uEHomeFurnitureNormal != null && !uEHomeFurnitureNormal.isLegal())
		{
			DeleteFuriniture(PullbackFurniture);
		}
		PullbackFurniture = -1;
		if (UEGlobal.GetHomelandMan().GetFurnitureNumByTid(Tid)[2] > 0)
		{
			int firstUnusedFurniture = UEGlobal.GetHomelandMan().GetFirstUnusedFurniture(Tid);
			if (firstUnusedFurniture == -1)
			{
				return;
			}
			furnitureInitInfo.mid = firstUnusedFurniture;
			if (UEHomeFurnitureMan.GetLogicType((UEHomeFurnitureType)fURNITURE_CONFIG.furniture_type) == FurnitureLogicType.SingleFixed)
			{
				if ((UEGlobal.GetHomelandMan().GetCurrentHouseTypeMask() & fURNITURE_CONFIG.home_type) > 0)
				{
					UEC2SCmd.PutFurniture(firstUnusedFurniture, 0, 0, 0, true, (int)Tid);
					return;
				}
				UEGlobal.GetFurnitureMan().AddBuyFurniture(furnitureInitInfo);
				SelectFurnitureInDecorate(firstUnusedFurniture);
			}
			else if (UEHomeFurnitureMan.GetLogicType((UEHomeFurnitureType)fURNITURE_CONFIG.furniture_type) == FurnitureLogicType.Normal)
			{
				UEGlobal.GetFurnitureMan().AddBuyFurniture(furnitureInitInfo);
				SelectFurnitureInDecorate(firstUnusedFurniture);
				if (UEGlobal.GetCamCtrlMan() != null && UEGlobal.GetCamCtrlMan().GetCurCtrlAsHome() != null)
				{
					UEGlobal.GetCamCtrlMan().GetCurCtrlAsHome().Reset();
				}
			}
			return;
		}
		if (UEHomeFurnitureMan.GetLogicType((UEHomeFurnitureType)fURNITURE_CONFIG.furniture_type) == FurnitureLogicType.SingleFixed && UEGlobal.GetHomelandMan().GetFurnitureNumByTid(Tid)[0] > 0)
		{
			List<int> inUseFurnitureMidsByTid = UEGlobal.GetHomelandMan().GetInUseFurnitureMidsByTid(Tid);
			if (inUseFurnitureMidsByTid != null && inUseFurnitureMidsByTid.Count > 0)
			{
				furnitureInitInfo.mid = inUseFurnitureMidsByTid[0];
				UEGlobal.GetFurnitureMan().AddBuyFurniture(furnitureInitInfo);
				SelectFurnitureInDecorate(inUseFurnitureMidsByTid[0]);
				return;
			}
		}
		if (OpenFormShop)
		{
			if (UEHomeFurnitureMan.GetLogicType((UEHomeFurnitureType)fURNITURE_CONFIG.furniture_type) == FurnitureLogicType.Normal && UEGlobal.GetCamCtrlMan() != null && UEGlobal.GetCamCtrlMan().GetCurCtrlAsHome() != null)
			{
				UEGlobal.GetCamCtrlMan().GetCurCtrlAsHome().Reset();
			}
			int mid = UEGlobal.GetFurnitureMan().AddPreviewFurniture(furnitureInitInfo);
			SelectFurnitureInDecorate(mid);
			return;
		}
		UEHomeFunitureUpgradeMan homeFunitureUpgradeMan = UEGlobal.GetHomeFunitureUpgradeMan();
		if (homeFunitureUpgradeMan == null)
		{
			return;
		}
		if (homeFunitureUpgradeMan.CanUpgradeBase(furnitureInitInfo.tid))
		{
			if (UEHomeFurnitureMan.GetLogicType((UEHomeFurnitureType)fURNITURE_CONFIG.furniture_type) == FurnitureLogicType.Normal && UEGlobal.GetCamCtrlMan() != null && UEGlobal.GetCamCtrlMan().GetCurCtrlAsHome() != null)
			{
				UEGlobal.GetCamCtrlMan().GetCurCtrlAsHome().Reset();
			}
			int mid2 = UEGlobal.GetFurnitureMan().AddPreviewFurniture(furnitureInitInfo);
			SelectFurnitureInDecorate(mid2);
		}
		else
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("HOME_DECORATION_USE_BUY_ERR"));
		}
	}

	public bool CanPutFurnitureInCurrentHouseForUI()
	{
		if (UEGlobal.GetFurnitureMan() != null)
		{
			UEHomeFurnitureObjBase furnitureObj = UEGlobal.GetFurnitureMan().GetFurnitureObj(CurrrentSelectForUI);
			if (furnitureObj != null)
			{
				return CanPutFurnitureInCurrentHouse(furnitureObj.TID);
			}
		}
		return false;
	}

	public bool CanPutFurnitureInCurrentHouse()
	{
		if (UEGlobal.GetFurnitureMan() != null)
		{
			UEHomeFurnitureObjBase furnitureObj = UEGlobal.GetFurnitureMan().GetFurnitureObj(CurrrentSelectFurnitureId);
			if (furnitureObj != null)
			{
				return CanPutFurnitureInCurrentHouse(furnitureObj.TID);
			}
		}
		return false;
	}

	public bool CanPutFurnitureInCurrentHouse(uint Tid)
	{
		DataMan dataMan = UEGlobal.GetDataMan();
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		if (dataMan != null && homelandMan != null)
		{
			DATA_TYPE dt;
			FURNITURE_CONFIG fURNITURE_CONFIG = dataMan.GetData(Tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as FURNITURE_CONFIG;
			if (fURNITURE_CONFIG != null && (homelandMan.GetCurrentHouseTypeMask() & fURNITURE_CONFIG.home_type) > 0)
			{
				return true;
			}
		}
		return false;
	}

	public bool GetWorldCellByFurnitureCellZX(int localCellX, int localCellZ, UEHomeFurnitureNormal Obj, out int[] worldCell)
	{
		worldCell = new int[2];
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		if (homelandMan == null || Obj == null)
		{
			return false;
		}
		UEHomeInstanceConf.HouseInfo currentHouseXML = homelandMan.GetCurrentHouseXML();
		if (currentHouseXML != null)
		{
			int cellXMax = currentHouseXML.cellXMax;
			int cellZMax = currentHouseXML.cellZMax;
			int num = Obj.CellX + localCellX - 3;
			int num2 = Obj.CellZ + localCellZ - 3;
			worldCell[0] = num2;
			worldCell[1] = num;
			if (num < 0 || num2 < 0 || num >= cellXMax || num2 >= cellZMax)
			{
				return false;
			}
			return true;
		}
		return false;
	}

	public UEHomeCell GetCell(int localCellX, int localCellZ, UEHomeFurnitureNormal Obj)
	{
		if (Obj == null)
		{
			return null;
		}
		int[] worldCell;
		if (GetWorldCellByFurnitureCellZX(localCellX, localCellZ, Obj, out worldCell) && homeCellsZX.Count > worldCell[0] && homeCellsZX[worldCell[0]] != null && homeCellsZX[worldCell[0]].Count > worldCell[1])
		{
			return homeCellsZX[worldCell[0]][worldCell[1]];
		}
		return null;
	}

	public void SetCell(int localCellX, int localCellZ, UEHomeFurnitureNormal Obj, bool putIn)
	{
		UEHomeCell cell = GetCell(localCellX, localCellZ, Obj);
		if (cell == null || homeCellsZX.Count <= 0)
		{
			return;
		}
		if (putIn)
		{
			if (!cell.IsFurnitureIdIn(Obj.MID))
			{
				cell.mask &= ~Obj.FurnitureMask;
				if (Obj.allowRaise)
				{
					cell.mask |= 2u;
				}
				if (Obj.FurnitureMask == 1)
				{
					cell.specialFurnitureIDs[1] = Obj.MID;
				}
				else if (Obj.FurnitureMask == 2)
				{
					cell.specialFurnitureIDs[0] = Obj.MID;
				}
				if (!cell.IsFurnitureIdIn(Obj.MID))
				{
					cell.otherIds.Add(Obj.MID);
				}
				if (Obj.type == UEHomeFurnitureType.NORMAL)
				{
					cell.height += Obj.ConfigHeight;
				}
			}
		}
		else if (cell.IsFurnitureIdIn(Obj.MID))
		{
			cell.mask |= Obj.FurnitureMask;
			if (Obj.FurnitureMask == 1)
			{
				cell.specialFurnitureIDs[1] = -1;
			}
			else if (Obj.FurnitureMask == 2)
			{
				cell.specialFurnitureIDs[0] = -1;
			}
			if (Obj.allowRaise)
			{
				cell.mask &= 4294967293u;
			}
			if (cell.IsFurnitureIdIn(Obj.MID))
			{
				cell.otherIds.Remove(Obj.MID);
			}
			if (Obj.type == UEHomeFurnitureType.NORMAL)
			{
				cell.height -= Obj.ConfigHeight;
			}
		}
	}

	public bool isMurlPosIlegal(int localCellX, int localCellZ, UEHomeFurnitureNormal Obj, int armDir)
	{
		if (UEGlobal.GetHomelandMan() == null || Obj == null)
		{
			return false;
		}
		UEHomeInstanceConf.HouseInfo currentHouseXML = UEGlobal.GetHomelandMan().GetCurrentHouseXML();
		if (currentHouseXML == null)
		{
			return false;
		}
		if (Obj.dirType != (UEHomeFurnitureNormal.TheDirType)armDir)
		{
			return false;
		}
		int[] worldCell;
		if (GetWorldCellByFurnitureCellZX(localCellX, localCellZ, Obj, out worldCell) && homeCellsZX.Count > worldCell[0] && homeCellsZX[worldCell[0]] != null && homeCellsZX[worldCell[0]].Count > worldCell[1])
		{
			int num = worldCell[0];
			int num2 = worldCell[1];
			if (num2 == 0 || num2 == currentHouseXML.cellXMax - 1 || num == 0 || num == currentHouseXML.cellZMax - 1)
			{
				return true;
			}
		}
		return false;
	}

	public bool isCellLegal(int localCellX, int localCellZ, UEHomeFurnitureNormal Obj)
	{
		if (Obj == null)
		{
			return false;
		}
		UEHomeCell cell = GetCell(localCellX, localCellZ, Obj);
		if (cell != null && homeCellsZX.Count > 0 && ((cell.mask & Obj.FurnitureMask) != 0 || cell.IsFurnitureIdIn(Obj.MID)))
		{
			return true;
		}
		return false;
	}

	public bool ProcessMessage(UEMsg msg)
	{
		switch (msg.id)
		{
		case 400:
			OnMsgTap(msg);
			break;
		case 402:
			OnMsgMovingFurniture(msg);
			break;
		case 403:
			OnMsgMoveEndFurniture(msg);
			break;
		}
		return true;
	}

	private void OnMsgTap(UEMsg msg)
	{
		if (!CanPutFurnitureInCurrentHouse() && GetCurrentSelectFurniture() != null && GetCurrentSelectFurniture().mModelLoadAll)
		{
			DeleteFuriniture(CurrrentSelectFurnitureId);
		}
		Vector2 vector = new Vector2(UEMathUtil.Fix16ToFloat(msg.param1), UEMathUtil.Fix16ToFloat(msg.param2));
		Ray ray = UEEngineRoot.UECamera.Camera.ScreenPointToRay(vector);
		UELogMan.LogError("OnMsgTap tapPos:" + vector);
		UETraceRt traceRt;
		if (UECollision.RayTrace(ray.origin, ray.direction, 2000f, out traceRt, 3u))
		{
			long objectID = traceRt.objectID;
			uint hitEntity = traceRt.hitEntity;
			if (hitEntity == 7)
			{
				SelectFurnitureInDecorate((int)objectID);
			}
		}
	}

	private void OnMsgMovingFurniture(UEMsg msg)
	{
		if (!CanPutFurnitureInCurrentHouse() && GetCurrentSelectFurniture() != null && GetCurrentSelectFurniture().mModelLoadAll)
		{
			DeleteFuriniture(CurrrentSelectFurnitureId);
		}
		Vector2 vector = new Vector2(UEMathUtil.Fix16ToFloat(msg.param1), UEMathUtil.Fix16ToFloat(msg.param2));
		Ray ray = UEEngineRoot.UECamera.Camera.ScreenPointToRay(vector);
		UETraceRt traceRt;
		if (UECollision.RayTrace(ray.origin, ray.direction, 2000f, out traceRt, 1u))
		{
			uint hitEntity = traceRt.hitEntity;
			if (hitEntity == 1 || hitEntity == 2)
			{
				MoveFurniture(traceRt.hitPos);
			}
		}
	}

	private void OnMsgMoveEndFurniture(UEMsg msg)
	{
		FurnitureMoveEnd();
	}

	public static bool PickCurSelectedFurniture(ref Finger finger, bool twoFinger)
	{
		if (finger == null)
		{
			return false;
		}
		if (UEGlobal.GetHomeCellMan() != null && UEGlobal.GetHomeCellMan().CurrrentSelectFurnitureId >= 0)
		{
			Vector2 vector = ((!twoFinger) ? finger.startPosition : finger.complexStartPosition);
			Ray ray = UEEngineRoot.UECamera.Camera.ScreenPointToRay(vector);
			UETraceRt traceRt;
			if (UECollision.RayTrace(ray.origin, ray.direction, 2000f, out traceRt, 3u))
			{
				long objectID = traceRt.objectID;
				if (UEGlobal.GetHomeCellMan().CurrrentSelectFurnitureId == objectID)
				{
					uint hitEntity = traceRt.hitEntity;
					if (hitEntity == 7)
					{
						UEHomeFurnitureObjBase currentSelectFurniture = UEGlobal.GetHomeCellMan().GetCurrentSelectFurniture();
						if (currentSelectFurniture != null)
						{
							finger.pickedObject = currentSelectFurniture.ObjTransform.gameObject;
							return true;
						}
					}
				}
			}
		}
		return false;
	}

	public void RecoverSelectFurnitureForUI()
	{
		if (UEGlobal.GetFurnitureMan() != null)
		{
			UEHomeFurnitureObjBase furnitureObj = UEGlobal.GetFurnitureMan().GetFurnitureObj(CurrrentSelectForUI);
			if (furnitureObj != null)
			{
				furnitureObj.SetSelectShader(false);
			}
			CurrrentSelectForUI = -1;
		}
	}

	public void SelectFurnitureForUI(int mid)
	{
		if (UEGlobal.GetFurnitureMan() == null)
		{
			return;
		}
		if (CurrrentSelectForUI != mid)
		{
			RecoverSelectFurnitureForUI();
			CurrrentSelectForUI = mid;
			UEHomeFurnitureNormal uEHomeFurnitureNormal = UEGlobal.GetFurnitureMan().GetFurnitureObj(CurrrentSelectForUI) as UEHomeFurnitureNormal;
			if (uEHomeFurnitureNormal != null)
			{
				if (uEHomeFurnitureNormal.CanSelectFurnitureInDecoration())
				{
					uEHomeFurnitureNormal.SetSelectShader(true);
				}
				else
				{
					CurrrentSelectForUI = -1;
				}
			}
		}
		DlgHomeDecoration dialog = UEGlobal.GetUIMan().GetDialog<DlgHomeDecoration>();
		if (dialog != null && !dialog.IsComposeAnimation())
		{
			dialog.Refresh();
		}
	}

	public void SelectFurnitureInDecorate(int mid)
	{
		if (UEGlobal.GetFurnitureMan() == null)
		{
			return;
		}
		if (CurrrentSelectFurnitureId != mid)
		{
			UEHomeFurnitureNormal uEHomeFurnitureNormal = UEGlobal.GetFurnitureMan().GetFurnitureObj(CurrrentSelectFurnitureId) as UEHomeFurnitureNormal;
			if (uEHomeFurnitureNormal != null)
			{
				if (!uEHomeFurnitureNormal.isLegal())
				{
					uEHomeFurnitureNormal.SetRotate(BeForeSelect_Dir);
					uEHomeFurnitureNormal.SetCellXZ(BeForeSelect_CellX, BeForeSelect_CellZ);
					uEHomeFurnitureNormal.SetPlaneColor(false);
					PullbackFurniture = uEHomeFurnitureNormal.MID;
				}
				FurnitureMoveEnd();
			}
			CurrrentSelectFurnitureId = mid;
			UEHomeFurnitureObjBase furnitureObj = UEGlobal.GetFurnitureMan().GetFurnitureObj(CurrrentSelectFurnitureId);
			if (furnitureObj != null)
			{
				UEHomeFurnitureNormal uEHomeFurnitureNormal2 = furnitureObj as UEHomeFurnitureNormal;
				if (uEHomeFurnitureNormal2 != null)
				{
					if (uEHomeFurnitureNormal2.CanSelectFurnitureInDecoration())
					{
						uEHomeFurnitureNormal2.PlaySelectSound();
						uEHomeFurnitureNormal2.PutFurniture(false);
						BeForeSelect_CellX = uEHomeFurnitureNormal2.CellX;
						BeForeSelect_CellZ = uEHomeFurnitureNormal2.CellZ;
						BeForeSelect_Dir = uEHomeFurnitureNormal2.dirType;
						uEHomeFurnitureNormal2.OnSelected();
					}
					else
					{
						CurrrentSelectFurnitureId = -1;
					}
				}
			}
		}
		else
		{
			UEHomeFurnitureObjBase furnitureObj2 = UEGlobal.GetFurnitureMan().GetFurnitureObj(CurrrentSelectFurnitureId);
			UEHomeFurnitureNormal uEHomeFurnitureNormal3 = furnitureObj2 as UEHomeFurnitureNormal;
			if (uEHomeFurnitureNormal3 != null && uEHomeFurnitureNormal3.isSelected)
			{
				if (!uEHomeFurnitureNormal3.isLegal())
				{
					uEHomeFurnitureNormal3.SetRotate(BeForeSelect_Dir);
					uEHomeFurnitureNormal3.SetCellXZ(BeForeSelect_CellX, BeForeSelect_CellZ);
					uEHomeFurnitureNormal3.SetPlaneColor(false);
				}
				FurnitureMoveEnd();
			}
		}
		SelectFurnitureForUI(mid);
	}

	public void FurnitureMoveEnd()
	{
		if (UEGlobal.GetFurnitureMan() == null || UEGlobal.GetHomeCellMan() == null)
		{
			return;
		}
		UEHomeFurnitureNormal uEHomeFurnitureNormal = UEGlobal.GetFurnitureMan().GetFurnitureObj(CurrrentSelectFurnitureId) as UEHomeFurnitureNormal;
		if (uEHomeFurnitureNormal == null)
		{
			return;
		}
		if (!uEHomeFurnitureNormal.isLegal())
		{
			NeedDeleteFurnitureId = CurrrentSelectFurnitureId;
			uEHomeFurnitureNormal.PlayPutSound(false);
			return;
		}
		uEHomeFurnitureNormal.PlayPutSound(true);
		if (NeedDeleteFurnitureId == CurrrentSelectFurnitureId)
		{
			NeedDeleteFurnitureId = -1;
		}
		int[] furnitureInitCell = UEGlobal.GetHomeCellMan().GetFurnitureInitCell();
		if (uEHomeFurnitureNormal.CellX == furnitureInitCell[0] && uEHomeFurnitureNormal.CellZ == furnitureInitCell[1])
		{
			NeedDeleteFurnitureId = CurrrentSelectFurnitureId;
		}
		bool flag = NeedDeleteFurnitureId == CurrrentSelectFurnitureId;
		CurrrentSelectFurnitureId = -1;
		uEHomeFurnitureNormal.HideCellPlane();
		uEHomeFurnitureNormal.OnUnSelected();
		uEHomeFurnitureNormal.PutFurniture(true);
		if (!flag)
		{
			if (uEHomeFurnitureNormal.IsDelayPut() && UEGlobal.GetFurnitureMan() != null)
			{
				UEGlobal.GetFurnitureMan().AddInDelayPutIndexList(uEHomeFurnitureNormal.MID);
			}
			if (uEHomeFurnitureNormal.isDelayDelete() && UEGlobal.GetFurnitureMan() != null)
			{
				UEGlobal.GetFurnitureMan().AddInDelayDeleteList(uEHomeFurnitureNormal.MID);
			}
			if (uEHomeFurnitureNormal.isBuy)
			{
				UEC2SCmd.PutFurniture(uEHomeFurnitureNormal.MID, (int)uEHomeFurnitureNormal.dirType, uEHomeFurnitureNormal.CellX, uEHomeFurnitureNormal.CellZ, true, (int)uEHomeFurnitureNormal.TID);
			}
		}
	}

	private void MoveFurniture(Vector3 hitpos)
	{
		if (UEGlobal.GetFurnitureMan() == null)
		{
			return;
		}
		UEHomeFurnitureNormal uEHomeFurnitureNormal = UEGlobal.GetFurnitureMan().GetFurnitureObj(CurrrentSelectFurnitureId) as UEHomeFurnitureNormal;
		if (uEHomeFurnitureNormal != null)
		{
			if (uEHomeFurnitureNormal.type == UEHomeFurnitureType.MURAL)
			{
				uEHomeFurnitureNormal.SetCurrentDir();
			}
			int[] houseCellXZ = GetHouseCellXZ(hitpos, uEHomeFurnitureNormal.GetCellOff());
			uEHomeFurnitureNormal.SetCellXZ(houseCellXZ[0], houseCellXZ[1]);
			if (uEHomeFurnitureNormal.isLegal())
			{
				uEHomeFurnitureNormal.SetPlaneColor(true);
			}
			else
			{
				uEHomeFurnitureNormal.SetPlaneColor(false);
			}
		}
	}
}
