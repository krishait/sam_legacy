using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace UEEngine
{
	public class UEModelData
	{
		protected int mVersion;

		protected float mScale = 1f;

		private List<UEModelCompData> mListObjectComponent = new List<UEModelCompData>();

		private string _ModelName = string.Empty;

		protected UESkeletonData mSkeleton;

		protected UEAnimationData mAnimData;

		internal Action OnFinishedCallBack { get; set; }

		internal LOADPRIORITY LoadPriority { get; set; }

		internal ASSET_STAY_TYPE StayType { get; set; }

		public T GetCompData<T>() where T : UEModelCompData
		{
			for (int i = 0; i < mListObjectComponent.Count; i++)
			{
				if (mListObjectComponent[i].GetType() == typeof(T))
				{
					return mListObjectComponent[i] as T;
				}
			}
			return (T)null;
		}

		internal void Release()
		{
			for (int i = 0; i < mListObjectComponent.Count; i++)
			{
				mListObjectComponent[i].ReleaseData();
			}
			mListObjectComponent.Clear();
			if (UEEngineRoot.ResMgrImp != null)
			{
				UEEngineRoot.ResMgrImp.ReleaseAssetCallback(_ModelName, OnLoadData);
			}
		}

		internal bool HasChildExceptSkeleton()
		{
			return mListObjectComponent.Count > 1;
		}

		protected bool IsAllCompLoaded()
		{
			for (int i = 0; i < mListObjectComponent.Count; i++)
			{
				if (!mListObjectComponent[i].IsLoaded())
				{
					return false;
				}
			}
			return true;
		}

		public bool Load(UEBinaryFile fs)
		{
			if (fs == null || fs.Reader == null)
			{
				return false;
			}
			mVersion = fs.Reader.ReadInt32();
			mScale = fs.Reader.ReadSingle();
			mListObjectComponent.Clear();
			bool flag = true;
			flag &= LoadComp<UESkeletonData>(fs, (uint)mVersion);
			flag &= LoadComp<UESkinData>(fs, (uint)mVersion);
			flag &= LoadComp<UEAttachData>(fs, (uint)mVersion);
			return flag & LoadComp<UEAnimationData>(fs, (uint)mVersion);
		}

		private bool LoadComp<T>(UEBinaryFile fs, uint version) where T : UEModelCompData
		{
			bool flag = true;
			Type typeFromHandle = typeof(T);
			int num = fs.Reader.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				T val = typeFromHandle.Assembly.CreateInstance(typeFromHandle.FullName) as T;
				if (val != null)
				{
					flag &= val.Load(fs, version);
					mListObjectComponent.Add(val);
					if (typeof(T) == typeof(UESkeletonData))
					{
						mSkeleton = val as UESkeletonData;
					}
				}
			}
			return flag;
		}

		protected bool LoadData(byte[] data)
		{
			UEBinaryFile uEBinaryFile = new UEBinaryFile(Encoding.Unicode);
			if (!uEBinaryFile.OpenRead(data))
			{
				uEBinaryFile.Close();
				return false;
			}
			Load(uEBinaryFile);
			uEBinaryFile.Close();
			return true;
		}

		public bool LoadModelByPath(string pathname)
		{
			Release();
			UEBinaryFile uEBinaryFile = new UEBinaryFile(Encoding.Unicode);
			if (!uEBinaryFile.OpenRead(pathname))
			{
				uEBinaryFile.Close();
				return false;
			}
			Load(uEBinaryFile);
			uEBinaryFile.Close();
			return true;
		}

		public bool LoadModel(string name)
		{
			Release();
			_ModelName = name;
			return UEEngineRoot.ResMgrImp.GetAsset(name, OnLoadData, LoadPriority, StayType);
		}

		private void OnLoadData(string name, object obj)
		{
			if (string.IsNullOrEmpty(name) || _ModelName != name)
			{
				UEEngineRoot.ResMgrImp.ReleaseAsset(name);
				SendCallBack();
				return;
			}
			TextAsset textAsset = obj as TextAsset;
			if (null == textAsset || textAsset.bytes == null)
			{
				SendCallBack();
			}
			else if (!LoadData(textAsset.bytes))
			{
				SendCallBack();
			}
			else if (mSkeleton != null)
			{
				mSkeleton.LoadModelPart(OnSkeletonLoaded);
			}
		}

		private void OnSkeletonLoaded(UEEntityMessageParam param)
		{
			if (!HasChildExceptSkeleton())
			{
				OnCompLoaded(param);
			}
			else
			{
				OnPreCacheSkeletonLoaded();
			}
		}

		private void OnPreCacheSkeletonLoaded()
		{
			for (int i = 0; i < mListObjectComponent.Count; i++)
			{
				if (mListObjectComponent[i].ModelType != UEMODEL_TYPE.SKELETON)
				{
					mListObjectComponent[i].LoadModelPart(OnCompLoaded);
				}
			}
		}

		private void OnCompLoaded(UEEntityMessageParam param)
		{
			if (IsAllCompLoaded())
			{
				SendCallBack();
			}
		}

		private void SendCallBack()
		{
			if (OnFinishedCallBack != null)
			{
				OnFinishedCallBack();
			}
		}
	}
}
