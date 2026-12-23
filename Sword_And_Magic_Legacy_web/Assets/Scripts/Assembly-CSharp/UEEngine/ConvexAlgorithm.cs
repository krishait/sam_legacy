using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	public abstract class ConvexAlgorithm
	{
		protected Vector3 mCentroid;

		protected List<Face> mLstFaces = new List<Face>();

		protected List<Vector3> mLstVertex = new List<Vector3>();

		protected List<bool> mLstVInvalid = new List<bool>();

		protected List<bool> mLstExtremeVertex = new List<bool>();

		protected List<List<int>> mLstPlanes = new List<List<int>>();

		public Vector3 Centroid
		{
			get
			{
				return mCentroid;
			}
			set
			{
				mCentroid = value;
			}
		}

		public List<Vector3> LstVertex
		{
			get
			{
				return mLstVertex;
			}
			protected set
			{
				mLstVertex = value;
			}
		}

		public List<bool> LstExtremeVertex
		{
			get
			{
				return mLstExtremeVertex;
			}
			protected set
			{
				mLstExtremeVertex = value;
			}
		}

		public List<Face> LstFaces
		{
			get
			{
				return mLstFaces;
			}
			protected set
			{
				mLstFaces = value;
			}
		}

		public List<List<int>> LstPlanes
		{
			get
			{
				return mLstPlanes;
			}
			protected set
			{
				mLstPlanes = value;
			}
		}

		public ConvexAlgorithm()
		{
			Reset();
		}

		public virtual void ComputeConvexHull()
		{
			mLstFaces.Clear();
		}

		public bool IsEdgeInCH(Edge edge)
		{
			if (edge == null)
			{
				return false;
			}
			for (int i = 0; i < mLstFaces.Count; i++)
			{
				if (edge.InFace(mLstFaces[i]))
				{
					return true;
				}
			}
			for (int j = 0; j < mLstPlanes.Count; j++)
			{
				if (IsVInVSets(edge.start, mLstPlanes[j]) && IsVInVSets(edge.end, mLstPlanes[j]))
				{
					return true;
				}
			}
			return false;
		}

		public virtual void Reset()
		{
			mLstFaces.Clear();
			mLstVInvalid.Clear();
			mLstExtremeVertex.Clear();
			for (int i = 0; i < mLstPlanes.Count; i++)
			{
				mLstPlanes[i].Clear();
			}
			mLstPlanes.Clear();
		}

		public bool IsVInVSets(int vid, List<int> verts)
		{
			return verts.Contains(vid);
		}

		public bool IsFaceInCH(Face face)
		{
			if (face == null)
			{
				return false;
			}
			for (int i = 0; i < mLstPlanes.Count; i++)
			{
				if (IsVInVSets(face.v1, mLstPlanes[i]) && IsVInVSets(face.v2, mLstPlanes[i]) && IsVInVSets(face.v3, mLstPlanes[i]))
				{
					return true;
				}
			}
			return false;
		}

		public virtual void SetVertexes(List<Vector3> vertexes, bool trans = false)
		{
			mLstVertex = vertexes;
			mCentroid = Vector3.zero;
			if (trans)
			{
				for (int i = 0; i < mLstVertex.Count; i++)
				{
					mCentroid += mLstVertex[i];
				}
				if (mLstVertex.Count > 0)
				{
					mCentroid /= (float)mLstVertex.Count;
				}
				for (int j = 0; j < mLstVertex.Count; j++)
				{
					mLstVertex[j] -= mCentroid;
				}
			}
			mLstVInvalid.Clear();
			mLstExtremeVertex.Clear();
			for (int k = 0; k < mLstVertex.Count; k++)
			{
				mLstVInvalid.Add(false);
				mLstExtremeVertex.Add(false);
			}
		}

		private List<Face> GetCHFaces()
		{
			return mLstFaces;
		}
	}
}
