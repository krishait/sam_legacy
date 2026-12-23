using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	public class Patch : HalfSpace
	{
		public float mRemovedError;

		private List<VPNeighbor> mLstNeighbors;

		private ConvexPolytope mConvexPolytope;

		public List<VPNeighbor> LstNeighbors
		{
			get
			{
				return mLstNeighbors;
			}
			private set
			{
				mLstNeighbors = value;
			}
		}

		public float RemovedError
		{
			get
			{
				return mRemovedError;
			}
			set
			{
				mRemovedError = value;
			}
		}

		public Patch(ConvexPolytope cp)
		{
			mLstNeighbors = new List<VPNeighbor>();
			mConvexPolytope = cp;
		}

		public Patch(Patch pat)
		{
			mLstNeighbors = pat.LstNeighbors;
			mRemovedError = pat.RemovedError;
			mConvexPolytope = pat.mConvexPolytope;
		}

		public void Set(Patch pat)
		{
			base.Normal = pat.Normal;
			base.Dist = pat.Dist;
			mRemovedError = pat.mRemovedError;
			mConvexPolytope = pat.mConvexPolytope;
			if (pat.LstNeighbors == null)
			{
				mLstNeighbors = null;
				return;
			}
			if (mLstNeighbors == null)
			{
				mLstNeighbors = new List<VPNeighbor>();
			}
			mLstNeighbors.Clear();
			for (int i = 0; i < pat.LstNeighbors.Count; i++)
			{
				mLstNeighbors.Add(pat.LstNeighbors[i]);
			}
		}

		public void DecreVDegree()
		{
			for (int i = 0; i < mLstNeighbors.Count; i++)
			{
				int vid = mLstNeighbors[i].Vid;
				mConvexPolytope.LstVertexInfo[i].Degree--;
			}
		}

		public void IncreVDegree()
		{
			for (int i = 0; i < mLstNeighbors.Count; i++)
			{
				int vid = mLstNeighbors[i].Vid;
				mConvexPolytope.LstVertexInfo[i].Degree++;
			}
		}

		public bool InNeighbors(Patch pat)
		{
			for (int i = 0; i < mLstNeighbors.Count; i++)
			{
				if (pat == mLstNeighbors[i].NeighborPatch)
				{
					return true;
				}
			}
			return false;
		}

		public bool Removed()
		{
			int count = mLstNeighbors.Count;
			if (count < 3)
			{
				return false;
			}
			List<Vector3> list = new List<Vector3>();
			List<byte> list2 = new List<byte>();
			List<List<int>> list3 = new List<List<int>>();
			List<List<int>> list4 = new List<List<int>>(count);
			for (int i = 0; i < count; i++)
			{
				list4.Add(new List<int>());
			}
			List<int> list5 = new List<int>();
			CombGenerator combGenerator = new CombGenerator(3, count);
			Vector3 intersection = Vector3.zero;
			while (!combGenerator.Over)
			{
				combGenerator.GetNextComb(list5);
				if (Processed(list5, list3) || !Solve3NPIntersection(list5, ref intersection))
				{
					continue;
				}
				bool flag = true;
				if (Inside(intersection))
				{
					continue;
				}
				List<int> list6 = new List<int>();
				for (int i = 0; i < count; i++)
				{
					if (i != list5[0] && i != list5[1] && i != list5[2])
					{
						if (mLstNeighbors[i].NeighborPatch.Outside(intersection))
						{
							flag = false;
							break;
						}
						if (mLstNeighbors[i].NeighborPatch.OnPlane(intersection))
						{
							list6.Add(i);
						}
					}
				}
				if (flag)
				{
					list.Add(intersection);
					list6.Add(list5[0]);
					list6.Add(list5[1]);
					list6.Add(list5[2]);
					int num;
					if ((num = HasPIntersectVExist(list6, list3)) == -1)
					{
						list3.Add(list6);
						list2.Add((byte)list6.Count);
						int item = list.Count - 1;
						for (int i = 0; i < list6.Count; i++)
						{
							int index = list6[i];
							list4[index].Add(item);
						}
						continue;
					}
					list.RemoveAt(list.Count - 1);
					List<int> list7 = list3[num];
					list3[num] = list6;
					list2[num] = (byte)list6.Count;
					for (int i = 0; i < list6.Count; i++)
					{
						int num2 = list6[i];
						if (!InArray(num2, list7))
						{
							list4[num2].Add(num);
						}
					}
					list7.Clear();
				}
				else
				{
					list6.Clear();
				}
			}
			if (list.Count == 0)
			{
				mRemovedError = -1f;
				mConvexPolytope.ExceptionOccur = true;
				return false;
			}
			int count2 = mConvexPolytope.LstVertecies.Count;
			for (int i = 0; i < list.Count; i++)
			{
				VertexInfo vertexInfo = new VertexInfo();
				vertexInfo.Degree = list2[i];
				mConvexPolytope.AddV(list[i], vertexInfo);
			}
			List<int> list8 = new List<int>();
			List<int> list9 = null;
			for (int i = 0; i < count; i++)
			{
				list8.Clear();
				int num3 = ((i + 1 < count) ? (i + 1) : 0);
				int num4 = ((i - 1 >= 0) ? (i - 1) : (count - 1));
				Patch neighborPatch = mLstNeighbors[i].NeighborPatch;
				int vid = mLstNeighbors[i].Vid;
				int vid2 = mLstNeighbors[num3].Vid;
				list9 = list4[i];
				int j;
				for (j = 0; j < list9.Count; j++)
				{
					int num5 = list9[j];
					if (InArray(i, list3[num5]) && InArray(num3, list3[num5]))
					{
						list8.Add(num5);
						break;
					}
				}
				if (list8.Count != 1)
				{
					mRemovedError = -1f;
					mConvexPolytope.ExceptionOccur = true;
					return false;
				}
				int num6 = 1;
				int num7;
				while (num6 < list9.Count)
				{
					num6++;
					num7 = list8[list8.Count - 1];
					int num8 = ((list8.Count >= 2) ? list8[list8.Count - 2] : (-1));
					for (j = 0; j < list9.Count; j++)
					{
						int num5 = list9[j];
						if (num5 != num7 && num5 != num8 && IsVAdjacent(list3[num7], list3[num5]))
						{
							list8.Add(num5);
							break;
						}
					}
				}
				if (num6 != list8.Count)
				{
					mRemovedError = -1f;
					mConvexPolytope.ExceptionOccur = true;
					return false;
				}
				if (list8.Count != 1)
				{
				}
				num7 = list8[list8.Count - 1];
				if (!InArray(num4, list3[num7]) || !InArray(i, list3[num7]))
				{
					mRemovedError = -1f;
					mConvexPolytope.ExceptionOccur = true;
					return false;
				}
				List<VPNeighbor> lstNeighbors = neighborPatch.LstNeighbors;
				for (j = 0; j < lstNeighbors.Count; j++)
				{
					int vid3 = lstNeighbors[j].Vid;
					if (vid2 == vid3)
					{
						break;
					}
				}
				int num9 = j;
				if (num9 >= lstNeighbors.Count)
				{
					mRemovedError = -1f;
					mConvexPolytope.ExceptionOccur = true;
					return false;
				}
				if (vid != neighborPatch.GetNextV(num9))
				{
					mRemovedError = -1f;
					mConvexPolytope.ExceptionOccur = true;
					return false;
				}
				bool flag2 = num9 == lstNeighbors.Count - 1;
				VertexInfo vertexInfo2 = mConvexPolytope.LstVertexInfo[vid];
				if (vertexInfo2.Degree == 3)
				{
					lstNeighbors.RemoveAt(neighborPatch.GetNext(num9));
					if (flag2)
					{
						num9--;
					}
				}
				VertexInfo vertexInfo3 = mConvexPolytope.LstVertexInfo[vid2];
				int index2;
				if (vertexInfo3.Degree == 3)
				{
					lstNeighbors.RemoveAt(num9);
					index2 = num9;
				}
				else
				{
					lstNeighbors[num9].NeighborPatch = mLstNeighbors[num3].NeighborPatch;
					index2 = neighborPatch.GetNext(num9);
				}
				List<VPNeighbor> list10 = new List<VPNeighbor>();
				VPNeighbor vPNeighbor = new VPNeighbor();
				for (j = 0; j < list8.Count; j++)
				{
					vPNeighbor.Vid = list8[j] + count2;
					if (j == list8.Count - 1)
					{
						vPNeighbor.NeighborPatch = mLstNeighbors[num4].NeighborPatch;
					}
					else
					{
						for (int k = 0; k < count; k++)
						{
							if (k != i)
							{
								List<int> lst = list4[k];
								if (InArray(list8[j], lst) && InArray(list8[j + 1], lst))
								{
									vPNeighbor.NeighborPatch = mLstNeighbors[k].NeighborPatch;
								}
							}
						}
					}
					if (vPNeighbor.NeighborPatch == null)
					{
						mRemovedError = -1f;
						mConvexPolytope.ExceptionOccur = true;
						return false;
					}
					list10.Add(vPNeighbor);
				}
				lstNeighbors.InsertRange(index2, list10);
				neighborPatch.UpdateRemovedError();
			}
			for (int i = 0; i < count; i++)
			{
				int vid4 = mLstNeighbors[i].Vid;
				VertexInfo vertexInfo4 = mConvexPolytope.LstVertexInfo[vid4];
				vertexInfo4.Degree--;
			}
			return true;
		}

		public void UpdateRemovedError()
		{
			mRemovedError = -1f;
			int count = mLstNeighbors.Count;
			if (count < 3)
			{
				return;
			}
			bool[] array = new bool[count];
			List<int> list = new List<int>();
			Vector3 intersection = Vector3.zero;
			bool flag = false;
			CombGenerator combGenerator = new CombGenerator(3, count);
			if (!combGenerator.Solvable)
			{
				return;
			}
			while (!combGenerator.Over)
			{
				combGenerator.GetNextComb(list);
				if (!Solve3NPIntersection(list, ref intersection))
				{
					continue;
				}
				flag = true;
				if (Inside(intersection))
				{
					continue;
				}
				for (int i = 0; i < count; i++)
				{
					if (i != list[0] && i != list[1] && i != list[2] && LstNeighbors[i].NeighborPatch.Outside(intersection))
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					float num = ((!OnPlane(intersection)) ? Dist2Plane(intersection) : 0f);
					if (num > mRemovedError)
					{
						mRemovedError = num;
					}
					array[list[0]] = true;
					array[list[1]] = true;
					array[list[2]] = true;
				}
			}
			bool flag2 = true;
			for (int j = 0; j < array.Length; j++)
			{
				if (!array[j])
				{
					flag2 = false;
					break;
				}
			}
			if (flag2)
			{
				mRemovedError = -1f;
			}
		}

		public void Neighbor(Patch pat)
		{
			for (int i = 0; i < mLstNeighbors.Count; i++)
			{
				int vid = mLstNeighbors[i].Vid;
				int vid2 = ((i != mLstNeighbors.Count - 1) ? mLstNeighbors[i + 1].Vid : mLstNeighbors[0].Vid);
				if (pat.VInPatch(vid) && pat.VInPatch(vid2))
				{
					mLstNeighbors[i].NeighborPatch = pat;
				}
			}
		}

		public int GetVNum()
		{
			return mLstNeighbors.Count;
		}

		public Vector3 GetVertex(int vid)
		{
			if (vid < 0 || vid >= mLstNeighbors.Count)
			{
				return Vector3.zero;
			}
			int vid2 = mLstNeighbors[vid].Vid;
			if (vid2 < 0 || vid2 >= mConvexPolytope.LstVertecies.Count)
			{
				return Vector3.zero;
			}
			return mConvexPolytope.LstVertecies[vid2];
		}

		public void GetEdge(int id, ref Vector3 v1, ref Vector3 v2)
		{
			v1 = mConvexPolytope.LstVertecies[mLstNeighbors[id].Vid];
			v2 = mConvexPolytope.LstVertecies[GetNextV(id)];
		}

		public int GetVID(int idx)
		{
			if (idx >= 0 && idx < mLstNeighbors.Count)
			{
				return mLstNeighbors[idx].Vid;
			}
			return -1;
		}

		protected int HasPIntersectVExist(List<int> lstPIntersectV, List<List<int>> patchIntersectV)
		{
			if (lstPIntersectV.Count == 3)
			{
				return -1;
			}
			for (int i = 0; i < patchIntersectV.Count; i++)
			{
				bool flag = true;
				List<int> list = patchIntersectV[i];
				for (int j = 0; j < list.Count; j++)
				{
					int pid = list[j];
					if (!InArray(pid, lstPIntersectV))
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					return i;
				}
			}
			return -1;
		}

		protected bool IsVAdjacent(List<int> lst1, List<int> lst2)
		{
			int num = 0;
			for (int i = 0; i < lst1.Count; i++)
			{
				if (InArray(lst1[i], lst2))
				{
					num++;
					if (num == 2)
					{
						return true;
					}
				}
			}
			return false;
		}

		protected bool InArray(int pid, List<int> lst)
		{
			for (int i = 0; i < lst.Count; i++)
			{
				if (pid == lst[i])
				{
					return true;
				}
			}
			return false;
		}

		protected bool VInPatch(int vid)
		{
			for (int i = 0; i < mLstNeighbors.Count; i++)
			{
				if (vid == mLstNeighbors[i].Vid)
				{
					return true;
				}
			}
			return false;
		}

		protected bool Processed(List<int> lstN, List<List<int>> coSolutionList)
		{
			bool[] array = new bool[3];
			List<int> list = null;
			for (int i = 0; i < coSolutionList.Count; i++)
			{
				list = coSolutionList[i];
				if (list.Count == 3)
				{
					continue;
				}
				array[0] = false;
				array[1] = false;
				array[2] = false;
				for (int j = 0; j < list.Count; j++)
				{
					if (lstN[0] == list[j])
					{
						array[0] = true;
					}
					if (lstN[1] == list[j])
					{
						array[1] = true;
					}
					if (lstN[2] == list[j])
					{
						array[2] = true;
					}
				}
				if (array[0] && array[1] && array[2])
				{
					return true;
				}
			}
			return false;
		}

		protected bool Solve3NPIntersection(List<int> lstN, ref Vector3 intersection)
		{
			int count = mLstNeighbors.Count;
			if (lstN == null || lstN.Count < 3 || lstN[0] < 0 || lstN[0] >= count || lstN[1] < 0 || lstN[1] >= count || lstN[2] < 0 || lstN[2] >= count)
			{
				return false;
			}
			Matrix matrix = new Matrix(3, 3);
			Matrix matrix2 = new Matrix(3, 1);
			for (int i = 0; i < 3; i++)
			{
				Patch neighborPatch = mLstNeighbors[lstN[i]].NeighborPatch;
				Vector3 normal = neighborPatch.Normal;
				matrix.SetElement(i, 0, normal.x);
				matrix.SetElement(i, 1, normal.y);
				matrix.SetElement(i, 2, normal.z);
				matrix2.SetElement(i, 0, neighborPatch.Dist);
			}
			LEquations lEquations = new LEquations(matrix, matrix2);
			Matrix result;
			if (!lEquations.GetRootsetGauss(out result))
			{
				return false;
			}
			intersection.x = (float)result.GetElement(0, 0);
			intersection.y = (float)result.GetElement(1, 0);
			intersection.z = (float)result.GetElement(2, 0);
			return true;
		}

		protected int GetNextV(int i)
		{
			return (i >= mLstNeighbors.Count - 1) ? mLstNeighbors[0].Vid : mLstNeighbors[i + 1].Vid;
		}

		protected int GetNext(int i)
		{
			return (i < mLstNeighbors.Count - 1) ? (i + 1) : 0;
		}

		protected int GetPre(int i)
		{
			return (i >= 1) ? (i - 1) : (mLstNeighbors.Count - 1);
		}
	}
}
