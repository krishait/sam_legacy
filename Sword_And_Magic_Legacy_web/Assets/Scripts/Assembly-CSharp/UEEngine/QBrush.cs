using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	public class QBrush
	{
		public class QPlane
		{
			public HalfSpace HS;

			public int CHIndex;

			public bool Bevel;

			public Vector3 Vert;
		}

		public const int MAX_FACE_IN_HULL = 200;

		private List<QPlane> mLstQPlanes = new List<QPlane>();

		private UEDebugMeshRender _DebugRender;

		public ConvexData CHData { get; set; }

		public int GetSideNum()
		{
			return mLstQPlanes.Count;
		}

		public HalfSpace GetSide(int i)
		{
			if (0 > i || i >= mLstQPlanes.Count)
			{
				return null;
			}
			return mLstQPlanes[i].HS;
		}

		public bool IsBevel(int i)
		{
			if (0 > i || i >= mLstQPlanes.Count)
			{
				return false;
			}
			return mLstQPlanes[i].Bevel;
		}

		public void Release()
		{
		}

		public void Update()
		{
			if (_DebugRender != null)
			{
				_DebugRender.Update();
			}
		}

		public void ClearDebugRender()
		{
			if (_DebugRender != null)
			{
				_DebugRender.Destroy();
				_DebugRender = null;
			}
		}

		public void DebugRender(bool debug = true)
		{
			if (!debug)
			{
				ClearDebugRender();
				return;
			}
			if (_DebugRender == null)
			{
				_DebugRender = new UEDebugMeshRender();
			}
			List<Vector3> list = new List<Vector3>();
			int num = 0;
			for (int i = 0; i < mLstQPlanes.Count; i++)
			{
				QPlane qPlane = mLstQPlanes[i];
				CovFace face = CHData.GetFace(qPlane.CHIndex);
				int vNum = face.GetVNum();
				Vector3 zero = Vector3.zero;
				for (int j = 0; j < vNum; j++)
				{
					int vID = face.GetVID(j);
					Vector3 vertex = CHData.GetVertex(vID);
					list.Add(vertex);
					zero += vertex;
					int num2 = (j + 1) % vNum;
					vID = face.GetVID(num2);
					Vector3 vertex2 = CHData.GetVertex(vID);
					list.Add(vertex2);
					zero += vertex2;
					num2 = (num2 + 1) % vNum;
					Vector3 vertex3 = CHData.GetVertex(face.GetVID(num2));
					list.Add(vertex3);
					zero += vertex3;
				}
			}
			for (int k = 0; k < list.Count; k++)
			{
				_DebugRender.SetPoint(k, list[k]);
			}
			_DebugRender.CreateLineRender();
		}

		public bool AddBrushBevels(ConvexData chData)
		{
			Release();
			CHData = chData;
			if (!FlushCH())
			{
				return false;
			}
			AABB aabb;
			if (!CHData.GetAABB(out aabb))
			{
				return false;
			}
			QPlane qPlane = null;
			int num = 0;
			for (int i = 0; i < 3; i++)
			{
				int num2 = -1;
				while (num2 <= 1)
				{
					int j;
					for (j = 0; j < GetSideNum() && (float)num2 != mLstQPlanes[j].HS.Normal[i]; j++)
					{
					}
					if (j == GetSideNum())
					{
						if (j >= 200)
						{
							UELogMan.LogError("add convex brush bevel error: side >= 200!");
							return false;
						}
						Vector3 zero = Vector3.zero;
						zero[i] = num2;
						float dist = ((num2 != 1) ? (0f - aabb.Mins[i]) : aabb.Maxs[i]);
						QPlane qPlane2 = new QPlane();
						qPlane2.HS = new HalfSpace();
						qPlane2.HS.Normal = zero;
						qPlane2.HS.Dist = dist;
						qPlane2.Bevel = true;
						mLstQPlanes.Add(qPlane2);
					}
					if (j != num)
					{
						qPlane = mLstQPlanes[num];
						mLstQPlanes[num] = mLstQPlanes[j];
						mLstQPlanes[j] = qPlane;
					}
					num2 += 2;
					num++;
				}
			}
			if (GetSideNum() == 6)
			{
				return true;
			}
			AddAngleBevel();
			return true;
		}

		private bool AddObseluteAngleBevel()
		{
			for (int i = 0; i < GetSideNum(); i++)
			{
				QPlane qPlane = mLstQPlanes[i];
				if (qPlane.Bevel)
				{
					continue;
				}
				CovFace face = CHData.GetFace(qPlane.CHIndex);
				int vNum = face.GetVNum();
				for (int j = 0; j < vNum; j++)
				{
					int vID = face.GetVID(j);
					Vector3 vertex = CHData.GetVertex(vID);
					int i2 = (j + 1) % vNum;
					vID = face.GetVID(i2);
					Vector3 vertex2 = CHData.GetVertex(vID);
					Vector3 vec = vertex2 - vertex;
					float num = UEMathUtil.Normalize(ref vec);
					if (num < 0.5f)
					{
						continue;
					}
					UEMathUtil.Snap(ref vec);
					for (i2 = 0; i2 < 3 && vec[i2] != -1f && vec[i2] != 1f; i2++)
					{
					}
					if (i2 != 3)
					{
						continue;
					}
					for (int k = 0; k < 3; k++)
					{
						for (int l = -1; l <= 1; l += 2)
						{
							vertex2 = Vector3.zero;
							vertex2[k] = l;
							Vector3 vec2 = Vector3.Cross(vec, vertex2);
							num = UEMathUtil.Normalize(ref vec2);
							if ((double)num < 0.5)
							{
								continue;
							}
							float num2 = Vector3.Dot(vertex, vec2);
							for (i2 = 0; i2 < GetSideNum(); i2++)
							{
								QPlane qPlane2 = mLstQPlanes[i2];
								Vector3 normal = qPlane2.HS.Normal;
								float dist = qPlane2.HS.Dist;
								if (UEMathUtil.FloatEqual(normal.x, vec2.x, 0.01f) && UEMathUtil.FloatEqual(normal.y, vec2.y, 0.01f) && UEMathUtil.FloatEqual(normal.z, vec2.z, 0.01f) && UEMathUtil.FloatEqual(dist, num2, 0.01f))
								{
									break;
								}
								if (qPlane2.Bevel)
								{
									continue;
								}
								CovFace face2 = CHData.GetFace(qPlane2.CHIndex);
								int num3 = -1;
								for (num3 = 0; num3 < face2.GetVNum(); num3++)
								{
									int vID2 = face2.GetVID(num3);
									Vector3 vertex3 = CHData.GetVertex(vID2);
									float num4 = Vector3.Dot(vertex3, vec2) - num2;
									if (num4 > 0.1f)
									{
										break;
									}
								}
								if (num3 != face2.GetVNum())
								{
									break;
								}
							}
							if (i2 == GetSideNum())
							{
								if (GetSideNum() >= 200)
								{
									UELogMan.LogError("add convex brush bevel error: side >= 200!");
									return false;
								}
								QPlane qPlane3 = new QPlane();
								qPlane3.HS = new HalfSpace();
								qPlane3.HS.Normal = vec2;
								qPlane3.HS.Dist = num2;
								qPlane3.Vert = vertex;
								qPlane3.Bevel = true;
								mLstQPlanes.Add(qPlane3);
							}
						}
					}
				}
			}
			return true;
		}

		private void AddAngleBevel()
		{
			for (int i = 0; i < CHData.GetFaceNum(); i++)
			{
				CovFace face = CHData.GetFace(i);
				Vector3 vector = face.Normal;
				int vNum = face.GetVNum();
				for (int j = 0; j < vNum; j++)
				{
					int vID = face.GetVID(j);
					Vector3 vertex = CHData.GetVertex(vID);
					int i2 = (j + 1) % vNum;
					int vID2 = face.GetVID(i2);
					Vector3 vertex2 = CHData.GetVertex(vID2);
					CovFace neighborFace = CHData.GetNeighborFace(face, vID, vID2);
					if (neighborFace == null)
					{
						continue;
					}
					Vector3 normal = neighborFace.Normal;
					if (!(Vector3.Dot(vector, normal) < -0.33333f))
					{
						continue;
					}
					Vector3 lhs = normal - vector;
					Vector3 rhs = vertex2 - vertex;
					lhs = Vector3.Cross(lhs, rhs);
					lhs.Normalize();
					vector = ((!(Vector3.Dot(lhs, normal + vector) < 0f)) ? lhs : (-lhs));
					float num = Vector3.Dot(vertex, vector);
					num = Vector3.Dot(vertex2, vector);
					for (i2 = 0; i2 < GetSideNum(); i2++)
					{
						QPlane qPlane = mLstQPlanes[i2];
						Vector3 normal2 = qPlane.HS.Normal;
						float dist = qPlane.HS.Dist;
						if (UEMathUtil.FloatEqual(normal2.x, vector.x, 0.01f) && UEMathUtil.FloatEqual(normal2.y, vector.y, 0.01f) && UEMathUtil.FloatEqual(normal2.z, vector.z, 0.01f) && UEMathUtil.FloatEqual(dist, num, 0.01f))
						{
							break;
						}
					}
					if (i2 < mLstQPlanes.Count)
					{
						continue;
					}
					for (i2 = 0; i2 < CHData.GetVertexNum(); i2++)
					{
						float num2 = Vector3.Dot(CHData.GetVertex(i2), vector) - num;
						if ((double)num2 > 0.0001)
						{
							break;
						}
					}
					if (i2 >= CHData.GetVertexNum())
					{
						if (mLstQPlanes.Count >= 200)
						{
							UELogMan.LogError("add convex angle bevel error: side >= 200!");
							continue;
						}
						QPlane qPlane2 = new QPlane();
						qPlane2.HS = new HalfSpace();
						qPlane2.HS.Normal = vector;
						qPlane2.HS.Dist = num;
						qPlane2.Bevel = true;
						mLstQPlanes.Add(qPlane2);
					}
				}
			}
		}

		public void Export(CDBrush cdBrush)
		{
			if (cdBrush != null)
			{
				cdBrush.Release();
				for (int i = 0; i < GetSideNum(); i++)
				{
					CDSide cDSide = new CDSide();
					cDSide.Init(mLstQPlanes[i].HS, mLstQPlanes[i].Bevel);
					cdBrush.LstSides.Add(cDSide);
				}
				AABB aabb;
				CHData.GetAABB(out aabb);
				if (aabb != null)
				{
					cdBrush.BoundAABB = aabb;
				}
				cdBrush.Flags = CHData.Flags;
			}
		}

		private bool FlushCH()
		{
			if (CHData == null || CHData.IsEmpty())
			{
				return false;
			}
			if (mLstQPlanes.Count != 0)
			{
				return false;
			}
			int faceNum = CHData.GetFaceNum();
			for (int i = 0; i < faceNum; i++)
			{
				QPlane qPlane = new QPlane();
				qPlane.HS = new HalfSpace();
				qPlane.HS.Normal = CHData.GetFace(i).Normal;
				qPlane.HS.Dist = CHData.GetFace(i).Dist;
				qPlane.CHIndex = i;
				qPlane.Bevel = false;
				mLstQPlanes.Add(qPlane);
			}
			return true;
		}
	}
}
