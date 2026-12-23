using System;
using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	[UEModelTypeName(UEMODEL_TYPE.ATTACH)]
	[UEDisplayName("模型挂件")]
	public class UEModelAttach : UEModelComponent
	{
		public static GameObject msAttachHelper;

		private static GameObject msAttachHelperChild;

		protected string mHangerName;

		protected string mParentHangPoint;

		protected string mChildHangPoint;

		protected Transform mHHTrans;

		protected Transform mCCTrans;

		protected Transform mFloatTrans;

		protected string mLastHangerName;

		protected string mLastParentHangPoint;

		protected string mLastChildHangPoint;

		protected UEEntity mChildEntity;

		protected UEFloatMoveInfo mFloatMove;

		protected UETrickSurroundMoveInfo mTrickSurround;

		private float mCurTime;

		internal ATTACH_FOLLOW_TYPE FollowType { get; set; }

		internal Vector3 CurPos { get; set; }

		internal Vector3 CurDir { get; set; }

		[UEDisplayName("挂件名称")]
		public string HangerName
		{
			get
			{
				return mHangerName;
			}
			set
			{
				mHangerName = value;
			}
		}

		[UEDisplayName("CC挂点名称")]
		public string ChildHangPoint
		{
			get
			{
				return mChildHangPoint;
			}
			set
			{
				mChildHangPoint = value;
			}
		}

		[UEEditorField(UEEditorFieldTypes.AttachHHBind)]
		[UEDisplayName("HH挂点名称")]
		public string ParentHangPoint
		{
			get
			{
				return mParentHangPoint;
			}
			set
			{
				mParentHangPoint = value;
			}
		}

		private float FloatMoveAcceleration { get; set; }

		internal UEEntity ChildEntity
		{
			get
			{
				return mChildEntity;
			}
			set
			{
				mChildEntity = value;
			}
		}

		public UEModelAttach()
			: base(UEMODEL_TYPE.ATTACH)
		{
			mMultiple = true;
			mFloatMove = new UEFloatMoveInfo(this);
			mTrickSurround = new UETrickSurroundMoveInfo(this);
			FollowType = ATTACH_FOLLOW_TYPE.NONE;
		}

		internal override bool LoadModelPart(Action<UEEntityMessageParam> OnLoaded, string name = "")
		{
			base.LoadModelPart(OnLoaded, name);
			base.ModelData.Clear();
			if (!string.IsNullOrEmpty(name))
			{
				Name = name;
			}
			return Load();
		}

		internal bool IsTheSameEntityAttach(string hhhang, string cchang, UEEntity entity)
		{
			if (entity == null)
			{
				return true;
			}
			return hhhang == mLastParentHangPoint && cchang == mLastChildHangPoint && ChildEntity == entity;
		}

		internal bool IsTheSameHanger(string hangername, string parenthang, string childhang, string pathname, ATTACH_FOLLOW_TYPE type)
		{
			if (FollowType != type)
			{
				return false;
			}
			if (string.IsNullOrEmpty(mLastHangerName) || null == base.CompObject)
			{
				return false;
			}
			if (pathname != Name)
			{
				return false;
			}
			return mLastHangerName == hangername && parenthang == mLastParentHangPoint && childhang == mLastChildHangPoint;
		}

		internal void ChangeAttacherHangPoint(ATTACH_FOLLOW_TYPE type = ATTACH_FOLLOW_TYPE.NONE)
		{
			FollowType = type;
			switch (type)
			{
			case ATTACH_FOLLOW_TYPE.FLOAT:
				ResetFloatTrans();
				BeginMove();
				break;
			case ATTACH_FOLLOW_TYPE.SURROUND:
				if (mLastParentHangPoint != "CC_Stand")
				{
					AttachToSkeleton(false);
				}
				BeginMove();
				break;
			default:
				if (!AttachToSkeleton(false))
				{
				}
				break;
			}
		}

		protected void BeginMove()
		{
			if (FollowType == ATTACH_FOLLOW_TYPE.SURROUND)
			{
				if (mFloatMove.InUse)
				{
					mFloatMove.Reset();
				}
				mTrickSurround.Begin(base.UEModel.Entity);
			}
			else if (FollowType == ATTACH_FOLLOW_TYPE.FLOAT)
			{
				if (mTrickSurround.InUse)
				{
					mTrickSurround.Reset();
				}
				mFloatMove.Begin(base.UEModel.Entity);
			}
		}

		internal override void Destroy(bool delobj = true)
		{
			base.Destroy(delobj);
			mFloatMove.Reset();
			mFloatMove = null;
			mTrickSurround.Reset();
			mTrickSurround = null;
			if (ChildEntity != null)
			{
				ChildEntity.Destroy();
				ChildEntity = null;
			}
			mParentHangPoint = string.Empty;
			mChildHangPoint = string.Empty;
			mLastHangerName = string.Empty;
			mLastParentHangPoint = string.Empty;
			mLastChildHangPoint = string.Empty;
			mFloatTrans = null;
			mHHTrans = null;
			mCCTrans = null;
		}

		internal override bool CloneData(UEModelComponent comp)
		{
			if (!base.CloneData(comp))
			{
				return false;
			}
			UEModelAttach uEModelAttach = comp as UEModelAttach;
			if (uEModelAttach == null)
			{
				return false;
			}
			HangerName = uEModelAttach.HangerName;
			ParentHangPoint = uEModelAttach.ParentHangPoint;
			ChildHangPoint = uEModelAttach.ChildHangPoint;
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
			HangerName = EditSLBinary.LoadString(fs);
			ParentHangPoint = EditSLBinary.LoadString(fs);
			ChildHangPoint = EditSLBinary.LoadString(fs);
			if (version >= 13)
			{
				FloatMoveAcceleration = fs.Reader.ReadSingle();
			}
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
			EditSLBinary.SaveString(fs, HangerName);
			EditSLBinary.SaveString(fs, ParentHangPoint);
			EditSLBinary.SaveString(fs, ChildHangPoint);
			fs.Writer.Write(FloatMoveAcceleration);
			return true;
		}

		protected override bool OnLoadModelAsset(string name, UnityEngine.Object obj)
		{
			if (!base.OnLoadModelAsset(name, obj))
			{
				return false;
			}
			if (AttachToSkeleton())
			{
			}
			return true;
		}

		private void LoadEntityInEditor()
		{
		}

		private void OnLoadedEntityInEditor(UEEntityMessageParam param)
		{
			if (param.LoadType == UEMODEL_TYPE.ENTITY && ChildEntity != null && !(ChildEntity.GameObject == null))
			{
				AttachToSkeleton();
			}
		}

		internal bool AttachToSkeleton(bool needboardcast = true)
		{
			bool flag = false;
			if (IsCompMatchSkeleton())
			{
				RemoveFromSkeleton();
				BindToSkeleton();
				flag = true;
			}
			if (flag)
			{
				mResOK = true;
				if (mCompObj != null)
				{
					UEGameObjectUtil.FixObjectShaders(mCompObj);
					if (mHangerName == "Animus")
					{
						if (mCompObj.GetComponent<HuTiUVAnimation>() == null)
						{
							mCompObj.AddComponent<HuTiUVAnimation>();
						}
						Renderer[] renderers = mCompObj.GetComponentsInChildren<Renderer>(true);
						for (int i = 0; i < renderers.Length; i++)
						{
							if (renderers[i] != null)
							{
								renderers[i].shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
								renderers[i].receiveShadows = false;
							}
						}
					}
				}
			}
			if (base.UEModel.Entity != null && needboardcast)
			{
				base.UEModel.Entity.SendModelLoaded(base.ModelType, Name, OnResLoaded, mLastHangerName);
				base.UEModel.DoChangeHanger();
			}
			return flag;
		}

		public override bool IsCompMatchSkeleton()
		{
			if (ChildEntity != null)
			{
				return true;
			}
			return null != base.CompObject;
		}

		public override void RemoveFromSkeleton()
		{
			if (ChildEntity != null)
			{
				ChildEntity.Parent = null;
			}
			if (null != mCompObj)
			{
				mCompObj.transform.parent = null;
				mCompObj.SetActive(false);
			}
		}

		public override bool IsLoaded()
		{
			return mResOK;
		}

		public override void SetVisible(bool bv)
		{
			if (null != base.CompObject)
			{
				base.CompObject.SetActive(bv);
			}
		}

		internal override void SetRenderLayer(int layer, string excepthang = "")
		{
			if (HangerName == "Animus" && layer == 10)
			{
				return;
			}
			if (string.IsNullOrEmpty(excepthang) || !(excepthang == HangerName))
			{
				if (ChildEntity != null)
				{
					ChildEntity.SetRenderLayer(layer, excepthang);
				}
				else if (null != base.CompObject)
				{
					UEGameObjectUtil.SetLayer(base.CompObject, layer);
				}
			}
		}

		internal override List<Renderer> GetActiveRenderer()
		{
			if (HangerName == "Animus")
			{
				return new List<Renderer>();
			}
			if (null != base.CompObject)
			{
				return UEGameObjectUtil.GetGameObjectRenderer(base.CompObject);
			}
			return new List<Renderer>();
		}

		public override bool BindToSkeleton()
		{
			UEModel uEModel = mOwner as UEModel;
			if (uEModel == null || uEModel.Skeleton == null || (ChildEntity == null && base.CompObject == null))
			{
				return false;
			}
			ResetFloatTrans();
			mHHTrans = uEModel.GetSkeletonTransform(ParentHangPoint);
			if (mHHTrans == null)
			{
				mHHTrans = uEModel.Skeleton.CompObject.transform;
			}
			GameObject gameObject = null;
			Vector3 one = Vector3.one;
			if (ChildEntity != null)
			{
				one = ChildEntity.Scale;
				gameObject = ChildEntity.GameObject;
			}
			else if (base.CompObject != null)
			{
				base.CompObject.SetActive(true);
				one = base.CompObject.transform.localScale;
				gameObject = base.CompObject;
			}
			mCCTrans = UEGameObjectUtil.GetGameObjectTransform(gameObject, ChildHangPoint);
			if (mCCTrans == null)
			{
				if (null != gameObject)
				{
					mCCTrans = gameObject.transform;
				}
				if (gameObject == null || gameObject.name.IndexOf("touming", System.StringComparison.OrdinalIgnoreCase) < 0)
				{
					UELogMan.LogError("cant find point: " + ChildHangPoint + " in attach: " + ((!(null != gameObject)) ? string.Empty : gameObject.name));
				}
			}
			if (!DoAttach(gameObject, mCCTrans, mHHTrans))
			{
				UELogMan.LogError("AttachNodeInOffset error of attachname: " + HangerName + " modelname:" + Name + " attached bone: " + ParentHangPoint + " attach bone: " + ChildHangPoint);
				return false;
			}
			if (ChildEntity != null)
			{
				ChildEntity.ResetEntityScale();
			}
			mLastHangerName = HangerName;
			mLastParentHangPoint = ParentHangPoint;
			mLastChildHangPoint = ChildHangPoint;
			if (!CurPos.Equals(Vector3.zero) && FollowType != ATTACH_FOLLOW_TYPE.NONE)
			{
				gameObject.transform.position = CurPos;
			}
			return true;
		}

		internal override void Update()
		{
			if (mCurTime == 0f)
			{
				mCurTime = Time.realtimeSinceStartup;
			}
			float deltime = Time.realtimeSinceStartup - mCurTime;
			if (mTrickSurround != null)
			{
				mTrickSurround.TickSurroundFollow(deltime);
			}
			if (mFloatMove != null)
			{
				mFloatMove.TickFloatFollow(deltime);
			}
			mCurTime = Time.realtimeSinceStartup;
		}

		public override void LateUpdate()
		{
			if (ChildEntity != null && ChildEntity.IsLoaded() && !(ChildEntity.GameObject == null))
			{
				DoAttach(ChildEntity.GameObject, mCCTrans, mHHTrans);
			}
		}

		private void ResetFloatTrans()
		{
			UEModel uEModel = mOwner as UEModel;
			if (uEModel != null)
			{
				string name = "HH_RightHandWeapon";
				if (FollowType == ATTACH_FOLLOW_TYPE.FLOAT)
				{
					name = ParentHangPoint;
				}
				Transform skeletonTransform = uEModel.GetSkeletonTransform(name);
				if (!(null == skeletonTransform) && !(mFloatTrans == skeletonTransform))
				{
					mFloatTrans = skeletonTransform;
				}
			}
		}

		internal Vector3 GetAttachPos()
		{
			if (mChildEntity != null)
			{
				return mChildEntity.Position;
			}
			if (null != mCompObj)
			{
				return mCompObj.transform.position;
			}
			return Vector3.zero;
		}

		internal Vector3 GetAttachDir()
		{
			if (mChildEntity != null)
			{
				return mChildEntity.Direction;
			}
			if (null != mCompObj)
			{
				return mCompObj.transform.rotation.eulerAngles;
			}
			return Vector3.zero;
		}

		internal void SetAttachPos(Vector3 pos)
		{
			if (mChildEntity != null)
			{
				mChildEntity.Position = pos;
				CurPos = pos;
			}
			else if (null != mCompObj)
			{
				mCompObj.transform.position = pos;
				CurPos = pos;
			}
		}

		internal void SetAttachDir(Vector3 dir)
		{
			CurDir = dir;
			if (mChildEntity != null)
			{
				mChildEntity.Direction = dir;
			}
			else if (null != mCompObj)
			{
				mCompObj.transform.localRotation = Quaternion.LookRotation(dir, Vector3.right);
			}
		}

		internal void SetAttachRotate(Vector3 axe, float degree)
		{
			if (null != mCompObj)
			{
				mCompObj.transform.Rotate(axe, degree);
			}
			else if (mChildEntity != null && null != mChildEntity.transform)
			{
				mChildEntity.transform.Rotate(axe, degree);
			}
		}

		public Vector3 GetFloatTargetPos()
		{
			if (null == mFloatTrans)
			{
				return Vector3.zero;
			}
			return mFloatTrans.position;
		}

		public Vector3 GetSurroundTargetPos(bool random = false)
		{
			if (null == mHHTrans)
			{
				return Vector3.zero;
			}
			return mHHTrans.position;
		}

		public static void Coincide(GameObject attachObj, Transform attach, Transform attached)
		{
			if (!(null == attachObj) && !(null == attach) && !(null == attached))
			{
				Matrix4x4 identity = Matrix4x4.identity;
				attachObj.transform.rotation = attached.rotation;
				attachObj.transform.position = attached.position;
			}
		}

		public static bool DoAttach(GameObject attachObj, Transform attach, Transform attached, bool setScale = false)
		{
			if (null == attachObj || null == attach || null == attached)
			{
				return false;
			}
			Vector3 localScale = attachObj.transform.localScale;
			bool flag = attachObj.transform.parent == attached.transform;
			if (null == msAttachHelper)
			{
				msAttachHelper = UEGameObjectUtil.NewGameObject("AttachHelper");
			}
			msAttachHelper.transform.localScale = Vector3.one;
			msAttachHelper.transform.rotation = attach.transform.rotation;
			msAttachHelper.transform.position = attach.transform.position;
			attachObj.transform.parent = msAttachHelper.transform;
			msAttachHelper.transform.rotation = attached.rotation;
			msAttachHelper.transform.position = attached.position;
			attachObj.transform.parent = attached.transform;
			if (flag || setScale)
			{
				attachObj.transform.localScale = localScale;
			}
			else
			{
				attachObj.transform.localScale = Vector3.one;
			}
			return true;
		}

		public static bool AttachNodeInOffset(GameObject attachObj, Transform attach, Transform attached, bool setScale = false)
		{
			if (null == attachObj || null == attach || null == attached)
			{
				return false;
			}
			if (attachObj.transform == attach)
			{
				if (!(attachObj.transform.parent == attached.transform))
				{
					attachObj.transform.parent = attached.transform;
				}
				attachObj.transform.rotation = attached.transform.rotation;
				attachObj.transform.position = attached.transform.position;
			}
			else
			{
				Vector3 localScale = attachObj.transform.localScale;
				bool flag = attachObj.transform.parent == attached.transform;
				if (null == msAttachHelper)
				{
					msAttachHelper = UEGameObjectUtil.NewGameObject("AttachHelper");
					msAttachHelperChild = UEGameObjectUtil.NewGameObject("AttachHelperChild");
					msAttachHelperChild.transform.parent = msAttachHelper.transform;
				}
				msAttachHelper.transform.localScale = Vector3.one;
				msAttachHelper.transform.rotation = attach.transform.rotation;
				msAttachHelper.transform.position = attach.transform.position;
				msAttachHelperChild.transform.rotation = attachObj.transform.rotation;
				msAttachHelperChild.transform.position = attachObj.transform.position;
				msAttachHelper.transform.rotation = attached.rotation;
				msAttachHelper.transform.position = attached.position;
				if (!flag)
				{
					attachObj.transform.parent = attached.transform;
				}
				attachObj.transform.rotation = msAttachHelperChild.transform.rotation;
				attachObj.transform.position = msAttachHelperChild.transform.position;
				if (flag || setScale)
				{
					attachObj.transform.localScale = localScale;
				}
			}
			return true;
		}
	}
}
