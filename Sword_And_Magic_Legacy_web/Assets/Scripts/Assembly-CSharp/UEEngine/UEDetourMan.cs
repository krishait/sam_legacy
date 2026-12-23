using System.Collections.Generic;
using UnityEngine;
using detour;

namespace UEEngine
{
	[UEEditorField(UEEditorFieldTypes.UnEditable)]
	public class UEDetourMan
	{
		public enum SamplePolyAreas
		{
			SAMPLE_POLYAREA_GROUND = 0,
			SAMPLE_POLYAREA_WATER = 1,
			SAMPLE_POLYAREA_ROAD = 2,
			SAMPLE_POLYAREA_DOOR = 3,
			SAMPLE_POLYAREA_GRASS = 4,
			SAMPLE_POLYAREA_JUMP = 5
		}

		public enum SamplePolyFlags
		{
			SAMPLE_POLYFLAGS_WALK = 1,
			SAMPLE_POLYFLAGS_SWIM = 2,
			SAMPLE_POLYFLAGS_DOOR = 4,
			SAMPLE_POLYFLAGS_JUMP = 8,
			SAMPLE_POLYFLAGS_DISABLED = 16,
			SAMPLE_POLYFLAGS_BLOCK1 = 32,
			SAMPLE_POLYFLAGS_BLOCK2 = 64,
			SAMPLE_POLYFLAGS_BLOCK3 = 128,
			SAMPLE_POLYFLAGS_BLOCK4 = 256,
			SAMPLE_POLYFLAGS_BLOCK5 = 512,
			SAMPLE_POLYFLAGS_ALL = 65535
		}

		public class NavPath
		{
			public const int MAX_POLYS = 512;

			public float[] startPos = new float[3];

			public float[] endPos = new float[3];

			public float[] straightPath = new float[1536];

			public byte[] straightPathFlags = new byte[512];

			public uint[] straightPathPolys = new uint[512];

			public int straightPathCount;
		}

		public const int DT_SUCCESS = 0;

		public const int DT_ERR_NO_NEAR_START = -1;

		public const int DT_ERR_NO_NEAR_END = -2;

		public const int DT_ERR_NO_PATH = -3;

		public const int DT_ERR_NO_MESH = -4;

		private const int MAX_NODE = 4096;

		private static readonly float[] DT_EXTEND = new float[3] { 2f, 20f, 2f };

		private dtNavMesh navMesh;

		private dtNavMeshQuery navQuery;

		private dtQueryFilter mFilter;

		private float[] polyPickExt;

		public UEDetourMan()
		{
			mFilter = new dtQueryFilter();
			mFilter.setIncludeFlags(ushort.MaxValue);
			mFilter.setAreaCost(0, 1f);
			mFilter.setAreaCost(1, 10f);
			mFilter.setAreaCost(2, 1f);
			mFilter.setAreaCost(3, 1f);
			mFilter.setAreaCost(4, 2f);
			mFilter.setAreaCost(5, 1.5f);
			polyPickExt = new float[3]
			{
				DT_EXTEND[0],
				DT_EXTEND[1],
				DT_EXTEND[2]
			};
		}

		internal bool LoadNavMesh(byte[] data)
		{
			if (data == null || data.Length == 0)
			{
				UELogMan.LogWarning("invalid mesh data");
				return false;
			}
			navMesh = new dtNavMesh();
			navMesh.load(data);
			navQuery = new dtNavMeshQuery();
			navQuery.init(navMesh, 4096);
			return true;
		}

		internal void UnLoadNavMesh()
		{
			navMesh = null;
			navQuery = null;
		}

