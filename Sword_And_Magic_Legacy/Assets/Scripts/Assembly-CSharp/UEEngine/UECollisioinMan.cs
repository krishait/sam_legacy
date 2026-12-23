using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	public class UECollisioinMan
	{
		protected UECollisionTree _Tree;

		protected BrushTraceInfo _BrushTrace;

		public bool DebugRender;

		protected UEDebugRender mDebug;

		public UECollisioinMan()
		{
			_Tree = new UECollisionTree();
			_BrushTrace = new BrushTraceInfo();
		}

		public void UnLoad()
		{
			_Tree.Release();
			if (mDebug != null)
			{
				mDebug.Destroy();
				mDebug = null;
			}
		}

		public bool RayTrace(Vector3 start, Vector3 delta, UERayTrace trace)
		{
			_BrushTrace.Init(start, delta, Vector3.zero, 0u, true);
			bool flag = BrushTrace(_BrushTrace);
			if (flag)
			{
				Vector3 vector = delta * _BrushTrace.Fraction;
				Vector3 hitPos = start + vector;
				if (vector.magnitude < trace.traceRt.hitDist)
				{
					trace.traceRt.hitPos = hitPos;
					trace.traceRt.hitDist = vector.magnitude;
					trace.traceRt.StartSolid = _BrushTrace.StartSolid;
					if (!_BrushTrace.StartSolid)
					{
						trace.traceRt.hitNormal = _BrushTrace.ClipPlane.Normal;
					}
				}
			}
			return flag;
		}

		public bool RayTrace(Vector3 start, Vector3 delta, UERayTrace trace, UECollide collideData)
		{
			bool result = false;
			_BrushTrace.Init(start, delta, Vector3.zero, 0u, true);
			AABB bound = collideData.GetBound();
			Vector3 point;
			float fraction;
			Vector3 normal;
			if (!UECollisionUtil.RayToAABB3(trace.ray.origin, trace.ray.direction * trace.traceDist, bound.Mins, bound.Maxs, out point, out fraction, out normal))
			{
				return false;
			}
			List<CDBrush> lstBrush = collideData.LstBrush;
			for (int i = 0; i < lstBrush.Count; i++)
			{
				CDBrush cDBrush = lstBrush[i];
				if (!cDBrush.Trace(_BrushTrace))
				{
					continue;
				}
				result = true;
				Vector3 vector = delta * _BrushTrace.Fraction;
				Vector3 hitPos = start + vector;
				if (vector.magnitude < trace.traceRt.hitDist)
				{
					trace.traceRt.hitPos = hitPos;
					trace.traceRt.hitDist = vector.magnitude;
					trace.traceRt.StartSolid = _BrushTrace.StartSolid;
					if (!_BrushTrace.StartSolid)
					{
						trace.traceRt.hitNormal = _BrushTrace.ClipPlane.Normal;
					}
				}
				if (_BrushTrace.Fraction == 0f)
				{
					break;
				}
			}
			return result;
		}

		public bool BrushTrace(BrushTraceInfo info)
		{
			return _Tree.BrushTrace(info);
		}

		public void ResetCollisionMap()
		{
			List<CDBrush> list = new List<CDBrush>();
			Dictionary<uint, UETerrData> terrDataDict = UEEngineRoot.Scene.GetTerrDataDict(TERRAINDATA_TYPE.CONVEX_HULL);
			if (terrDataDict != null)
			{
				Dictionary<uint, UETerrData>.Enumerator enumerator = terrDataDict.GetEnumerator();
				while (enumerator.MoveNext())
				{
					UECollide uECollide = enumerator.Current.Value as UECollide;
					if (uECollide != null && !uECollide.Info.IsDynamic)
					{
						list.AddRange(uECollide.LstBrush);
					}
				}
			}
			terrDataDict = UEEngineRoot.Scene.GetTerrDataDict(TERRAINDATA_TYPE.DYN_CONVEX_DATA);
			if (terrDataDict != null)
			{
				Dictionary<uint, UETerrData>.Enumerator enumerator = terrDataDict.GetEnumerator();
				while (enumerator.MoveNext())
				{
					UEDynCollideData uEDynCollideData = enumerator.Current.Value as UEDynCollideData;
					if (uEDynCollideData != null && !uEDynCollideData.Info.IsDynamic)
					{
						list.AddRange(uEDynCollideData.LstBrush);
					}
				}
			}
			if (list.Count != 0)
			{
				_Tree.Build(list);
			}
		}

		public void Update()
		{
			if (mDebug != null)
			{
				mDebug.Update();
			}
		}
	}
}
