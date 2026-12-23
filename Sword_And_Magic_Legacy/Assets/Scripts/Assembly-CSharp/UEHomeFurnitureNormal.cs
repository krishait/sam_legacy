using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class UEHomeFurnitureNormal : UEHomeFurnitureObjBase
{
	public enum TheDirType
	{
		Z_MIN_FACE_TO_MAX = 0,
		X_MIN_FACE_TO_MAX = 1,
		Z_MAX_FACE_TO_MIN = 2,
		X_MAX_FACE_TO_MIN = 3,
		COUNT = 4
	}

	public class CellOffSet
	{
		public int XminOff;

		public int XmaxOff;

		public int ZminOff;

		public int ZmaxOff;
	}

	private UEHomeFurniturePlane CellPlane;

	public uint FurnitureMask;

	public int CellX;

	public int CellZ;

	public TheDirType dirType;

	public Vector3 EnitityOffSet;

	private int initCellX;

	private int initCellZ;

	private TheDirType initDirType;

	public bool isSelected;

	public bool allowRaise;

	public List<List<bool>> homeCells = new List<List<bool>>();

	public const int AUTO_ROTATE_RANGE = 2;

	public UEHomeFurnitureNormal(UEHomeFurnitureMan man)
		: base(man)
	{
	}

	public override bool Init(FurnitureInitInfo info)
	{
		initDirType = (TheDirType)info.dirType;
		initCellX = info.cellX;
		initCellZ = info.cellZ;
		InitHeight = base.ObjTransform.position.y;
		return base.Init(info);
	}

	public override bool InitDataConfig(uint tid, long mid)
	{
		if (base.InitDataConfig(tid, mid))
		{
			UEHomeCellMan homeCellMan = UEGlobal.GetHomeCellMan();
			if (homeCellMan != null)
			{
				homeCells = homeCellMan.GetCellBoolLstByMask((ulong)PositionMask, out EnitityOffSet);
			}
			if (type == UEHomeFurnitureType.MURAL)
			{
				EnitityOffSet.y = ConfigHeight;
			}
			SetFurnitureMask(mFurnitureConfig);
			SetCellXZ(initCellX, initCellZ);
			SetRotate(initDirType);
			return true;
		}
		return false;
	}

	public override bool InitModel()
	{
		base.InitModel();
		if (mHomeFurnitureObjEntity != null)
		{
			mHomeFurnitureObjEntity.LocalPosition = EnitityOffSet;
		}
		return true;
	}

	protected override void OnMatterModelLoaded(UEEntityMessageParam param)
	{
		base.OnMatterModelLoaded(param);
		if (mHomeFurnitureObjEntity == null || mHomeFurnitureObjEntity.ResStatus != ResStatus.OK)
		{
			mModelLoadAll = true;
			return;
		}
		mHomeFurnitureObjEntity.LocalPosition = EnitityOffSet;
		ResetDynCov();
		if (isSelected)
		{
			ShowCellPlane();
		}
	}

	public void SetFurnitureMask(FURNITURE_CONFIG config)
	{
		switch ((UEHomeFurnitureType)config.furniture_type)
		{
		case UEHomeFurnitureType.CARPET:
			FurnitureMask = 4u;
			break;
		case UEHomeFurnitureType.MURAL:
			FurnitureMask = 8u;
			break;
		case UEHomeFurnitureType.NORMAL:
			switch ((UEHomeFurniturePutType)config.put_type)
			{
			case UEHomeFurniturePutType.FALL:
				FurnitureMask = 1u;
				if (config.covered_access == 0)
				{
					allowRaise = false;
				}
				if (config.covered_access == 1)
				{
					allowRaise = true;
				}
				break;
			case UEHomeFurniturePutType.RAISE:
				FurnitureMask = 2u;
				break;
			}
			break;
		}
	}

	public CellOffSet GetCellOff()
	{
		CellOffSet cellOffSet = new CellOffSet();
		int num = 7;
		int num2 = 0;
		int num3 = 7;
		int num4 = 0;
		for (int i = 0; i < homeCells.Count; i++)
		{
			for (int j = 0; j < homeCells[i].Count; j++)
			{
				if (homeCells[i][j])
				{
					num = ((num >= j) ? j : num);
					num2 = ((num2 <= j) ? j : num2);
					num3 = ((num3 >= i) ? i : num3);
					num4 = ((num4 <= i) ? i : num4);
				}
			}
		}
		cellOffSet.XminOff = 3 - num;
		cellOffSet.ZminOff = 3 - num3;
		cellOffSet.XmaxOff = num2 - 3;
		cellOffSet.ZmaxOff = num4 - 3;
		return cellOffSet;
	}

	public void SetCellXZ(int cellX, int cellZ)
	{
		CellX = cellX;
		CellZ = cellZ;
		UEHomeCellMan homeCellMan = UEGlobal.GetHomeCellMan();
		if (homeCellMan != null)
		{
			Vector3 houseCellPos = homeCellMan.GetHouseCellPos(cellX, cellZ);
			SetPos(houseCellPos);
		}
		SetCurrentHeight();
	}

	public void SetCurrentDir()
	{
		if (type == UEHomeFurnitureType.MURAL)
		{
			TheDirType armDir = GetArmDir(2);
			SetRotate(armDir);
		}
	}

	private TheDirType GetArmDir(int expandRange = 0)
	{
		if (UEGlobal.GetHomelandMan() == null)
		{
			return dirType;
		}
		UEHomeInstanceConf.HouseInfo currentHouseXML = UEGlobal.GetHomelandMan().GetCurrentHouseXML();
		if (currentHouseXML == null)
		{
			return dirType;
		}
		CellOffSet cellOff = GetCellOff();
		TheDirType theDirType = dirType;
		if (cellOff != null)
		{
			if (CellX <= cellOff.XminOff + expandRange)
			{
				theDirType = TheDirType.X_MIN_FACE_TO_MAX;
				if (CellZ <= cellOff.ZminOff + expandRange)
				{
					if (dirType != theDirType)
					{
						theDirType = TheDirType.Z_MIN_FACE_TO_MAX;
					}
				}
				else if (CellZ >= currentHouseXML.cellZMax - 1 - cellOff.ZmaxOff - expandRange && dirType != theDirType)
				{
					theDirType = TheDirType.Z_MAX_FACE_TO_MIN;
				}
			}
			else if (CellX >= currentHouseXML.cellXMax - 1 - cellOff.XmaxOff - expandRange)
			{
				theDirType = TheDirType.X_MAX_FACE_TO_MIN;
				if (CellZ <= cellOff.ZminOff + expandRange)
				{
					if (dirType != theDirType)
					{
						theDirType = TheDirType.Z_MIN_FACE_TO_MAX;
					}
				}
				else if (CellZ >= currentHouseXML.cellZMax - 1 - cellOff.ZmaxOff - expandRange && dirType != theDirType)
				{
					theDirType = TheDirType.Z_MAX_FACE_TO_MIN;
				}
			}
			else if (CellZ <= cellOff.ZminOff + expandRange)
			{
				theDirType = TheDirType.Z_MIN_FACE_TO_MAX;
			}
			else if (CellZ >= currentHouseXML.cellZMax - 1 - cellOff.ZmaxOff - expandRange)
			{
				theDirType = TheDirType.Z_MAX_FACE_TO_MIN;
			}
		}
		return theDirType;
	}

	public void SetCurrentHeight()
	{
		float num = InitHeight;
		if (type == UEHomeFurnitureType.NORMAL)
		{
			num += GetCellHeightest();
		}
		if (UEGlobal.GetClientSpecialConf() != null && isSelected)
		{
			num += UEGlobal.GetClientSpecialConf().OnSelectUpHeight;
		}
		SetPos(new Vector3(base.ObjTransform.position.x, num, base.ObjTransform.position.z));
	}

	public float GetCellHeightest()
	{
		UEHomeCellMan homeCellMan = UEGlobal.GetHomeCellMan();
		if (homeCellMan == null)
		{
			return 0f;
		}
		float num = 0f;
		for (int i = 0; i < homeCells.Count; i++)
		{
			for (int j = 0; j < homeCells[i].Count; j++)
			{
				if (homeCells[i][j])
				{
					UEHomeCell cell = homeCellMan.GetCell(j, i, this);
					if (cell != null)
					{
						num = ((!(num > cell.height)) ? cell.height : num);
					}
				}
			}
		}
		return num;
	}

	private int GetRoteLeastTimes(int currentDir, int armDir, bool clockwise)
	{
		int num = 0;
		int num2 = 0;
		if (currentDir > armDir)
		{
			num = armDir + 4 - currentDir;
			num2 = currentDir - armDir;
		}
		else
		{
			num = armDir - currentDir;
			num2 = armDir + 4 - currentDir;
		}
		if (num > num2)
		{
			clockwise = false;
			return num2;
		}
		clockwise = true;
		return num;
	}

	public void SetRotate(TheDirType armDir)
	{
		List<List<bool>> list = homeCells;
		TheDirType theDirType = dirType;
		bool clockwise = true;
		int roteLeastTimes = GetRoteLeastTimes((int)dirType, (int)armDir, clockwise);
		for (int i = 0; i < roteLeastTimes; i++)
		{
			if (!Rotate(clockwise, i == roteLeastTimes))
			{
				homeCells = list;
				dirType = theDirType;
				SetObjRotation();
				return;
			}
		}
		SetCurrentHeight();
	}

	public bool Rotate(bool clockwise = true, bool judge = true)
	{
		UEHomeCellMan homeCellMan = UEGlobal.GetHomeCellMan();
		List<List<bool>> newList;
		if (homeCellMan != null && homeCellMan.RotateCell(homeCells, clockwise, out newList, this, judge))
		{
			homeCells = newList;
			dirType++;
			dirType = (TheDirType)((int)dirType % 4);
			SetObjRotation();
			return true;
		}
		return false;
	}

	private void SetObjRotation()
	{
		Vector3 eulerAngles = Vector3.zero;
		switch (dirType)
		{
		case TheDirType.Z_MIN_FACE_TO_MAX:
			eulerAngles = new Vector3(0f, 0f, 0f);
			break;
		case TheDirType.X_MIN_FACE_TO_MAX:
			eulerAngles = new Vector3(0f, 90f, 0f);
			break;
		case TheDirType.Z_MAX_FACE_TO_MIN:
			eulerAngles = new Vector3(0f, 180f, 0f);
			break;
		case TheDirType.X_MAX_FACE_TO_MIN:
			eulerAngles = new Vector3(0f, -90f, 0f);
			break;
		}
		base.ObjTransform.eulerAngles = eulerAngles;
	}

	public bool CanOneKeyBuy()
	{
		if (mFurnitureConfig != null && (isBuy || mFurnitureConfig.buy_type == 3))
		{
			return false;
		}
		return true;
	}

	public bool CanSelectFurnitureInDecoration()
	{
		if (FurnitureMask == 1 && allowRaise)
		{
			List<int> furnitureInCell = GetFurnitureInCell(CellSpecialFurnitureType.RAISE);
			if (furnitureInCell.Count > 0)
			{
				return false;
			}
		}
		return true;
	}

	public override void OnSelected()
	{
		UEGameRun gameRun = UEGlobal.GetGameRun();
		if (gameRun != null && UEGlobal.GetCamCtrlMan() != null && UEGlobal.GetCamCtrlMan().GetCurCtrlAsHome() != null)
		{
			ShowCellPlane();
			isSelected = true;
			SetCurrentHeight();
		}
	}

	public override void OnUnSelected()
	{
		UEGameRun gameRun = UEGlobal.GetGameRun();
		if (gameRun != null && UEGlobal.GetCamCtrlMan() != null && UEGlobal.GetCamCtrlMan().GetCurCtrlAsHome() != null)
		{
			isSelected = false;
			SetCurrentHeight();
		}
	}

	public void PutFurniture(bool putIn)
	{
		UEHomeCellMan homeCellMan = UEGlobal.GetHomeCellMan();
		if (homeCellMan == null || !isLegal(putIn))
		{
			return;
		}
		for (int i = 0; i < homeCells.Count; i++)
		{
			for (int j = 0; j < homeCells[i].Count; j++)
			{
				if (homeCells[i][j])
				{
					homeCellMan.SetCell(j, i, this, putIn);
				}
			}
		}
		if (putIn)
		{
			ResetDynCov();
			ResetFurnitureMesh();
		}
	}

	public bool IsDelayPut()
	{
		UEHomeFurnitureMan furnitureMan = UEGlobal.GetFurnitureMan();
		if (furnitureMan == null)
		{
			return false;
		}
		bool result = false;
		if (mFurnitureConfig != null && FurnitureMask == 2 && (isBuy || mFurnitureConfig.buy_type == 3))
		{
			result = true;
		}
		return result;
	}

	public bool isDelayDelete()
	{
		UEHomeFurnitureMan furnitureMan = UEGlobal.GetFurnitureMan();
		if (furnitureMan == null)
		{
			return false;
		}
		bool result = false;
		if (FurnitureMask == 2)
		{
			List<int> furnitureInCell = GetFurnitureInCell(CellSpecialFurnitureType.FALL);
			for (int i = 0; i < furnitureInCell.Count; i++)
			{
				UEHomeFurnitureNormal uEHomeFurnitureNormal = furnitureMan.GetFurnitureObj(furnitureInCell[i]) as UEHomeFurnitureNormal;
				if (uEHomeFurnitureNormal != null && uEHomeFurnitureNormal.mFurnitureConfig != null && !uEHomeFurnitureNormal.isBuy)
				{
					result = true;
				}
			}
		}
		return result;
	}

	public List<int> GetFurnitureInCell(CellSpecialFurnitureType specialType)
	{
		List<int> list = new List<int>();
		UEHomeCellMan homeCellMan = UEGlobal.GetHomeCellMan();
		if (homeCellMan == null)
		{
			return list;
		}
		for (int i = 0; i < homeCells.Count; i++)
		{
			for (int j = 0; j < homeCells[i].Count; j++)
			{
				if (!homeCells[i][j])
				{
					continue;
				}
				UEHomeCell cell = homeCellMan.GetCell(j, i, this);
				if (cell == null)
				{
					continue;
				}
				bool flag = false;
				for (int k = 0; k < list.Count; k++)
				{
					if (cell.specialFurnitureIDs[(int)specialType] == list[k])
					{
						flag = true;
					}
				}
				if (!flag && cell.specialFurnitureIDs[(int)specialType] > 0 && cell.IsFurnitureIdIn(base.MID))
				{
					list.Add(cell.specialFurnitureIDs[(int)specialType]);
				}
			}
		}
		return list;
	}

	public bool isLegal(bool putIn = true)
	{
		if (mFurnitureConfig == null)
		{
			return false;
		}
		if (putIn && type == UEHomeFurnitureType.NORMAL && mFurnitureConfig.put_type == 2)
		{
			FurnitureMask = 2u;
			allowRaise = false;
			if (isLegalBase())
			{
				return true;
			}
			FurnitureMask = 1u;
			return isLegalBase();
		}
		return isLegalBase();
	}

	public bool isLegalBase()
	{
		UEHomeCellMan homeCellMan = UEGlobal.GetHomeCellMan();
		if (homeCellMan == null)
		{
			return false;
		}
		bool flag = true;
		bool flag2 = false;
		if (homeCells != null)
		{
			for (int i = 0; i < homeCells.Count; i++)
			{
				if (homeCells[i] == null)
				{
					continue;
				}
				for (int j = 0; j < homeCells[i].Count; j++)
				{
					if (!homeCells[i][j])
					{
						continue;
					}
					if (type == UEHomeFurnitureType.MURAL)
					{
						int armDir = (int)GetArmDir();
						if (homeCellMan.isMurlPosIlegal(j, i, this, armDir))
						{
							flag2 = true;
						}
					}
					if (!homeCellMan.isCellLegal(j, i, this))
					{
						flag = false;
					}
				}
			}
		}
		if (type == UEHomeFurnitureType.MURAL)
		{
			if (flag2 && flag)
			{
				return true;
			}
			return false;
		}
		return flag;
	}

	public override bool RayTrace(UERayTrace pTraceInfo)
	{
		bool result = false;
		if (mHomeFurnitureObjEntity == null || mHomeFurnitureObjEntity.ResStatus != ResStatus.OK)
		{
			return false;
		}
		float hitDist = pTraceInfo.traceRt.hitDist;
		float hitDist2 = 0f;
		if (mHomeFurnitureObjEntity.IntersectRayForConvex(pTraceInfo, out hitDist2) && hitDist2 < hitDist)
		{
			pTraceInfo.traceRt.objectID = base.MID;
			pTraceInfo.traceRt.hitEntity = 7u;
			pTraceInfo.traceRt.hitDist = hitDist2;
			result = true;
		}
		return result;
	}

	public void PlaySelectSound()
	{
		if (UEEngineRoot.SoundMan != null)
		{
			UEEngineRoot.SoundMan.PlayUISound(mHomeFurnitureSelectSounds);
		}
	}

	public void PlayPutSound(bool isLegal)
	{
		if (UEEngineRoot.SoundMan != null)
		{
			if (isLegal)
			{
				UEEngineRoot.SoundMan.PlayUISound(mHomeFurniturePutValidSounds);
			}
			else
			{
				UEEngineRoot.SoundMan.PlayUISound(mHomeFurniturePutInValidSounds);
			}
		}
	}

	public void ShowCellPlane()
	{
		if (!mModelLoadAll)
		{
			return;
		}
		if (CellPlane == null)
		{
			CellPlane = new UEHomeFurniturePlane(base.ObjTransform, (ulong)PositionMask);
			if (UEGlobal.GetHomelandMan() != null && UEGlobal.GetHomelandMan().GetCurrentHouseXML() != null)
			{
				CellPlane.CreateMesh(UEGlobal.GetHomelandMan().GetCurrentHouseXML().cellLength);
			}
		}
		SetPlaneColor();
		CellPlane.Show();
	}

	public void HideCellPlane()
	{
		if (CellPlane != null)
		{
			CellPlane.Hide();
		}
	}

	public void DestroyCellPlane()
	{
		if (CellPlane != null)
		{
			CellPlane.Destroy();
		}
	}

	public override void Release()
	{
		PutFurniture(false);
		DestroyCellPlane();
		base.Release();
	}

	public void SetPlaneColor()
	{
		if (CellPlane != null)
		{
			CellPlane.SetColor(isLegal());
		}
	}

	public void SetPlaneColor(bool isLegal)
	{
		if (CellPlane != null)
		{
			CellPlane.SetColor(isLegal);
		}
	}

	public override void OnClick()
	{
		UELogMan.LogMsg(string.Concat(type, "Furniture onClick : ", base.MID));
	}

	public override bool CanReceiverShaow()
	{
		if (isBuy || !CanUseTransparent())
		{
			switch (type)
			{
			case UEHomeFurnitureType.CARPET:
				return true;
			case UEHomeFurnitureType.MURAL:
				return true;
			default:
				return false;
			}
		}
		return false;
	}

	public override bool CanAddShaow()
	{
		switch (type)
		{
		case UEHomeFurnitureType.CARPET:
			return false;
		case UEHomeFurnitureType.MURAL:
			return false;
		default:
			return true;
		}
	}
}