		internal int FindStraightPath(IDetourSender sender, Vector3 start, Vector3 end, out List<Vector3> nodeList, float[] extents = null)
		{
			if (extents == null)
			{
				extents = DT_EXTEND;
			}
			dtQueryFilter dtQueryFilter2 = mFilter;
			if (sender != null)
			{
				dtQueryFilter2 = new dtQueryFilter(mFilter);
				int motionAilityFlags = sender.GetMotionAilityFlags();
				dtQueryFilter2.setIncludeFlags((ushort)motionAilityFlags);
				dtQueryFilter2.setExcludeFlags((ushort)(0xFFFF ^ motionAilityFlags));
			}
			nodeList = new List<Vector3>();
			if (navMesh == null || navQuery == null)
			{
				return -4;
			}
			NavPath navPath = new NavPath();
			float[] nearestPt = new float[3];
			float[] nearestPt2 = new float[3];
			float[] array = Vector3UnityToDetour(start);
			float[] array2 = Vector3UnityToDetour(end);
			uint nearestRef;
			if (Globals.dtStatusFailed(navQuery.findNearestPoly(array, extents, dtQueryFilter2, out nearestRef, nearestPt)))
			{
				return -1;
			}
			uint nearestRef2;
			if (Globals.dtStatusFailed(navQuery.findNearestPoly(array2, extents, dtQueryFilter2, out nearestRef2, nearestPt2)))
			{
				return -2;
			}
			int pathCount = 0;
			uint[] array3 = new uint[512];
			navQuery.findPath(nearestRef, nearestRef2, array, array2, dtQueryFilter2, array3, ref pathCount, 512);
			if (pathCount > 0)
			{
				float[] array4 = new float[3];
				Globals.dtVcopy(array4, array2);
				if (array3[pathCount - 1] != nearestRef2)
				{
					navQuery.closestPointOnPoly(array3[pathCount - 1], array2, array4);
				}
				if (Globals.dtStatusFailed(navQuery.findStraightPath(array, array4, array3, pathCount, navPath.straightPath, navPath.straightPathFlags, navPath.straightPathPolys, ref navPath.straightPathCount, 512)))
				{
					return -3;
				}
			}
			Globals.dtVcopy(navPath.startPos, array);
			Globals.dtVcopy(navPath.endPos, array2);
			for (int i = 0; i < navPath.straightPathCount; i++)
			{
				float[] vec = new float[3]
				{
					navPath.straightPath[i * 3],
					navPath.straightPath[i * 3 + 1],
					navPath.straightPath[i * 3 + 2]
				};
				Vector3 item = Vector3DetourToUnity(vec);
				if (!item.Equals(start))
				{
					nodeList.Add(item);
				}
			}
			return 0;
		}

		public bool CheckPass(IDetourSender sender, Vector3 start, Vector3 end, float[] extents = null)
		{
			if (extents == null)
			{
				extents = DT_EXTEND;
			}
			dtQueryFilter dtQueryFilter2 = mFilter;
			if (sender != null)
			{
				dtQueryFilter2 = new dtQueryFilter(mFilter);
				int motionAilityFlags = sender.GetMotionAilityFlags();
				dtQueryFilter2.setIncludeFlags((ushort)motionAilityFlags);
				dtQueryFilter2.setExcludeFlags((ushort)(0xFFFF ^ motionAilityFlags));
			}
			if (navMesh == null || navQuery == null)
			{
				return false;
			}
			NavPath navPath = new NavPath();
			float[] nearestPt = new float[3];
			float[] nearestPt2 = new float[3];
			float[] array = Vector3UnityToDetour(start);
			float[] array2 = Vector3UnityToDetour(end);
			uint nearestRef;
			if (Globals.dtStatusFailed(navQuery.findNearestPoly(array, extents, dtQueryFilter2, out nearestRef, nearestPt)))
			{
				return false;
			}
			uint nearestRef2;
			if (Globals.dtStatusFailed(navQuery.findNearestPoly(array2, extents, dtQueryFilter2, out nearestRef2, nearestPt2)))
			{
				return false;
			}
			int pathCount = 0;
			uint[] path = new uint[512];
			uint num = navQuery.findPath(nearestRef, nearestRef2, array, array2, dtQueryFilter2, path, ref pathCount, 512);
			if ((num & Globals.DT_PARTIAL_RESULT) != 0)
			{
				return false;
			}
			return true;
		}

		private float GetHeight(IDetourSender sender, Vector3 point)
		{
			dtQueryFilter dtQueryFilter2 = mFilter;
			if (sender != null)
			{
				dtQueryFilter2 = new dtQueryFilter(mFilter);
				int motionAilityFlags = sender.GetMotionAilityFlags();
				dtQueryFilter2.setIncludeFlags((ushort)motionAilityFlags);
				dtQueryFilter2.setExcludeFlags((ushort)(0xFFFF ^ motionAilityFlags));
			}
			float height = 0f;
			float[] extents = new float[3] { 2f, 4f, 2f };
			float[] array = Vector3UnityToDetour(point);
			uint nearestRef;
			if (Globals.dtStatusFailed(navQuery.findNearestPoly(array, extents, dtQueryFilter2, out nearestRef, null)))
			{
				return 0f;
			}
			if (Globals.dtStatusFailed(navQuery.getPolyHeight(nearestRef, array, ref height)))
			{
				return 0f;
			}
			return height;
		}

