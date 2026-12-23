using System;
using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	[UEDisplayName("模型动作")]
	[UEModelTypeName(UEMODEL_TYPE.ANIMATION)]
	public class UEModelAnimation : UEModelComponent
	{
		protected List<UEModelAnimationData> mClipData = new List<UEModelAnimationData>();

		private List<string> mAnimBundleList = new List<string>();

		private List<string> mLoadNameList = new List<string>();

		private List<string> mCatchForDestroy = new List<string>();

		private Dictionary<string, AnimationClip> mAnimDic = new Dictionary<string, AnimationClip>();

		private List<string> mPreloadAsyncNames = new List<string>();

		private string mSearchText;

		private bool mJiaYuanAnimOk;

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

		[UEDisplayName("动作名字")]
		[UEEditorField(UEEditorFieldTypes.HasChildren)]
		public List<UEModelAnimationData> ClipData
		{
			get
			{
				return mClipData;
			}
			set
			{
				mClipData = value;
			}
		}

		public UEModelAnimation()
			: base(UEMODEL_TYPE.ANIMATION)
		{
		}

		internal override bool CloneData(UEModelComponent comp)
		{
			if (!base.CloneData(comp))
			{
				return false;
			}
			ClipData.Clear();
			UEModelAnimation uEModelAnimation = comp as UEModelAnimation;
			if (uEModelAnimation == null)
			{
				return false;
			}
			for (int i = 0; i < uEModelAnimation.ClipData.Count; i++)
			{
				UEModelAnimationData uEModelAnimationData = new UEModelAnimationData(this);
				if (uEModelAnimationData.Clone(uEModelAnimation.ClipData[i]))
				{
					ClipData.Add(uEModelAnimationData);
				}
			}
			return true;
		}

		public override bool Load(UEBinaryFile fs, uint version)
		{
			if (fs == null || fs.Reader == null)
			{
				return false;
			}
			ClipData.Clear();
			int num = fs.Reader.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				UEModelAnimationData uEModelAnimationData = new UEModelAnimationData(this);
				if (uEModelAnimationData.Load(fs, version))
				{
					ClipData.Add(uEModelAnimationData);
				}
			}
			return true;
		}

		public override bool Save(UEBinaryFile fs)
		{
			if (fs == null || fs.Writer == null)
			{
				return false;
			}
			int count = ClipData.Count;
			fs.Writer.Write(count);
			for (int i = 0; i < count; i++)
			{
				ClipData[i].Save(fs);
			}
			return true;
		}

		internal override bool LoadModelPart(Action<UEEntityMessageParam> OnLoaded, string name = "")
		{
			base.LoadModelPart(OnLoaded, name);
			return Load();
		}

		public override bool Load()
		{
			ResetAllClipsInGame();
			Animation parasitiferAnimation = GetParasitiferAnimation();
			if (null == parasitiferAnimation)
			{
				mResOK = true;
				if (base.UEModel.Entity != null)
				{
					base.UEModel.Entity.SendModelLoaded(base.ModelType, Name, OnResLoaded, string.Empty);
				}
				return false;
			}
			mResOK = true;
			PreloadTransientBundleClips();
			if (base.UEModel.Entity != null)
			{
				base.UEModel.Entity.SendModelLoaded(base.ModelType, Name, OnResLoaded, string.Empty);
			}
			return true;
		}

		private static string NormalizeAnimAssetName(string assetname)
		{
			if (string.IsNullOrEmpty(assetname))
			{
				return string.Empty;
			}
			if (assetname.Contains("Assets&Resources&"))
			{
				return UEEngineFileUtil.GetResourcePathNameByPath(assetname);
			}
			return assetname;
		}

		private void PreloadTransientBundleClips()
		{
			if (ClipData == null || ClipData.Count == 0 || UEEngineRoot.ResMgrImp == null)
			{
				return;
			}
			LOADPRIORITY priority = (base.UEModel != null && base.UEModel.Entity != null) ? base.UEModel.Entity.Priority : LOADPRIORITY.NORMAL;
			ASSET_STAY_TYPE stayType = (base.UEModel != null && base.UEModel.Entity != null) ? base.UEModel.Entity.StayType : ASSET_STAY_TYPE.USE_LIFE;
			for (int i = 0; i < ClipData.Count; i++)
			{
				UEModelAnimationData data = ClipData[i];
				if (data == null || string.IsNullOrEmpty(data.AnimName))
				{
					continue;
				}
				if (UEEngineRoot.LoadFromBundle && UEEngineRoot.ResMgrImp.DLCMan != null)
				{
					UEBundle bundle = UEEngineRoot.ResMgrImp.DLCMan.GetBundleByAssetName(data.AnimName);
					if (bundle != null && bundle.IsNotUnLoadPackage())
					{
						continue;
					}
				}
				if (data.SetAnimDataState())
				{
					continue;
				}
				if (UEEngineRoot.ResMgrImp.HasAsset(data.AnimName))
				{
					string norm = NormalizeAnimAssetName(data.AnimName);
					bool alreadyPending = false;
					for (int j = 0; j < mPreloadAsyncNames.Count; j++)
					{
						if (string.Equals(mPreloadAsyncNames[j], norm, StringComparison.OrdinalIgnoreCase))
						{
							alreadyPending = true;
							break;
						}
					}
					if (!alreadyPending)
					{
						mPreloadAsyncNames.Add(norm);
						UEEngineRoot.ResMgrImp.GetAsset(data.AnimName, OnAsyncPreloadClip, priority, stayType);
					}
				}
			}
		}

		private void OnAsyncPreloadClip(string name, object obj)
		{
			if (UEEngineRoot.ResMgrImp != null && !string.IsNullOrEmpty(name))
			{
				UEEngineRoot.ResMgrImp.ReleaseAsset(name);
			}
			string norm = NormalizeAnimAssetName(name);
			for (int i = mPreloadAsyncNames.Count - 1; i >= 0; i--)
			{
				if (string.Equals(mPreloadAsyncNames[i], norm, StringComparison.OrdinalIgnoreCase))
				{
					mPreloadAsyncNames.RemoveAt(i);
				}
			}
			if (!mResOK || null == (obj as AnimationClip) || null == GetParasitiferAnimation() || GetSkeleton() == null || ClipData == null)
			{
				return;
			}
			UEEntityAnimationComponent animComp = (base.UEModel != null && base.UEModel.Entity != null) ? base.UEModel.Entity.GetComponent<UEEntityAnimationComponent>() : null;
			for (int i = 0; i < ClipData.Count; i++)
			{
				UEModelAnimationData data = ClipData[i];
				if (data != null && string.Equals(NormalizeAnimAssetName(data.AnimName), norm, StringComparison.OrdinalIgnoreCase))
				{
					if (data.SetAnimDataState() && animComp != null)
					{
						animComp.OnAsyncClipReady(data.AnimDataClipName);
					}
				}
			}
		}

		protected void PreLoad()
		{
			string empty = string.Empty;
			for (int i = 0; i < ClipData.Count; i++)
			{
				empty = ClipData[i].AnimName;
				string bundleName = UEEngineRoot.ResMgr.GetBundleName(empty);
				if (!string.IsNullOrEmpty(bundleName) || !UEEngineRoot.LoadFromBundle)
				{
					mAnimBundleList.Add(bundleName);
					if (!mLoadNameList.Contains(empty))
					{
						mLoadNameList.Add(empty);
					}
					else
					{
						UELogMan.LogError("Load Anim of the same name: " + empty);
					}
				}
			}
			mResOK = true;
			if (mLoadNameList.Count == 0)
			{
				if (base.UEModel.Entity != null)
				{
					base.UEModel.Entity.SendModelLoaded(base.ModelType, Name, OnResLoaded, string.Empty);
				}
			}
			else
			{
				LoadAllClips();
			}
		}

		internal UEModelAnimationData GetAnimDataByClipName(string clipname)
		{
			for (int i = 0; i < ClipData.Count; i++)
			{
				if (ClipData[i].AnimDataClipName.Equals(clipname))
				{
					return ClipData[i];
				}
			}
			return null;
		}

		protected void LoadAllClips()
		{
			base.LoadTime = Time.realtimeSinceStartup;
			mAnimBundleList.Clear();
			for (int i = 0; i < mLoadNameList.Count; i++)
			{
				UEEngineRoot.ResMgr.GetAsset(mLoadNameList[i], OnLoadAnimRes, base.UEModel.Entity.Priority, base.UEModel.Entity.StayType);
			}
		}

		private void OnLoadAnimRes(string name, object obj)
		{
			if (!mAnimDic.ContainsKey(name))
			{
				mAnimDic.Add(name, obj as AnimationClip);
			}
			if (IsLoaded() && base.UEModel.Entity != null)
			{
				base.UEModel.Entity.SendModelLoaded(base.ModelType, Name, OnResLoaded, string.Empty);
			}
		}

		private bool SetAnimDataState()
		{
			Animation parasitiferAnimation = GetParasitiferAnimation();
			if (null == parasitiferAnimation)
			{
				return false;
			}
			UEModelSkeleton skeleton = GetSkeleton();
			if (skeleton == null)
			{
				return false;
			}
			AnimationClip value = null;
			for (int i = 0; i < ClipData.Count; i++)
			{
				UEModelAnimationData uEModelAnimationData = ClipData[i];
				if (!string.IsNullOrEmpty(uEModelAnimationData.AnimName))
				{
					mAnimDic.TryGetValue(uEModelAnimationData.AnimName, out value);
					if (!(null == value))
					{
						SetAnimationClip(parasitiferAnimation, value, uEModelAnimationData, skeleton);
					}
				}
			}
			return true;
		}

		internal void SetAnimationClip(Animation anim, AnimationClip clip, UEModelAnimationData clipdata, UEModelSkeleton sken)
		{
			if (null == anim || null == clip || clipdata == null || sken == null)
			{
				UELogMan.LogError("SetAnimationState error  of name ");
				return;
			}
			UEModelAnimationClipData uEModelAnimationClipData = null;
			UEModelAnimationClipData uEModelAnimationClipData2 = null;
			if (!clipdata.IsSplitAnim)
			{
				uEModelAnimationClipData = clipdata.AnimList[0];
				if (!string.IsNullOrEmpty(uEModelAnimationClipData.ClipName))
				{
					AnimationClip clip2 = anim.GetClip(uEModelAnimationClipData.ClipName);
					if (!(null != clip2))
					{
						anim.AddClip(clip, uEModelAnimationClipData.ClipName);
						anim.enabled = false;
						anim.enabled = true;
						AnimationState animationState = anim[uEModelAnimationClipData.ClipName];
						animationState.layer = (int)uEModelAnimationClipData.ActionLayer;
						animationState.weight = uEModelAnimationClipData.Weight;
					}
				}
				return;
			}
			uEModelAnimationClipData = clipdata.AnimList[0];
			uEModelAnimationClipData2 = clipdata.AnimList[1];
			if (!string.IsNullOrEmpty(uEModelAnimationClipData.ClipName) && !string.IsNullOrEmpty(uEModelAnimationClipData2.ClipName))
			{
				anim.AddClip(clip, uEModelAnimationClipData.ClipName);
				anim.AddClip(clip, uEModelAnimationClipData2.ClipName);
				anim.enabled = false;
				anim.enabled = true;
				AnimationState animationState2 = anim[uEModelAnimationClipData.ClipName];
				animationState2.layer = (int)uEModelAnimationClipData.ActionLayer;
				animationState2.weight = uEModelAnimationClipData.Weight;
				sken.SetAnimMixTransform(animationState2, uEModelAnimationClipData.GetMixType());
				animationState2 = anim[uEModelAnimationClipData2.ClipName];
				animationState2.layer = (int)uEModelAnimationClipData2.ActionLayer;
				animationState2.weight = uEModelAnimationClipData2.Weight;
				sken.SetAnimMixTransform(animationState2, uEModelAnimationClipData2.GetMixType());
			}
		}

		internal bool IsAnimClipExist(Animation anim, UEModelAnimationData data)
		{
			UEModelAnimationClipData uEModelAnimationClipData = null;
			UEModelAnimationClipData uEModelAnimationClipData2 = null;
			if (!data.IsSplitAnim)
			{
				uEModelAnimationClipData = data.AnimList[0];
				if (string.IsNullOrEmpty(uEModelAnimationClipData.ClipName))
				{
					return true;
				}
				AnimationClip clip = anim.GetClip(uEModelAnimationClipData.ClipName);
				if (null != clip)
				{
					return true;
				}
				return false;
			}
			uEModelAnimationClipData = data.AnimList[0];
			uEModelAnimationClipData2 = data.AnimList[1];
			if (string.IsNullOrEmpty(uEModelAnimationClipData.ClipName) || string.IsNullOrEmpty(uEModelAnimationClipData2.ClipName))
			{
				return true;
			}
			bool result = true;
			AnimationClip clip2 = anim.GetClip(uEModelAnimationClipData.ClipName);
			if (null == clip2)
			{
				result = false;
			}
			clip2 = anim.GetClip(uEModelAnimationClipData2.ClipName);
			if (null == clip2)
			{
				result = false;
			}
			return result;
		}

		public override bool IsLoaded()
		{
			if (!mResOK)
			{
				return false;
			}
			return mAnimDic.Count == mLoadNameList.Count;
		}

		internal override void Destroy(bool delobj = true)
		{
			base.Destroy(delobj);
			DestroyLoadedAnims();
			mResOK = false;
			mClipData.Clear();
		}

		protected void DestroyLoadedAnims()
		{
			if (UEEngineRoot.ResMgrImp != null)
			{
				for (int i = 0; i < mPreloadAsyncNames.Count; i++)
				{
					UEEngineRoot.ResMgrImp.ReleaseAssetCallback(mPreloadAsyncNames[i], OnAsyncPreloadClip);
				}
			}
			mPreloadAsyncNames.Clear();
			for (int i = 0; i < mLoadNameList.Count; i++)
			{
				UEEngineRoot.ResMgr.ReleaseAssetCallback(mLoadNameList[i], OnLoadAnimRes);
			}
			mLoadNameList.Clear();
			Dictionary<string, AnimationClip>.Enumerator enumerator = mAnimDic.GetEnumerator();
			while (enumerator.MoveNext())
			{
				UEEngineRoot.ResMgr.ReleaseAsset(enumerator.Current.Key);
			}
			mAnimDic.Clear();
		}

		public void ResetAllClipsInGame()
		{
			if (UEEngineRoot.ResMgrImp != null)
			{
				for (int i = 0; i < mPreloadAsyncNames.Count; i++)
				{
					UEEngineRoot.ResMgrImp.ReleaseAssetCallback(mPreloadAsyncNames[i], OnAsyncPreloadClip);
				}
			}
			mPreloadAsyncNames.Clear();
			mAnimDic.Clear();
			mAnimBundleList.Clear();
			mLoadNameList.Clear();
			mCatchForDestroy.Clear();
			mResOK = false;
		}

		internal Animation GetParasitiferAnimation()
		{
			UEModel uEModel = mOwner as UEModel;
			if (uEModel != null && uEModel.Skeleton != null)
			{
				return uEModel.Skeleton.GetSkeletonAnimation();
			}
			return null;
		}

		internal UEModelSkeleton GetSkeleton()
		{
			if (base.UEModel != null && base.UEModel.Skeleton != null)
			{
				return base.UEModel.Skeleton;
			}
			return null;
		}

		internal UEAnimationLayer GetAnimLayerByName(string animname)
		{
			for (int i = 0; i < mClipData.Count; i++)
			{
				if (mClipData[i].AnimDataClipName == animname)
				{
					return mClipData[i].GetAnimLayer();
				}
			}
			return UEAnimationLayer.None;
		}

		internal string GetModelPath()
		{
			if (base.UEModel == null)
			{
				return string.Empty;
			}
			return base.UEModel.GetModelPath();
		}

		public void CreateAnimationData()
		{
			UEModelAnimationData uEModelAnimationData = new UEModelAnimationData(this);
			uEModelAnimationData.CreateClipData(false);
			ClipData.Add(uEModelAnimationData);
		}

		public void SearchName()
		{
			for (int i = 0; i < ClipData.Count; i++)
			{
				ClipData[i].SearchName(mSearchText);
			}
		}

		public void SetSearchText(string text)
		{
			mSearchText = text;
		}

		public string GetSearchText()
		{
			return mSearchText;
		}
	}
}
