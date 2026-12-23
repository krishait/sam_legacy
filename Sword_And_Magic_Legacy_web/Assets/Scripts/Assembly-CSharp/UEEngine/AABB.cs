using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	public class AABB
	{
		public static float Epsilon = 0.0001f;

		private Vector3 mCenter;

		private Vector3 mExtents;

		private Vector3 mMins;

		private Vector3 mMaxs;

		public Vector3 Center
		{
			get
			{
				return mCenter;
			}
			set
			{
				mCenter = value;
			}
		}

		public Vector3 Extents
		{
			get
			{
				return mExtents;
			}
			set
			{
				mExtents = value;
			}
		}

		public Vector3 Mins
		{
			get
			{
				return mMins;
			}
			set
			{
				mMins = value;
			}
		}

		public Vector3 Maxs
		{
			get
			{
				return mMaxs;
			}
			set
			{
				mMaxs = value;
			}
		}

		public AABB()
		{
			mMins = Vector3.zero;
			mMaxs = Vector3.zero;
		}

		public AABB(AABB aabb)
		{
			Center = aabb.Center;
			Extents = aabb.Extents;
			Mins = aabb.Mins;
			Maxs = aabb.Maxs;
		}

		public AABB(Vector3 mins, Vector3 maxs)
		{
			Mins = mins;
			Maxs = maxs;
			Center = 0.5f * (mins + maxs);
			Extents = maxs - Center;
		}

		public void CompleteMinsMaxs()
		{
			Mins = Center - Extents;
			Maxs = Center + Extents;
		}

		public void CompleteCenterExts()
		{
			Center = (Mins + Maxs) * 0.5f;
			Extents = Maxs - Center;
		}

		public void Extend(float ext)
		{
			Vector3 vector = new Vector3(ext, ext, ext);
			Mins -= vector;
			Maxs += vector;
			CompleteCenterExts();
		}

		public void Clear()
		{
			Mins = new Vector3(999999f, 999999f, 999999f);
			Maxs = new Vector3(-999999f, -999999f, -999999f);
		}

		public void AddVertex(Vector3 v)
		{
			mMins = Vector3.Min(mMins, v);
			mMaxs = Vector3.Max(mMaxs, v);
		}

		public void Build(OBB obb)
		{
			Clear();
			ExpandAABB(ref mMins, ref mMaxs, obb);
			CompleteCenterExts();
		}

		public void Merge(AABB subaabb)
		{
			mMins = Vector3.Min(mMins, subaabb.Mins);
			mMaxs = Vector3.Max(mMaxs, subaabb.Maxs);
			CompleteCenterExts();
		}

		public void Merge(Vector3 mins, Vector3 maxs)
		{
			mMins = Vector3.Min(mMins, mins);
			mMaxs = Vector3.Max(mMaxs, maxs);
			CompleteCenterExts();
		}

		public bool IsPointIn(Vector3 v)
		{
			if (v.x > Maxs.x || v.x < Mins.x || v.y > Maxs.y || v.y < Mins.y || v.z > Maxs.z || v.z < Mins.z)
			{
				return false;
			}
			return true;
		}

		public bool IsAABBIn(AABB aabb)
		{
			if (aabb == null)
			{
				return false;
			}
			Vector3 vector = aabb.Center - Center;
			vector.x = Mathf.Abs(vector.x);
			if (vector.x + aabb.Extents.x > aabb.Extents.x)
			{
				return false;
			}
			vector.y = Mathf.Abs(vector.y);
			if (vector.y + aabb.Extents.y > aabb.Extents.y)
			{
				return false;
			}
			vector.z = Mathf.Abs(vector.z);
			if (vector.z + aabb.Extents.z > aabb.Extents.z)
			{
				return false;
			}
			return true;
		}

		public void Build(Vector3[] lstVerPos)
		{
			Clear();
			for (int i = 0; i < lstVerPos.Length; i++)
			{
				mMins = Vector3.Min(mMins, lstVerPos[i]);
				mMaxs = Vector3.Max(mMaxs, lstVerPos[i]);
			}
			CompleteCenterExts();
		}

		public void GetVertices(List<Vector3> lstVertPos, List<short> lstIndices, bool wire)
		{
			OBB oBB = new OBB();
			oBB.Center = Center;
			oBB.Extents = Extents;
			oBB.XAxis.Set(1f, 0f, 0f);
			oBB.YAxis.Set(0f, 1f, 0f);
			oBB.ZAxis.Set(0f, 0f, 1f);
			oBB.CompleteExtAxis();
			oBB.GetVertices(lstVertPos, lstIndices, wire);
		}

		public static void ExpandAABB(ref Vector3 mins, ref Vector3 maxs, AABB subaabb)
		{
			mins = Vector3.Min(mins, subaabb.Mins);
			maxs = Vector3.Max(maxs, subaabb.Maxs);
		}

		public static void ExpandAABB(ref Vector3 mins, ref Vector3 maxs, OBB obb)
		{
			Vector3[] array = new Vector3[8];
			array[0] = obb.Center + obb.ExtY - obb.ExtX + obb.ExtZ;
			array[1] = array[0] + obb.ExtX + obb.ExtX;
			array[2] = array[1] - obb.ExtZ - obb.ExtZ;
			array[3] = array[2] - obb.ExtX - obb.ExtX;
			array[4] = obb.Center - obb.ExtY - obb.ExtX + obb.ExtZ;
			array[5] = array[4] + obb.ExtX + obb.ExtX;
			array[6] = array[5] - obb.ExtZ - obb.ExtZ;
			array[7] = array[6] - obb.ExtX - obb.ExtX;
			for (int i = 0; i < 8; i++)
			{
				mins = Vector3.Min(mins, array[i]);
				maxs = Vector3.Max(maxs, array[i]);
			}
		}
	}
}