		private bool IsPositionWalkable(IDetourSender sender, Vector3 point)
		{
			dtQueryFilter dtQueryFilter2 = mFilter;
			if (sender != null)
			{
				dtQueryFilter2 = new dtQueryFilter(mFilter);
				int motionAilityFlags = sender.GetMotionAilityFlags();
				dtQueryFilter2.setIncludeFlags((ushort)motionAilityFlags);
				dtQueryFilter2.setExcludeFlags((ushort)(0xFFFF ^ motionAilityFlags));
			}
			float[] extents = new float[3] { 2f, 4f, 2f };
			float[] center = Vector3UnityToDetour(point);
			uint nearestRef;
			if (Globals.dtStatusFailed(navQuery.findNearestPoly(center, extents, dtQueryFilter2, out nearestRef, null)))
			{
				return false;
			}
			dtMeshTile tile = null;
			dtPoly poly = null;
			navMesh.getTileAndPolyByRefUnsafe(nearestRef, ref tile, ref poly);
			if (tile == null || poly == null)
			{
				return false;
			}
			return mFilter.passFilter(nearestRef, tile, poly);
		}

		private float RaycastDistance(IDetourSender sender, Vector3 start, Vector3 dir)
		{
			Vector3 end = start + dir * 10f;
			Vector3 hitpoint;
			switch (Raycast(sender, start, end, out hitpoint))
			{
			case 1:
				return (hitpoint - start).magnitude;
			case 0:
				return (hitpoint - start).magnitude;
			default:
				return 0f;
			}
		}

		internal int Raycast(IDetourSender sender, Vector3 start, Vector3 end, out Vector3 hitpoint)
		{
			dtQueryFilter dtQueryFilter2 = mFilter;
			if (sender != null)
			{
				dtQueryFilter2 = new dtQueryFilter(mFilter);
				int motionAilityFlags = sender.GetMotionAilityFlags();
				dtQueryFilter2.setIncludeFlags((ushort)motionAilityFlags);
				dtQueryFilter2.setExcludeFlags((ushort)(0xFFFF ^ motionAilityFlags));
			}
			uint[] array = new uint[512];
			hitpoint = Vector3.zero;
			float[] nearestPt = new float[3];
			float[] array2 = new float[3];
			float[] array3 = Vector3UnityToDetour(start);
			float[] array4 = Vector3UnityToDetour(end);
			uint nearestRef;
			if (Globals.dtStatusFailed(navQuery.findNearestPoly(array3, polyPickExt, dtQueryFilter2, out nearestRef, nearestPt)))
			{
				return -1;
			}
			int pathCount = 0;
			float t = 0f;
			if (Globals.dtStatusFailed(navQuery.raycast(nearestRef, array3, array4, dtQueryFilter2, ref t, array2, array, ref pathCount, 512)))
			{
				return -2;
			}
			if (t > 1f)
			{
				hitpoint = end;
				return 1;
			}
			array2[0] = array3[0] + (array4[0] - array3[0]) * t;
			array2[1] = array3[1] + (array4[1] - array3[1]) * t;
			array2[2] = array3[2] + (array4[2] - array3[2]) * t;
			if (pathCount > 0)
			{
				float height = 0f;
				navQuery.getPolyHeight(array[pathCount - 1], array2, ref height);
				array2[1] = height;
			}
			hitpoint = Vector3DetourToUnity(array2);
			return 0;
		}

		private float[] Vector3UnityToDetour(Vector3 point)
		{
			return new float[3] { point.z, point.y, point.x };
		}

		private Vector3 Vector3DetourToUnity(float[] vec)
		{
			return new Vector3(vec[2], vec[1], vec[0]);
		}

		internal void OnLeave()
		{
			UnLoadNavMesh();
		}
	}
}
