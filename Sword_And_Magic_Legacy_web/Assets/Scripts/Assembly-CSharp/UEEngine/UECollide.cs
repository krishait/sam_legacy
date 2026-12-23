using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	public class UECollide : UETerrData
	{
		private const string _Key_EntityID = "EntityID";

		private const string _Key_ObjectID = "ObjectID";

		private const string _Key_ConvexHullDataNum = "ConvexHullDataNum";

		private const string _Key_LstBrushNum = "LstBrushNum";

		protected List<ConvexData> mLstConvexHullData = new List<ConvexData>();

		protected List<CDBrush> mLstBrush = new List<CDBrush>();

		protected AABB mAABB;

		protected List<QBrush> mLstQBrush = new List<QBrush>();

		private Matrix4x4 inverseTrans = Matrix4x4.identity;

		public UECollideInfo Info { get; private set; }

		public COLLIDE_DATA_FLAG DataFlag { get; set; }

		public List<CDBrush> LstBrush
		{
			get
			{
				return mLstBrush;
			}
		}

		public UECollide()
			: base(TERRAINDATA_TYPE.CONVEX_HULL)
		{
			Info = new UECollideInfo();
			mAABB = new AABB();
		}

		public UECollide(TERRAINDATA_TYPE type)
			: base(type)
		{
			Info = new UECollideInfo();
			mAABB = new AABB();
		}

		public void SetDebugParent(Transform tr)
		{
			if (null == tr)
			{
				return;
			}
			for (int i = 0; i < mLstConvexHullData.Count; i++)
			{
				UEDebugMeshRender debugRender = mLstConvexHullData[i]._DebugRender;
				if (debugRender != null && null != debugRender._MeshObj)
				{
					debugRender._MeshObj.transform.parent = tr;
				}
			}
		}

		public void DebugRender(bool debug = true)
		{
			for (int i = 0; i < mLstConvexHullData.Count; i++)
			{
				mLstConvexHullData[i].DebugRender(debug);
			}
			for (int j = 0; j < mLstQBrush.Count; j++)
			{
				mLstQBrush[j].DebugRender(debug);
			}
		}

		public void UpdateMeshColor(Color color)
		{
			for (int i = 0; i < mLstConvexHullData.Count; i++)
			{
				if (mLstConvexHullData[i]._DebugRender != null)
				{
					mLstConvexHullData[i]._DebugRender.ChangeColor(color);
				}
			}
		}

		public override void Update()
		{
			for (int i = 0; i < mLstConvexHullData.Count; i++)
			{
				mLstConvexHullData[i].Update();
			}
			for (int j = 0; j < mLstQBrush.Count; j++)
			{
				mLstQBrush[j].Update();
			}
		}

		public int GetCDBrushNum()
		{
			return mLstBrush.Count;
		}

		public CDBrush GetCDBrush(int idx)
		{
			if (idx < 0 || idx >= GetCDBrushNum())
			{
				return null;
			}
			return mLstBrush[idx];
		}

		public int GetConvexHullDataNum()
		{
			return mLstConvexHullData.Count;
		}

		public void AddConvexHullData(ConvexData data)
		{
			if (data != null)
			{
				mLstConvexHullData.Add(data);
			}
		}

		public ConvexData GetConvexData(int index)
		{
			if (index < 0 || index >= mLstConvexHullData.Count)
			{
				return null;
			}
			return mLstConvexHullData[index];
		}

		public void RemoveConvexHullData(int index)
		{
			if (index >= 0 && index < mLstConvexHullData.Count)
			{
				mLstConvexHullData.RemoveAt(index);
			}
		}

		public int GetVetexNum(int convexdataindex)
		{
			if (convexdataindex < 0 || convexdataindex >= GetConvexHullDataNum())
			{
				return 0;
			}
			ConvexData convexData = mLstConvexHullData[convexdataindex];
			return convexData.GetVertexNum();
		}

		public int GetFaceNum(int convexdataindex)
		{
			if (convexdataindex < 0 || convexdataindex >= GetConvexHullDataNum())
			{
				return 0;
			}
			ConvexData convexData = mLstConvexHullData[convexdataindex];
			return convexData.GetFaceNum();
		}

		public override bool Load(UEBinaryFile fs, uint version)
		{
			if (DataFlag == COLLIDE_DATA_FLAG.LOAD_CHF)
			{
				return LoadCHF(fs, version);
			}
			return LoadCBD(fs, version);
		}

		public override bool Save(UEBinaryFile fs)
		{
			if (DataFlag == COLLIDE_DATA_FLAG.LOAD_CHF)
			{
				return SaveCHF(fs);
			}
			Transform();
			return SaveCBD(fs);
		}

		public bool LoadCBD(UEBinaryFile fs, uint version)
		{
			if (fs == null || fs.Reader == null)
			{
				return false;
			}
			UnLoad();
			mAABB.Clear();
			if (!base.Load(fs, version))
			{
				return false;
			}
			if (version > 1)
			{
				Info.IsDynamic = fs.Reader.ReadBoolean();
				Info.ObjectID = fs.Reader.ReadUInt32();
				Info.EntityID = fs.Reader.ReadInt32();
			}
			int num = fs.Reader.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				CDBrush cDBrush = new CDBrush();
				if (!cDBrush.Load(fs))
				{
					return false;
				}
				mLstBrush.Add(cDBrush);
				mAABB.Merge(cDBrush.BoundAABB);
			}
			return true;
		}

		public bool SaveCBD(UEBinaryFile fs)
		{
			if (fs == null || fs.Writer == null)
			{
				return false;
			}
			if (!base.Save(fs))
			{
				return false;
			}
			fs.Writer.Write(Info.IsDynamic);
			fs.Writer.Write(Info.ObjectID);
			fs.Writer.Write(Info.EntityID);
			List<CDBrush> list = new List<CDBrush>();
			for (int i = 0; i < mLstBrush.Count; i++)
			{
				if (mLstBrush[i].LstSides.Count > 0)
				{
					list.Add(mLstBrush[i]);
				}
			}
			bool flag = true;
			int count = list.Count;
			fs.Writer.Write(count);
			for (int j = 0; j < count; j++)
			{
				flag &= list[j].Save(fs);
			}
			return flag;
		}

		public bool LoadCHF(UEBinaryFile fs, uint version)
		{
			if (fs == null || fs.Reader == null)
			{
				return false;
			}
			UnLoad();
			mAABB.Clear();
			if (!base.Load(fs, version))
			{
				return false;
			}
			if (version > 1)
			{
				Info.IsDynamic = fs.Reader.ReadBoolean();
				Info.ObjectID = fs.Reader.ReadUInt32();
				Info.EntityID = fs.Reader.ReadInt32();
			}
			int num = fs.Reader.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				ConvexData convexData = new ConvexData();
				convexData.Load(fs, version);
				mLstConvexHullData.Add(convexData);
			}
			Transform();
			return true;
		}

		public bool SaveCHF(UEBinaryFile fs)
		{
			if (fs == null || fs.Writer == null)
			{
				return false;
			}
			if (!base.Save(fs))
			{
				return false;
			}
			fs.Writer.Write(Info.IsDynamic);
			fs.Writer.Write(Info.ObjectID);
			fs.Writer.Write(Info.EntityID);
			List<ConvexData> list = new List<ConvexData>();
			for (int i = 0; i < mLstConvexHullData.Count; i++)
			{
				if (mLstConvexHullData[i].GetFaceNum() > 0)
				{
					list.Add(mLstConvexHullData[i]);
				}
			}
			bool flag = true;
			int count = list.Count;
			fs.Writer.Write(count);
			for (int j = 0; j < count; j++)
			{
				flag &= list[j].Save(fs);
			}
			return flag;
		}

		public void Transform(Matrix4x4 mtxTrans)
		{
			mAABB.Clear();
			ReleaseBrushList();
			int count = mLstConvexHullData.Count;
			for (int i = 0; i < count; i++)
			{
				mLstConvexHullData[i].Transform(mtxTrans);
				QBrush qBrush = new QBrush();
				if (qBrush.AddBrushBevels(mLstConvexHullData[i]))
				{
					CDBrush cDBrush = new CDBrush();
					if (cDBrush != null)
					{
						qBrush.Export(cDBrush);
						mLstBrush.Add(cDBrush);
						mAABB.Merge(cDBrush.BoundAABB);
					}
				}
			}
		}

		public void TransformFromOrigin(Matrix4x4 mtxTrans)
		{
			mAABB.Clear();
			ReleaseBrushList();
			int count = mLstConvexHullData.Count;
			for (int i = 0; i < count; i++)
			{
				mLstConvexHullData[i].Transform(mtxTrans * inverseTrans.inverse);
				QBrush qBrush = new QBrush();
				if (!qBrush.AddBrushBevels(mLstConvexHullData[i]))
				{
					inverseTrans = mtxTrans;
					continue;
				}
				CDBrush cDBrush = new CDBrush();
				if (cDBrush != null)
				{
					qBrush.Export(cDBrush);
					mLstBrush.Add(cDBrush);
					mAABB.Merge(cDBrush.BoundAABB);
				}
			}
			inverseTrans = mtxTrans;
		}

		public void Transform()
		{
			mAABB.Clear();
			ReleaseBrushList();
			mLstQBrush.Clear();
			int count = mLstConvexHullData.Count;
			for (int i = 0; i < count; i++)
			{
				QBrush qBrush = new QBrush();
				if (qBrush.AddBrushBevels(mLstConvexHullData[i]))
				{
					CDBrush cDBrush = new CDBrush();
					if (cDBrush != null)
					{
						qBrush.Export(cDBrush);
						mLstBrush.Add(cDBrush);
						mAABB.Merge(cDBrush.BoundAABB);
					}
				}
			}
		}

		public void SetCollideInfo(UECollideInfo info)
		{
		}

		public override void UnLoad()
		{
			ReleaseBrushList();
			ReleaseConvexHullDataList();
			DebugRender(false);
		}

		protected void ReleaseBrushList()
		{
			mLstBrush.Clear();
		}

		protected void ReleaseConvexHullDataList()
		{
			for (int i = 0; i < mLstConvexHullData.Count; i++)
			{
				mLstConvexHullData[i].Reset();
			}
			mLstConvexHullData.Clear();
		}

		public AABB GetBound()
		{
			mAABB.Clear();
			int count = mLstConvexHullData.Count;
			for (int i = 0; i < count; i++)
			{
				mAABB.Merge(mLstConvexHullData[i].GetAABB());
			}
			return mAABB;
		}
	}
}
