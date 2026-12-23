using System;
using UnityEngine;

namespace UEEngine
{
	public class UESkinData : UEModelCompData
	{
		protected UEModelSkinData mModelSkinData = new UEModelSkinData();

		protected SkinModelType mSkinType = SkinModelType.All;

		protected string mSkinPath = string.Empty;

		public UESkinData()
			: base(UEMODEL_TYPE.SKIN)
		{
			base.LoadPriority = LOADPRIORITY.HIGHEST;
		}

		public override bool Load(UEBinaryFile fs, uint version)
		{
			if (fs == null || fs.Reader == null)
			{
				return false;
			}
			if (!base.Load(fs, version))
			{
				return false;
			}
			mSkinType = (SkinModelType)Enum.Parse(typeof(SkinModelType), EditSLBinary.LoadString(fs));
			mSkinPath = EditSLBinary.LoadString(fs);
			Name = mSkinPath;
			return true;
		}

		public override bool Save(UEBinaryFile fs)
		{
			if (fs == null || fs.Writer == null)
			{
				return false;
			}
			if (!base.Save(fs))
			{
				return false;
			}
			EditSLBinary.SaveString(fs, mSkinType.ToString());
			EditSLBinary.SaveString(fs, mSkinPath);
			return true;
		}

		internal override bool LoadModelPart(Action<UEEntityMessageParam> OnLoaded)
		{
			if (string.IsNullOrEmpty(mSkinPath))
			{
				base.State = MODEL_PART_LOAD_STATE.LOADING_FAILED;
				SendOnLoaded();
				return false;
			}
			OnResLoaded = (Action<UEEntityMessageParam>)Delegate.Remove(OnResLoaded, OnLoaded);
			OnResLoaded = (Action<UEEntityMessageParam>)Delegate.Combine(OnResLoaded, OnLoaded);
			ReleaseData();
			base.ModelData.Clear();
			return LoadSkinModelData();
		}

		internal bool LoadSkinModelData()
		{
			base.State = MODEL_PART_LOAD_STATE.LOADING_DATA;
			return UEEngineRoot.ResMgrImp.GetAsset(mSkinPath, OnLoadSkinData, base.LoadPriority, base.StayType);
		}

		protected void OnLoadSkinData(string name, object obj)
		{
			TextAsset textAsset = obj as TextAsset;
			if (null == textAsset)
			{
				base.State = MODEL_PART_LOAD_STATE.LOADING_DATA_FAILED;
				SendOnLoaded();
				return;
			}
			byte[] bytes = textAsset.bytes;
			if (bytes == null)
			{
				base.State = MODEL_PART_LOAD_STATE.LOADING_DATA_FAILED;
				SendOnLoaded();
				return;
			}
			mModelSkinData.Clear();
			try
			{
				UEBinaryFile uEBinaryFile = new UEBinaryFile();
				if (!uEBinaryFile.OpenRead(bytes))
				{
					uEBinaryFile.Close();
					base.State = MODEL_PART_LOAD_STATE.LOADING_DATA_FAILED;
					SendOnLoaded();
				}
				else if (!mModelSkinData.Load(uEBinaryFile, 1u))
				{
					uEBinaryFile.Close();
					base.State = MODEL_PART_LOAD_STATE.LOADING_DATA_FAILED;
					SendOnLoaded();
				}
				else
				{
					Name = mModelSkinData.GetSkinPathName();
					uEBinaryFile.Close();
					Load();
				}
			}
			catch (Exception ex)
			{
				UELogMan.LogException(ex);
			}
		}

		public override bool Load()
		{
			if (mName.Length <= 0)
			{
				base.State = MODEL_PART_LOAD_STATE.LOADING_FAILED;
				SendOnLoaded();
				return false;
			}
			base.State = MODEL_PART_LOAD_STATE.LOADING_COMPONENT;
			mLastName = mName;
			return UEEngineRoot.ResMgrImp.GetAsset(mName, OnDataLoaded, base.LoadPriority, base.StayType);
		}

		internal override void ReleaseData()
		{
			base.ReleaseData();
			if (base.State >= MODEL_PART_LOAD_STATE.LOADING_DATA)
			{
				UEEngineRoot.ResMgrImp.ReleaseAssetCallback(mSkinPath, OnLoadSkinData);
			}
			if (base.State >= MODEL_PART_LOAD_STATE.LOADING_DATA_FAILED)
			{
				UEEngineRoot.ResMgrImp.ReleaseAsset(mSkinPath);
			}
		}
	}
}
