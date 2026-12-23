using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class InstanceInfo
{
	public enum MapType
	{
		WorldMap = 0,
		HomeMap = 1,
		Count = 2
	}

	public class BloomParam
	{
		public float bloomIntensity;

		public float bloomThreshhold;

		public Color bloomThreshholdColor;

		public int bloomBlurIterations;

		public float bloomBlurSpread;
	}

	public class TransPoint
	{
		public int id;

		public Vector3 pos;

		public float radius;
	}

	public class MapPoint
	{
		public int id;

		public string name;

		public int homeTid;

		public Vector3 pos;

		public string imgPath;

		public bool showInList;
	}

	public class PathMovePoint
	{
		public int id;

		public Vector3 pos;

		public Vector3 tpos;

		public List<int> targetId;
	}

	public int InstID;

	public string Name;

	public string NameEn;

	public bool NoSceneOpen;

	public uint DataSet;

	public int needLv;

	public bool canswitchLine;

	public bool isForbidSendPos;

	public bool showpitcar;

	public int leagueWarLine;

	public bool ForbidRide;

	public bool NoLoading;

	public string Path;

	public string BackMusic;

	public BloomParam bloomParam;

	public bool shadowEnable = true;

	public float shadowRotationY = 45f;

	public float shadowRotationX = 45f;

	public bool showPlayerName = true;

	public string mapPath;

	public Vector3 coordinaterLD;

	public Vector3 coordinaterRU;

	public Vector3 coordinaterLU;

	public Vector2 mapPos;

	public float mapScale;

	public bool IsShowInMap;

	public float mapWidth;

	public float mapHeight;

	public List<TransPoint> transPointList = new List<TransPoint>();

	public List<MapPoint> mapPointList = new List<MapPoint>();

	public Vector3 leagueWarPoint = default(Vector3);

	public Dictionary<int, PathMovePoint> pathMovePointDic = new Dictionary<int, PathMovePoint>();

	public bool hangUpTickEnable = true;

	public uint autoClickReadyTick = 10u;

	public uint autoInTick = 5u;

	public uint clickInTick = 20u;

	public TransPoint FindNearestTransPos(Vector3 desPos)
	{
		if (transPointList.Count < 1)
		{
			return null;
		}
		float num = float.MaxValue;
		TransPoint result = null;
		for (int i = 0; i < transPointList.Count; i++)
		{
			float num2 = UEMathUtil.MagnitudeH(desPos - transPointList[i].pos);
			if (num2 < num)
			{
				num = num2;
				result = transPointList[i];
			}
		}
		return result;
	}

	public bool isMapLengthXAxis()
	{
		if (coordinaterRU.z == coordinaterLU.z)
		{
			return true;
		}
		if (coordinaterRU.x == coordinaterLU.x)
		{
			return false;
		}
		return false;
	}
}
