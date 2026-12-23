using UEEngine;
using UnityEngine;

public class UEHomeFurnitureSingleFixed : UEHomeFurnitureObjBase
{
	public UEHomeFurnitureSingleFixed(UEHomeFurnitureMan man)
		: base(man)
	{
	}

	public override bool InitDataConfig(uint tid, long mid)
	{
		if (base.InitDataConfig(tid, mid))
		{
			SetSpecialPosDir();
			return true;
		}
		return false;
	}

	protected override void OnMatterModelLoaded(UEEntityMessageParam param)
	{
		base.OnMatterModelLoaded(param);
		ResetDynCov();
	}

	public FurnitureInitInfo GetFurnitureInitInfo()
	{
		FurnitureInitInfo furnitureInitInfo = new FurnitureInitInfo();
		furnitureInitInfo.mid = base.MID;
		furnitureInitInfo.tid = base.TID;
		return furnitureInitInfo;
	}

	public void SetSpecialPosDir()
	{
		if (UEGlobal.GetHomelandMan() == null)
		{
			return;
		}
		UEHomeInstanceConf.HouseInfo currentHouseXML = UEGlobal.GetHomelandMan().GetCurrentHouseXML();
		if (currentHouseXML != null)
		{
			Vector3 pos = default(Vector3);
			Vector3 euler = default(Vector3);
			switch (type)
			{
			case UEHomeFurnitureType.DROPLIGHT:
				pos = currentHouseXML.LightPosXYZ;
				euler = currentHouseXML.LightDir;
				break;
			case UEHomeFurnitureType.FIREPLACE:
				pos = currentHouseXML.FirePlacePosXYZ;
				euler = currentHouseXML.FirePlaceDir;
				break;
			case UEHomeFurnitureType.WALL:
				pos = currentHouseXML.WallPosXYZ;
				euler = currentHouseXML.WallDir;
				break;
			case UEHomeFurnitureType.CEILING:
				pos = currentHouseXML.CeilingPosXYZ;
				euler = currentHouseXML.CeilingDir;
				break;
			case UEHomeFurnitureType.FLOOR:
				pos = currentHouseXML.FloorPosXYZ;
				euler = currentHouseXML.FloorDir;
				break;
			case UEHomeFurnitureType.WINDOW:
				pos = currentHouseXML.WindowPosXYZ;
				euler = currentHouseXML.WindowDir;
				break;
			case UEHomeFurnitureType.DOOR:
				pos = currentHouseXML.DoorPosXYZ;
				euler = currentHouseXML.DoorDir;
				break;
			}
			SetPos(pos);
			Quaternion quaternion = Quaternion.Euler(euler);
			SetDir(quaternion * Vector3.forward);
		}
	}

	public new bool CanAddShaow()
	{
		if (UEGlobal.GetHomelandMan() != null)
		{
			UEHomeInstanceConf.HouseInfo currentHouseXML = UEGlobal.GetHomelandMan().GetCurrentHouseXML();
			if (currentHouseXML != null)
			{
				return false;
			}
		}
		return false;
	}

	public override bool CanReceiverShaow()
	{
		if ((isBuy || !CanUseTransparent()) && UEGlobal.GetHomelandMan() != null)
		{
			UEHomeInstanceConf.HouseInfo currentHouseXML = UEGlobal.GetHomelandMan().GetCurrentHouseXML();
			if (currentHouseXML != null)
			{
				switch (type)
				{
				case UEHomeFurnitureType.FIREPLACE:
				case UEHomeFurnitureType.WALL:
				case UEHomeFurnitureType.CEILING:
				case UEHomeFurnitureType.FLOOR:
				case UEHomeFurnitureType.WINDOW:
				case UEHomeFurnitureType.DOOR:
					return true;
				}
			}
		}
		return false;
	}

	public override bool CanUseTransparent()
	{
		switch (type)
		{
		case UEHomeFurnitureType.DROPLIGHT:
		case UEHomeFurnitureType.FIREPLACE:
		case UEHomeFurnitureType.WALL:
		case UEHomeFurnitureType.CEILING:
		case UEHomeFurnitureType.FLOOR:
		case UEHomeFurnitureType.WINDOW:
		case UEHomeFurnitureType.DOOR:
			return false;
		default:
			return true;
		}
	}
}
