using System;
using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	public class GiftWrap2D : GiftWrap
	{
		public GiftWrap2D()
		{
			mLstVertex.Clear();
		}

		private new List<int> GetCHVertecies()
		{
			if (mLstPlanes.Count == 1)
			{
				return mLstPlanes[0];
			}
			return null;
		}

		public void SetVertexes(List<Vector3> vertexes)
		{
			base.SetVertexes(vertexes);
			mLstVertex = new List<Vector3>();
			mLstVertex.AddRange(vertexes);
			for (int i = 0; i < mLstVertex.Count; i++)
			{
				Vector3 value = mLstVertex[i];
				value.y = 0f;
				mLstVertex[i] = value;
			}
		}

		public override void ComputeConvexHull()
		{
			float num = 0.1f;
			do
			{
				num *= 0.1f;
				HalfSpace.SetDistThresh(num);
				base.ComputeConvexHull();
				ResetSameVertices();
				DealEdge(mFirstEdge = SearchFirstEdge(Vector3.up));
			}
			while (mExceptionOccur && (double)num > 5E-07);
			if (num < 5E-07f)
			{
				mExceptionOccur = true;
			}
			mEdgeStack.Clear();
			HalfSpace.SetDistThresh();
		}

		public void SetVertexes(List<float> lstX, List<float> lstZ)
		{
			base.SetVertexes(null);
			mLstVertex = new List<Vector3>();
			for (int i = 0; i < lstX.Count; i++)
			{
				mLstVertex.Add(new Vector3(lstX[i], 0f, lstZ[i]));
			}
		}

		public void Export2DObstruct(Obstruct2D obstruct)
		{
			throw new NotImplementedException();
		}
	}
}
