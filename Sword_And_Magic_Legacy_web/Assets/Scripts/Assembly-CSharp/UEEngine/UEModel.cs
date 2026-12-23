using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace UEEngine
{
	public class UEModel : UEEntityComponent
	{
		public const string Format_Version = "Version: ";

		public const string Format_CompCount = "CompCount: ";

		protected int mVersion;

		protected float mScale = 1f;

		private List<UEModelComponent> mListObjectComponent = new List<UEModelComponent>();

		protected UEModelSkeleton mSkeleton;

		protected Mesh _CreateMesh;

		protected UEActionMan mCurActionMan;

		protected UEModelAABBInfo mAABBInfo;

		protected UETransformMove mNameMove;

		public UELogicActionBarMan mActionBarMan;

		private Dictionary<string, Transform> mDictSkeletonTransforms = new Dictionary<string, Transform>();

		private List<Transform> mListBJHangPointTransforms = new List<Transform>();

		private List<UEModelAttach> mLstAttachData = new List<UEModelAttach>();

		private bool isHideWeapon;

		internal MODEL_LOAD_STATE LoadingState { get; set; }

		internal string SkinPath { get; set; }

		internal bool HasDefaultSkin { get; set; }

		internal string ModelName { get; private set; }

		[UEDisplayName("缩放")]
		public float Scale
		{
			get
			{
				return mScale;
			}
			set
			{
				mScale = value;
			}
		}

		[UEEditorField(UEEditorFieldTypes.HasOneChild)]
		public UEModelAABBInfo AABBInfo
		{
			get
			{
				return mAABBInfo;
			}
			set
			{
				mAABBInfo = value;
			}
		}

		[UEEditorField(UEEditorFieldTypes.HasChildren)]
		public List<UEModelComponent> ListComponent
		{
			get
			{
				return mListObjectComponent;
			}
			set
			{
				mListObjectComponent = value;
			}
		}

		internal UEModelSkeleton Skeleton
		{
			get
			{
				return mSkeleton;
			}
		}

		[UEEditorField(UEEditorFieldTypes.UnEditable)]
		public UEModelAnimation ModelAnimation { get; set; }

		[UEEditorField(UEEditorFieldTypes.UnEditable)]
		public UEModelDynCov ModelDynCov { get; set; }

		internal Transform ModelTransform
		{
			get
			{
				return (Skeleton == null) ? null : ((!(Skeleton.CompObject != null)) ? null : Skeleton.CompObject.transform);
			}
		}

		[UEEditorField(UEEditorFieldTypes.UnEditable)]
		public UEActionMan ActionMan
		{
			get
			{
				return mCurActionMan;
			}
			set
			{
				mCurActionMan = value;
			}
		}

		[UEEditorField(UEEditorFieldTypes.UnEditable)]
		public UELogicActionBarMan ActionBarMan { get; set; }

		internal UEActorEntity ActorEntity
		{
			get
			{
				return base.Entity as UEActorEntity;
			}
		}

		public UEModel()
		{
			mCurActionMan = new UEActionMan(this);
			mAABBInfo = new UEModelAABBInfo(this);
			LoadingState = MODEL_LOAD_STATE.INIT;
			ActionBarMan = new UELogicActionBarMan(this);
			isHideWeapon = false;
		}

		public Dictionary<string, Transform> GetSkeletonTransforms()
		{
			return mDictSkeletonTransforms;
		}

		internal Transform GetSkeletonTransform(string name)
		{
			Transform value = null;
			mDictSkeletonTransforms.TryGetValue(name, out value);
			return value;
		}

		internal Transform GetNearestBJHangPoint(Vector3 curPos)
		{
			if (Skeleton == null || Skeleton.CompObject == null)
			{
				return null;
			}
			Transform result = Skeleton.CompObject.transform;
			if (mListBJHangPointTransforms.Count <= 0)
			{
				return result;
			}
			if (mListBJHangPointTransforms.Count == 1)
			{
				return mListBJHangPointTransforms[0];
			}
			float num = float.MaxValue;
			for (int i = 0; i < mListBJHangPointTransforms.Count; i++)
			{
				float sqrMagnitude = (mListBJHangPointTransforms[i].position - curPos).sqrMagnitude;
				if (sqrMagnitude < num)
				{
					num = sqrMagnitude;
					result = mListBJHangPointTransforms[i];
				}
			}
			return result;
		}

		public List<string> GetBoneListByPreName(string prename)
		{
			List<string> list = new List<string>();
			Dictionary<string, Transform>.Enumerator enumerator = mDictSkeletonTransforms.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.Key.Contains(prename))
				{
					list.Add(enumerator.Current.Key);
				}
			}
			return list;
		}

		internal override void Update()
		{
			base.Update();
			for (int i = 0; i < mListObjectComponent.Count; i++)
			{
				mListObjectComponent[i].Update();
			}
			if (mCurActionMan != null)
			{
				mCurActionMan.Update();
			}
			if (ActionBarMan != null)
			{
				ActionBarMan.Update();
			}
			UpdateSpecialHanger();
		}

		public override void LateUpdate()
		{
			for (int i = 0; i < mListObjectComponent.Count; i++)
			{
				mListObjectComponent[i].LateUpdate();
			}
		}

		internal override void OnDestroy()
		{
			base.OnDestroy();
			Reset();
			if (mNameMove != null)
			{
				mNameMove.Reset();
				mNameMove = null;
			}
			mAABBInfo = null;
			UEEngineRoot.ResMgrImp.ReleaseAssetCallback(ModelName, OnLoadData);
		}

		internal void DoChangeHanger()
		{
			if (mCurActionMan != null)
			{
				mCurActionMan.DoChangeHanger();
			}
			if (ActionBarMan != null)
			{
				ActionBarMan.DoChangeHanger();
			}
		}

		private void Reset()
		{
			LoadingState = MODEL_LOAD_STATE.INIT;
			if (ActionBarMan != null)
			{
				ActionBarMan.Destroy();
			}
			mCurActionMan.Destroy();
			mAABBInfo.Destroy();
			UEModelAnimation uEModelComponent = GetUEModelComponent<UEModelAnimation>();
			if (uEModelComponent != null)
			{
				uEModelComponent.Destroy(false);
				mListObjectComponent.Remove(uEModelComponent);
			}
			for (int i = 0; i < mLstAttachData.Count; i++)
			{
				mLstAttachData[i].ReleaseData();
			}
			mLstAttachData.Clear();
			HasDefaultSkin = false;
			SkinPath = null;
			mSkeleton = null;
			ModelAnimation = null;
			ModelDynCov = null;
			for (int j = 0; j < mListObjectComponent.Count; j++)
			{
				mListObjectComponent[j].Destroy();
			}
			mListObjectComponent.Clear();
			mDictSkeletonTransforms.Clear();
			mListBJHangPointTransforms.Clear();
			DestroyRenderMesh();
		}

		public string GetModelPath()
		{
			if (mSkeleton != null)
			{
				return UEEngineFileUtil.GetFileDirByPathName(mSkeleton.Name);
			}
			return string.Empty;
		}

		internal bool GetEntityVisible()
		{
			if (base.Entity == null)
			{
				return false;
			}
			return base.Entity.Visible;
		}

		internal int GetEntityLayer()
		{
			if (base.Entity == null)
			{
				return 0;
			}
			return base.Entity.Layer;
		}

		public bool CanAddComponent(UEModelComponent comp)
		{
			if (comp == null)
			{
				return false;
			}
			if (comp.CanMulity)
			{
				return true;
			}
			for (int i = 0; i < mListObjectComponent.Count; i++)
			{
				if (mListObjectComponent[i].GetType() == comp.GetType())
				{
					return false;
				}
			}
			return true;
		}

		public void AddUEModelComponent(UEModelComponent comp)
		{
			comp.Owner = this;
			ListComponent.Add(comp);
			if (comp.GetType() == typeof(UEModelSkeleton))
			{
				mSkeleton = comp as UEModelSkeleton;
			}
			else if (comp.GetType() == typeof(UEModelAnimation))
			{
				ModelAnimation = comp as UEModelAnimation;
			}
			else if (comp.GetType() == typeof(UEModelDynCov))
			{
				ModelDynCov = comp as UEModelDynCov;
			}
		}

		public T AddUEModelComponent<T>() where T : UEModelComponent, new()
		{
			T val = new T
			{
				Owner = this
			};
			mListObjectComponent.Add(val);
			if (typeof(T) == typeof(UEModelSkeleton))
			{
				mSkeleton = val as UEModelSkeleton;
			}
			else
			{
				val.AddLoadedAction(OnCompLoaded);
				if (typeof(T) == typeof(UEModelAnimation))
				{
					ModelAnimation = val as UEModelAnimation;
				}
			}
			return val;
		}

		public T[] GetUEModelComponents<T>() where T : UEModelComponent
		{
			List<T> list = new List<T>();
			for (int i = 0; i < mListObjectComponent.Count; i++)
			{
				UEModelComponent uEModelComponent = mListObjectComponent[i];
				T val = uEModelComponent as T;
				if (val != null)
				{
					list.Add(val);
				}
			}
			return list.ToArray();
		}

		public T GetUEModelComponent<T>() where T : UEModelComponent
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

		public UEModelComponent RemoveComps(UEMODEL_TYPE type)
		{
			for (int num = mListObjectComponent.Count - 1; num >= 0; num--)
			{
				UEModelComponent uEModelComponent = mListObjectComponent[num];
				if (uEModelComponent.ModelType == type)
				{
					uEModelComponent.ReleaseData();
					mListObjectComponent.RemoveAt(num);
					return uEModelComponent;
				}
			}
			return null;
		}

		public int GetUEModelComponentCount()
		{
			return mListObjectComponent.Count;
		}

		public UEModelComponent GetUEModelComponentByIndex(int index)
		{
			return ListComponent[index];
		}

		public void DelUEModelComponentByIndex(int index)
		{
			if (index >= 0 && index < mListObjectComponent.Count)
			{
				mListObjectComponent[index].Destroy();
				mListObjectComponent.RemoveAt(index);
			}
		}

		public UEModelAttach GetUEModelAttachByHangerName(string name)
		{
			for (int i = 0; i < mListObjectComponent.Count; i++)
			{
				if (mListObjectComponent[i].ModelType == UEMODEL_TYPE.ATTACH)
				{
					UEModelAttach uEModelAttach = mListObjectComponent[i] as UEModelAttach;
					if (uEModelAttach != null && uEModelAttach.HangerName == name)
					{
						return uEModelAttach;
					}
				}
			}
			return null;
		}

		public void RemoveAttachByHangerName(string name)
		{
			for (int i = 0; i < mListObjectComponent.Count; i++)
			{
				if (mListObjectComponent[i].ModelType == UEMODEL_TYPE.ATTACH)
				{
					UEModelAttach uEModelAttach = mListObjectComponent[i] as UEModelAttach;
					if (uEModelAttach != null && uEModelAttach.HangerName == name)
					{
						mListObjectComponent[i].Destroy();
						mListObjectComponent.Remove(mListObjectComponent[i]);
						break;
					}
				}
			}
		}

		public UEModelSkin GetUESkinModelCompByType(SkinModelType type)
		{
			for (int i = 0; i < mListObjectComponent.Count; i++)
			{
				if (mListObjectComponent[i].ModelType == UEMODEL_TYPE.SKIN)
				{
					UEModelSkin uEModelSkin = mListObjectComponent[i] as UEModelSkin;
					if (uEModelSkin != null && uEModelSkin.SkinType == Enum.GetName(typeof(SkinModelType), type))
					{
						return uEModelSkin;
					}
				}
			}
			return null;
		}

		public UEModelAnimationData GetAnimDataByClipName(string clipname)
		{
			UEModelAnimation uEModelComponent = GetUEModelComponent<UEModelAnimation>();
			if (uEModelComponent != null)
			{
				return uEModelComponent.GetAnimDataByClipName(clipname);
			}
			return null;
		}

		public UEModelAnimationData GetAnimDataByName(string clipname)
		{
			UEModelAnimation uEModelComponent = GetUEModelComponent<UEModelAnimation>();
			if (uEModelComponent == null)
			{
				return null;
			}
			return uEModelComponent.GetAnimDataByClipName(clipname);
		}

		public List<UEModelAnimationClipData> GetAnimClipDataListByClipName(string clipname)
		{
			UEModelAnimation uEModelComponent = GetUEModelComponent<UEModelAnimation>();
			if (uEModelComponent == null)
			{
				return null;
			}
			for (int i = 0; i < uEModelComponent.ClipData.Count; i++)
			{
				if (uEModelComponent.ClipData[i].AnimDataClipName.Equals(clipname))
				{
				}
			}
			return null;
		}

		public List<string> GetAnimationClipList()
		{
			if (base.Entity == null || null == base.Entity.GameObject)
			{
				return null;
			}
			UEModelAnimation uEModelComponent = GetUEModelComponent<UEModelAnimation>();
			if (uEModelComponent == null)
			{
				return null;
			}
			List<string> list = new List<string>();
			for (int i = 0; i < uEModelComponent.ClipData.Count; i++)
			{
				list.Add(uEModelComponent.ClipData[i].AnimDataClipName);
			}
			return list;
		}

		public List<string> GetAnimationClipPathNameList()
		{
			if (base.Entity == null || null == base.Entity.GameObject)
			{
				return null;
			}
			UEModelAnimation uEModelComponent = GetUEModelComponent<UEModelAnimation>();
			if (uEModelComponent == null)
			{
				return null;
			}
			List<string> list = new List<string>();
			for (int i = 0; i < uEModelComponent.ClipData.Count; i++)
			{
				list.Add(uEModelComponent.ClipData[i].AnimName);
			}
			return list;
		}

		protected void UpdateSpecialHanger()
		{
			if (base.Entity.UpdateHeadName)
			{
				if (mNameMove == null)
				{
					mNameMove = new UETransformMove(this);
					mNameMove.Begin();
				}
				mNameMove.TickMove();
			}
		}

		internal bool HasChildExceptSkeleton()
		{
			return mListObjectComponent.Count > 1;
		}

		protected bool IsAllCompLoaded<T>(ref bool needcombine) where T : UEModelComponent
		{
			T[] uEModelComponents = GetUEModelComponents<T>();
			if (uEModelComponents == null || uEModelComponents.Length <= 0)
			{
				needcombine = false;
				return true;
			}
			for (int i = 0; i < uEModelComponents.Length; i++)
			{
				if (!uEModelComponents[i].IsLoaded())
				{
					return false;
				}
				if (uEModelComponents[i].NeedCombine)
				{
					needcombine = true;
				}
			}
			return true;
		}

		public void ApplyModel()
		{
			if (UEEngineRoot.IsEditor)
			{
				LoadModel(ModelName);
			}
		}

		public void ApplySkin()
		{
			if (UEEngineRoot.IsEditor)
			{
				UEModelSkin[] uEModelComponents = GetUEModelComponents<UEModelSkin>();
				for (int i = 0; i < uEModelComponents.Length; i++)
				{
					uEModelComponents[i].LoadModelPart(OnCompLoaded, string.Empty);
				}
			}
		}

		public void ApplyAttach()
		{
			if (UEEngineRoot.IsEditor)
			{
				UEModelAttach[] uEModelComponents = GetUEModelComponents<UEModelAttach>();
				for (int i = 0; i < uEModelComponents.Length; i++)
				{
					uEModelComponents[i].LoadModelPart(OnCompLoaded, string.Empty);
				}
			}
		}

		public void ApplyAnim()
		{
			if (UEEngineRoot.IsEditor)
			{
				LoadModel(ModelName);
			}
		}

		public void SetIsHideWeapon(bool hideWeapon)
		{
			for (int i = 0; i < mListObjectComponent.Count; i++)
			{
				UEModelComponent uEModelComponent = mListObjectComponent[i];
				if (uEModelComponent.GetType() == typeof(UEModelAttach) && (uEModelComponent as UEModelAttach).ChildHangPoint == "CC_Weapon")
				{
					isHideWeapon = hideWeapon;
					uEModelComponent.SetVisible(!isHideWeapon);
				}
			}
		}

		internal void SetVisibleWithEntity(bool bv)
		{
			for (int i = 0; i < mListObjectComponent.Count; i++)
			{
				UEModelComponent uEModelComponent = mListObjectComponent[i];
				if (uEModelComponent.GetType() == typeof(UEModelAttach))
				{
					if (isHideWeapon && (uEModelComponent as UEModelAttach).ChildHangPoint == "CC_Weapon")
					{
						uEModelComponent.SetVisible(false);
					}
					else
					{
						uEModelComponent.SetVisible(bv);
					}
				}
			}
		}

		internal bool GetModelAABB(ref AABB aabb)
		{
			if (mAABBInfo == null)
			{
				return false;
			}
			return mAABBInfo.GetAABB(ref aabb);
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
			flag &= LoadComp<UEModelSkeleton>(fs, (uint)mVersion);
			flag &= LoadComp<UEModelSkin>(fs, (uint)mVersion);
			flag &= LoadComp<UEModelAttach>(fs, (uint)mVersion);
			flag &= LoadComp<UEModelAnimation>(fs, (uint)mVersion);
			if (mVersion > 14)
			{
				flag &= LoadComp<UEModelDynCov>(fs, (uint)mVersion);
			}
			if (mVersion >= 34)
			{
				int numNode = fs.Reader.ReadInt32();
				for (int n = 0; n < numNode; n++)
				{
					EditSLBinary.LoadString(fs);
					fs.Reader.ReadInt32();
					EditSLBinary.LoadString(fs);
				}
			}
			if (mVersion >= 8)
			{
				flag &= mAABBInfo.Load(fs);
			}
			if (mVersion >= 34)
			{
				bool overrideBounds = fs.Reader.ReadBoolean();
				if (overrideBounds)
				{
					fs.Reader.ReadBytes(24);
				}
			}
			try
			{
				return flag & mCurActionMan.Load(fs, (uint)mVersion);
			}
			catch (System.Exception ex)
			{
				UELogMan.LogError(string.Format("Failed to load ActionMan for model: {0}", ex.Message));
				return flag;
			}
		}

		public bool Save(UEBinaryFile fs)
		{
			if (fs == null || fs.Writer == null)
			{
				return false;
			}
			fs.Writer.Write(15u);
			fs.Writer.Write(mScale);
			bool flag = true;
			flag &= SaveComp<UEModelSkeleton>(fs);
			flag &= SaveComp<UEModelSkin>(fs);
			flag &= SaveComp<UEModelAttach>(fs);
			flag &= SaveComp<UEModelAnimation>(fs);
			flag &= SaveComp<UEModelDynCov>(fs);
			flag &= mAABBInfo.Save(fs);
			return flag & mCurActionMan.Save(fs);
		}

		private bool SaveComp<T>(UEBinaryFile fs) where T : UEModelComponent
		{
			T[] uEModelComponents = GetUEModelComponents<T>();
			fs.Writer.Write(uEModelComponents.Length);
			bool flag = true;
			for (int i = 0; i < uEModelComponents.Length; i++)
			{
				flag &= uEModelComponents[i].Save(fs);
			}
			return flag;
		}

		private bool LoadComp<T>(UEBinaryFile fs, uint version) where T : UEModelComponent
		{
			bool flag = true;
			Type typeFromHandle = typeof(T);
			int num = fs.Reader.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				T val = typeFromHandle.Assembly.CreateInstance(typeFromHandle.FullName) as T;
				if (val != null)
				{
					val.Owner = this;
					flag &= val.Load(fs, version);
					mListObjectComponent.Add(val);
					if (typeof(T) == typeof(UEModelSkeleton))
					{
						mSkeleton = val as UEModelSkeleton;
					}
					else if (typeof(T) == typeof(UEModelAnimation))
					{
						ModelAnimation = val as UEModelAnimation;
					}
					else if (typeof(T) == typeof(UEModelSkin))
					{
						HasDefaultSkin = true;
					}
					else if (typeof(T) == typeof(UEModelDynCov))
					{
						ModelDynCov = val as UEModelDynCov;
					}
				}
			}
			return flag;
		}

		public bool SaveData(string name)
		{
			string pathByName = UEEngineFileUtil.GetPathByName(name, true);
			UEBinaryFile uEBinaryFile = new UEBinaryFile(Encoding.Unicode);
			if (!uEBinaryFile.OpenWrite(pathByName))
			{
				uEBinaryFile.Close();
				return false;
			}
			Save(uEBinaryFile);
			uEBinaryFile.Close();
			return true;
		}

		protected bool LoadData(byte[] data)
		{
			UEBinaryFile uEBinaryFile = new UEBinaryFile(Encoding.Unicode);
			if (!uEBinaryFile.OpenRead(data))
			{
				uEBinaryFile.Close();
				return false;
			}
			try
			{
				Load(uEBinaryFile);
			}
			catch (System.Exception ex)
			{
				UELogMan.LogError(string.Format("UEModel.LoadData failed for {0}: {1}", ModelName, ex.ToString()));
			}
			finally
			{
				uEBinaryFile.Close();
			}
			return true;
		}

		public void LoadModel(string name)
		{
			LoadingState = MODEL_LOAD_STATE.LOADING_MODEL_DATA;
			UEEntity entity = base.Entity;
			entity.OnLoadResource = (Action<UEEntityMessageParam>)Delegate.Remove(entity.OnLoadResource, new Action<UEEntityMessageParam>(ActionMan.OnEntityLoaded));
			UEEntity entity2 = base.Entity;
			entity2.OnLoadResource = (Action<UEEntityMessageParam>)Delegate.Combine(entity2.OnLoadResource, new Action<UEEntityMessageParam>(ActionMan.OnEntityLoaded));
			ModelName = name;
			if (UEEngineRoot.ResMgrImp.GetAsset(name, OnLoadData, base.Entity.Priority, base.Entity.StayType, base.Entity.AsyncType))
			{
			}
		}

		private void OnLoadData(string name, object obj)
		{
			UEEngineRoot.ResMgrImp.ReleaseAsset(name);
			if (obj == null)
			{
				UELogMan.LogError("onLoadModData error data is null: " + name);
				LoadingState = MODEL_LOAD_STATE.LOADING_MODEL_DATA_ERROR;
				SendLoadCallBack();
				return;
			}
			if (obj.GetType() == typeof(UEModel))
			{
				if (!CloneData(obj as UEModel))
				{
					LoadingState = MODEL_LOAD_STATE.LOADING_MODEL_DATA_ERROR;
					SendLoadCallBack();
					return;
				}
			}
			else
			{
				if (string.IsNullOrEmpty(name) || ModelName != name)
				{
					LoadingState = MODEL_LOAD_STATE.LOADING_MODEL_DATA_ERROR;
					SendLoadCallBack();
					return;
				}
				if (!LoadDataFromBytes(name, obj as UnityEngine.Object))
				{
					LoadingState = MODEL_LOAD_STATE.LOADING_MODEL_DATA_ERROR;
					SendLoadCallBack();
					return;
				}
			}
			if (ActorEntity != null && mListObjectComponent.Count > 0)
			{
				for (int num = mListObjectComponent.Count - 1; num >= 0; num--)
				{
					if (ActorEntity.IsModelSkipFlag(mListObjectComponent[num].ModelType))
					{
						UEModelComponent uEModelComponent = mListObjectComponent[num];
						uEModelComponent.ReleaseData();
						UEModelSkin uEModelSkin = uEModelComponent as UEModelSkin;
						if (uEModelSkin != null)
						{
							SkinPath = uEModelSkin.SkinPath;
						}
						UEModelAttach uEModelAttach = uEModelComponent as UEModelAttach;
						if (uEModelAttach != null)
						{
							mLstAttachData.Add(uEModelAttach);
						}
						mListObjectComponent.RemoveAt(num);
					}
				}
				ActorEntity.ClearModelSkipFlag();
			}
			SetSkeleton();
		}

		internal bool LoadDataFromBytes(string name, UnityEngine.Object databytes)
		{
			TextAsset textAsset = databytes as TextAsset;
			if (null == textAsset)
			{
				UELogMan.LogError("load model data error: obj == null " + name);
				textAsset = null;
				return false;
			}
			byte[] bytes = textAsset.bytes;
			if (bytes == null)
			{
				UELogMan.LogError("load model data error: TextAsset.bytes == null " + name);
				textAsset = null;
				return false;
			}
			Reset();
			if (!LoadData(bytes))
			{
				textAsset = null;
				return false;
			}
			textAsset = null;
			return true;
		}

		internal bool CloneData(UEModel model)
		{
			if (model == null)
			{
				return false;
			}
			mVersion = model.mVersion;
			mScale = model.mScale;
			for (int i = 0; i < model.mListObjectComponent.Count; i++)
			{
				UEMODEL_TYPE modelType = model.mListObjectComponent[i].ModelType;
				UEModelComponent uEModelComponent = UEModelComponent.CreateComponent(modelType);
				if (uEModelComponent != null && uEModelComponent.CloneData(model.mListObjectComponent[i]))
				{
					uEModelComponent.Owner = this;
					switch (modelType)
					{
					case UEMODEL_TYPE.SKELETON:
						mSkeleton = uEModelComponent as UEModelSkeleton;
						break;
					case UEMODEL_TYPE.ANIMATION:
						ModelAnimation = uEModelComponent as UEModelAnimation;
						break;
					case UEMODEL_TYPE.SKIN:
						HasDefaultSkin = true;
						break;
					case UEMODEL_TYPE.DYNCOV:
						ModelDynCov = uEModelComponent as UEModelDynCov;
						break;
					}
					mListObjectComponent.Add(uEModelComponent);
				}
			}
			mAABBInfo.CloneData(model.mAABBInfo);
			return mCurActionMan.CloneData(model.mCurActionMan);
		}

		protected void SetSkeleton()
		{
			if (mSkeleton == null)
			{
				LoadingState = MODEL_LOAD_STATE.LOADING_SKELETON_ERROR;
				SendLoadCallBack();
				string text = ((!(null != base.Entity.GameObject)) ? string.Empty : base.Entity.GameObject.name);
				UELogMan.LogError("SetSkeleton error mSkeleton == null pathname:" + ModelName + " objname: " + text);
				return;
			}
			UEModelSkeleton uEModelSkeleton = mSkeleton;
			uEModelSkeleton.OnResLoaded = (Action<UEEntityMessageParam>)Delegate.Remove(uEModelSkeleton.OnResLoaded, new Action<UEEntityMessageParam>(OnSkeletonLoaded));
			UEModelSkeleton uEModelSkeleton2 = mSkeleton;
			uEModelSkeleton2.OnResLoaded = (Action<UEEntityMessageParam>)Delegate.Combine(uEModelSkeleton2.OnResLoaded, new Action<UEEntityMessageParam>(OnSkeletonLoaded));
			LoadingState = MODEL_LOAD_STATE.LOADING_SKELETON;
			if (!mSkeleton.Load())
			{
				LoadingState = MODEL_LOAD_STATE.LOADING_SKELETON_ERROR;
				SendLoadCallBack();
			}
		}

		public bool SetDefaultSkin(SkinModelType type = SkinModelType.All)
		{
			if (string.IsNullOrEmpty(SkinPath))
			{
				return false;
			}
			return SetModelSkin(SkinPath, type);
		}

		public bool SetModelSkin(string skinpathname, SkinModelType type = SkinModelType.All)
		{
			if (string.IsNullOrEmpty(skinpathname))
			{
				return RemoveSkin(type);
			}
			if (Skeleton == null || !Skeleton.IsLoaded())
			{
				UELogMan.LogMsg("Add skin error of name: " + skinpathname + " Skeleton is null !");
				return false;
			}
			UEModelSkin uEModelSkin = GetUESkinModelCompByType(type);
			if (uEModelSkin == null)
			{
				uEModelSkin = AddUEModelComponent<UEModelSkin>();
				uEModelSkin.SkinType = Enum.GetName(typeof(SkinModelType), type);
			}
			else if (uEModelSkin.SkinPath == skinpathname)
			{
				return false;
			}
			return uEModelSkin.LoadModelPart(OnCompLoaded, skinpathname);
		}

		public bool RemoveSkin(SkinModelType type = SkinModelType.All)
		{
			UEModelSkin uESkinModelCompByType = GetUESkinModelCompByType(type);
			if (uESkinModelCompByType == null)
			{
				return false;
			}
			base.Entity.StopAllMaterialChanges();
			if (Skeleton != null)
			{
				Skeleton.RemoveSkinRenderer();
			}
			uESkinModelCompByType.Destroy();
			mListObjectComponent.Remove(uESkinModelCompByType);
			return true;
		}

		public bool SetDefaultAttacher()
		{
			bool flag = true;
			for (int i = 0; i < mLstAttachData.Count; i++)
			{
				flag &= EquipAttacher(mLstAttachData[i].HangerName, mLstAttachData[i].GetLoadPathName(), mLstAttachData[i].ParentHangPoint, mLstAttachData[i].ChildHangPoint);
			}
			return flag;
		}

		public void RemoveDefaultAttacher()
		{
			for (int i = 0; i < mLstAttachData.Count; i++)
			{
				RemoveAttacher(mLstAttachData[i].HangerName);
			}
		}

		public bool EquipAttacher(string hanger, string file, string hh, string cc)
		{
			if (Skeleton == null || !Skeleton.IsLoaded())
			{
				UELogMan.LogMsg("Add attacher error of name: " + hanger + ", Skeleton is null!");
				return false;
			}
			if (string.IsNullOrEmpty(file))
			{
				UELogMan.LogMsg("Add attacher error of name: " + hanger + ", attcher file is null!");
				return false;
			}
			UEModelAttach uEModelAttach = GetUEModelAttachByHangerName(hanger);
			if (uEModelAttach == null)
			{
				uEModelAttach = AddUEModelComponent<UEModelAttach>();
				uEModelAttach.HangerName = hanger;
				uEModelAttach.ParentHangPoint = hh;
				uEModelAttach.ChildHangPoint = cc;
				uEModelAttach.ChildEntity = null;
			}
			if (uEModelAttach.IsTheSameHanger(hanger, hh, cc, file, uEModelAttach.FollowType))
			{
				return false;
			}
			uEModelAttach.Name = file;
			return uEModelAttach.LoadModelPart(OnCompLoaded, string.Empty);
		}

		public bool AddEntityAttacher(string hanger, UEEntity entity, string hh, string cc)
		{
			if (Skeleton == null || !Skeleton.IsLoaded())
			{
				UELogMan.LogMsg("Add attacher error of name: " + hanger + ", Skeleton is null!");
				return false;
			}
			if (entity == null)
			{
				UELogMan.LogMsg("Add attacher error of name: " + hanger + ", attcher entity is null!");
				return false;
			}
			if (string.IsNullOrEmpty(hanger) || string.IsNullOrEmpty(hh) || string.IsNullOrEmpty(cc))
			{
				UELogMan.LogMsg("Add attach error of attachname: " + hanger + " hhbind: " + hh + " ccbind: " + cc);
				return false;
			}
			UEModelAttach uEModelAttach = GetUEModelAttachByHangerName(hanger);
			if (uEModelAttach == null)
			{
				uEModelAttach = AddUEModelComponent<UEModelAttach>();
				uEModelAttach.HangerName = hanger;
			}
			else if (uEModelAttach.IsTheSameEntityAttach(hh, cc, entity))
			{
				return false;
			}
			uEModelAttach.ParentHangPoint = hh;
			uEModelAttach.ChildHangPoint = cc;
			uEModelAttach.ChildEntity = entity;
			uEModelAttach.AttachToSkeleton();
			return true;
		}

		public bool AddObjectAttacher(string hanger, string file, string hh, string cc)
		{
			if (Skeleton == null || !Skeleton.IsLoaded())
			{
				UELogMan.LogMsg("Add attacher error of name: " + hanger + ", Skeleton is null!");
				return false;
			}
			if (file == null)
			{
				UELogMan.LogMsg("Add attacher error of name: " + hanger + ", attcher entity is null!");
				return false;
			}
			UEModelAttach uEModelAttachByHangerName = GetUEModelAttachByHangerName(hanger);
			if (uEModelAttachByHangerName == null)
			{
				uEModelAttachByHangerName = AddUEModelComponent<UEModelAttach>();
				uEModelAttachByHangerName.HangerName = hanger;
				uEModelAttachByHangerName.ChildEntity = null;
				if (string.Empty == hh || string.Empty == cc)
				{
					UELogMan.LogMsg("Add attach error of attachname: " + hanger + " hhbind: " + hh + " ccbind: " + cc);
					return false;
				}
				if (uEModelAttachByHangerName.IsTheSameHanger(hanger, hh, cc, file, uEModelAttachByHangerName.FollowType))
				{
					return false;
				}
				uEModelAttachByHangerName.ParentHangPoint = hh;
				uEModelAttachByHangerName.ChildHangPoint = cc;
				uEModelAttachByHangerName.Name = file;
				uEModelAttachByHangerName.LoadModelPart(OnCompLoaded, string.Empty);
				return true;
			}
			UELogMan.LogMsg("Add attacher error, hanger name: " + hanger + " conflict!");
			return false;
		}

		public object GetAttacher(string hanger)
		{
			UEModelAttach uEModelAttachByHangerName = GetUEModelAttachByHangerName(hanger);
			if (uEModelAttachByHangerName == null)
			{
				return null;
			}
			if (uEModelAttachByHangerName.ChildEntity != null)
			{
				return uEModelAttachByHangerName.ChildEntity;
			}
			return uEModelAttachByHangerName.CompObject;
		}

		public void RemoveAttacher(string hanger)
		{
			RemoveAttachByHangerName(hanger);
		}

		public bool DettachEntityHanger(string hanger)
		{
			if (Skeleton == null)
			{
				UELogMan.LogMsg("Add attacher error of name: " + hanger + ", Skeleton is null!");
				return false;
			}
			UEModelAttach uEModelAttachByHangerName = GetUEModelAttachByHangerName(hanger);
			if (uEModelAttachByHangerName == null)
			{
				return true;
			}
			uEModelAttachByHangerName.RemoveFromSkeleton();
			uEModelAttachByHangerName.ChildEntity = null;
			return true;
		}

		public void ChangeAttacherHangPoint(string hanger, string newhh, string newcc, ATTACH_FOLLOW_TYPE type = ATTACH_FOLLOW_TYPE.NONE)
		{
			UEModelAttach uEModelAttachByHangerName = GetUEModelAttachByHangerName(hanger);
			if (uEModelAttachByHangerName != null && !uEModelAttachByHangerName.IsTheSameHanger(hanger, newhh, newcc, uEModelAttachByHangerName.Name, type))
			{
				uEModelAttachByHangerName.ParentHangPoint = newhh;
				uEModelAttachByHangerName.ChildHangPoint = newcc;
				uEModelAttachByHangerName.ChangeAttacherHangPoint(type);
			}
		}

		private void SetupTransforms()
		{
			Transform[] array = ((Skeleton == null) ? null : Skeleton.GetSkeletonTransform());
			if (array == null)
			{
				return;
			}
			for (int i = 0; i < array.Length; i++)
			{
				if (!(null == array[i]))
				{
					if (!mDictSkeletonTransforms.ContainsKey(array[i].name))
					{
						mDictSkeletonTransforms.Add(array[i].name, array[i]);
					}
					if (array[i].name.Contains("BJ_") && !mListBJHangPointTransforms.Contains(array[i]))
					{
						mListBJHangPointTransforms.Add(array[i]);
					}
				}
			}
		}

		private void OnSkeletonLoaded(UEEntityMessageParam param)
		{
			if (mSkeleton == null || null == mSkeleton.CompObject)
			{
				UELogMan.LogError("load skeleton object error name: " + ((mSkeleton != null) ? mSkeleton.Name : "null"));
				return;
			}
			SetupTransforms();
			if (!HasChildExceptSkeleton())
			{
				LoadingState = MODEL_LOAD_STATE.LOADING_SUCCED;
				SendLoadCallBack();
				return;
			}
			LoadingState = MODEL_LOAD_STATE.LOADING_SKIN_ATTACH_ANIM;
			bool flag = true;
			for (int i = 0; i < mListObjectComponent.Count; i++)
			{
				if (mListObjectComponent[i].ModelType != UEMODEL_TYPE.SKELETON)
				{
					flag &= mListObjectComponent[i].LoadModelPart(OnCompLoaded, mListObjectComponent[i].GetLoadPathName());
				}
			}
			if (!flag)
			{
				LoadingState = MODEL_LOAD_STATE.LOADING_SKIN_ATTACH_ANIM_ERROR;
				SendLoadCallBack();
			}
		}

		private void OnPreCacheSkeletonLoaded()
		{
			for (int i = 0; i < mListObjectComponent.Count; i++)
			{
				if (mListObjectComponent[i].ModelType != UEMODEL_TYPE.SKELETON)
				{
					mListObjectComponent[i].LoadModelPart(OnCompLoaded, mListObjectComponent[i].GetLoadPathName());
				}
			}
		}

		private void OnCompLoaded(UEEntityMessageParam param)
		{
			bool needcombine = false;
			if (!IsAllCompLoaded<UEModelSkin>(ref needcombine))
			{
				return;
			}
			if (needcombine)
			{
				CombineSkins();
			}
			if (!IsAllCompLoaded<UEModelAttach>(ref needcombine))
			{
				return;
			}
			isHideWeapon = false;
			if (IsAllCompLoaded<UEModelAnimation>(ref needcombine) && IsAllCompLoaded<UEModelDynCov>(ref needcombine))
			{
				if (Skeleton == null)
				{
					SendLoadCallBack();
					return;
				}
				base.Entity.GameObject = Skeleton.CompObject;
				base.Entity.SetGameObjectState();
				mCurActionMan.ResetHideAction();
			}
		}

		private void CombineSkins()
		{
			Skeleton.SetSkinRenderer();
			if (null == Skeleton.SkeletonRender)
			{
				UELogMan.LogError("Combine Skin error of Skeleton.SkeletonRender is Null");
				return;
			}
			DestroyRenderMesh();
			UEModelCombineData uEModelCombineData = null;
			for (int i = 0; i < mListObjectComponent.Count; i++)
			{
				if (mListObjectComponent[i].ModelType == UEMODEL_TYPE.SKIN)
				{
					if (uEModelCombineData == null)
					{
						uEModelCombineData = mListObjectComponent[i].ModelData;
					}
					mListObjectComponent[i].NeedCombine = false;
				}
			}
			if (uEModelCombineData != null)
			{
				uEModelCombineData.SetSkinRender(Skeleton.SkeletonRender);
				uEModelCombineData.Clear();
				if (uEModelCombineData.ModelSkin != null)
				{
					SendSetSkin(uEModelCombineData.ModelSkin);
				}
			}
		}

		private void SendSetSkin(UEModelSkin skin)
		{
			if (base.Entity != null)
			{
				Action<UEEntityMessageParam> action = (Action<UEEntityMessageParam>)Delegate.Remove(skin.OnResLoaded, new Action<UEEntityMessageParam>(OnCompLoaded));
				base.Entity.SendModelLoaded(UEMODEL_TYPE.SKIN, skin.Name, action, string.Empty);
			}
		}

		private void SendLoadCallBack()
		{
			if (LoadingState == MODEL_LOAD_STATE.LOADING_MODEL_DATA_ERROR && ActorEntity != null)
			{
				ActorEntity.ClearModelSkipFlag();
			}
			base.Entity.SetGameObjectState();
			if (base.Entity != null && base.Entity.GameObject != null)
			{
				UEGameObjectUtil.FixObjectShaders(base.Entity.GameObject);
			}
			base.Entity.SendModelLoaded(UEMODEL_TYPE.ENTITY, base.Entity.PathName, base.Entity.OnLoadResource, string.Empty, LoadingState != MODEL_LOAD_STATE.LOADING_MODEL_DATA_ERROR);
		}

		internal void DestroyRenderMesh()
		{
			if (Skeleton == null || null == Skeleton.SkeletonRender)
			{
				return;
			}
			if (Skeleton.SkeletonRender.sharedMaterials != null)
			{
				for (int i = 0; i < Skeleton.SkeletonRender.sharedMaterials.Length; i++)
				{
					UEGameObjectUtil.Destroy(Skeleton.SkeletonRender.sharedMaterials[i]);
				}
			}
			if (!(null == _CreateMesh))
			{
				UEGameObjectUtil.Destroy(_CreateMesh);
			}
		}

		internal void SetRenderLayer(int layer, string excepthang = "")
		{
			for (int i = 0; i < mListObjectComponent.Count; i++)
			{
				mListObjectComponent[i].SetRenderLayer(layer, excepthang);
			}
		}

		internal List<Renderer> GetActiveRenderer()
		{
			List<Renderer> list = new List<Renderer>();
			for (int i = 0; i < mListObjectComponent.Count; i++)
			{
				list.AddRange(mListObjectComponent[i].GetActiveRenderer());
			}
			return list;
		}
	}
}
