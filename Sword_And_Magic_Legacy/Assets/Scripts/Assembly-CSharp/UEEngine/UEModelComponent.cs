using System;
using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	public class UEModelComponent : UEBaseComponent
	{
		public const string Format_Name = "ModelCompName: ";

		public const string Format_UserID = "UserID: ";

		protected string mName = string.Empty;

		protected bool mResOK;

		protected int mUserID = -1;

		protected GameObject mCompObj;

		protected UnityEngine.Object mObj;

		public Action<UEEntityMessageParam> OnResLoaded;

		protected UEModelCombineData mModelData = new UEModelCombineData();

		protected bool mNeedCombine;

		protected bool mMultiple;

		protected UEMODEL_TYPE _Type;

		protected bool mVisible = true;

		internal MODEL_PART_LOAD_STATE State { get; set; }

		internal LOADPRIORITY LoadPriority { get; set; }

		internal float LoadTime { get; set; }

		[UEDisplayName("prefab名字")]
		[UEPropertyShow(UEPropertyShowType.ReadOnly)]
		[UEEditorField(UEEditorFieldTypes.NameOfObject)]
		public virtual string Name
		{
			get
			{
				return mName;
			}
			set
			{
				CheckName(value);
			}
		}

		[UEEditorField(UEEditorFieldTypes.UnEditable)]
		public UEModel UEModel
		{
			get
			{
				return mOwner as UEModel;
			}
		}

		[UEEditorField(UEEditorFieldTypes.UnEditable)]
		internal GameObject CompObject
		{
			get
			{
				return mCompObj;
			}
		}

		internal UEModelCombineData ModelData
		{
			get
			{
				return mModelData;
			}
		}

		internal bool NeedCombine
		{
			get
			{
				return mNeedCombine;
			}
			set
			{
				mNeedCombine = value;
			}
		}

		[UEEditorField(UEEditorFieldTypes.UnEditable)]
		public bool CanMulity
		{
			get
			{
				return mMultiple;
			}
		}

		[UEEditorField(UEEditorFieldTypes.UnEditable)]
		public UEMODEL_TYPE ModelType
		{
			get
			{
				return _Type;
			}
		}

		public UEModelComponent(UEMODEL_TYPE type)
		{
			_Type = type;
			State = MODEL_PART_LOAD_STATE.INIT;
		}

		public void AddLoadedAction(Action<UEEntityMessageParam> action)
		{
			OnResLoaded = (Action<UEEntityMessageParam>)Delegate.Remove(OnResLoaded, action);
			OnResLoaded = (Action<UEEntityMessageParam>)Delegate.Combine(OnResLoaded, action);
		}

		internal virtual bool LoadModelPart(Action<UEEntityMessageParam> OnLoaded, string name = "")
		{
			State = MODEL_PART_LOAD_STATE.INIT;
			ClearCallBack();
			OnResLoaded = (Action<UEEntityMessageParam>)Delegate.Remove(OnResLoaded, OnLoaded);
			OnResLoaded = (Action<UEEntityMessageParam>)Delegate.Combine(OnResLoaded, OnLoaded);
			return true;
		}

		internal virtual string GetLoadPathName()
		{
			return Name;
		}

		public virtual bool Load()
		{
			bool flag = false;
			if (mName.Length <= 0)
			{
				State = MODEL_PART_LOAD_STATE.LOADING_FAILED;
				mResOK = true;
				return false;
			}
			State = MODEL_PART_LOAD_STATE.LOADING_COMPONENT;
			LoadTime = Time.realtimeSinceStartup;
			mResOK = false;
			flag = UEEngineRoot.ResMgrImp.GetAsset(mName, OnLoaded, UEModel.Entity.Priority, UEModel.Entity.StayType, UEModel.Entity.AsyncType);
			if (!flag)
			{
				State = MODEL_PART_LOAD_STATE.LOADING_FAILED;
			}
			return flag;
		}

		protected void OnLoaded(string name, object obj)
		{
			OnLoadModelAsset(name, obj as UnityEngine.Object);
		}

		protected virtual void PreLoadAsset()
		{
			if (!string.IsNullOrEmpty(mName))
			{
				UEEngineRoot.ResMgrImp.GetAsset(mName, null, LoadPriority);
			}
		}

		protected virtual bool OnLoadModelAsset(string name, UnityEngine.Object obj)
		{
			if (null == obj)
			{
				State = MODEL_PART_LOAD_STATE.LOADING_FAILED;
				mNeedCombine = false;
				mResOK = false;
				return false;
			}
			if (mCompObj != null && mCompObj.name == obj.name)
			{
				State = MODEL_PART_LOAD_STATE.LOADING_SUCCED;
				UEEngineRoot.ResMgrImp.ReleaseAsset(name);
				mNeedCombine = false;
				mResOK = true;
				if (UEModel.Entity != null)
				{
					UEModel.Entity.SendModelLoaded(ModelType, Name, OnResLoaded, string.Empty);
				}
				return true;
			}
			DestoryObject();
			if (null == mCompObj)
			{
				mCompObj = UEGameObjectUtil.Instantiate(obj) as GameObject;
				mNeedCombine = true;
			}
			if (null == mCompObj)
			{
				State = MODEL_PART_LOAD_STATE.LOADING_FAILED;
				UELogMan.LogMsg("obj: " + name + " is null");
				return false;
			}
			mResOK = true;
			mCompObj.name = mCompObj.name.Replace("(Clone)", string.Empty);
			State = MODEL_PART_LOAD_STATE.LOADING_SUCCED;
			return true;
		}

		internal void ReleaseData()
		{
			if (null != mCompObj)
			{
				DestoryObject();
				UEEngineRoot.ResMgrImp.ReleaseAssetCallback(mName, OnLoaded);
				UEEngineRoot.ResMgrImp.ReleaseAsset(mName);
			}
		}

		internal virtual void Destroy(bool delobj = true)
		{
			ClearCallBack();
			if (null != mCompObj)
			{
				UEEngineRoot.ResMgrImp.ReleaseAsset(mName);
			}
			if (delobj)
			{
				DestoryObject();
			}
			else
			{
				mCompObj = null;
				mResOK = false;
				mNeedCombine = false;
			}
			mName = string.Empty;
			mModelData.Clear();
		}

		public virtual bool Load(UEBinaryFile fs, uint version)
		{
			if (fs == null || fs.Reader == null)
			{
				return false;
			}
			Name = EditSLBinary.LoadString(fs);
			mUserID = fs.Reader.ReadInt32();
			return true;
		}

		public virtual bool Save(UEBinaryFile fs)
		{
			if (fs == null || fs.Writer == null)
			{
				return false;
			}
			EditSLBinary.SaveString(fs, Name);
			fs.Writer.Write(mUserID);
			return true;
		}

		internal virtual bool CloneData(UEModelComponent comp)
		{
			Name = comp.Name;
			mUserID = comp.mUserID;
			return true;
		}

		public virtual void DestoryObject()
		{
			if (null != mCompObj)
			{
				if (UEEngineRoot.IsEditor)
				{
					UEGameObjectUtil.Destroy(mCompObj, true);
				}
				else
				{
					UEGameObjectUtil.Destroy(mCompObj);
				}
				mCompObj = null;
			}
			mResOK = false;
			mNeedCombine = false;
		}

		public virtual void ClearCallBack()
		{
			UEEngineRoot.ResMgrImp.ReleaseAssetCallback(mName, OnLoaded);
		}

		public virtual bool IsCompMatchSkeleton()
		{
			if (null == CompObject)
			{
				return false;
			}
			return true;
		}

		public virtual bool BindToSkeleton()
		{
			return true;
		}

		public virtual bool IsLoaded()
		{
			return mResOK && null != mCompObj;
		}

		public virtual void RemoveFromSkeleton()
		{
			if (null != mCompObj)
			{
				mCompObj.transform.parent = null;
			}
		}

		protected virtual void SetName()
		{
		}

		protected Transform GetModelTransformByName(string name)
		{
			if (UEModel == null)
			{
				return null;
			}
			return UEModel.GetSkeletonTransform(name);
		}

		public virtual void SetVisible(bool bv)
		{
		}

		internal virtual void SetRenderLayer(int layer, string excepthang = "")
		{
		}

		internal virtual List<Renderer> GetActiveRenderer()
		{
			return new List<Renderer>();
		}

		protected void CheckName(string name)
		{
			if (!string.IsNullOrEmpty(name) && (name.Contains("Fbx") || name.Contains("fbx")))
			{
				if (mName.Contains("Fbx") || mName.Contains("fbx"))
				{
					mName = string.Empty;
				}
			}
			else
			{
				mName = name;
			}
		}

		internal static UEModelComponent CreateComponent(UEMODEL_TYPE type)
		{
			UEModelComponent result = null;
			switch (type)
			{
			case UEMODEL_TYPE.SKELETON:
				result = new UEModelSkeleton();
				break;
			case UEMODEL_TYPE.SKIN:
				result = new UEModelSkin();
				break;
			case UEMODEL_TYPE.ATTACH:
				result = new UEModelAttach();
				break;
			case UEMODEL_TYPE.ANIMATION:
				result = new UEModelAnimation();
				break;
			case UEMODEL_TYPE.DYNCOV:
				result = new UEModelDynCov();
				break;
			}
			return result;
		}
	}
}
