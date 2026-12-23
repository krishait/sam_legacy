using System;
using UnityEngine;

namespace UEEngine
{
	public class UEObjectResource : UEComponentOperation
	{
		protected string mPathName = string.Empty;

		protected ResStatus mResStatus;

		protected UnityEngine.Object mObject;

		protected float mDelayDestroyTime;

		private LOADPRIORITY mLoadPriority = LOADPRIORITY.NORMAL;

		public Action OnResLoaded;

		[UEEditorField(UEEditorFieldTypes.UnEditable)]
		public ResStatus ResStatus
		{
			get
			{
				return mResStatus;
			}
			set
			{
				mResStatus = value;
			}
		}

		internal UnityEngine.Object Object
		{
			get
			{
				return mObject;
			}
		}

		public string PathName
		{
			get
			{
				return mPathName;
			}
			set
			{
				if (mPathName != value && mResStatus != ResStatus.NONE)
				{
					mResStatus = ResStatus.NONE;
				}
				mPathName = value;
			}
		}

		internal LOADPRIORITY Priority
		{
			get
			{
				return mLoadPriority;
			}
			set
			{
				mLoadPriority = value;
			}
		}

		public virtual bool IsLoaded()
		{
			return mResStatus == ResStatus.OK;
		}

		public virtual bool Load()
		{
			if (string.IsNullOrEmpty(mPathName))
			{
				return false;
			}
			if (mResStatus != ResStatus.NONE)
			{
				return false;
			}
			mResStatus = ResStatus.WAIT;
			return LoadRes(mPathName, OnLoadRes);
		}

		protected virtual bool LoadRes(string name, Action<string, object> callback)
		{
			return UEEngineRoot.ResMgrImp.GetAsset(name, callback, mLoadPriority);
		}

		internal virtual void Destroy()
		{
			DestoryObject();
		}

		protected virtual void DestoryObject()
		{
			if (ResStatus == ResStatus.OK || ResStatus == ResStatus.ERROR)
			{
				UEEngineRoot.ResMgrImp.ReleaseAsset(PathName);
			}
			else if (ResStatus == ResStatus.WAIT)
			{
				UEEngineRoot.ResMgrImp.ReleaseAssetCallback(PathName, OnLoadRes);
			}
			if (mObject != null)
			{
				mObject = null;
			}
			mResStatus = ResStatus.NONE;
		}

		private void OnLoadRes(string name, object obj)
		{
			if (mObject != null)
			{
				DestoryObject();
			}
			mResStatus = ResStatus.OK;
			mObject = obj as UnityEngine.Object;
			if (null == mObject)
			{
				mResStatus = ResStatus.ERROR;
			}
			OnLoadRes(name);
			if (OnResLoaded != null)
			{
				OnResLoaded();
			}
		}

		protected virtual bool OnLoadRes(string name)
		{
			return true;
		}
	}
}
