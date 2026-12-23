using System;
using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	public class UEEntity : UEGameObjectResource
	{
		internal static long mEntityDebugCount = 0L;

		internal static Vector3 DEFAULT_POSITION = new Vector3(0f, -100f, 0f);

		protected Vector3 mPosition = Vector3.zero;

		protected Vector3 mLocalPosition = Vector3.zero;

		protected Quaternion mRotation = Quaternion.identity;

		protected Vector3 mScale = Vector3.one;

		protected Transform mParent;

		protected AABB mAABB = new AABB();

		protected bool mVisible = true;

		protected bool mRendererVisible = true;

		protected long mClientID;

		protected Vector3 mDirection = Vector3.forward;

		protected int mLayer;

		protected CastShadows mCastShadows;

		protected int mDelayCreateTime = 200;

		protected bool mIsDebug;

		private UEDebugAABB mDebugAABB;

		private UEScene mScene;

		private UEEntitySoundComponent mSoundComp;

		private MeshCollider mMeshCollider;

		private List<UEEntityCallBackData> mCallBackLst = new List<UEEntityCallBackData>();

		private Action<UEEntityMessageParam> mOnLoadResource;

		private UEMaterialMan mMaterialMan;

		private Action mOnLoadSkinCallBack;

		internal Animation innerAnimation;

		public UEEntityEffectMan EffectMan { get; set; }

		internal UEEntityShakeComponent ShakeComp { get; set; }

		public int EntityType { get; set; }

		public UEENTITY_LOAD_TYPE LoadType { get; set; }

		internal bool UpdateHeadName { get; set; }

		internal ASSET_STAY_TYPE StayType { get; set; }

		public LOAD_ASYNC AsyncType { get; set; }

		public UEMaterialMan MaterialMan
		{
			get
			{
				if (mMaterialMan == null)
				{
					mMaterialMan = new UEMaterialMan(this);
				}
				return mMaterialMan;
			}
		}

		public Action<UEEntityMessageParam> OnLoadResource
		{
			get
			{
				return mOnLoadResource;
			}
			set
			{
				mOnLoadResource = value;
			}
		}

		internal UEScene Scene
		{
			get
			{
				return mScene;
			}
			set
			{
				mScene = value;
			}
		}

		public int DelayCreateTime
		{
			get
			{
				return mDelayCreateTime;
			}
			set
			{
				mDelayCreateTime = value;
			}
		}

		public long ID
		{
			get
			{
				return mClientID;
			}
			internal set
			{
				mClientID = value;
			}
		}

		public MeshCollider MeshCollider
		{
			get
			{
				return mMeshCollider;
			}
		}

		public CastShadows CastShadows
		{
			get
			{
				return mCastShadows;
			}
			set
			{
				SetCastShadows(value);
			}
		}

		public Vector3 Position
		{
			get
			{
				return GetPos();
			}
			set
			{
				SetPos(value);
			}
		}

		public Vector3 LocalPosition
		{
			get
			{
				return GetLocalPos();
			}
			set
			{
				SetLocalPos(value);
			}
		}

		public Vector3 Direction
		{
			get
			{
				return GetDirection();
			}
			set
			{
				SetDirection(value);
			}
		}

		public Quaternion Rotation
		{
			get
			{
				return GetRotation();
			}
			set
			{
				SetRotation(value);
			}
		}

		public Vector3 Scale
		{
			get
			{
				return mScale;
			}
			set
			{
				SetScale(value);
			}
		}

		public bool GlobalVisible
		{
			get
			{
				return !(null == base.GameObject) && base.GameObject.activeInHierarchy;
			}
		}

		public bool Visible
		{
			get
			{
				return mVisible;
			}
			set
			{
				if (mVisible != value)
				{
					mVisible = value;
				}
			}
		}

		public bool RendererVisible
		{
			get
			{
				return (!(null != base.GameObject)) ? mRendererVisible : base.GameObject.activeSelf;
			}
		}

		public Transform Parent
		{
			get
			{
				return GetParent();
			}
			set
			{
				SetParent(value);
			}
		}

		public int Layer
		{
			get
			{
				return mLayer;
			}
			set
			{
				SetLayer(value);
			}
		}

		internal Transform transform
		{
			get
			{
				if (base.GameObject != null)
				{
					return base.GameObject.transform;
				}
				return null;
			}
		}

		internal Animation Animation
		{
			get
			{
				if (innerAnimation != null)
				{
					return innerAnimation;
				}
				if (base.GameObject == null)
				{
					return null;
				}
				innerAnimation = base.GameObject.GetComponent<Animation>();
				return innerAnimation;
			}
		}

		public UEEntity(string name)
		{
			base.PathName = name;
			mEntityDebugCount++;
			ID = mEntityDebugCount;
			StayType = ASSET_STAY_TYPE.USE_LIFE;
			AsyncType = LOAD_ASYNC.ASYNC;
		}

		public UEEntity()
		{
			mEntityDebugCount++;
			ID = mEntityDebugCount;
			StayType = ASSET_STAY_TYPE.USE_LIFE;
			AsyncType = LOAD_ASYNC.ASYNC;
		}

		public void SetLoadSkinAction(Action action)
		{
			mOnLoadSkinCallBack = action;
		}

		public override bool IsLoaded()
		{
			if (ID < 0)
			{
				return false;
			}
			return base.IsLoaded();
		}

		public void DebugShowAABBBox(bool showLine)
		{
			if (!showLine)
			{
				ReleaseDebugAABB();
				return;
			}
			AABB aABBInWorld = GetAABBInWorld();
			if (mDebugAABB == null)
			{
				mDebugAABB = new UEDebugAABB();
				mDebugAABB.BeginDebug(aABBInWorld);
				UELogMan.LogMsg(string.Concat("first set DebugShowAABBBox center:", aABBInWorld.Center, " extent: ", aABBInWorld.Extents, "name:", base.PathName, " guid:", ID));
			}
			mDebugAABB.SetAABB(aABBInWorld);
			mDebugAABB.Update();
		}

		internal override void Destroy()
		{
			Parent = null;
			if (null != mMeshCollider && null != mMeshCollider.sharedMesh)
			{
				UEGameObjectUtil.Destroy(mMeshCollider.sharedMesh);
			}
			mMeshCollider = null;
			ReleaseDebugAABB();
			OnDestroy();
			base.Destroy();
		}

		internal override void OnDestroy()
		{
			base.OnDestroy();
			if (EffectMan != null)
			{
				EffectMan.OnDestroy();
				EffectMan = null;
			}
			if (mMaterialMan != null)
			{
				mMaterialMan.Destroy();
				mMaterialMan = null;
			}
		}

		internal override void Update()
		{
			base.Update();
			ResetRenderVisible();
			if (EffectMan != null)
			{
				EffectMan.Update();
			}
			if (mMaterialMan != null)
			{
				mMaterialMan.Update();
			}
			BoardCastAction();
			UpdateDebugAABB();
		}

		protected virtual void UpdateDebugAABB()
		{
			if (UEEntityDebugParam.msDebugAABBBox)
			{
				DebugShowAABBBox(UEEntityDebugParam.msDebugAABBBox);
				mIsDebug = UEEntityDebugParam.msDebugAABBBox;
			}
			else if (mIsDebug != UEEntityDebugParam.msDebugAABBBox)
			{
				DebugShowAABBBox(false);
				mIsDebug = UEEntityDebugParam.msDebugAABBBox;
			}
		}

		internal void SetDestroyState()
		{
			if (mCallBackLst != null)
			{
				mCallBackLst.Clear();
			}
			OnDestroy();
			Visible = false;
			ResetRenderVisible();
			LoadType = UEENTITY_LOAD_TYPE.WAITING_DELETE;
		}

		internal void ResetRenderVisible()
		{
			if (mRendererVisible != mVisible)
			{
				mRendererVisible = mVisible;
				SetVisible(mRendererVisible);
			}
		}

		private void ReleaseDebugAABB()
		{
			if (mDebugAABB != null)
			{
				mDebugAABB.Destroy();
				mDebugAABB = null;
			}
		}

		private void SetLayer(int nlayer)
		{
			mLayer = nlayer;
			if (base.GameObject != null)
			{
				UEGameObjectUtil.SetLayer(base.GameObject, nlayer);
			}
		}

		public AABB GetAABBInWorld()
		{
			AABB aABB = new AABB(mAABB);
			float x = GetEntityScale().x;
			if (x > 0f)
			{
				aABB.Center *= x;
				aABB.Extents *= x;
			}
			aABB.Center += Position;
			aABB.CompleteMinsMaxs();
			return aABB;
		}

		public long AddEffect(EffectParam param)
		{
			if (EffectMan == null)
			{
				EffectMan = new UEEntityEffectMan();
				EffectMan.Owner = this;
			}
			return EffectMan.AddEffect(param);
		}

		public bool RemoveEffect(UEEffect effect)
		{
			if (EffectMan == null)
			{
				return false;
			}
			return EffectMan.RemoveEffect(effect);
		}

		public bool RemoveEffect(long id)
		{
			if (EffectMan == null)
			{
				return false;
			}
			return EffectMan.RemoveEffect(id);
		}

		public UEEffect GetEffectByID(long id)
		{
			if (EffectMan == null)
			{
				return null;
			}
			return EffectMan.GetEffectByID(id) as UEEffect;
		}

		protected virtual void SetParent(Transform parent)
		{
			if (base.GameObject != null)
			{
				mParent = parent;
				base.GameObject.transform.parent = parent;
				base.GameObject.transform.localPosition = mLocalPosition;
				base.GameObject.transform.localRotation = Quaternion.identity;
				Vector3 entityScale = GetEntityScale();
				if (entityScale != base.GameObject.transform.localScale)
				{
					base.GameObject.transform.localScale = entityScale;
				}
				if (mParent != null)
				{
					Position = mParent.position;
					Rotation = mParent.rotation;
				}
			}
			else
			{
				mParent = parent;
			}
		}

		private Transform GetParent()
		{
			if (base.GameObject != null)
			{
				return base.GameObject.transform.parent;
			}
			return mParent;
		}

		protected void SetVisible(bool bVisible)
		{
			mVisible = bVisible;
			if (!(base.GameObject != null) || base.GameObject.activeSelf == bVisible)
			{
				return;
			}
			base.GameObject.SetActive(bVisible);
			if (bVisible)
			{
				if (null != Animation)
				{
					Animation.enabled = false;
					Animation.enabled = true;
				}
				UEActorEntity uEActorEntity = this as UEActorEntity;
				if (uEActorEntity != null && uEActorEntity.Model != null)
				{
					uEActorEntity.Model.SetVisibleWithEntity(bVisible);
					uEActorEntity.ActionMan.CheckAnimation();
				}
			}
		}

		private void SetPos(Vector3 pos)
		{
			if (base.GameObject != null)
			{
				base.GameObject.transform.position = pos;
			}
			mPosition = pos;
		}

		private Vector3 GetPos()
		{
			if (base.GameObject != null)
			{
				return base.GameObject.transform.position;
			}
			return mPosition;
		}

		private void SetLocalPos(Vector3 localpos)
		{
			if (base.GameObject != null)
			{
				base.GameObject.transform.localPosition = localpos;
			}
			mLocalPosition = localpos;
		}

		private Vector3 GetLocalPos()
		{
			if (base.GameObject != null)
			{
				return base.GameObject.transform.localPosition;
			}
			return mLocalPosition;
		}

		private void SetDirection(Vector3 ori)
		{
			if (!(ori == Vector3.zero))
			{
				mDirection = ori;
				Rotation = Quaternion.LookRotation(ori);
			}
		}

		private Vector3 GetDirection()
		{
			if (base.GameObject != null)
			{
				return base.GameObject.transform.TransformDirection(Vector3.forward);
			}
			return mDirection;
		}

		private void SetRotation(Quaternion rotation)
		{
			if (base.GameObject != null)
			{
				base.GameObject.transform.rotation = rotation;
			}
			mRotation = rotation;
		}

		private Quaternion GetRotation()
		{
			if (base.GameObject != null)
			{
				return base.GameObject.transform.rotation;
			}
			return mRotation;
		}

		protected virtual void SetScale(Vector3 scale)
		{
			mScale = scale;
			ResetEntityScale();
		}

		private Vector3 GetScale()
		{
			if (base.GameObject != null)
			{
				return base.GameObject.transform.localScale;
			}
			return mScale;
		}

		internal void ResetEntityScale()
		{
			if (base.GameObject != null)
			{
				base.GameObject.transform.localScale = GetEntityScale();
			}
		}

		internal virtual Vector3 GetEntityScale()
		{
			return mScale;
		}

		public override bool Load()
		{
			LoadType = UEENTITY_LOAD_TYPE.LOADING;
			return base.Load();
		}

		protected override bool OnLoadRes(string name)
		{
			if (!base.OnLoadRes(name))
			{
				LoadType = UEENTITY_LOAD_TYPE.LOADING_FAILED;
				return false;
			}
			LoadType = UEENTITY_LOAD_TYPE.LOADED;
			base.GameObject.SetActive(false);
			base.GameObject.transform.localScale = GetEntityScale();
			OnLoadSetParent();
			if (Position.Equals(Vector3.zero))
			{
				SetPos(DEFAULT_POSITION);
			}
			SetVisible(mVisible);
			mRendererVisible = mVisible;
			if (Layer > 0)
			{
				UEGameObjectUtil.SetLayer(base.GameObject, Layer);
			}
			else
			{
				mLayer = base.GameObject.layer;
			}
			for (int i = 0; i < mListComponent.Count; i++)
			{
				(mListComponent[i] as UEEntityComponent).OnLoadGameObject();
			}
			SetAutoDestory();
			SendModelLoaded(UEMODEL_TYPE.ENTITY, base.PathName, OnLoadResource, string.Empty);
			return true;
		}

		public override void SetGameObjectState()
		{
			UpdateModelAABB();
		}

		internal void SendModelLoaded(UEMODEL_TYPE type, string path, Action<UEEntityMessageParam> action, string hangname = "", bool loadSuccess = true)
		{
			UEEntityMessageParam uEEntityMessageParam = new UEEntityMessageParam
			{
				IsAllLoaded = false,
				LoadType = type,
				Path = path,
				HangerName = hangname,
				LoadSuccess = loadSuccess
			};
			Action<UEEntityMessageParam> callBack = null;
			if (type != UEMODEL_TYPE.ENTITY)
			{
				if (action != null)
				{
					action(uEEntityMessageParam);
				}
				if (type == UEMODEL_TYPE.ATTACH || type == UEMODEL_TYPE.SKIN)
				{
					callBack = OnLoadResource;
					if (mOnLoadSkinCallBack != null)
					{
						mOnLoadSkinCallBack();
					}
					ResetMaterial();
				}
			}
			else
			{
				uEEntityMessageParam.IsAllLoaded = true;
				callBack = action;
			}
			UEEntityCallBackData uEEntityCallBackData = new UEEntityCallBackData();
			uEEntityCallBackData.CallBack = callBack;
			uEEntityCallBackData.Param = uEEntityMessageParam;
			if (mCallBackLst == null)
			{
				mCallBackLst = new List<UEEntityCallBackData>();
			}
			mCallBackLst.Add(uEEntityCallBackData);
		}

		private void BoardCastAction()
		{
			if (mCallBackLst == null || mCallBackLst.Count == 0)
			{
				return;
			}
			if (LoadType == UEENTITY_LOAD_TYPE.WAITING_DELETE)
			{
				mCallBackLst.Clear();
				return;
			}
			for (int i = 0; i < mCallBackLst.Count; i++)
			{
				mCallBackLst[i].BoardCast();
			}
			mCallBackLst.Clear();
		}

		protected virtual void UpdateModelAABB()
		{
			if (!(null == base.GameObject))
			{
				if (!base.GameObject.activeInHierarchy)
				{
					base.GameObject.SetActive(true);
					UEGameObjectUtil.GetGameObjectAABB(base.GameObject, ref mAABB);
					base.GameObject.SetActive(false);
				}
				else
				{
					UEGameObjectUtil.GetGameObjectAABB(base.GameObject, ref mAABB);
				}
				SetAABB();
			}
		}

		protected void SetAABB()
		{
			Vector3 extents = mAABB.Extents;
			extents.x = (extents.z = ((!(extents.x > extents.z)) ? extents.z : extents.x));
			mAABB.Extents = extents;
			Vector3 zero = Vector3.zero;
			zero.y = extents.y;
			mAABB.Center = zero;
			mAABB.CompleteMinsMaxs();
		}

		protected virtual void OnLoadSetParent()
		{
			if (mParent != null)
			{
				Parent = mParent;
				transform.localPosition = mLocalPosition;
				transform.localRotation = Quaternion.identity;
			}
			else
			{
				LocalPosition = mLocalPosition;
				Position = mPosition;
				Rotation = mRotation;
			}
		}

		protected virtual void SetAutoDestory()
		{
		}

		protected virtual void OnDestroyEffect()
		{
			Destroy();
		}

		protected void SetCastShadows(CastShadows cast)
		{
			mCastShadows = cast;
			if (cast != CastShadows.Default && base.ResStatus == ResStatus.OK)
			{
				Renderer[] componentsInChildren = base.GameObject.GetComponentsInChildren<Renderer>(true);
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					Renderer r = componentsInChildren[i];
					if (r == null)
					{
						continue;
					}
					if (r.GetComponent<HuTiUVAnimation>() != null || r.GetComponentInParent<HuTiUVAnimation>() != null)
					{
						r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
						r.receiveShadows = false;
						continue;
					}
					r.shadowCastingMode = (cast == CastShadows.Yes) ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off;
					r.receiveShadows = false;
				}
			}
		}

		public Transform GetBindPoint(string name)
		{
			if (base.ResStatus != ResStatus.OK)
			{
				return null;
			}
			return UEGameObjectUtil.GetBindPoint(base.GameObject, name);
		}

		public virtual Transform GetTransform(string name)
		{
			if (base.ResStatus != ResStatus.OK)
			{
				return null;
			}
			return UEGameObjectUtil.GetBindPoint(base.GameObject, name);
		}

		public void ShakeEntity()
		{
			if (ShakeComp == null)
			{
				ShakeComp = UEEntityComponent.Add<UEEntityShakeComponent>(this);
			}
			ShakeComp.BeginShake(80u, new Vector3(0f, 0f, 0.3f), new Vector3(0f, 0f, 0f));
		}

		public void SetSoundProperty(string name, float volume, float pitch, float level3d)
		{
			if (mSoundComp != null)
			{
				mSoundComp.SetSoundProperty(name, volume, pitch, level3d);
			}
		}

		public bool SetMaterial(MaterialParam param)
		{
			return MaterialMan.SetMaterial(param);
		}

		public void ResetMaterial()
		{
			if (mMaterialMan != null)
			{
				mMaterialMan.ResetAllMaterial();
			}
		}

		public virtual void SetRenderLayer(int layer, string excepthang = "")
		{
			if (layer >= 0 && layer <= 31 && !(base.GameObject == null))
			{
				UEGameObjectUtil.impGameObjectlayer(base.GameObject, layer, false);
			}
		}

		internal virtual List<Renderer> GetActiveRenderer()
		{
			return UEGameObjectUtil.GetGameObjectRenderer(base.GameObject);
		}

		public void StopAllMaterialChanges()
		{
			MaterialMan.StopAllMaterial();
		}
	}
}
