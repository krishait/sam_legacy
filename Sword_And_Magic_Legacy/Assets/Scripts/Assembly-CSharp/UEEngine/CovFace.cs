using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	public class CovFace : HalfSpace
	{
		public const string _Key_FaceNormal = "FaceNormal";

		public const string _Key_FaceDist = "FaceDist";

		public const string _Key_FaceEleNum = "FaceEleNum";

		public const string _Key_FaceEleVid = "FaceEleVid";

		public const string _Key_FaceEleNormal = "FaceEleNormal";

		public const string _Key_FaceEleDist = "FaceEleDist";

		private static float ANGLE_ACUTE_THRESH;

		private List<int> mLstVIDs = new List<int>();

		private List<HalfSpace> mLstEdgeHSs = new List<HalfSpace>();

		private List<HalfSpace> mLstExtraHSs = new List<HalfSpace>();

		public ConvexData CHData { get; set; }

		public CovFace()
		{
		}

		public CovFace(CovFace face)
		{
			Set(face);
		}

		public static void SetAngleAcuteThresh(float AAThresh)
		{
			ANGLE_ACUTE_THRESH = AAThresh;
		}

		public void Set(CovFace face)
		{
			base.Normal = face.Normal;
			base.Dist = face.Dist;
			SetVIDNum(face.GetVNum());
			SetEdgeHSNum(face.GetVNum());
			for (int i = 0; i < face.GetVNum(); i++)
			{
				int vID = face.GetVID(i);
				HalfSpace edgeHalfSpace = face.GetEdgeHalfSpace(i);
				AddElement(vID, face.GetEdgeHalfSpace(i));
			}
			SetExtraHSNum(face.GetExtraHSNum());
			for (int j = 0; j < face.GetExtraHSNum(); j++)
			{
				AddExtraHS(face.GetExtraHalfSpace(j));
			}
		}

		public void SetHS(HalfSpace hs)
		{
			base.Normal = hs.Normal;
			base.Dist = hs.Dist;
		}

		public HalfSpace GetNearestHS(Vector3 pos)
		{
			float num = 1000f;
			int num2 = -1;
			bool flag = true;
			for (int i = 0; i < mLstEdgeHSs.Count; i++)
			{
				float num3 = Mathf.Abs(mLstEdgeHSs[i].Dist2Plane(pos));
				if (num3 < num)
				{
					num = num3;
					num2 = i;
				}
			}
			for (int j = 0; j < mLstExtraHSs.Count; j++)
			{
				float num3 = Mathf.Abs(mLstExtraHSs[j].Dist2Plane(pos));
				if (num3 < num)
				{
					num = num3;
					num2 = j;
					flag = false;
				}
			}
			HalfSpace result = null;
			if (num2 >= 0)
			{
				result = ((!flag) ? mLstExtraHSs[num2] : mLstEdgeHSs[num2]);
			}
			return result;
		}

		public void ComputeExtraHS()
		{
			if (mLstEdgeHSs.Count == 0)
			{
				return;
			}
			Vector3 zero = Vector3.zero;
			Vector3 zero2 = Vector3.zero;
			for (int i = 0; i < mLstEdgeHSs.Count; i++)
			{
				zero = mLstEdgeHSs[i].Normal;
				int i2;
				if (i == mLstEdgeHSs.Count - 1)
				{
					zero2 = mLstEdgeHSs[0].Normal;
					i2 = 0;
				}
				else
				{
					zero2 = mLstEdgeHSs[i + 1].Normal;
					i2 = i + 1;
				}
				if (Vector3.Dot(zero, zero2) < ANGLE_ACUTE_THRESH)
				{
					AddExtraHS(i2);
				}
			}
		}

		public override void Transform(Matrix4x4 mtxTrans)
		{
			base.Transform(mtxTrans);
			for (int i = 0; i < mLstEdgeHSs.Count; i++)
			{
				mLstEdgeHSs[i].Transform(mtxTrans);
			}
			for (int j = 0; j < mLstExtraHSs.Count; j++)
			{
				mLstExtraHSs[j].Transform(mtxTrans);
			}
		}

		public override void MirrorTransform(ConvexData.MIRROR_TYPE mirror)
		{
			base.MirrorTransform(mirror);
			int count = mLstEdgeHSs.Count;
			for (int i = 0; i < count; i++)
			{
				mLstEdgeHSs[i].MirrorTransform(mirror);
			}
			int count2 = mLstExtraHSs.Count;
			for (int j = 0; j < count2; j++)
			{
				mLstExtraHSs[j].MirrorTransform(mirror);
			}
			int count3 = mLstVIDs.Count;
			int num = count3 / 2;
			for (int k = 0; k < num; k++)
			{
				int value = mLstVIDs[k];
				mLstVIDs[k] = mLstVIDs[count3 - 1 - k];
				mLstVIDs[count3 - 1 - k] = value;
			}
		}

		public void Reset()
		{
			mLstVIDs.Clear();
			mLstEdgeHSs.Clear();
			mLstExtraHSs.Clear();
		}

		public int GetEdgeNum()
		{
			return mLstVIDs.Count;
		}

		public int GetVNum()
		{
			return mLstVIDs.Count;
		}

		public int GetExtraHSNum()
		{
			return mLstExtraHSs.Count;
		}

		public HalfSpace GetExtraHalfSpace(int id)
		{
			return mLstExtraHSs[id];
		}

		public HalfSpace GetEdgeHalfSpace(int eid)
		{
			return mLstEdgeHSs[eid];
		}

		public int GetVID(int i)
		{
			return mLstVIDs[i];
		}

		public void AddExtraHS(HalfSpace hs)
		{
			mLstExtraHSs.Add(hs);
		}

		public void AddElement(int vid, HalfSpace hs)
		{
			mLstVIDs.Add(vid);
			mLstEdgeHSs.Add(hs);
		}

		public bool EditLoad(UEEditTextFile file)
		{
			base.Normal = file.LoadVector3Line("FaceNormal");
			base.Dist = file.LoadValueLine("FaceDist", UEEditTextFile.MISS_OPT.SKIP, 0f);
			int num = file.LoadValueLine("FaceEleNum", UEEditTextFile.MISS_OPT.SKIP, 0);
			for (int i = 0; i < num; i++)
			{
				HalfSpace halfSpace = new HalfSpace();
				int vid = file.LoadValueLine("FaceEleVid", UEEditTextFile.MISS_OPT.SKIP, 0);
				halfSpace.Normal = file.LoadVector3Line("FaceEleNormal");
				halfSpace.Dist = file.LoadValueLine("FaceEleDist", UEEditTextFile.MISS_OPT.SKIP, 0f);
				AddElement(vid, halfSpace);
			}
			return true;
		}

		public bool EditSave(UEEditTextFile file)
		{
			file.SaveVector3Line("FaceNormal", base.Normal);
			file.SaveValueLine("FaceDist", base.Dist);
			int edgeNum = GetEdgeNum();
			file.SaveValueLine("FaceEleNum", edgeNum);
			for (int i = 0; i < edgeNum; i++)
			{
				file.SaveValueLine("FaceEleVid", mLstVIDs[i]);
				file.SaveVector3Line("FaceEleNormal", mLstEdgeHSs[i].Normal);
				file.SaveValueLine("FaceEleDist", mLstEdgeHSs[i].Dist);
			}
			return true;
		}

		public virtual bool Load(UEBinaryFile fs, uint version)
		{
			base.Normal = EditSLBinary.LoadVector3(fs);
			base.Dist = fs.Reader.ReadSingle();
			int num = fs.Reader.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				HalfSpace halfSpace = new HalfSpace();
				int vid = fs.Reader.ReadInt32();
				halfSpace.Normal = EditSLBinary.LoadVector3(fs);
				halfSpace.Dist = fs.Reader.ReadSingle();
				AddElement(vid, halfSpace);
			}
			return true;
		}

		public virtual bool Save(UEBinaryFile fs)
		{
			EditSLBinary.SaveVector3(fs, base.Normal);
			fs.Writer.Write(base.Dist);
			int edgeNum = GetEdgeNum();
			fs.Writer.Write(edgeNum);
			for (int i = 0; i < edgeNum; i++)
			{
				fs.Writer.Write(mLstVIDs[i]);
				EditSLBinary.SaveVector3(fs, mLstEdgeHSs[i].Normal);
				fs.Writer.Write(mLstEdgeHSs[i].Dist);
			}
			return true;
		}

		public void SetVIDNum(int num)
		{
			mLstVIDs = new List<int>();
		}

		public void SetEdgeHSNum(int num)
		{
			mLstEdgeHSs = new List<HalfSpace>(num);
		}

		public void SetExtraHSNum(int num)
		{
			mLstExtraHSs = new List<HalfSpace>(num);
		}

		protected void AddExtraHS(int i)
		{
			Vector3 vertex = CHData.GetVertex(GetVID(i));
			int index = ((i != 0) ? (i - 1) : (GetVNum() - 1));
			Matrix matrix = new Matrix(3, 3);
			Matrix matrix2 = new Matrix(3, 1);
			Matrix result = null;
			matrix.SetElement(0, 0, mLstEdgeHSs[index].Normal.x);
			matrix.SetElement(0, 1, mLstEdgeHSs[index].Normal.y);
			matrix.SetElement(0, 2, mLstEdgeHSs[index].Normal.z);
			matrix.SetElement(1, 0, mLstEdgeHSs[i].Normal.x);
			matrix.SetElement(1, 1, mLstEdgeHSs[i].Normal.y);
			matrix.SetElement(1, 2, mLstEdgeHSs[i].Normal.z);
			matrix.SetElement(2, 0, base.Normal.x);
			matrix.SetElement(2, 1, base.Normal.y);
			matrix.SetElement(2, 2, base.Normal.z);
			matrix2.SetElement(0, 0, mLstEdgeHSs[index].Dist + 1f);
			matrix2.SetElement(1, 0, mLstEdgeHSs[i].Dist + 1f);
			matrix2.SetElement(2, 0, base.Dist);
			LEquations lEquations = new LEquations(matrix, matrix2);
			if (lEquations.GetRootsetGauss(out result))
			{
				Vector3 normal = new Vector3((float)result.GetElement(0, 0), (float)result.GetElement(1, 0), (float)result.GetElement(2, 0));
				normal -= vertex;
				HalfSpace halfSpace = new HalfSpace();
				halfSpace.SetNV(normal, vertex);
				AddExtraHS(halfSpace);
			}
		}
	}
}
