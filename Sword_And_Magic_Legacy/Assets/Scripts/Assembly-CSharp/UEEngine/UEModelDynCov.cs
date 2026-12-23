using System;
using UnityEngine;

namespace UEEngine
{
	[UEDisplayName("动态凸包")]
	[UEModelTypeName(UEMODEL_TYPE.DYNCOV)]
	public class UEModelDynCov : UEModelComponent
	{
		private UEDynCollideData mDynCollideData;

		[UEEditorField(UEEditorFieldTypes.UnEditable)]
		public override string Name
		{
			get
			{
				return mName;
			}
			set
			{
				mName = value;
			}
		}

		[UEPropertyShow(UEPropertyShowType.ReadOnly)]
		[UEEditorField(UEEditorFieldTypes.NameOfObject)]
		[UEDisplayName("凸包名字")]
		public string DynCovName { get; set; }

		internal Transform DynCovTrans { get; set; }

		public UEModelDynCov()
			: base(UEMODEL_TYPE.DYNCOV)
		{
			DynCovName = string.Empty;
		}

		public override bool Load(UEBinaryFile fs, uint version)
		{
			if (!base.Load(fs, version))
			{
				return false;
			}
			DynCovName = EditSLBinary.LoadString(fs);
			return true;
		}

		public override bool Save(UEBinaryFile fs)
		{
			if (!base.Save(fs))
			{
				return false;
			}
			EditSLBinary.SaveString(fs, DynCovName);
			return true;
		}

		internal override bool CloneData(UEModelComponent comp)
		{
			if (!base.CloneData(comp))
			{
				return false;
			}
			UEModelDynCov uEModelDynCov = comp as UEModelDynCov;
			if (uEModelDynCov == null)
			{
				return false;
			}
			DynCovName = uEModelDynCov.DynCovName;
			return true;
		}

		internal override bool LoadModelPart(Action<UEEntityMessageParam> OnLoaded, string name = "")
		{
			base.LoadModelPart(OnLoaded, name);
			return Load();
		}

		public override bool Load()
		{
			LoadConvex();
			return true;
		}

		public Transform GetTransformByName(string name)
		{
			if (null == DynCovTrans)
			{
				return null;
			}
			if (DynCovTrans.name.Equals(name))
			{
				return DynCovTrans;
			}
			return null;
		}

		public void SetTransform(Matrix4x4 mat, uint id)
		{
			if (mDynCollideData != null)
			{
				mDynCollideData.ID = id;
				mDynCollideData.TransformFromOrigin(mat);
				if (UEEngineRoot.Scene.CollisioinMan.DebugRender)
				{
					mDynCollideData.DebugRender();
				}
			}
		}

		public override void DestoryObject()
		{
			base.DestoryObject();
			UnLoadConvex();
		}

		public UEDynCollideData GetCollide()
		{
			return mDynCollideData;
		}

		public bool LoadConvex()
		{
			UnLoadConvex();
			if (!string.IsNullOrEmpty(DynCovName))
			{
				if (mDynCollideData == null)
				{
					return UEEngineRoot.ResMgrImp.GetAsset(DynCovName, OnLoadConvex, LOADPRIORITY.NORMAL, ASSET_STAY_TYPE.USE_LIFE, LOAD_ASYNC.SYNC);
				}
				UELogMan.LogError(DynCovName + "重复加载！");
				return true;
			}
			mResOK = true;
			if (base.UEModel.Entity != null)
			{
				base.UEModel.Entity.SendModelLoaded(base.ModelType, Name, OnResLoaded, string.Empty);
			}
			UELogMan.LogError("DynCovName 为空！");
			return false;
		}

		public override bool IsLoaded()
		{
			return mResOK;
		}

		public void UnLoadConvex()
		{
			if (!string.IsNullOrEmpty(DynCovName))
			{
				UEEngineRoot.ResMgrImp.ReleaseAssetCallback(DynCovName, OnReleaseConvex);
			}
			else if (mDynCollideData != null)
			{
				mDynCollideData.Info.IsDynamic = true;
			}
			if (mDynCollideData != null)
			{
				mDynCollideData.UnLoad();
				mDynCollideData = null;
			}
			mResOK = false;
		}

		private void OnLoadConvex(string name, object obj)
		{
			TextAsset textAsset = obj as TextAsset;
			if (null == textAsset)
			{
				UEEngineRoot.ResMgr.ReleaseAsset(name);
				UELogMan.LogError("OnLoadConvex error convex name: " + name);
				mResOK = true;
				if (base.UEModel.Entity != null)
				{
					base.UEModel.Entity.SendModelLoaded(base.ModelType, Name, OnResLoaded, string.Empty);
				}
				return;
			}
			mDynCollideData = new UEDynCollideData();
			if (UEConvexSaveTool.LoadCollide(textAsset.bytes, mDynCollideData))
			{
				if (UEEngineRoot.Scene.CollisioinMan.DebugRender)
				{
					mDynCollideData.DebugRender();
				}
			}
			else
			{
				mDynCollideData = null;
			}
			mResOK = true;
			if (base.UEModel.Entity != null)
			{
				base.UEModel.Entity.SendModelLoaded(base.ModelType, Name, OnResLoaded, string.Empty);
			}
			UEEngineRoot.ResMgr.ReleaseAsset(name);
		}

		private void OnReleaseConvex(string name, object obj)
		{
			TextAsset textAsset = obj as TextAsset;
			if (null == textAsset)
			{
				UEEngineRoot.ResMgr.ReleaseAsset(name);
				UELogMan.LogError("OnLoadConvex error convex name: " + name);
				return;
			}
			mDynCollideData = new UEDynCollideData();
			if (UEConvexSaveTool.LoadCollide(textAsset.bytes, mDynCollideData))
			{
				if (UEEngineRoot.Scene.CollisioinMan.DebugRender)
				{
					mDynCollideData.DebugRender();
				}
			}
			else
			{
				mDynCollideData = null;
			}
			UEEngineRoot.ResMgr.ReleaseAsset(name);
		}
	}
}
