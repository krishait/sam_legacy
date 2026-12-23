using System;
using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	public class ConvexData
	{
		public enum MIRROR_TYPE
		{
			MIRROR_AXIS_X = 0,
			MIRROR_AXIS_Y = 1,
			MIRROR_AXIS_Z = 2,
			MIRROR_AXIS_XY = 3,
			MIRROR_AXIS_YZ = 4,
			MIRROR_AXIS_XZ = 5,
			MIRROR_AXIS_NUM = 6
		}

		public const uint CHFLAG_BAD_DETOUR_FIT = 1u;

		public const uint CHFLAG_BLOCK_NPC = 2u;

		public const uint CHFLAG_SKIP_MOVETRACE = 4u;

		public const uint CHFLAG_SKIP_RAYTRACE = 8u;

		public const uint CHFLAG_SKIP_CAMTRACE = 16u;

		private const string _Key_ConvexDataHead = "=========Convex_Data_Start=========";

		private const string _Key_ConvexFlag = "ConvexFlag";

		private const string _Key_VertexNum = "VertexNum";

		private const string _Key_Vertex = "Vertex";

		private const string _Key_FaceNum = "FaceNum";

		public static float VERT_VALUE_MAX = 100000f;

		private bool mAABBDirty;

		private AABB mAABB = new AABB();

		private List<Vector3> mLstVertices = new List<Vector3>();

		private List<CovFace> mLstCovFace = new List<CovFace>();

		private uint mFlags;

		public UEDebugMeshRender _DebugRender;

		public uint Flags
		{
			get
			{
				return mFlags;
			}
			set
			{
				mFlags = value;
			}
		}

		public ConvexData()
		{
			Flags = 0u;
			mAABBDirty = false;
			mAABB.Clear();
		}

		public ConvexData(ConvexData chData)
		{
			Set(chData);
		}

		public void Set(ConvexData src)
		{
			Reset();
			for (int i = 0; i < src.GetVertexNum(); i++)
			{
				AddVertex(src.mLstVertices[i]);
			}
			for (int i = 0; i < src.GetFaceNum(); i++)
			{
				AddFace(src.mLstCovFace[i]);
			}
			Flags = src.Flags;
			mAABB = src.mAABB;
		}

		public ConvexData Clone()
		{
			return new ConvexData(this);
		}

		public virtual bool EditLoad(UEEditTextFile file)
		{
			Reset();
			file.SkipLine("=========Convex_Data_Start=========");
			mFlags = file.LoadValueLine("ConvexFlag", UEEditTextFile.MISS_OPT.SKIP, 0u);
			int num = file.LoadValueLine("VertexNum", UEEditTextFile.MISS_OPT.SKIP, 0);
			for (int i = 0; i < num; i++)
			{
				Vector3 item = file.LoadVector3Line("Vertex");
				mLstVertices.Add(item);
			}
			int num2 = file.LoadValueLine("FaceNum", UEEditTextFile.MISS_OPT.SKIP, 0);
			for (int j = 0; j < num2; j++)
			{
				CovFace covFace = new CovFace();
				covFace.EditLoad(file);
				mLstCovFace.Add(covFace);
			}
			return true;
		}

		public virtual bool EditSave(UEEditTextFile file)
		{
			file.SaveStrLine("=========Convex_Data_Start=========", string.Empty);
			file.SaveValueLine("ConvexFlag", mFlags);
			int vertexNum = GetVertexNum();
			file.SaveValueLine("VertexNum", vertexNum);
			for (int i = 0; i < vertexNum; i++)
			{
				file.SaveVector3Line("Vertex", mLstVertices[i]);
			}
			int faceNum = GetFaceNum();
			file.SaveValueLine("FaceNum", faceNum);
			for (int j = 0; j < faceNum; j++)
			{
				mLstCovFace[j].EditSave(file);
			}
			return true;
		}

		public virtual bool Load(UEBinaryFile fs, uint version)
		{
			Reset();
			mFlags = fs.Reader.ReadUInt32();
			int num = fs.Reader.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				Vector3 item = EditSLBinary.LoadVector3(fs);
				mLstVertices.Add(item);
			}
			int num2 = fs.Reader.ReadInt32();
			for (int j = 0; j < num2; j++)
			{
				CovFace covFace = new CovFace();
				covFace.Load(fs, version);
				mLstCovFace.Add(covFace);
			}
			return true;
		}

		public virtual bool Save(UEBinaryFile fs)
		{
			fs.Writer.Write(mFlags);
			int vertexNum = GetVertexNum();
			fs.Writer.Write(vertexNum);
			for (int i = 0; i < vertexNum; i++)
			{
				EditSLBinary.SaveVector3(fs, mLstVertices[i]);
			}
			int faceNum = GetFaceNum();
			fs.Writer.Write(faceNum);
			for (int j = 0; j < faceNum; j++)
			{
				mLstCovFace[j].Save(fs);
			}
			return true;
		}

		public void Update()
		{
			if (_DebugRender != null)
			{
				_DebugRender.Update();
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
			List<int> list2 = new List<int>();
			List<Color> list3 = new List<Color>();
			int num = 0;
			for (int i = 0; i < GetFaceNum(); i++)
			{
				CovFace face = GetFace(i);
				Vector3 vertex = GetVertex(face.GetVID(0));
				for (int j = 1; j < face.GetVNum() - 1; j++)
				{
					list.Add(vertex);
					list2.Add(num++);
					Vector3 vertex2 = GetVertex(face.GetVID(j));
					list.Add(vertex2);
					list2.Add(num++);
					Vector3 vertex3 = GetVertex(face.GetVID(j + 1));
					list.Add(vertex3);
					list2.Add(num++);
					Vector3 lhs = Vector3.Cross(vertex - vertex2, vertex2 - vertex3);
					lhs.Normalize();
					float b = Vector3.Dot(lhs, Vector3.left - Vector3.down);
					float num2 = Mathf.Max(0f, b) * 0.8f;
					Color item = Color.red * (0.2f + num2);
					list3.Add(item);
					list3.Add(item);
					list3.Add(item);
				}
			}
			int num3 = 0;
			foreach (Vector3 item2 in list)
			{
				_DebugRender.SetPoint(num3++, item2);
			}
			_DebugRender.CreateLineRender();
			_DebugRender.Create(list, list2, list3);
		}

		public int ConvexHullOverlapTest(ConvexData another)
		{
			AABB aABB = another.GetAABB();
			if (!UECollisionUtil.AABBAABBOverlap(mAABB.Center, mAABB.Extents, aABB.Center, aABB.Extents))
			{
				return 0;
			}
			bool flag = false;
			bool flag2 = false;
			for (int i = 0; i < GetVertexNum(); i++)
			{
				flag2 = flag;
				flag = UECollisionUtil.IsVertexOutsideCH(mLstVertices[i], another);
				if (i > 0 && flag != flag2)
				{
					return 1;
				}
			}
			if (flag)
			{
				for (int j = 0; j < another.GetVertexNum(); j++)
				{
					flag2 = flag;
					flag = UECollisionUtil.IsVertexOutsideCH(another.mLstVertices[j], this);
					if (j > 0 && flag != flag2)
					{
						return 1;
					}
				}
				if (flag)
				{
					Vector3 hitPos = Vector3.zero;
					CovFace hitFace = null;
					float fraction = 0f;
					for (int k = 0; k < GetFaceNum(); k++)
					{
						for (int l = 0; l < mLstCovFace[k].GetVNum(); l++)
						{
							Vector3 vector = mLstVertices[mLstCovFace[k].GetVID(l)];
							Vector3 delta = ((l != mLstCovFace[k].GetVNum() - 1) ? mLstVertices[mLstCovFace[k].GetVID(l + 1)] : mLstVertices[mLstCovFace[k].GetVID(0)]);
							delta -= vector;
							if (UECollisionUtil.RayIntersectWithCH(vector, delta, another, ref hitFace, ref hitPos, ref fraction))
							{
								return 1;
							}
						}
					}
					for (int m = 0; m < another.GetFaceNum(); m++)
					{
						for (int n = 0; n < another.mLstCovFace[m].GetVNum(); n++)
						{
							Vector3 vector = another.mLstVertices[another.mLstCovFace[m].GetVID(n)];
							Vector3 delta = ((n != another.mLstCovFace[m].GetVNum() - 1) ? another.mLstVertices[another.mLstCovFace[m].GetVID(n + 1)] : another.mLstVertices[another.mLstCovFace[m].GetVID(0)]);
							delta -= vector;
							if (UECollisionUtil.RayIntersectWithCH(vector, delta, this, ref hitFace, ref hitPos, ref fraction))
							{
								return 1;
							}
						}
					}
					return 0;
				}
				return 3;
			}
			return 2;
		}

		public void Import(OBB obb)
		{
			Reset();
			List<Vector3> list = new List<Vector3>();
			List<short> lstIndices = new List<short>();
			obb.GetVertices(list, lstIndices, true);
			for (int i = 0; i < 8; i++)
			{
				AddVertex(list[i]);
			}
			HalfSpace halfSpace = new HalfSpace();
			HalfSpace halfSpace2 = new HalfSpace();
			HalfSpace halfSpace3 = new HalfSpace();
			HalfSpace halfSpace4 = new HalfSpace();
			HalfSpace halfSpace5 = new HalfSpace();
			HalfSpace halfSpace6 = new HalfSpace();
			halfSpace.SetNV(obb.XAxis, obb.Center + obb.ExtX);
			halfSpace2.SetNV(-obb.XAxis, obb.Center - obb.ExtX);
			halfSpace3.SetNV(obb.YAxis, obb.Center + obb.ExtY);
			halfSpace4.SetNV(-obb.YAxis, obb.Center - obb.ExtY);
			halfSpace5.SetNV(obb.ZAxis, obb.Center + obb.ExtZ);
			halfSpace6.SetNV(-obb.ZAxis, obb.Center - obb.ExtZ);
			CovFace covFace = null;
			covFace = new CovFace();
			covFace.CHData = this;
			covFace.SetHS(halfSpace);
			covFace.AddElement(2, halfSpace3);
			covFace.AddElement(1, halfSpace5);
			covFace.AddElement(5, halfSpace4);
			covFace.AddElement(6, halfSpace6);
			mLstCovFace.Add(covFace);
			covFace = new CovFace();
			covFace.CHData = this;
			covFace.SetHS(halfSpace2);
			covFace.AddElement(0, halfSpace3);
			covFace.AddElement(3, halfSpace6);
			covFace.AddElement(7, halfSpace4);
			covFace.AddElement(4, halfSpace5);
			mLstCovFace.Add(covFace);
			covFace = new CovFace();
			covFace.CHData = this;
			covFace.SetHS(halfSpace3);
			covFace.AddElement(0, halfSpace5);
			covFace.AddElement(1, halfSpace);
			covFace.AddElement(2, halfSpace6);
			covFace.AddElement(3, halfSpace2);
			mLstCovFace.Add(covFace);
			covFace = new CovFace();
			covFace.CHData = this;
			covFace.SetHS(halfSpace4);
			covFace.AddElement(6, halfSpace);
			covFace.AddElement(5, halfSpace5);
			covFace.AddElement(4, halfSpace2);
			covFace.AddElement(7, halfSpace6);
			mLstCovFace.Add(covFace);
			covFace = new CovFace();
			covFace.CHData = this;
			covFace.SetHS(halfSpace5);
			covFace.AddElement(1, halfSpace3);
			covFace.AddElement(0, halfSpace2);
			covFace.AddElement(4, halfSpace4);
			covFace.AddElement(5, halfSpace);
			mLstCovFace.Add(covFace);
			covFace = new CovFace();
			covFace.CHData = this;
			covFace.SetHS(halfSpace6);
			covFace.AddElement(3, halfSpace3);
			covFace.AddElement(2, halfSpace);
			covFace.AddElement(6, halfSpace4);
			covFace.AddElement(7, halfSpace2);
			mLstCovFace.Add(covFace);
		}

		public bool CreateConvexHullData(Vector3[] vertBuf, CovFace faceTop, CovFace faceBottom)
		{
			if (vertBuf == null || vertBuf.Length <= 0)
			{
				return false;
			}
			int num = vertBuf.Length;
			Reset();
			for (int i = 0; i < num; i++)
			{
				AddVertex(vertBuf[i]);
			}
			Vector3 normal = faceTop.Normal;
			Vector3 normal2 = faceBottom.Normal;
			int num2 = 0;
			int num3 = num / 2;
			int num4 = (num3 - 1) * 2;
			for (int j = 0; j < num3; j++)
			{
				int num5 = num2;
				int num6 = num2 + 1;
				int num7 = num2 + 2;
				int num8 = num2 + 3;
				if (num7 >= num)
				{
					num7 -= num;
				}
				if (num8 >= num)
				{
					num8 -= num;
				}
				CovFace covFace = new CovFace();
				covFace.Set(vertBuf[num5], vertBuf[num6], vertBuf[num7]);
				Vector3 normal3 = covFace.Normal;
				HalfSpace halfSpace = new HalfSpace();
				halfSpace.Set(vertBuf[num5], vertBuf[num7], vertBuf[num7] + normal3);
				covFace.AddElement(num5, halfSpace);
				HalfSpace halfSpace2 = new HalfSpace();
				halfSpace2.Set(vertBuf[num7], vertBuf[num8], vertBuf[num8] + normal3);
				covFace.AddElement(num7, halfSpace2);
				HalfSpace halfSpace3 = new HalfSpace();
				halfSpace3.Set(vertBuf[num8], vertBuf[num6], vertBuf[num6] + normal3);
				covFace.AddElement(num8, halfSpace3);
				HalfSpace halfSpace4 = new HalfSpace();
				halfSpace4.Set(vertBuf[num6], vertBuf[num5], vertBuf[num5] + normal3);
				covFace.AddElement(num6, halfSpace4);
				AddFace(covFace);
				HalfSpace halfSpace5 = new HalfSpace();
				halfSpace5.Set(vertBuf[num6], vertBuf[num8], vertBuf[num8] + normal2);
				faceBottom.AddElement(num6, halfSpace5);
				int num9 = num4;
				int num10 = num4 + 1;
				int num11 = num4 + 2;
				int num12 = num4 + 3;
				if (num11 >= num)
				{
					num11 -= num;
				}
				if (num12 >= num)
				{
					num12 -= num;
				}
				HalfSpace halfSpace6 = new HalfSpace();
				halfSpace6.Set(vertBuf[num9], vertBuf[num11], vertBuf[num11] + normal);
				faceTop.AddElement(num9, halfSpace6);
				num2 += 2;
				num4 -= 2;
			}
			AddFace(faceTop);
			AddFace(faceBottom);
			return true;
		}

		public bool Import(Vector3[] triangle, float fThickness = 0.01f)
		{
			if (triangle == null)
			{
				return false;
			}
			fThickness = Mathf.Abs(fThickness);
			if (0.0001 > (double)fThickness)
			{
				return false;
			}
			Vector3 lhs = triangle[1] - triangle[0];
			Vector3 vector = triangle[2] - triangle[1];
			Vector3 rhs = triangle[0] - triangle[2];
			Vector3 vec = Vector3.Cross(lhs, rhs);
			float num = UEMathUtil.Normalize(ref vec);
			if ((double)num < 1E-05)
			{
				return false;
			}
			Reset();
			Vector3[] array = new Vector3[6];
			float num2 = 0.5f * fThickness;
			array[0] = triangle[0] + num2 * vec;
			array[1] = triangle[0] - num2 * vec;
			array[2] = triangle[1] + num2 * vec;
			array[3] = triangle[1] - num2 * vec;
			array[4] = triangle[2] + num2 * vec;
			array[5] = triangle[2] - num2 * vec;
			float dist = Vector3.Dot(vec, array[0]);
			CovFace covFace = new CovFace();
			covFace.Normal = vec;
			covFace.Dist = dist;
			float dist2 = Vector3.Dot(vec * -1f, array[3]);
			CovFace covFace2 = new CovFace();
			covFace2.Normal = vec * -1f;
			covFace2.Dist = dist2;
			return CreateConvexHullData(array, covFace, covFace2);
		}

		public bool Import(CYLINDER cylinder, int nbFaceInSide)
		{
			if (nbFaceInSide < 3)
			{
				return false;
			}
			float num = (float)Math.PI / (float)nbFaceInSide;
			float num2 = num * 2f;
			float num3 = cylinder.Radius / Mathf.Cos(num);
			Matrix4x4 identity = Matrix4x4.identity;
			identity.SetRow(0, cylinder.AxisX);
			identity.SetRow(1, cylinder.AxisY);
			identity.SetRow(2, cylinder.AxisZ);
			identity.SetRow(3, cylinder.Center);
			Vector3 vector = cylinder.AxisY * cylinder.HalfLen;
			int num4 = nbFaceInSide * 2;
			Vector3[] array = new Vector3[num4];
			Vector3 vector2 = Vector3.zero;
			int num5 = 0;
			float num6 = 0f;
			for (int i = 0; i < nbFaceInSide; i++)
			{
				vector2.Set(0f, 0f, 0f);
				vector2.z -= num3 * Mathf.Cos(num6);
				vector2.x += num3 * Mathf.Sin(num6);
				vector2 = identity.MultiplyPoint3x4(vector2);
				array[num5] = vector2 + vector;
				array[num5 + 1] = vector2 - vector;
				num5 += 2;
				num6 += num2;
			}
			Vector3 rhs = cylinder.Center + vector;
			float dist = Vector3.Dot(cylinder.AxisY, rhs);
			CovFace covFace = new CovFace();
			covFace.Normal = cylinder.AxisY;
			covFace.Dist = dist;
			Vector3 rhs2 = cylinder.Center - vector;
			float dist2 = Vector3.Dot(cylinder.AxisY * -1f, rhs2);
			CovFace covFace2 = new CovFace();
			covFace2.Normal = cylinder.AxisY * -1f;
			covFace2.Dist = dist2;
			return CreateConvexHullData(array, covFace, covFace2);
		}

		public void ComputeFaceExtraHS()
		{
			for (int i = 0; i < mLstCovFace.Count; i++)
			{
				mLstCovFace[i].ComputeExtraHS();
			}
		}

		public virtual void Transform(Matrix4x4 mtxTrans)
		{
			for (int i = 0; i < mLstVertices.Count; i++)
			{
				mLstVertices[i] = mtxTrans.MultiplyPoint3x4(mLstVertices[i]);
			}
			for (int j = 0; j < mLstCovFace.Count; j++)
			{
				mLstCovFace[j].Transform(mtxTrans);
			}
			mAABBDirty = true;
		}

		public virtual void MirrorTransform(MIRROR_TYPE mirror)
		{
			Vector3 zero = Vector3.zero;
			switch (mirror)
			{
			case MIRROR_TYPE.MIRROR_AXIS_X:
			{
				for (int i = 0; i < mLstVertices.Count; i++)
				{
					zero = mLstVertices[i];
					zero.x = 0f - zero.x;
					mLstVertices[i] = zero;
				}
				break;
			}
			case MIRROR_TYPE.MIRROR_AXIS_Y:
			{
				for (int i = 0; i < mLstVertices.Count; i++)
				{
					zero = mLstVertices[i];
					zero.y = 0f - zero.y;
					mLstVertices[i] = zero;
				}
				break;
			}
			case MIRROR_TYPE.MIRROR_AXIS_Z:
			{
				for (int i = 0; i < mLstVertices.Count; i++)
				{
					zero = mLstVertices[i];
					zero.z = 0f - zero.z;
					mLstVertices[i] = zero;
				}
				break;
			}
			case MIRROR_TYPE.MIRROR_AXIS_XY:
			{
				for (int i = 0; i < mLstVertices.Count; i++)
				{
					zero = mLstVertices[i];
					float x2 = zero.x;
					zero.x = zero.y;
					zero.y = x2;
					mLstVertices[i] = zero;
				}
				break;
			}
			case MIRROR_TYPE.MIRROR_AXIS_YZ:
			{
				for (int i = 0; i < mLstVertices.Count; i++)
				{
					zero = mLstVertices[i];
					float y = zero.y;
					zero.y = zero.z;
					zero.z = y;
					mLstVertices[i] = zero;
				}
				break;
			}
			case MIRROR_TYPE.MIRROR_AXIS_XZ:
			{
				for (int i = 0; i < mLstVertices.Count; i++)
				{
					zero = mLstVertices[i];
					float x = zero.x;
					zero.x = zero.z;
					zero.z = x;
					mLstVertices[i] = zero;
				}
				break;
			}
			}
			for (int i = 0; i < mLstCovFace.Count; i++)
			{
				mLstCovFace[i].MirrorTransform(mirror);
			}
			mAABBDirty = true;
		}

		public void Reset()
		{
			mLstVertices.Clear();
			mLstCovFace.Clear();
			mAABBDirty = true;
			ClearDebugRender();
		}

		public void ClearDebugRender()
		{
			if (_DebugRender != null)
			{
				_DebugRender.Destroy();
				_DebugRender = null;
			}
		}

		public int GetVertexNum()
		{
			return mLstVertices.Count;
		}

		public int GetFaceNum()
		{
			return mLstCovFace.Count;
		}

		public bool IsEmpty()
		{
			return GetFaceNum() == 0 || GetVertexNum() < 2;
		}

		public Vector3 GetVertex(int vid)
		{
			return mLstVertices[vid];
		}

		public CovFace GetFace(int fid)
		{
			return mLstCovFace[fid];
		}

		public bool GetAABB(out AABB aabb)
		{
			if (GetVertexNum() < 2)
			{
				aabb = null;
				return false;
			}
			if (mAABBDirty)
			{
				BuildAABB();
			}
			aabb = mAABB;
			return true;
		}

		public AABB GetAABB()
		{
			if (mAABBDirty)
			{
				BuildAABB();
			}
			return mAABB;
		}

		public void AddVertex(Vector3 v)
		{
			mLstVertices.Add(v);
			mAABBDirty = true;
		}

		public void AddFace(CovFace face)
		{
			CovFace item = new CovFace(face);
			face.CHData = this;
			mLstCovFace.Add(item);
		}

		public void SetBadFitFlag(bool badfit = true)
		{
			if (badfit)
			{
				mFlags |= 1u;
			}
			else
			{
				mFlags &= 4294967294u;
			}
		}

		public bool IsBadFit()
		{
			return (mFlags & 1) != 0;
		}

		public bool IsValidte()
		{
			for (int i = 0; i < mLstVertices.Count; i++)
			{
				if (Mathf.Abs(mLstVertices[i].x) < 2E-05f || Mathf.Abs(mLstVertices[i].y) < 2E-05f || Mathf.Abs(mLstVertices[i].z) < 2E-05f)
				{
					return false;
				}
				if (mLstVertices[i].x > VERT_VALUE_MAX || mLstVertices[i].x < 0f - VERT_VALUE_MAX || mLstVertices[i].y > VERT_VALUE_MAX || mLstVertices[i].y < 0f - VERT_VALUE_MAX || mLstVertices[i].z > VERT_VALUE_MAX || mLstVertices[i].z < 0f - VERT_VALUE_MAX)
				{
					return false;
				}
			}
			for (int j = 0; j < mLstCovFace.Count; j++)
			{
				float sqrMagnitude = mLstCovFace[j].Normal.sqrMagnitude;
				if (sqrMagnitude < 0.0001f)
				{
					return false;
				}
			}
			return true;
		}

		public CovFace GetNeighborFace(CovFace face, int vID1, int vID2)
		{
			for (int i = 0; i < GetFaceNum(); i++)
			{
				CovFace face2 = GetFace(i);
				if (face2 == face)
				{
					continue;
				}
				int j;
				for (j = 0; j < face2.GetVNum() - 1; j++)
				{
					if ((face2.GetVID(j) == vID1 && face2.GetVID(j + 1) == vID2) || (face2.GetVID(j) == vID2 && face2.GetVID(j + 1) == vID1))
					{
						return face2;
					}
				}
				if ((face2.GetVID(j) == vID1 && face2.GetVID(0) == vID2) || (face2.GetVID(j) == vID2 && face2.GetVID(0) == vID1))
				{
					return face2;
				}
			}
			return null;
		}

		protected void BuildAABB()
		{
			mAABBDirty = false;
			mAABB.Build(mLstVertices.ToArray());
			mAABB.Extend(AABB.Epsilon);
		}
	}
}
