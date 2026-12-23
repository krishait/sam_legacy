using System;

namespace UEEngine
{
	public class UEModelCompData
	{
		protected string mName = string.Empty;

		protected string mLastName = string.Empty;

		public Action<UEEntityMessageParam> OnResLoaded;

		protected UEModelCombineData mModelData;

		protected bool mNeedCombine;

		protected UEMODEL_TYPE _Type;

		internal MODEL_PART_LOAD_STATE State { get; set; }

		internal LOADPRIORITY LoadPriority { get; set; }

		internal ASSET_STAY_TYPE StayType { get; set; }

		internal virtual string Name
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

		internal UEModelCombineData ModelData
		{
			get
			{
				return mModelData;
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

		public UEModelCompData(UEMODEL_TYPE type)
		{
			_Type = type;
			State = MODEL_PART_LOAD_STATE.INIT;
			LoadPriority = LOADPRIORITY.NORMAL;
			StayType = ASSET_STAY_TYPE.USE_LIFE;
			mModelData = new UEModelCombineData();
		}

		public void AddLoadedAction(Action<UEEntityMessageParam> action)
		{
			OnResLoaded = (Action<UEEntityMessageParam>)Delegate.Remove(OnResLoaded, action);
			OnResLoaded = (Action<UEEntityMessageParam>)Delegate.Combine(OnResLoaded, action);
		}

		internal virtual bool LoadModelPart(Action<UEEntityMessageParam> OnLoaded)
		{
			OnResLoaded = (Action<UEEntityMessageParam>)Delegate.Remove(OnResLoaded, OnLoaded);
			OnResLoaded = (Action<UEEntityMessageParam>)Delegate.Combine(OnResLoaded, OnLoaded);
			return Load();
		}

		public virtual bool Load()
		{
			if (mName.Length <= 0)
			{
				State = MODEL_PART_LOAD_STATE.LOADING_FAILED;
				return false;
			}
			ReleaseData();
			State = MODEL_PART_LOAD_STATE.LOADING_COMPONENT;
			mLastName = mName;
			return UEEngineRoot.ResMgrImp.GetAsset(mName, OnDataLoaded, LoadPriority, StayType);
		}

		protected virtual void OnDataLoaded(string name, object obj)
		{
			if (obj == null)
			{
				State = MODEL_PART_LOAD_STATE.LOADING_FAILED;
			}
			else
			{
				State = MODEL_PART_LOAD_STATE.LOADING_SUCCED;
			}
			SendOnLoaded();
		}

		protected virtual void SendOnLoaded()
		{
			if (OnResLoaded != null)
			{
				UEEntityMessageParam obj = new UEEntityMessageParam
				{
					IsAllLoaded = false,
					LoadType = _Type,
					Path = Name
				};
				OnResLoaded(obj);
			}
		}

		internal virtual void ReleaseData()
		{
			if (State >= MODEL_PART_LOAD_STATE.LOADING_COMPONENT)
			{
				UEEngineRoot.ResMgrImp.ReleaseAssetCallback(mLastName, OnDataLoaded);
			}
			if (State >= MODEL_PART_LOAD_STATE.LOADING_FAILED)
			{
				UEEngineRoot.ResMgrImp.ReleaseAsset(mLastName);
			}
			State = MODEL_PART_LOAD_STATE.INIT;
		}

		public virtual bool Load(UEBinaryFile fs, uint version)
		{
			if (fs == null || fs.Reader == null)
			{
				return false;
			}
			Name = EditSLBinary.LoadString(fs);
			fs.Reader.ReadInt32();
			return true;
		}

		public virtual bool Save(UEBinaryFile fs)
		{
			if (fs == null || fs.Writer == null)
			{
				return false;
			}
			EditSLBinary.SaveString(fs, Name);
			fs.Writer.Write(0);
			return true;
		}

		public virtual bool IsLoaded()
		{
			return State == MODEL_PART_LOAD_STATE.LOADING_SUCCED || State == MODEL_PART_LOAD_STATE.LOADING_FAILED;
		}
	}
}
