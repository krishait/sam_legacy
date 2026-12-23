using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	public class ConvexPolytope
	{
		private struct NeighborBak
		{
			public Patch PatchCur;

			public Patch PatchBak;

			public NeighborBak(Patch cur, Patch bak)
			{
				PatchCur = cur;
				PatchBak = bak;
			}
		}

		private struct RemoveOperatorRecord
		{
			public Patch Removed;

			public List<NeighborBak> LstNeighborBak;

			public int VNumAdded;
		}

		public const float MAX_ERROR = 100000000f;

		public static float HULL2D_HALF_THICKNESS = 0.05f;

		protected List<ushort> mLstIndices;

		protected List<ushort> mLstLEPIndices;

		protected List<ushort> mLstLEPNIndices;

		protected int mCurVNum;

		protected List<Vector3> mLstVerticesForRender;

		protected Patch mCurLeastErrorPatch;

		protected List<float> mLstRemovedError;

		private List<RemoveOperatorRecord> mLstRemoveOperatorRecords = new List<RemoveOperatorRecord>();

		private int mCurOperator;

		public Vector3 Centroid { get; set; }

		public bool ExceptionOccur { get; set; }

		public float ErrorBase { get; set; }

		public int OriginPatchNum { get; set; }

		public int MinPatchNum { get; set; }

		public int CurVNum { get; set; }

		public List<Vector3> LstVertecies { get; set; }

		public List<VertexInfo> LstVertexInfo { get; set; }

		public List<Patch> LstPatches { get; set; }

		public ConvexPolytope()
		{
			mLstIndices = new List<ushort>();
			mLstLEPIndices = new List<ushort>();
			mLstLEPNIndices = new List<ushort>();
			mLstVerticesForRender = new List<Vector3>();
			OriginPatchNum = 0;
			mCurOperator = -1;
			mLstRemovedError = null;
			ErrorBase = 1f;
			MinPatchNum = 4;
			ExceptionOccur = false;
			Centroid = Vector3.zero;
			HalfSpace.SetDistThresh();
		}

		public static void AddDifferentV(List<Vector3> lstVertices, Vector3 v)
		{
			for (int i = 0; i < lstVertices.Count; i++)
			{
				if ((lstVertices[i] - v).sqrMagnitude < 1E-06f)
				{
					return;
				}
			}
			lstVertices.Add(v);
		}

		public static int FindInArray(int id, List<int> lstArr)
		{
			if (lstArr == null)
			{
				return -1;
			}
			for (int i = 0; i < lstArr.Count; i++)
			{
				if (lstArr[i] == id)
				{
					return i;
				}
			}
			return -1;
		}

		public static void SetHull2DThickness(float fThickness)
		{
			HULL2D_HALF_THICKNESS = fThickness * 0.5f;
		}

		public AABB GetAABB()
		{
			AABB aABB = new AABB();
			for (int i = 0; i < LstVertecies.Count; i++)
			{
				if (LstVertexInfo[i].Degree >= 3)
				{
					aABB.AddVertex(LstVertecies[i]);
				}
			}
			aABB.CompleteCenterExts();
			return aABB;
		}

		public Patch IsVertexOnPatch(Vector3 v, float fInflateRadius)
		{
			HalfSpace halfSpace = new HalfSpace();
			Patch patch = null;
			for (int i = 0; i < LstPatches.Count; i++)
			{
				patch = LstPatches[i];
				halfSpace.Normal = patch.Normal;
				halfSpace.Dist = patch.Dist + fInflateRadius;
				if (halfSpace.OnPlane(v))
				{
					return patch;
				}
			}
			return null;
		}

		public bool IsVertexInside(Vector3 v, float fInflateRadius)
		{
			HalfSpace halfSpace = new HalfSpace();
			Patch patch = null;
			for (int i = 0; i < LstPatches.Count; i++)
			{
				patch = LstPatches[i];
				halfSpace.Normal = patch.Normal;
				halfSpace.Dist = patch.Dist + fInflateRadius;
				if (halfSpace.Inside(v))
				{
					return false;
				}
			}
			return true;
		}

		public bool IsVertexOutside(Vector3 v, float fInflateRadius = 0f)
		{
			HalfSpace halfSpace = new HalfSpace();
			Patch patch = null;
			for (int i = 0; i < LstPatches.Count; i++)
			{
				patch = LstPatches[i];
				halfSpace.Normal = patch.Normal;
				halfSpace.Dist = patch.Dist + fInflateRadius;
				if (halfSpace.Outside(v))
				{
					return true;
				}
			}
			return false;
		}

		public bool Init(GiftWrap gw)
		{
			if (gw.ExceptionOccur())
			{
				return false;
			}
			Reset();
			Centroid = gw.Centroid;
			if (gw.HullType == GiftWrap.HULL_TYPE.HULL_3D)
			{
				int[] array = new int[gw.LstVertex.Count];
				int num = 0;
				for (int i = 0; i < gw.LstVertex.Count; i++)
				{
					array[i] = -1;
					if (gw.LstExtremeVertex[i])
					{
						Vector3 item = gw.LstVertex[i];
						LstVertecies.Add(item);
						LstVertexInfo.Add(new VertexInfo());
						array[i] = num++;
					}
				}
				for (int i = 0; i < gw.LstFaces.Count; i++)
				{
					Face face = gw.LstFaces[i];
					if (!face.InPolygon)
					{
						Vector3 v = gw.LstVertex[face.v1];
						Vector3 v2 = gw.LstVertex[face.v2];
						Vector3 v3 = gw.LstVertex[face.v3];
						Patch patch = new Patch(this);
						patch.Set(v, v2, v3);
						VPNeighbor vPNeighbor = new VPNeighbor();
						List<VPNeighbor> lstNeighbors = patch.LstNeighbors;
						vPNeighbor.Vid = array[face.v1];
						lstNeighbors.Add(vPNeighbor);
						vPNeighbor = new VPNeighbor();
						vPNeighbor.Vid = array[face.v2];
						lstNeighbors.Add(vPNeighbor);
						vPNeighbor = new VPNeighbor();
						vPNeighbor.Vid = array[face.v3];
						lstNeighbors.Add(vPNeighbor);
						LstVertexInfo[array[face.v1]].Degree++;
						LstVertexInfo[array[face.v2]].Degree++;
						LstVertexInfo[array[face.v3]].Degree++;
						LstPatches.Add(patch);
					}
				}
				for (int i = 0; i < gw.LstPlanes.Count; i++)
				{
					List<int> list = gw.LstPlanes[i];
					Vector3 v4 = gw.LstVertex[list[0]];
					Vector3 v5 = gw.LstVertex[list[1]];
					Vector3 v6 = gw.LstVertex[list[2]];
					Patch patch2 = new Patch(this);
					patch2.Set(v4, v5, v6);
					VPNeighbor vPNeighbor2 = new VPNeighbor();
					List<VPNeighbor> lstNeighbors2 = patch2.LstNeighbors;
					for (int j = 0; j < list.Count; j++)
					{
						vPNeighbor2 = new VPNeighbor();
						vPNeighbor2.Vid = array[list[j]];
						lstNeighbors2.Add(vPNeighbor2);
						LstVertexInfo[vPNeighbor2.Vid].Degree++;
					}
					LstPatches.Add(patch2);
				}
			}
			else
			{
				List<int> cHVertecies = gw.GetCHVertecies();
				if (cHVertecies == null)
				{
					return false;
				}
				if (cHVertecies.Count < 3)
				{
					return false;
				}
				VertexInfo vertexInfo = new VertexInfo();
				vertexInfo.Degree = 3;
				HalfSpace halfSpace = new HalfSpace();
				HalfSpace halfSpace2 = new HalfSpace();
				Vector3 vector = gw.LstVertex[cHVertecies[0]];
				Vector3 v7 = gw.LstVertex[cHVertecies[1]];
				Vector3 v8 = gw.LstVertex[cHVertecies[2]];
				halfSpace.Set(vector, v7, v8);
				halfSpace2.Normal = -halfSpace.Normal;
				halfSpace2.Dist = 0f - halfSpace.Dist;
				halfSpace2.Translate(HULL2D_HALF_THICKNESS);
				halfSpace.Translate(HULL2D_HALF_THICKNESS);
				Vector3 normal = halfSpace.Normal;
				Vector3 normal2 = halfSpace2.Normal;
				Vector3 vector2 = vector + HULL2D_HALF_THICKNESS * normal;
				Vector3 vector3 = vector + HULL2D_HALF_THICKNESS * normal2;
				for (int k = 0; k < cHVertecies.Count; k++)
				{
					Vector3 vector4 = gw.LstVertex[cHVertecies[k]];
					Vector3 vector5 = vector4;
					if (k < 3)
					{
						vector4 += HULL2D_HALF_THICKNESS * normal;
						vector5 += HULL2D_HALF_THICKNESS * normal2;
					}
					else
					{
						Vector3 lhs = vector4 - vector2;
						vector4 -= Vector3.Dot(lhs, normal) * normal;
						lhs = vector5 - vector3;
						vector5 -= Vector3.Dot(lhs, normal2) * normal2;
					}
					LstVertecies.Add(vector4);
					LstVertecies.Add(vector5);
					LstVertexInfo.Add(vertexInfo);
					LstVertexInfo.Add(vertexInfo);
				}
				Patch patch3 = new Patch(this);
				patch3.Normal = normal;
				patch3.Dist = halfSpace.Dist;
				VPNeighbor vPNeighbor3 = new VPNeighbor();
				List<VPNeighbor> lstNeighbors3 = patch3.LstNeighbors;
				for (int k = 0; k < cHVertecies.Count; k++)
				{
					vPNeighbor3 = new VPNeighbor();
					vPNeighbor3.Vid = 2 * k;
					lstNeighbors3.Add(vPNeighbor3);
				}
				LstPatches.Add(patch3);
				patch3 = new Patch(this);
				patch3.Normal = normal2;
				patch3.Dist = halfSpace2.Dist;
				List<VPNeighbor> lstNeighbors4 = patch3.LstNeighbors;
				for (int k = cHVertecies.Count - 1; k >= 0; k--)
				{
					vPNeighbor3 = new VPNeighbor();
					vPNeighbor3.Vid = 2 * k + 1;
					lstNeighbors4.Add(vPNeighbor3);
				}
				LstPatches.Add(patch3);
				for (int k = 0; k < cHVertecies.Count; k++)
				{
					patch3 = new Patch(this);
					List<VPNeighbor> lstNeighbors5 = patch3.LstNeighbors;
					if (k < cHVertecies.Count - 1)
					{
						vector = LstVertecies[2 * k + 2];
						v7 = LstVertecies[2 * k];
						v8 = LstVertecies[2 * k + 1];
						patch3.Set(vector, v7, v8);
						vPNeighbor3 = new VPNeighbor();
						vPNeighbor3.Vid = 2 * k;
						lstNeighbors5.Add(vPNeighbor3);
						vPNeighbor3 = new VPNeighbor();
						vPNeighbor3.Vid = 2 * k + 1;
						lstNeighbors5.Add(vPNeighbor3);
						vPNeighbor3 = new VPNeighbor();
						vPNeighbor3.Vid = 2 * k + 3;
						lstNeighbors5.Add(vPNeighbor3);
						vPNeighbor3 = new VPNeighbor();
						vPNeighbor3.Vid = 2 * k + 2;
						lstNeighbors5.Add(vPNeighbor3);
					}
					else
					{
						vector = LstVertecies[0];
						v7 = LstVertecies[2 * k];
						v8 = LstVertecies[2 * k + 1];
						patch3.Set(vector, v7, v8);
						vPNeighbor3 = new VPNeighbor();
						vPNeighbor3.Vid = 2 * k;
						lstNeighbors5.Add(vPNeighbor3);
						vPNeighbor3 = new VPNeighbor();
						vPNeighbor3.Vid = 2 * k + 1;
						lstNeighbors5.Add(vPNeighbor3);
						vPNeighbor3 = new VPNeighbor();
						vPNeighbor3.Vid = 1;
						lstNeighbors5.Add(vPNeighbor3);
						vPNeighbor3 = new VPNeighbor();
						vPNeighbor3.Vid = 0;
						lstNeighbors5.Add(vPNeighbor3);
					}
					LstPatches.Add(patch3);
				}
			}
			OriginPatchNum = LstPatches.Count;
			CurVNum = LstVertecies.Count;
			if (mLstRemovedError == null)
			{
				mLstRemovedError = new List<float>(OriginPatchNum + 1);
			}
			mLstRemovedError.Clear();
			for (int l = 0; l < OriginPatchNum + 1; l++)
			{
				mLstRemovedError.Add(-1f);
			}
			ExceptionOccur = false;
			ComputePatchNeighbors();
			SearchLeastErrorPatch();
			ReduceAll();
			return true;
		}

		public bool Init(GiftWrap gw, float error)
		{
			ErrorBase = error;
			return Init(gw);
		}

		public void Goto(float fError = 0.1f)
		{
			if (!(fError < 0f))
			{
				int lPNByError = GetLPNByError(fError);
				Goto(lPNByError);
			}
		}

		public bool Goto(int LeftPatchesNum)
		{
			if (LeftPatchesNum < MinPatchNum || LeftPatchesNum > OriginPatchNum)
			{
				return false;
			}
			int num = OriginPatchNum - LeftPatchesNum;
			int num2 = mCurOperator + 1 - num;
			if (num2 > 0)
			{
				for (int i = 0; i < num2; i++)
				{
					UndoRemove();
				}
			}
			else
			{
				for (int i = 0; i < -num2; i++)
				{
					RedoRemove();
				}
			}
			return true;
		}

		public void UndoRemove()
		{
			if (mCurOperator != -1)
			{
				RemoveOperatorRecord removeOperatorRecord = mLstRemoveOperatorRecords[mCurOperator];
				LstPatches.Add(removeOperatorRecord.Removed);
				removeOperatorRecord.Removed.IncreVDegree();
				CurVNum -= removeOperatorRecord.VNumAdded;
				Patch patch = null;
				Patch patch2 = null;
				Patch patch3 = new Patch(this);
				int count = removeOperatorRecord.LstNeighborBak.Count;
				for (int i = 0; i < count; i++)
				{
					patch = removeOperatorRecord.LstNeighborBak[i].PatchCur;
					patch2 = removeOperatorRecord.LstNeighborBak[i].PatchBak;
					patch3.Set(patch);
					patch.Set(patch2);
					patch2.Set(patch3);
				}
				mCurOperator--;
				mCurLeastErrorPatch = removeOperatorRecord.Removed;
			}
		}

		public void RedoRemove()
		{
			int count = mLstRemoveOperatorRecords.Count;
			if (mCurOperator != count - 1)
			{
				RemoveOperatorRecord removeOperatorRecord = mLstRemoveOperatorRecords[mCurOperator + 1];
				Patch patch = LstPatches[LstPatches.Count - 1];
				LstPatches.RemoveAt(LstPatches.Count - 1);
				removeOperatorRecord.Removed.DecreVDegree();
				CurVNum += removeOperatorRecord.VNumAdded;
				Patch patch2 = null;
				Patch patch3 = null;
				Patch patch4 = new Patch(this);
				int count2 = removeOperatorRecord.LstNeighborBak.Count;
				for (int i = 0; i < count2; i++)
				{
					patch2 = removeOperatorRecord.LstNeighborBak[i].PatchCur;
					patch3 = removeOperatorRecord.LstNeighborBak[i].PatchBak;
					patch4.Set(patch2);
					patch2.Set(patch3);
					patch3.Set(patch4);
				}
				mCurOperator++;
				if (mCurOperator == count - 1)
				{
					SearchLeastErrorPatch();
				}
				else
				{
					mCurLeastErrorPatch = mLstRemoveOperatorRecords[mCurOperator + 1].Removed;
				}
			}
		}

		public void ReduceAll()
		{
			int num = OriginPatchNum;
			do
			{
				mLstRemovedError[num] = GetCurLeastError() / ErrorBase;
				num--;
			}
			while (RemoveLeastErrorPatch());
			num = (MinPatchNum = num + 1);
			if (num < 4)
			{
				ExceptionOccur = true;
			}
		}

		public bool RedoAll()
		{
			return mCurOperator == mLstRemoveOperatorRecords.Count - 1;
		}

		public bool UndoAll()
		{
			if (mCurOperator == -1)
			{
				return true;
			}
			return false;
		}

		public void AddV(Vector3 v, VertexInfo vInfo)
		{
			LstVertecies.Add(v);
			LstVertexInfo.Add(vInfo);
		}

		public void ExportCHData(ConvexData chData)
		{
			List<int> list = new List<int>();
			for (int i = 0; i < LstPatches.Count; i++)
			{
				Patch patch = LstPatches[i];
				Vector3 normal = patch.Normal;
				CovFace covFace = new CovFace();
				covFace.Normal = normal;
				covFace.Dist = patch.Dist;
				HalfSpace halfSpace = new HalfSpace();
				for (int j = 0; j < patch.GetVNum(); j++)
				{
					int vID = patch.GetVID(j);
					Vector3 v = Vector3.zero;
					Vector3 v2 = Vector3.zero;
					patch.GetEdge(j, ref v, ref v2);
					halfSpace.Set(v, v2, v2 + normal);
					int num = FindInArray(vID, list);
					if (num == -1)
					{
						chData.AddVertex(v);
						int vid = chData.GetVertexNum() - 1;
						covFace.AddElement(vid, halfSpace);
						list.Add(vID);
					}
					else
					{
						covFace.AddElement(num, halfSpace);
					}
				}
				chData.AddFace(covFace);
			}
			chData.ComputeFaceExtraHS();
		}

		private bool IntersectPlanesProj2XOZ(List<HalfSpace> lstPlanes, GiftWrap2D gw2d, bool b2ParallelPlanes = false)
		{
			Vector3 vector = Vector3.zero;
			Vector3 vector2 = Vector3.zero;
			if (b2ParallelPlanes)
			{
				if (lstPlanes.Count != 2)
				{
					return false;
				}
				vector = lstPlanes[0].Normal;
				vector2 = lstPlanes[1].Normal;
				if (!(vector == vector2) && !(vector == -vector2))
				{
					return false;
				}
			}
			if (lstPlanes.Count < 1)
			{
				return false;
			}
			for (int i = 0; i < lstPlanes.Count; i++)
			{
				if (Mathf.Abs(lstPlanes[i].Normal.y) < 0.5f)
				{
					return false;
				}
			}
			List<Vector3> list = new List<Vector3>();
			for (int i = 0; i < LstPatches.Count; i++)
			{
				Patch patch = LstPatches[i];
				Vector3 v = Vector3.zero;
				Vector3 v2 = Vector3.zero;
				for (int j = 0; j < patch.GetVNum(); j++)
				{
					patch.GetEdge(j, ref v, ref v2);
					for (int k = 0; k < lstPlanes.Count; k++)
					{
						Vector3 inter = Vector3.zero;
						switch (lstPlanes[k].IntersectLineSeg(v, v2, ref inter))
						{
						case 1:
							AddDifferentV(list, v);
							break;
						case 2:
							AddDifferentV(list, v2);
							break;
						case 3:
							AddDifferentV(list, v);
							AddDifferentV(list, v2);
							break;
						case 4:
							AddDifferentV(list, inter);
							break;
						}
					}
				}
			}
			if (b2ParallelPlanes)
			{
				if (vector == -vector2)
				{
					lstPlanes[1].Inverse();
				}
				for (int i = 0; i < CurVNum; i++)
				{
					if (LstVertexInfo[i].Degree >= 3 && ((lstPlanes[0].Outside(LstVertecies[i]) && lstPlanes[1].Inside(LstVertecies[i])) || (lstPlanes[0].Inside(LstVertecies[i]) && lstPlanes[1].Outside(LstVertecies[i]))))
					{
						list.Add(LstVertecies[i]);
					}
				}
			}
			int count = list.Count;
			if (count < 3)
			{
				return false;
			}
			List<Vector3> list2 = new List<Vector3>(count);
			for (int i = 0; i < count; i++)
			{
				list2[i] = list[i];
			}
			gw2d.SetVertexes(list2);
			gw2d.ComputeConvexHull();
			return true;
		}

		public float GetCurLeastError()
		{
			if (mCurLeastErrorPatch != null)
			{
				return mCurLeastErrorPatch.RemovedError;
			}
			return -1f;
		}

		protected Patch SearchLeastErrorPatch()
		{
			int count = LstPatches.Count;
			if (count <= 4)
			{
				mCurLeastErrorPatch = null;
				return null;
			}
			Patch patch = null;
			Patch patch2 = null;
			float num = 100000000f;
			for (int i = 0; i < count; i++)
			{
				patch = LstPatches[i];
				float removedError = patch.RemovedError;
				if (removedError != -1f && removedError < num)
				{
					num = removedError;
					patch2 = patch;
				}
			}
			if (num != 100000000f)
			{
				mCurLeastErrorPatch = patch2;
			}
			else
			{
				mCurLeastErrorPatch = null;
			}
			return mCurLeastErrorPatch;
		}

		protected bool RemovePatch(Patch pat)
		{
			RemoveOperatorRecord item = new RemoveOperatorRecord
			{
				Removed = pat,
				LstNeighborBak = new List<NeighborBak>()
			};
			Patch patch = null;
			Patch patch2 = null;
			List<VPNeighbor> lstNeighbors = pat.LstNeighbors;
			int count = lstNeighbors.Count;
			for (int i = 0; i < count; i++)
			{
				patch2 = lstNeighbors[i].NeighborPatch;
				patch = new Patch(patch2);
				item.LstNeighborBak.Add(new NeighborBak(patch2, patch));
			}
			if (pat.Removed())
			{
				int num = LstPatches.IndexOf(pat);
				if (num != -1)
				{
					LstPatches.RemoveAt(num);
				}
				item.VNumAdded = LstVertecies.Count - CurVNum;
				CurVNum = LstVertecies.Count;
				mLstRemoveOperatorRecords.Add(item);
				mCurOperator++;
				return true;
			}
			return false;
		}

		protected bool RemoveLeastErrorPatch()
		{
			SearchLeastErrorPatch();
			if (mCurLeastErrorPatch == null)
			{
				return false;
			}
			return RemovePatch(mCurLeastErrorPatch);
		}

		protected int GetLPNByError(float error)
		{
			int num = OriginPatchNum;
			while (mLstRemovedError[num] < error && num > MinPatchNum)
			{
				num--;
			}
			return num;
		}

		protected void ComputePatchNeighbors()
		{
			for (int i = 0; i < LstPatches.Count; i++)
			{
				for (int j = 0; j < LstPatches.Count; j++)
				{
					if (i != j)
					{
						LstPatches[i].Neighbor(LstPatches[j]);
					}
				}
				LstPatches[i].UpdateRemovedError();
			}
		}

		protected void Reset()
		{
			LstVertecies = new List<Vector3>();
			LstVertexInfo = new List<VertexInfo>();
			if (LstPatches == null)
			{
				LstPatches = new List<Patch>();
			}
			LstPatches.Clear();
			mCurOperator = -1;
			mLstRemoveOperatorRecords.Clear();
		}
	}
}
