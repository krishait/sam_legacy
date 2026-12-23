using System;
using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	[UEDisplayName("模型蒙皮")]
	[UEModelTypeName(UEMODEL_TYPE.SKIN)]
	public class UEModelSkin : UEModelComponent
	{
		public const string Format_SkinType = "ModelSkinType: ";

		public const string Format_SkinPath = "SkinPath: ";

		protected UEModelSkinData mModelSkinData = new UEModelSkinData();

		protected List<UEModelSkinBoneName> mBoneNameList = new List<UEModelSkinBoneName>();

		protected SkinModelType mSkinType = SkinModelType.All;

		protected string mSkinPath = string.Empty;

		protected float mskinlt;

		protected UETextureConfig mTextureConfig;

		[UEDisplayName("prefab名字")]
		[UEPropertyShow(UEPropertyShowType.ModelSkinBoneName)]
		[UEEditorField(UEEditorFieldTypes.NameOfObject)]
		public string SkinPath
		{
			get
			{
				return mSkinPath;
			}
			set
			{
				mSkinPath = value;
			}
		}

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

		[UEEditorField(UEEditorFieldTypes.ModelSkinType)]
		[UEDisplayName("蒙皮类型")]
		[UEPropertyShow(UEPropertyShowType.ReadOnly)]
		public string SkinType
		{
			get
			{
				return mSkinType.ToString();
			}
			set
			{
				mSkinType = (SkinModelType)Enum.Parse(typeof(SkinModelType), value);
			}
		}

		internal UEModelSkinData SkinData
		{
			get
			{
				return mModelSkinData;
			}
		}

		[UEEditorField(UEEditorFieldTypes.HasChildren)]
		public List<UEModelSkinBoneName> BoneNameList
		{
			get
			{
				return mBoneNameList;
			}
			set
			{
				mBoneNameList = value;
			}
		}

		public UEModelSkin()
			: base(UEMODEL_TYPE.SKIN)
		{
			mMultiple = true;
			base.LoadPriority = LOADPRIORITY.HIGHEST;
			mModelData.ModelSkin = this;
		}

		public bool IsSkinType(SkinModelType type)
		{
			return mSkinType == type;
		}

		public void AddBoneNameList(UEModelSkinBoneName data)
		{
			BoneNameList.Add(data);
		}

		internal override string GetLoadPathName()
		{
			return SkinPath;
		}

		internal override bool CloneData(UEModelComponent comp)
		{
			if (!base.CloneData(comp))
			{
				return false;
			}
			UEModelSkin uEModelSkin = comp as UEModelSkin;
			if (uEModelSkin == null)
			{
				return false;
			}
			mSkinType = uEModelSkin.mSkinType;
			SkinPath = uEModelSkin.SkinPath;
			Name = SkinPath;
			return true;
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
			SkinType = EditSLBinary.LoadString(fs);
			SkinPath = EditSLBinary.LoadString(fs);
			Name = SkinPath;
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
			EditSLBinary.SaveString(fs, SkinType);
			EditSLBinary.SaveString(fs, SkinPath);
			return true;
		}

		internal override bool LoadModelPart(Action<UEEntityMessageParam> OnLoaded, string name = "")
		{
			base.LoadModelPart(OnLoaded, name);
			if (string.IsNullOrEmpty(name))
			{
				base.State = MODEL_PART_LOAD_STATE.LOADING_DATA_FAILED;
				string text = ((!(null != base.UEModel.Entity.GameObject)) ? string.Empty : base.UEModel.Entity.GameObject.name);
				UELogMan.LogError("skin LoadModelPart error name: " + name + " entity: " + base.UEModel.Entity.PathName + " gameobjname: " + text);
				return false;
			}
			if (SkinPath != name && mResOK)
			{
				UEEngineRoot.ResMgrImp.ReleaseAsset(SkinPath);
			}
			SkinPath = name;
			base.ModelData.Clear();
			return LoadSkinModelData();
		}

		public override void ClearCallBack()
		{
			base.ClearCallBack();
			UEEngineRoot.ResMgrImp.ReleaseAssetCallback(SkinPath, OnLoadSkinData);
		}

		internal bool LoadSkinModelData()
		{
			base.State = MODEL_PART_LOAD_STATE.LOADING_DATA;
			mskinlt = Time.realtimeSinceStartup;
			return UEEngineRoot.ResMgrImp.GetAsset(SkinPath, OnLoadSkinData, base.UEModel.Entity.Priority, base.UEModel.Entity.StayType, base.UEModel.Entity.AsyncType);
		}

		protected void OnLoadSkinData(string name, object obj)
		{
			UEEngineRoot.ResMgrImp.ReleaseAsset(name);
			TextAsset textAsset = obj as TextAsset;
			if (null == textAsset)
			{
				base.State = MODEL_PART_LOAD_STATE.LOADING_FAILED;
				mNeedCombine = false;
				mResOK = false;
				SendSkinLoad();
				UELogMan.LogError("load skin data error: " + name);
				return;
			}
			byte[] bytes = textAsset.bytes;
			if (bytes == null)
			{
				base.State = MODEL_PART_LOAD_STATE.LOADING_FAILED;
				mNeedCombine = false;
				mResOK = false;
				SendSkinLoad();
				UELogMan.LogError("load skin data error: " + name);
				return;
			}
			mModelSkinData.Clear();
			try
			{
				UEBinaryFile uEBinaryFile = new UEBinaryFile();
				if (!uEBinaryFile.OpenRead(bytes))
				{
					uEBinaryFile.Close();
					base.State = MODEL_PART_LOAD_STATE.LOADING_FAILED;
					mNeedCombine = false;
					mResOK = false;
					SendSkinLoad();
				}
				else if (!mModelSkinData.Load(uEBinaryFile, 1u))
				{
					uEBinaryFile.Close();
					base.State = MODEL_PART_LOAD_STATE.LOADING_FAILED;
					mNeedCombine = false;
					mResOK = false;
					SendSkinLoad();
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

		protected override bool OnLoadModelAsset(string name, UnityEngine.Object obj)
		{
			if (null == obj)
			{
				base.State = MODEL_PART_LOAD_STATE.LOADING_FAILED;
				mNeedCombine = false;
				mResOK = false;
				SendSkinLoad();
				return false;
			}
			if (mCompObj != null && mCompObj.name == obj.name)
			{
				base.State = MODEL_PART_LOAD_STATE.LOADING_SUCCED;
				mNeedCombine = false;
				mResOK = true;
				if (base.UEModel.Entity != null)
				{
					base.UEModel.Entity.SendModelLoaded(base.ModelType, Name, OnResLoaded, string.Empty);
				}
				return true;
			}
			DestoryObject();
			mCompObj = obj as GameObject;
			UETextureConfig[] componentsInChildren = mCompObj.transform.GetComponentsInChildren<UETextureConfig>(true);
			mCompObj.SetActive(false);
			if (componentsInChildren != null && componentsInChildren.Length > 0 && componentsInChildren[0].TextureArray != null && !componentsInChildren[0].IsAllLoaded())
			{
				UETextureConfig obj2 = componentsInChildren[0];
				obj2.IsLoaded = (Action)Delegate.Combine(obj2.IsLoaded, new Action(SendTexLoaded));
				componentsInChildren[0].StartLoad((base.UEModel.Entity != null) ? base.UEModel.Entity.AsyncType : LOAD_ASYNC.ASYNC);
				mTextureConfig = componentsInChildren[0];
			}
			else
			{
				SendTexLoaded();
			}
			return true;
		}

		protected void SendTexLoaded()
		{
			mNeedCombine = true;
			mResOK = true;
			mModelData.Clear();
			if (IsCompMatchSkeleton() && !BindToSkeleton())
			{
				mResOK = false;
			}
			base.State = MODEL_PART_LOAD_STATE.LOADING_SUCCED;
			if (null != mCompObj)
			{
				mCompObj = null;
			}
			SendSkinLoad();
		}

		public override bool BindToSkeleton()
		{
			UEModel uEModel = mOwner as UEModel;
			if (uEModel == null || uEModel.Skeleton == null || base.CompObject == null)
			{
				return false;
			}
			SkinnedMeshRenderer[] componentsInChildren = base.CompObject.GetComponentsInChildren<SkinnedMeshRenderer>(true);
			if (componentsInChildren == null || componentsInChildren.Length == 0)
			{
				UELogMan.LogError("SkinnedMeshRenderer not found: " + base.CompObject.name + " please check mengpi  info is using meshRender! in mod: " + uEModel.ModelName);
				return false;
			}
			Dictionary<SkinnedMeshRenderer, List<Transform>> dictionary = new Dictionary<SkinnedMeshRenderer, List<Transform>>();
			if (!BuildSkinBoneList(uEModel, base.CompObject, componentsInChildren, dictionary))
			{
				UELogMan.LogError("BuildSkinBoneList error: " + Name + " in mod: " + uEModel.ModelName);
				return false;
			}
			List<Transform> value = null;
			dictionary.TryGetValue(componentsInChildren[0], out value);
			mModelData.Bones = value;
			mModelData.SkinRender = componentsInChildren[0];
			return true;
		}

		private void SendSkinLoad()
		{
			if (base.UEModel.Entity != null)
			{
				base.UEModel.Entity.SendModelLoaded(UEMODEL_TYPE.SKIN_LOAD, Name, OnResLoaded, string.Empty);
			}
		}

		private bool BuildSkinBoneList(UEModel model, GameObject skinObj, SkinnedMeshRenderer[] smrs, Dictionary<SkinnedMeshRenderer, List<Transform>> boneListMap)
		{
			if (model == null || model.Skeleton == null || skinObj == null || smrs == null)
			{
				UELogMan.LogMsg("BuildSkinBoneList model : " + (model == null) + " skeleton: " + (model.Skeleton == null) + " skinobj: " + (skinObj == null) + " smrs : " + (smrs == null) + " in mod: " + model.ModelName);
				return false;
			}
			for (int i = 0; i < smrs.Length; i++)
			{
				List<Transform> list = new List<Transform>();
				string[] boneListInObject = GetBoneListInObject(smrs[i].name);
				if (boneListInObject == null)
				{
					UELogMan.LogError("bone not match to skin: " + skinObj.name + " in mod: " + model.ModelName);
					return false;
				}
				for (int j = 0; j < boneListInObject.Length; j++)
				{
					Transform skeletonTransform = model.GetSkeletonTransform(boneListInObject[j]);
					if (skeletonTransform == null)
					{
						UELogMan.LogError("bone not found: " + boneListInObject[j] + " in mod: " + model.ModelName);
						return false;
					}
					list.Add(skeletonTransform);
				}
				boneListMap.Add(smrs[i], list);
			}
			return true;
		}

		private void SetSkinMapData(Dictionary<SkinnedMeshRenderer, List<Transform>> boneListMap)
		{
			int subindex = 0;
			Dictionary<SkinnedMeshRenderer, List<Transform>>.Enumerator enumerator = boneListMap.GetEnumerator();
			while (enumerator.MoveNext())
			{
				SetSkinData(enumerator.Current.Key, enumerator.Current.Value.ToArray(), ref subindex);
			}
		}

		private void SetSkinData(SkinnedMeshRenderer smr, Transform[] partbones, ref int subindex)
		{
			if (!(null == smr) && partbones != null && !(null == smr.sharedMesh))
			{
				mModelData.SharedMesh = smr.sharedMesh;
				if (UEEngineRoot.IsEditor)
				{
					mModelData.Materials.AddRange(smr.sharedMaterials);
				}
				else
				{
					mModelData.Materials.AddRange(smr.sharedMaterials);
				}
				for (int i = 0; i < smr.sharedMesh.subMeshCount; i++)
				{
					CombineInstance item = new CombineInstance
					{
						mesh = smr.sharedMesh,
						subMeshIndex = i
					};
					mModelData.CombineInstances.Add(item);
					mModelData.Bones.AddRange(partbones);
				}
			}
		}

		private string[] GetBoneListInObject(string name)
		{
			if (mModelSkinData == null)
			{
				return null;
			}
			for (int i = 0; i < mModelSkinData.BoneNameList.Count; i++)
			{
				if (mModelSkinData.BoneNameList[i].Name == name)
				{
					return mModelSkinData.BoneNameList[i].BoneList;
				}
			}
			return null;
		}

		public override bool IsLoaded()
		{
			if (base.State == MODEL_PART_LOAD_STATE.LOADING_SUCCED)
			{
				return mResOK;
			}
			if (base.State == MODEL_PART_LOAD_STATE.LOADING_FAILED)
			{
				return true;
			}
			return mResOK;
		}

		internal override void Destroy(bool delobj = true)
		{
			ClearCallBack();
			UEEngineRoot.ResMgrImp.ReleaseAsset(mName);
			if (null != mTextureConfig)
			{
				mTextureConfig.OnDestroy();
				mTextureConfig = null;
			}
			DestoryObject();
			mResOK = false;
			mNeedCombine = false;
			mName = string.Empty;
			mModelData.Clear();
		}
	}
}
