using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	public class GiftWrap : ConvexAlgorithm
	{
		public enum HULL_TYPE
		{
			HULL_2D = 0,
			HULL_3D = 1
		}

		private const float CH_FLT_EPSILON = 2E-07f;

		private const float CH_VALID_TOLERANCE = 0.03f;

		private const float CH_IDENTICAL_POS_ERROR = 0.01f;

		protected EdgeStack mEdgeStack = new EdgeStack();

		protected Edge mFirstEdge;

		protected bool mExceptionOccur;

		protected float mIdenticalPosErr;

		public HULL_TYPE HullType { get; set; }

		public float HSDistThresh { get; set; }

		public GiftWrap()
		{
			HSDistThresh = 0.01f;
			HullType = HULL_TYPE.HULL_3D;
			Reset();
		}

		public GiftWrap(List<Vector3> lstVert)
		{
			HSDistThresh = 0.01f;
			HullType = HULL_TYPE.HULL_3D;
			Reset();
			SetVertexes(lstVert);
		}

		public List<int> GetCHVertecies()
		{
			if (base.LstPlanes.Count == 1)
			{
				return base.LstPlanes[0];
			}
			return null;
		}

		public override void Reset()
		{
			base.Reset();
			mEdgeStack.Clear();
			mExceptionOccur = false;
		}

		public void Start()
		{
			ComputeConvexHull();
			Edge edge = SearchFirstEdge(Vector3.up);
			mEdgeStack.Push(edge);
			mEdgeStack.Push(edge);
			mFirstEdge = edge;
		}

		public void GoOneStep()
		{
			Edge edge = new Edge();
			edge = mEdgeStack.Pop();
			DealEdge(edge);
		}

		public bool IsOver()
		{
			return mEdgeStack.Count == 0;
		}

		public bool ExceptionOccur()
		{
			return mExceptionOccur || !ValidConvexHull();
		}

		public bool ValidConvexHull()
		{
			HalfSpace halfSpace = new HalfSpace();
			for (int i = 0; i < mLstPlanes.Count; i++)
			{
				if (mLstPlanes[i].Count < 3)
				{
					continue;
				}
				halfSpace.Set(mLstVertex[mLstPlanes[i][0]], mLstVertex[mLstPlanes[i][1]], mLstVertex[mLstPlanes[i][2]]);
				for (int j = 3; j < mLstPlanes[i].Count; j++)
				{
					if (Mathf.Abs(halfSpace.Dist2Plane(mLstVertex[mLstPlanes[i][j]])) > 0.03f)
					{
						return false;
					}
				}
			}
			return true;
		}

		public bool SaveVerticesToFile(string filepath)
		{
			return true;
		}

		public override void ComputeConvexHull()
		{
			for (mIdenticalPosErr = 0.01f; mIdenticalPosErr >= 1E-05f; mIdenticalPosErr *= 0.1f)
			{
				InternalComputeConvexHull();
				if (!ExceptionOccur())
				{
					break;
				}
			}
		}

		protected Edge SearchFirstEdge(Vector3 refNormal)
		{
			Edge edge = new Edge();
			List<int> list = new List<int>();
			float y = mLstVertex[0].y;
			list.Add(0);
			int num = 0;
			for (num = 1; num < mLstVertex.Count; num++)
			{
				if (y - mLstVertex[num].y > mIdenticalPosErr)
				{
					y = mLstVertex[num].y;
					list.Clear();
					list.Add(num);
				}
				else if (Mathf.Abs(y - mLstVertex[num].y) < mIdenticalPosErr)
				{
					list.Add(num);
				}
			}
			if (list.Count == 1)
			{
				edge.start = list[0];
				for (num = 0; num == edge.start; num++)
				{
				}
				HalfSpace halfSpace = new HalfSpace(mLstVertex[edge.start], mLstVertex[num], mLstVertex[edge.start] + refNormal);
				List<int> list2 = new List<int>();
				list2.Add(num);
				for (num++; num < mLstVertex.Count; num++)
				{
					if (num != edge.start && !halfSpace.Inside(mLstVertex[num]))
					{
						if (halfSpace.OnPlane(mLstVertex[num]))
						{
							list2.Add(num);
							continue;
						}
						halfSpace.Set(mLstVertex[edge.start], mLstVertex[num], mLstVertex[edge.start] + refNormal);
						list2.Clear();
						list2.Add(num);
					}
				}
				if (list2.Count == 1)
				{
					edge.end = list2[0];
					return edge;
				}
				Vector3 normal = halfSpace.Normal;
				halfSpace.Set(mLstVertex[edge.start], mLstVertex[list2[0]], mLstVertex[edge.start] + normal);
				List<int> lst = new List<int>();
				lst.Add(list2[0]);
				for (num = 1; num < list2.Count; num++)
				{
					if (!halfSpace.Inside(mLstVertex[list2[num]]))
					{
						if (halfSpace.OnPlane(mLstVertex[list2[num]]))
						{
							lst.Add(list2[num]);
							continue;
						}
						halfSpace.Set(mLstVertex[edge.start], mLstVertex[list2[num]], mLstVertex[edge.start] + normal);
						lst.Clear();
						lst.Add(list2[num]);
					}
				}
				if (lst.Count == 1)
				{
					edge.end = lst[0];
					return edge;
				}
				SortByDist(edge.start, ref lst);
				edge.end = lst[lst.Count - 1];
				for (num = 0; num < lst.Count - 1; num++)
				{
					mLstVInvalid[lst[num]] = true;
				}
				return edge;
			}
			if (list.Count == 2)
			{
				edge.start = list[0];
				edge.end = list[1];
				return edge;
			}
			List<int> list3 = new List<int>();
			float z = mLstVertex[list[0]].z;
			list3.Add(list[0]);
			for (num = 1; num < list.Count; num++)
			{
				if (z - mLstVertex[list[num]].z > mIdenticalPosErr)
				{
					z = mLstVertex[list[num]].z;
					list3.Clear();
					list3.Add(list[num]);
				}
				else if (Mathf.Abs(z - mLstVertex[list[num]].z) < mIdenticalPosErr)
				{
					list3.Add(list[num]);
				}
			}
			if (list3.Count == 1)
			{
				edge.start = list3[0];
				List<int> lst2 = new List<int>();
				for (num = 0; list[num] == edge.start; num++)
				{
				}
				lst2.Add(list[num]);
				Vector3 vector = new Vector3(0f, -1f, 0f);
				HalfSpace halfSpace2 = new HalfSpace(mLstVertex[edge.start], mLstVertex[list[num]], mLstVertex[edge.start] + vector);
				for (num++; num < list.Count; num++)
				{
					if (list[num] != edge.start && !halfSpace2.Inside(mLstVertex[list[num]]))
					{
						if (halfSpace2.OnPlane(mLstVertex[list[num]]))
						{
							lst2.Add(list[num]);
							continue;
						}
						halfSpace2.Set(mLstVertex[edge.start], mLstVertex[list[num]], mLstVertex[edge.start] + vector);
						lst2.Clear();
						lst2.Add(list[num]);
					}
				}
				if (lst2.Count == 1)
				{
					edge.end = lst2[0];
					return edge;
				}
				SortByDist(edge.start, ref lst2);
				edge.end = lst2[lst2.Count - 1];
				for (num = 0; num < lst2.Count - 1; num++)
				{
					mLstVInvalid[lst2[num]] = true;
				}
				return edge;
			}
			int num2 = list3[0];
			int num3 = list3[0];
			float x = mLstVertex[list3[0]].x;
			float x2 = mLstVertex[list3[0]].x;
			for (num = 1; num < list3.Count; num++)
			{
				if (x - mLstVertex[list3[num]].x > mIdenticalPosErr)
				{
					x = mLstVertex[list3[num]].x;
					num2 = list3[num];
				}
				if (mLstVertex[list3[num]].x - x2 > mIdenticalPosErr)
				{
					x2 = mLstVertex[list3[num]].x;
					num3 = list3[num];
				}
			}
			for (num = 0; num < list3.Count; num++)
			{
				mLstVInvalid[list3[num]] = true;
			}
			mLstVInvalid[num3] = false;
			mLstVInvalid[num2] = false;
			mLstExtremeVertex[num3] = true;
			mLstExtremeVertex[num2] = true;
			edge.start = num2;
			edge.end = num3;
			return edge;
		}

		protected int EVRelation(Edge edge, int v)
		{
			if (v == edge.start)
			{
				return -1;
			}
			if (v == edge.end)
			{
				return -2;
			}
			if (!IsTriVsCoLinear(edge.start, edge.end, v))
			{
				return 0;
			}
			Vector3 rhs = mLstVertex[edge.end] - mLstVertex[edge.start];
			Vector3 lhs = mLstVertex[v] - mLstVertex[edge.start];
			Vector3 rhs2 = mLstVertex[v] - mLstVertex[edge.end];
			if (Vector3.Dot(lhs, rhs2) < 0f)
			{
				return 3;
			}
			if (Vector3.Dot(lhs, rhs) > 0f)
			{
				return 2;
			}
			return 1;
		}

		protected bool IsTriVsCoLinear(int v1, int v2, int v3)
		{
			Vector3 lhs = mLstVertex[v2] - mLstVertex[v1];
			Vector3 rhs = mLstVertex[v3] - mLstVertex[v1];
			lhs.Normalize();
			rhs.Normalize();
			if (1f - Mathf.Abs(Vector3.Dot(lhs, rhs)) < 6E-05f)
			{
				return true;
			}
			return false;
		}

		protected void SortByDist(int v, ref List<int> lst)
		{
			if (lst == null || lst.Count < 2)
			{
				return;
			}
			float[] array = new float[lst.Count];
			for (int i = 0; i < lst.Count; i++)
			{
				array[i] = (mLstVertex[lst[i]] - mLstVertex[v]).sqrMagnitude;
			}
			for (int j = 0; j < lst.Count; j++)
			{
				int num = j;
				for (int k = j + 1; k < lst.Count; k++)
				{
					if (array[k] < array[num])
					{
						num = k;
					}
				}
				int value = lst[j];
				lst[j] = lst[num];
				lst[num] = value;
				array[num] = array[j];
			}
		}

		protected void DealCoPlanarV(Edge edge, List<int> lstCoPlanarVertexes)
		{
			if (mLstVInvalid[edge.start] || mLstVInvalid[edge.end])
			{
				lstCoPlanarVertexes.Clear();
				return;
			}
			HalfSpace halfSpace = new HalfSpace();
			List<int> list = new List<int>();
			List<int> lst = new List<int>();
			lstCoPlanarVertexes.Add(edge.start);
			lstCoPlanarVertexes.Add(edge.end);
			int num = lstCoPlanarVertexes[0];
			Vector3 vector = Vector3.Cross(mLstVertex[edge.end] - mLstVertex[edge.start], mLstVertex[num] - mLstVertex[edge.start]);
			vector.Normalize();
			Edge edge2 = new Edge(edge.end, num);
			int num2 = lstCoPlanarVertexes.Count;
			while (edge2.start != edge.start)
			{
				halfSpace.Set(mLstVertex[edge2.start], mLstVertex[edge2.end], mLstVertex[edge2.start] + vector);
				lst.Clear();
				lst.Add(edge2.end);
				for (int i = 0; i < lstCoPlanarVertexes.Count; i++)
				{
					int num3 = lstCoPlanarVertexes[i];
					if (num3 != edge2.start && num3 != edge2.end && !mLstVInvalid[num3] && !halfSpace.Inside(mLstVertex[num3]))
					{
						if (halfSpace.OnPlane(mLstVertex[lstCoPlanarVertexes[i]]))
						{
							lst.Add(lstCoPlanarVertexes[i]);
							continue;
						}
						edge2.end = lstCoPlanarVertexes[i];
						halfSpace.Set(mLstVertex[edge2.start], mLstVertex[edge2.end], mLstVertex[edge2.start] + vector);
						lst.Clear();
						lst.Add(lstCoPlanarVertexes[i]);
					}
				}
				if (lst.Count == 1)
				{
					list.Add(lst[0]);
					edge2.start = lst[0];
					int j;
					for (j = 0; j < lstCoPlanarVertexes.Count && lstCoPlanarVertexes[j] == edge2.start; j++)
					{
					}
					edge2.end = lstCoPlanarVertexes[j];
					num2--;
					if (num2 < 0)
					{
						mExceptionOccur = true;
						lstCoPlanarVertexes.Clear();
						return;
					}
					continue;
				}
				SortByDist(edge2.start, ref lst);
				edge2.start = lst[lst.Count - 1];
				list.Add(edge2.start);
				int k;
				for (k = 0; k < lstCoPlanarVertexes.Count && (lstCoPlanarVertexes[k] == edge2.start || mLstVInvalid[lstCoPlanarVertexes[k]]); k++)
				{
				}
				edge2.end = lstCoPlanarVertexes[k];
				num2--;
				if (num2 >= 0)
				{
					continue;
				}
				mExceptionOccur = true;
				lstCoPlanarVertexes.Clear();
				return;
			}
			if (list.Count <= 1)
			{
				mExceptionOccur = true;
				lstCoPlanarVertexes.Clear();
				return;
			}
			Edge edge3 = new Edge(list[0], edge.end);
			SelectivePushStack(edge3);
			mLstFaces.Add(new Face(edge.start, edge.end, list[0], true));
			int l;
			for (l = 0; l < list.Count - 2; l++)
			{
				edge3 = new Edge(list[l + 1], list[l]);
				SelectivePushStack(edge3);
				mLstFaces.Add(new Face(edge.start, list[l], list[l + 1], true));
			}
			edge3 = new Edge(list[l + 1], list[l]);
			mEdgeStack.CheckPush(edge3);
			for (l = 0; l < lstCoPlanarVertexes.Count; l++)
			{
				mLstVInvalid[lstCoPlanarVertexes[l]] = true;
			}
			lstCoPlanarVertexes.Clear();
			list.Add(edge.end);
			for (l = 0; l < list.Count; l++)
			{
				mLstVInvalid[list[l]] = false;
				mLstExtremeVertex[list[l]] = true;
				lstCoPlanarVertexes.Add(list[l]);
			}
			mLstPlanes.Add(lstCoPlanarVertexes);
		}

		protected bool DealEdge(Edge edge)
		{
			int i;
			for (i = 0; i == edge.start || i == edge.end || IsFaceInCH(new Face(edge.start, edge.end, i)) || mLstVInvalid[i]; i++)
			{
			}
			HalfSpace halfSpace = new HalfSpace(mLstVertex[edge.start], mLstVertex[edge.end], mLstVertex[i]);
			List<int> list = new List<int>();
			list.Add(i);
			for (i++; i < mLstVertex.Count; i++)
			{
				if (i != edge.start && i != edge.end && !mLstVInvalid[i] && !IsFaceInCH(new Face(edge.start, edge.end, i)) && !halfSpace.Inside(mLstVertex[i]))
				{
					if (halfSpace.OnPlane(mLstVertex[i]))
					{
						list.Add(i);
						continue;
					}
					halfSpace.Set(mLstVertex[edge.start], mLstVertex[edge.end], mLstVertex[i]);
					list.Clear();
					list.Add(i);
				}
			}
			HullType = HULL_TYPE.HULL_2D;
			for (i = 0; i < mLstVertex.Count; i++)
			{
				if (i != edge.start && i != edge.end && !mLstVInvalid[i] && !IsVInVSets(i, list))
				{
					HalfSpace halfSpace2 = new HalfSpace(mLstVertex[edge.start], mLstVertex[edge.end], mLstVertex[list[0]]);
					if (!halfSpace2.OnPlane(mLstVertex[i]))
					{
						HullType = HULL_TYPE.HULL_3D;
						break;
					}
					list.Add(i);
				}
			}
			if (list.Count == 1)
			{
				int num = list[0];
				Edge edge2 = new Edge(edge.start, num);
				Edge edge3 = new Edge(num, edge.end);
				SelectivePushStack(edge2);
				SelectivePushStack(edge3);
				mLstFaces.Add(new Face(edge.start, edge.end, num));
				mLstExtremeVertex[edge.start] = true;
				mLstExtremeVertex[edge.end] = true;
				mLstExtremeVertex[num] = true;
				if (HullType == HULL_TYPE.HULL_2D)
				{
					list.Add(edge.start);
					list.Add(edge.end);
					mLstPlanes.Add(list);
				}
				else
				{
					list.Clear();
				}
			}
			else
			{
				DealCoPlanarV(edge, list);
			}
			return true;
		}

		protected void SelectivePushStack(Edge edge)
		{
			if (mEdgeStack.CheckPush(edge) && IsEdgeInCH(edge))
			{
				mExceptionOccur = true;
				mEdgeStack.Pop();
			}
		}

		protected void ResetSameVertices()
		{
			Reset();
			mLstVInvalid = new List<bool>();
			mLstExtremeVertex = new List<bool>();
			for (int i = 0; i < mLstVertex.Count; i++)
			{
				mLstVInvalid.Add(false);
				mLstExtremeVertex.Add(false);
			}
		}

		protected bool ValidateCHPlane(HalfSpace hs)
		{
			for (int i = 0; i < mLstVertex.Count; i++)
			{
				if (!hs.Inside(mLstVertex[i]) && !hs.OnPlane(mLstVertex[i]))
				{
					return false;
				}
			}
			return true;
		}

		protected void InternalComputeConvexHull()
		{
			HalfSpace plane = new HalfSpace();
			Vector3 zero = Vector3.zero;
			if (HalfSpace.BestFitPlane(base.LstVertex.ToArray(), ref plane, mIdenticalPosErr))
			{
			}
			zero = plane.Normal;
			if (zero == Vector3.zero)
			{
				zero.Set(0f, 1f, 0f);
			}
			float num = HSDistThresh * 10f;
			float hSDistThresh = HSDistThresh;
			do
			{
				float num2 = num;
				do
				{
					HullType = HULL_TYPE.HULL_3D;
					num2 *= 0.1f;
					HalfSpace.SetDistThresh(num2);
					base.ComputeConvexHull();
					ResetSameVertices();
					Edge edge = SearchFirstEdge(zero);
					if (!ValidateCHPlane(new HalfSpace(base.LstVertex[edge.start], base.LstVertex[edge.end], base.LstVertex[edge.start] + zero)))
					{
						Vector3[] array = new Vector3[3]
						{
							Vector3.right,
							Vector3.up,
							Vector3.forward
						};
						for (int i = 0; i < 3; i++)
						{
							if (!(Mathf.Abs(Vector3.Dot(zero, array[i])) > 0.9f))
							{
								Vector3 vector = Vector3.Cross(zero, array[i]);
								Edge edge2 = SearchFirstEdge(vector);
								if (ValidateCHPlane(new HalfSpace(base.LstVertex[edge2.start], base.LstVertex[edge2.end], base.LstVertex[edge2.start] + vector)))
								{
									edge = edge2;
									break;
								}
							}
						}
					}
					mFirstEdge = edge;
					mEdgeStack.Push(edge);
					mEdgeStack.Push(new Edge(edge.start, edge.end));
					while (!mEdgeStack.IsEmpty() && !mExceptionOccur && HullType == HULL_TYPE.HULL_3D)
					{
						Edge edge3 = mEdgeStack.Pop();
						DealEdge(edge3);
					}
				}
				while (ExceptionOccur() && num2 > 2E-07f);
				num -= hSDistThresh;
			}
			while (ExceptionOccur() && num > 0f);
			if (num <= 0f)
			{
				UELogMan.LogError("gift wrap ExceptionOccur: hsDistThreshBase <= 0.0f");
				mExceptionOccur = true;
			}
			HalfSpace.SetDistThresh();
		}
	}
}
