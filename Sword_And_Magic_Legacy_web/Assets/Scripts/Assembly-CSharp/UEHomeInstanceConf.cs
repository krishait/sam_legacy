using System;
using System.Collections.Generic;
using System.Xml;
using UnityEngine;

public class UEHomeInstanceConf : UEXmlConfigBase
{
	public class HouseInfo
	{
		public int type;

		public float cellLength;

		public int cellXMax;

		public int cellZMax;

		public float FloatBaseHight;

		public float[] FirstCellPosXZ;

		public int[] FurnitureInitCellXZ;

		public Vector3 MaidPosXYZ;

		public Vector3 MaidDir;

		public Vector3 InitCameraPosXYZ;

		public Vector3 InitCameraDir;

		public Vector3 LightPosXYZ;

		public Vector3 LightDir;

		public Vector3 FirePlacePosXYZ;

		public Vector3 FirePlaceDir;

		public Vector3 WallPosXYZ;

		public Vector3 WallDir;

		public Vector3 CeilingPosXYZ;

		public Vector3 CeilingDir;

		public Vector3 FloorPosXYZ;

		public Vector3 FloorDir;

		public Vector3 WindowPosXYZ;

		public Vector3 WindowDir;

		public Vector3 DoorPosXYZ;

		public Vector3 DoorDir;

		public List<ForbidCell> forbidCells;
	}

	public struct ForbidCell
	{
		public int[] CellXZ;

		public uint Mask;
	}

	public List<HouseInfo> houseInfo = new List<HouseInfo>();

	protected override void ParseData(XmlDocument document)
	{
		this.houseInfo.Clear();
		XmlElement xmlElement = document["Root"];
		XmlNodeList elementsByTagName = xmlElement.GetElementsByTagName("House");
		if (elementsByTagName == null || elementsByTagName.Count <= 0)
		{
			return;
		}
		foreach (XmlElement item2 in elementsByTagName)
		{
			HouseInfo houseInfo = new HouseInfo();
			houseInfo.type = UEXmlTools.GetInt(item2, "Type");
			houseInfo.cellLength = UEXmlTools.GetFloat(item2, "CellLength");
			houseInfo.cellXMax = UEXmlTools.GetInt(item2, "CellXMax");
			houseInfo.cellZMax = UEXmlTools.GetInt(item2, "CellZMax");
			houseInfo.FloatBaseHight = UEXmlTools.GetFloat(item2, "BaseHight");
			houseInfo.FirstCellPosXZ = UEXmlTools.GetFloatArray(item2, "FirstCellPosXZ");
			houseInfo.FurnitureInitCellXZ = UEXmlTools.GetIntArray(item2, "FurnitureInitCellXZ");
			if (houseInfo.FurnitureInitCellXZ == null)
			{
				houseInfo.FurnitureInitCellXZ = new int[2]
				{
					houseInfo.cellXMax / 2,
					houseInfo.cellZMax / 2
				};
			}
			houseInfo.MaidPosXYZ = UEXmlTools.GetVector3(item2, "MaidPosXYZ");
			houseInfo.MaidDir = UEXmlTools.GetVector3(item2, "MaidDir");
			houseInfo.InitCameraPosXYZ = UEXmlTools.GetVector3(item2, "InitCameraPosXYZ");
			houseInfo.InitCameraDir = UEXmlTools.GetVector3(item2, "InitCameraDir");
			houseInfo.LightPosXYZ = UEXmlTools.GetVector3(item2, "LightPosXYZ");
			houseInfo.LightDir = UEXmlTools.GetVector3(item2, "LightDir");
			houseInfo.FirePlacePosXYZ = UEXmlTools.GetVector3(item2, "FirePlacePosXYZ");
			houseInfo.FirePlaceDir = UEXmlTools.GetVector3(item2, "FirePlaceDir");
			houseInfo.WallPosXYZ = UEXmlTools.GetVector3(item2, "WallPosXYZ");
			houseInfo.WallDir = UEXmlTools.GetVector3(item2, "WallDir");
			houseInfo.CeilingPosXYZ = UEXmlTools.GetVector3(item2, "CeilingPosXYZ");
			houseInfo.CeilingDir = UEXmlTools.GetVector3(item2, "CeilingDir");
			houseInfo.FloorPosXYZ = UEXmlTools.GetVector3(item2, "FloorPosXYZ");
			houseInfo.FloorDir = UEXmlTools.GetVector3(item2, "FloorDir");
			houseInfo.WindowPosXYZ = UEXmlTools.GetVector3(item2, "WindowPosXYZ");
			houseInfo.WindowDir = UEXmlTools.GetVector3(item2, "WindowDir");
			houseInfo.DoorPosXYZ = UEXmlTools.GetVector3(item2, "DoorPosXYZ");
			houseInfo.DoorDir = UEXmlTools.GetVector3(item2, "DoorDir");
			houseInfo.forbidCells = new List<ForbidCell>();
			foreach (XmlElement item3 in item2)
			{
				ForbidCell item = new ForbidCell
				{
					CellXZ = UEXmlTools.GetIntArray(item3, "CellXZ")
				};
				item.CellXZ[0]--;
				item.CellXZ[1]--;
				string str = UEXmlTools.GetStr(item3, "ForbidType");
				item.Mask = Convert.ToUInt32(str, 2);
				houseInfo.forbidCells.Add(item);
			}
			this.houseInfo.Add(houseInfo);
		}
	}
}
