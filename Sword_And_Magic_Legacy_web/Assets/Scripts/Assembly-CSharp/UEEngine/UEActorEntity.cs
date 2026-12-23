using System;
using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	public class UEActorEntity : UEEntity, IDetourSender
	{
		protected int mMotionAilityFlags;

		private UEEntityAnimationComponent mAnimComp;

		protected string mModelPath = string.Empty;

		private bool mCanDetour;

		private UEModel mModel;

		protected int mModelSkipFlag;

		private bool mHasShadow;

		private float mSqrDistToCamera;

		public bool ClientDetour
		{
			get
			{
				return mCanDetour;
			}
			set
			{
				mCanDetour = value;
			}
		}

		public UEEntityAnimationComponent AnimationComp
		{
			get
			{
				return mAnimComp;
			}
		}

		public UEActionMan ActionMan
		{
			get
			{
				return (mModel == null) ? null : mModel.ActionMan;
			}
		}

		public string ModelPath
		{
			get
			{
				return mModelPath;
			}
			set
			{
				mModelPath = value;
			}
		}

		public UEModel Model
		{
			get
			{
				return mModel;
			}
			private set
			{
				mModel = value;
			}
		}

		public float ModelScale
		{
			get
			{
				if (Model == null)
				{
					return 1f;
				}
				return Model.Scale;
			}
		}

		public bool HasShadow
		{
			get
			{
				return mHasShadow;
			}
			set
			{
				mHasShadow = value;
			}
		}

		public float SqrDistToCamera
		{
			get
			{
				return mSqrDistToCamera;
			}
			protected set
			{
				mSqrDistToCamera = value;
			}
		}

		public UEActorEntity()
		{
			base.Layer = 13;
			mAnimComp = AddComponent<UEEntityAnimationComponent>();
			mMotionAilityFlags = 15;
		}

		public bool HasDefaultSkinInModel()
		{
			if (mModel == null)
			{
				return false;
			}
			return mModel.HasDefaultSkin;
		}

		public void AddModelSkipFlag(UEMODEL_TYPE flag)
		{
			mModelSkipFlag |= 1 << (int)flag;
		}

		public void RemoveModelSkipFlag(UEMODEL_TYPE flag)
		{
			mModelSkipFlag &= ~(1 << (int)flag);
		}

		public bool IsModelSkipFlag(UEMODEL_TYPE flag)
		{
			return (mModelSkipFlag & (1 << (int)flag)) > 0;
		}

		public void ClearModelSkipFlag()
		{
			mModelSkipFlag = 0;
		}

		public int GetMotionAilityFlags()
		{
			return mMotionAilityFlags;
		}

		public void PreLoadAtt(string name)
		{
			string attName = "Effect&AttackAction&" + name;
			if (UEEngineRoot.ResMgrImp != null && !UEEngineRoot.ResMgrImp.HasAsset(attName))
			{
				if (name.StartsWith("TY_BeiJi", StringComparison.OrdinalIgnoreCase) && UEEngineRoot.ResMgrImp.HasAsset("Effect&AttackAction&TY_BeiJi.att"))
				{
					attName = "Effect&AttackAction&TY_BeiJi.att";
				}
			}
			UEAttackActionParam param = new UEAttackActionParam
			{
				AttName = attName
			};
			UEEngineRoot.UEAttackActionMan.PreLoad(param);
		}

		public int PlayAttackActionByName(UEActionParam param)
		{
			if (!param.showeffect)
			{
				return -1;
			}
			string attName = "Effect&AttackAction&" + param.actName;
			if (UEEngineRoot.ResMgrImp != null && !UEEngineRoot.ResMgrImp.HasAsset(attName))
			{
				if (param.actName.StartsWith("TY_BeiJi", StringComparison.OrdinalIgnoreCase) && UEEngineRoot.ResMgrImp.HasAsset("Effect&AttackAction&TY_BeiJi.att"))
				{
					attName = "Effect&AttackAction&TY_BeiJi.att";
				}
			}
			UEAttackActionParam param2 = new UEAttackActionParam
			{
				CastEntityID = base.ID,
				TargetPos = param.targetPos,
				TargetEntityID = param.targetentityid,
				EffectLv = param.effectlv,
				StayType = base.StayType,
				AttName = attName
			};
			UEAttackAction uEAttackAction = UEEngineRoot.UEAttackActionMan.AddAttackAction(param2);
			return uEAttackAction.GetHashCode();
		}

		public void RemoveAttackAction(int guid)
		{
			UEEngineRoot.UEAttackActionMan.RemoveAttackAction(guid);
		}

		public bool IsActionPlaying(string actionname)
		{
			if (mModel == null)
			{
				return false;
			}
			UEEntityAction action = mModel.ActionMan.GetAction(actionname);
			if (action == null)
			{
				return false;
			}
			if (action.ActName.Equals(actionname))
			{
				return !action.LifeOver;
			}
			return false;
		}

		public bool PlayAnimation(string clipname, PlayMode mode = PlayMode.StopSameLayer)
		{
			if (mAnimComp == null)
			{
				return false;
			}
			return mAnimComp.PlayAnimation(clipname, mode);
		}

		public bool StopAnimation(string clipname)
		{
			if (mAnimComp == null)
			{
				return false;
			}
			return mAnimComp.StopAnimation(clipname);
		}

		public bool ResetActionAnimSpeed(string actionname, float speed)
		{
			if (mModel == null)
			{
				return false;
			}
			UEEntityAction action = mModel.ActionMan.GetAction(actionname);
			if (action == null)
			{
				return false;
			}
			return action.ResetAnimSpeed(speed);
		}

		internal bool PlayActionAnimation(UEAnimationParam param)
		{
			if (mAnimComp == null)
			{
				return false;
			}
			return mAnimComp.PlayActionAnimation(param);
		}

		public bool StopActionByName(string name)
		{
			if (mModel != null)
			{
				return mModel.ActionMan.StopActionByName(name);
			}
			return false;
		}

		public bool PreLoadActionByBranch(int branch, LOADPRIORITY priority = LOADPRIORITY.NORMAL, ASSET_STAY_TYPE staytype = ASSET_STAY_TYPE.USE_LIFE)
		{
			if (mModel == null)
			{
				return false;
			}
			return mModel.ActionMan.PreLoadByBranch(branch, priority, staytype);
		}

		public bool PreLoadAction(string actionname)
		{
			if (mModel == null)
			{
				return false;
			}
			return mModel.ActionMan.PreLoad(actionname);
		}

		public bool PlayAction(UEActionParam param)
		{
			if (mModel != null)
			{
				return mModel.ActionMan.PlayAction(param);
			}
			return false;
		}

		public bool QueueAction(UEActionParam param)
		{
			if (mModel != null)
			{
				return mModel.ActionMan.QueueAction(param);
			}
			return false;
		}

		public void StopChannelAction(UEACTIONLAYER layer)
		{
			if (mModel != null)
			{
				mModel.ActionMan.StopChannelAction(layer);
			}
		}

		public void StopChannelActionForce(UEACTIONLAYER layer)
		{
			if (mModel != null)
			{
				mModel.ActionMan.StopChannelActionForce(layer);
			}
		}

		public void RecoverChannelActionForce(UEACTIONLAYER layer)
		{
			if (mModel != null)
			{
				mModel.ActionMan.RecoverChannelActionForce(layer);
			}
		}

		public void StopAllChannelAction()
		{
			if (mModel != null)
			{
				mModel.ActionMan.StopAllChannelAction();
			}
		}

		public void StopChannelExceptDeath()
		{
			if (mModel != null)
			{
				mModel.ActionMan.StopChannelExceptDeath();
			}
		}

		internal override void Update()
		{
			base.Update();
			mSqrDistToCamera = (UEEngineRoot.UECamera.GetCameraPosition() - base.Position).sqrMagnitude;
			if (base.Visible && HasShadow && mSqrDistToCamera < UEShadowManager.GetInstance().GetShadowRadiusSqr())
			{
				UEShadowManager.GetInstance().AddShadowCaster(this);
			}
		}

		public override void LateUpdate()
		{
			base.LateUpdate();
			if (mModel != null)
			{
				mModel.LateUpdate();
			}
		}

		public void MonsterRankChange(bool isSilver, bool restart = false)
		{
			MaterialParam materialParam = new MaterialParam(this);
			materialParam.IsSilver = isSilver;
			materialParam.MatType = UEMaterialType.GoldSilverRank;
			materialParam.Continued = true;
			base.MaterialMan.SetMaterial(materialParam);
		}

		public void Chill(bool enable = true)
		{
			if (enable)
			{
				MaterialParam materialParam = new MaterialParam(this);
				materialParam.MatType = UEMaterialType.CHILL;
				materialParam.Continued = true;
				base.MaterialMan.SetMaterial(materialParam);
			}
			else
			{
				base.MaterialMan.StopMaterial(UEMaterialType.CHILL);
			}
		}

		public void Shield(bool enable = true)
		{
			if (enable)
			{
				MaterialParam materialParam = new MaterialParam(this);
				materialParam.MatType = UEMaterialType.Shield;
				materialParam.Continued = true;
				base.MaterialMan.SetMaterial(materialParam);
			}
			else
			{
				base.MaterialMan.StopMaterial(UEMaterialType.Shield);
			}
		}

		public void Immune(bool enable = true)
		{
			if (enable)
			{
				MaterialParam materialParam = new MaterialParam(this);
				materialParam.MatType = UEMaterialType.Immune;
				materialParam.Continued = true;
				base.MaterialMan.SetMaterial(materialParam);
			}
			else
			{
				base.MaterialMan.StopMaterial(UEMaterialType.Immune);
			}
		}

		public void ReflectDamage(bool enable = true)
		{
			if (enable)
			{
				MaterialParam materialParam = new MaterialParam(this);
				materialParam.MatType = UEMaterialType.ReflectDamage;
				materialParam.Continued = true;
				base.MaterialMan.SetMaterial(materialParam);
			}
			else
			{
				base.MaterialMan.StopMaterial(UEMaterialType.ReflectDamage);
			}
		}

		public void Blink(bool enable = true)
		{
			if (enable)
			{
				MaterialParam materialParam = new MaterialParam(this);
				materialParam.MatType = UEMaterialType.Blink;
				materialParam.Continued = true;
				base.MaterialMan.SetMaterial(materialParam);
			}
			else
			{
				base.MaterialMan.StopMaterial(UEMaterialType.Blink);
			}
		}

		public void Fade(uint fadetime = 1000u, bool fadein = true, bool restart = false, bool influencechild = true, float full = 1f)
		{
			FadeParam fadeParam = new FadeParam(this);
			fadeParam.MatType = UEMaterialType.Fade;
			fadeParam.TotalTime = (float)fadetime * 0.001f;
			fadeParam.IsFadeIn = fadein;
			fadeParam.ReStart = restart;
			fadeParam.InfluenceChild = influencechild;
			if (!fadein)
			{
				fadeParam.Hide = true;
			}
			fadeParam.Full = full;
			base.MaterialMan.SetMaterial(fadeParam);
		}

		public void NoMaterialFade(uint fadetime = 1000u, bool fadein = true, bool restart = false)
		{
			FadeParam fadeParam = new FadeParam(this);
			fadeParam.MatType = UEMaterialType.NoMaterialFade;
			fadeParam.TotalTime = (float)fadetime * 0.001f;
			fadeParam.IsFadeIn = fadein;
			fadeParam.ReStart = restart;
			if (!fadein)
			{
				fadeParam.Hide = true;
			}
			base.MaterialMan.SetMaterial(fadeParam);
		}

		public void Transparent(bool enable = true, bool restart = false)
		{
			if (enable)
			{
				MaterialParam materialParam = new MaterialParam(this);
				materialParam.MatType = UEMaterialType.Transparent;
				materialParam.Continued = true;
				materialParam.ReStart = restart;
				base.MaterialMan.SetMaterial(materialParam);
			}
			else
			{
				base.MaterialMan.StopMaterial(UEMaterialType.Transparent);
			}
		}

		public void TransparentOneMinusAlpha(bool enable = true, bool restart = false, float alphaFactor = 1f)
		{
			if (enable)
			{
				TransparentOneMinusAlphaParam transparentOneMinusAlphaParam = new TransparentOneMinusAlphaParam(this);
				transparentOneMinusAlphaParam.MatType = UEMaterialType.TransparentOneMinusAlpha;
				transparentOneMinusAlphaParam.Continued = true;
				transparentOneMinusAlphaParam.ReStart = restart;
				transparentOneMinusAlphaParam.AlphaFactor = alphaFactor;
				base.MaterialMan.SetMaterial(transparentOneMinusAlphaParam);
			}
			else
			{
				base.MaterialMan.StopMaterial(UEMaterialType.TransparentOneMinusAlpha);
			}
		}

		public void Invincible(float time = 0.3f)
		{
			MaterialParam materialParam = new MaterialParam(this);
			materialParam.MatType = UEMaterialType.Invincible;
			materialParam.Continued = false;
			materialParam.ReStart = false;
			materialParam.TotalTime = time;
			base.MaterialMan.SetMaterial(materialParam);
		}

		public void Voilent(bool enable = true)
		{
			if (enable)
			{
				MaterialParam materialParam = new MaterialParam(this);
				materialParam.MatType = UEMaterialType.Voilent;
				materialParam.Continued = true;
				materialParam.ReStart = false;
				base.MaterialMan.SetMaterial(materialParam);
			}
			else
			{
				base.MaterialMan.StopMaterial(UEMaterialType.Voilent);
			}
		}

		public void ChangeToGray(bool enable = true, bool restart = false)
		{
			if (enable)
			{
				MaterialParam materialParam = new MaterialParam(this);
				materialParam.MatType = UEMaterialType.Gray;
				materialParam.Continued = true;
				materialParam.ReStart = restart;
				base.MaterialMan.SetMaterial(materialParam);
			}
			else
			{
				base.MaterialMan.StopMaterial(UEMaterialType.Gray);
			}
		}

		public void Highlight(float time)
		{
			MaterialParam materialParam = new MaterialParam(this);
			materialParam.MatType = UEMaterialType.HighLight;
			materialParam.Continued = false;
			materialParam.ReStart = false;
			materialParam.TotalTime = time;
			base.MaterialMan.SetMaterial(materialParam);
		}

		public void Dissolve(DissolveType type, Color color, uint time = 2500u, bool opposite = false)
		{
			DissolveParam dissolveParam = new DissolveParam(this);
			dissolveParam.MatType = UEMaterialType.Dissolve;
			dissolveParam.TotalTime = (float)time * 0.001f;
			dissolveParam.DissolveType = type;
			dissolveParam.DissolveColor = color;
			dissolveParam.AntiSolvent = opposite;
			dissolveParam.ReStart = true;
			dissolveParam.Hide = true;
			base.MaterialMan.SetMaterial(dissolveParam);
		}

		public void TransparentAlpha(bool enable = true, bool restart = false, float alphaFactor = 1f)
		{
			if (enable)
			{
				TransparentOneMinusAlphaParam transparentOneMinusAlphaParam = new TransparentOneMinusAlphaParam(this);
				transparentOneMinusAlphaParam.MatType = UEMaterialType.TransparentOneMinusAlpha;
				transparentOneMinusAlphaParam.Continued = true;
				transparentOneMinusAlphaParam.ReStart = restart;
				transparentOneMinusAlphaParam.AlphaFactor = alphaFactor;
				base.MaterialMan.SetMat(transparentOneMinusAlphaParam);
			}
			else
			{
				base.MaterialMan.StopMaterial(UEMaterialType.TransparentOneMinusAlpha);
			}
		}

		public bool IntersectRay(UERayTrace traceInfo, out float hitDist)
		{
			AABB aABBInWorld = GetAABBInWorld();
			Vector3 point;
			float fraction;
			Vector3 normal;
			if (UECollisionUtil.RayToAABB3(traceInfo.ray.origin, traceInfo.ray.direction * traceInfo.traceDist, aABBInWorld.Mins, aABBInWorld.Maxs, out point, out fraction, out normal))
			{
				hitDist = traceInfo.traceDist * fraction;
				return true;
			}
			hitDist = 2.1474836E+09f;
			return false;
		}

		public bool IntersectRayForConvex(UERayTrace traceInfo, out float hitDist)
		{
			UECollide collide = GetCollide();
			if (collide != null)
			{
				if (UEEngineRoot.Scene.CollisioinMan.RayTrace(traceInfo.ray.origin, traceInfo.ray.direction * traceInfo.traceDist, traceInfo, collide))
				{
					hitDist = traceInfo.traceRt.hitDist;
					return true;
				}
			}
			else
			{
				AABB aABBInWorld = GetAABBInWorld();
				Vector3 point;
				float fraction;
				Vector3 normal;
				if (UECollisionUtil.RayToAABB3(traceInfo.ray.origin, traceInfo.ray.direction * traceInfo.traceDist, aABBInWorld.Mins, aABBInWorld.Maxs, out point, out fraction, out normal))
				{
					hitDist = traceInfo.traceDist * fraction;
					return true;
				}
			}
			hitDist = 2.1474836E+09f;
			return false;
		}

		public override bool Load()
		{
			if (base.LoadType == UEENTITY_LOAD_TYPE.WAITING)
			{
				base.LoadType = UEENTITY_LOAD_TYPE.LOADING;
				return true;
			}
			if (base.LoadType == UEENTITY_LOAD_TYPE.NO_WAITING)
			{
				base.LoadType = UEENTITY_LOAD_TYPE.LOADING_NO_WAITING;
				return true;
			}
			if (IsLoaded())
			{
				return true;
			}
			if (base.PathName.EndsWith(".mod") || base.PathName.EndsWith(".mod.bytes"))
			{
				return LoadModel(base.PathName);
			}
			return base.Load();
		}

		private bool LoadModel(string name)
		{
			mModel = GetComponent<UEModel>();
			if (mModel == null)
			{
				mModel = AddComponent<UEModel>();
			}
			mModel.LoadModel(name);
			return mModel != null;
		}

		public bool SetModelSkin(string name)
		{
			if (mModel != null)
			{
				return mModel.SetModelSkin(name);
			}
			return false;
		}

		public bool SetDefaultSkin()
		{
			if (mModel != null)
			{
				return mModel.SetDefaultSkin();
			}
			return false;
		}

		public void RemoveDefaultSkin()
		{
			if (mModel != null)
			{
				mModel.RemoveSkin();
			}
		}

		public bool SetDefaultAttacher()
		{
			if (mModel != null)
			{
				return mModel.SetDefaultAttacher();
			}
			return false;
		}

		public void RemoveDefaultAttacher()
		{
			if (mModel != null)
			{
				mModel.RemoveDefaultAttacher();
			}
		}

		public bool EquipAttacher(string hanger, string file, string hh, string cc)
		{
			if (mModel != null)
			{
				return mModel.EquipAttacher(hanger, file, hh, cc);
			}
			return false;
		}

		public bool AddEntityAttacher(string hanger, UEEntity entity, string hh, string cc)
		{
			if (mModel != null)
			{
				return mModel.AddEntityAttacher(hanger, entity, hh, cc);
			}
			return false;
		}

		public bool AddObjectAttacher(string hanger, string file, string hh, string cc)
		{
			if (mModel != null)
			{
				return mModel.AddObjectAttacher(hanger, file, hh, cc);
			}
			return false;
		}

		public object GetModelAttacher(string hanger)
		{
			if (mModel != null)
			{
				return mModel.GetAttacher(hanger);
			}
			return null;
		}

		public void RemoveAttacher(string hanger)
		{
			if (mModel != null)
			{
				mModel.RemoveAttacher(hanger);
			}
		}

		public bool DettachEntityHanger(string hanger)
		{
			if (mModel != null)
			{
				return mModel.DettachEntityHanger(hanger);
			}
			return false;
		}

		public void ChangeAttacherHangPoint(string hanger, string newhh, string newcc)
		{
			if (mModel != null)
			{
				mModel.ChangeAttacherHangPoint(hanger, newhh, newcc);
			}
		}

		public override Transform GetTransform(string name)
		{
			if (base.ResStatus != ResStatus.OK)
			{
				return null;
			}
			if (string.IsNullOrEmpty(name))
			{
				return mModel.ModelTransform;
			}
			if (mModel != null)
			{
				return mModel.GetSkeletonTransform(name);
			}
			return base.GetTransform(name);
		}

		public Transform GetModelTransform(string name)
		{
			if (mModel == null)
			{
				return null;
			}
			if (string.IsNullOrEmpty(name))
			{
				return mModel.ModelTransform;
			}
			return mModel.GetSkeletonTransform(name);
		}

		public Transform GetNearestBJHangPoint(Vector3 curPos)
		{
			if (mModel == null)
			{
				return base.transform;
			}
			return mModel.GetNearestBJHangPoint(curPos);
		}

		public override void SetRenderLayer(int layer, string excepthang = "")
		{
			base.SetRenderLayer(layer, excepthang);
			if (mModel != null)
			{
				mModel.SetRenderLayer(layer, excepthang);
			}
		}

		protected override void UpdateModelAABB()
		{
			base.UpdateModelAABB();
			if (mModel != null && mModel.GetModelAABB(ref mAABB))
			{
				SetAABB();
			}
		}

		internal override Vector3 GetEntityScale()
		{
			return mScale * ModelScale;
		}

		internal override List<Renderer> GetActiveRenderer()
		{
			if (mModel != null)
			{
				return mModel.GetActiveRenderer();
			}
			return base.GetActiveRenderer();
		}

		public bool SetDynCovTransform(Matrix4x4 mat, uint id)
		{
			if (Model != null && Model.ModelDynCov != null)
			{
				Model.ModelDynCov.SetTransform(mat, id);
				return true;
			}
			return false;
		}

		public UEDynCollideData GetCollide()
		{
			if (Model != null && Model.ModelDynCov != null)
			{
				return Model.ModelDynCov.GetCollide();
			}
			return null;
		}

		public void SetHideWeapon(bool hideWeapon)
		{
			if (Model != null)
			{
				Model.SetIsHideWeapon(hideWeapon);
			}
		}

		internal override void OnDestroy()
		{
			base.OnDestroy();
			UEShadowManager.GetInstance().RemoveShadowCaster(this);
		}
	}
}
