using UnityEngine;

namespace UEEngine
{
	public class BrushTraceInfo
	{
		public Vector3 Start;

		public Vector3 Delta;

		public Vector3 Extents;

		public AABB Bound = new AABB();

		public uint ChkFlags;

		public float Epsilon;

		public bool IsPoint;

		public bool StartSolid;

		public bool AllSolid;

		public HalfSpace ClipPlane;

		public int ClipPlaneIdx;

		public float Fraction;

		public object HitObject;

		public uint HitFlags;

		public BrushTraceInfo()
		{
			Start = Vector3.zero;
			Delta = Vector3.zero;
			Extents = Vector3.zero;
			Bound.Clear();
			ChkFlags = 0u;
			Epsilon = 1E-05f;
			IsPoint = true;
			StartSolid = false;
			AllSolid = false;
			ClipPlane = null;
			ClipPlaneIdx = -1;
			Fraction = 1f;
			HitObject = null;
			HitFlags = 0u;
		}

		public void Init(Vector3 start, Vector3 delta, Vector3 extents, uint flags = uint.MaxValue, bool ray = false)
		{
			Start = start;
			Delta = delta;
			Extents = extents;
			ChkFlags = flags;
			IsPoint = ray;
			StartSolid = false;
			AllSolid = false;
			ClipPlane = null;
			ClipPlaneIdx = -1;
			Fraction = 1f;
			HitObject = null;
			HitFlags = 0u;
			Bound.Clear();
			if (IsPoint)
			{
				Extents = Vector3.zero;
				Bound.AddVertex(start);
				Bound.AddVertex(start + delta);
				Epsilon = 1E-05f;
			}
			else
			{
				Bound.AddVertex(start);
				Bound.AddVertex(start + extents);
				Bound.AddVertex(start - extents);
				Bound.AddVertex(start + delta);
				Bound.AddVertex(start + delta + extents);
				Bound.AddVertex(start + delta - extents);
				Bound.Extend(Epsilon);
			}
			Bound.CompleteCenterExts();
		}

		public static bool RayAABBCollision(BrushTraceInfo pInfo, AABB aabb)
		{
			Vector3 start = pInfo.Start;
			Vector3 vector = pInfo.Start + pInfo.Delta;
			float num = aabb.Mins.x - pInfo.Epsilon;
			float num2 = aabb.Maxs.x + pInfo.Epsilon;
			float num3 = aabb.Mins.z - pInfo.Epsilon;
			float num4 = aabb.Maxs.z + pInfo.Epsilon;
			float num5 = aabb.Maxs.y + pInfo.Epsilon;
			float num6 = aabb.Mins.y - pInfo.Epsilon;
			if ((start.x > num2 && vector.x > num2) || (start.x < num && vector.x < num) || (start.y > num5 && vector.y > num5) || (start.y < num6 && vector.y < num6) || (start.z > num4 && vector.z > num4) || (start.z < num3 && vector.z < num3))
			{
				return false;
			}
			return true;
		}
	}
}
