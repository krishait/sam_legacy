using System;
using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	[UEAttackActionTypeName(UEAttackActionType.HitEffect)]
	[UEDisplayName("受击效果")]
	public class UEAttackHitComponent : UEAttackActionComponent
	{
		public const string Format_EffectName = "EffectName: ";

		public const string Format_TargetUseType = "TargetUseType: ";

		public const string Format_TargetBindPoint = "TargetBindPoint: ";

		public const string Format_AttachToActor = "AttachToActor: ";

		public const string Format_FlyDelayTime = "FlyDelayTime: ";

		public const string Format_MaxHitTime = "MaxHitTime: ";

		public const string Format_ActionName = "ActionName: ";

		public const string Format_ActionRange = "ctionRange: ";

		public const string Format_ActionStrength = "ActionStrength: ";

		public const string Format_MineAttacker = "MineAttacker: ";

		protected string mEffectName = string.Empty;

		protected UEAttackFlyUseType mTargetUseType;

		protected string mTargetBindPoint = "default";

		protected string mActionName = string.Empty;

		protected float mActionStrength;

		protected float mActionRange;

		protected bool mMineAttacker;

		protected float mFlyDelayTime;

		protected float mMaxHitTime = 1f;

		protected bool mIsHitShader;

		protected float mHitShaderTime = 0.2f;

		protected bool mIsFollowBindPoint = true;

		private List<long> mEffectList = new List<long>();

		private UEEffect mEffect;

		private long mEntityEffectID;

		private EffectParam mEffectParam;

		[UEEditorField(UEEditorFieldTypes.NameOfObject)]
		[UEDisplayName("受击特效名字")]
		public string EffectName
		{
			get
			{
				return mEffectName;
			}
			set
			{
				mEffectName = value;
			}
		}

		[UEDisplayName("受击最大持续时间(秒)")]
		public float MaxHitTime
		{
			get
			{
				return mMaxHitTime;
			}
			set
			{
				mMaxHitTime = value;
			}
		}

		[UEDisplayName("受击延迟时间(秒)")]
		public float FlyDelayTime
		{
			get
			{
				return mFlyDelayTime;
			}
			set
			{
				mFlyDelayTime = value;
			}
		}

		[UEEditorField(UEEditorFieldTypes.AttackFlyUseType)]
		[UEDisplayName("受击目标点")]
		public string TargetUseType
		{
			get
			{
				return mTargetUseType.ToString();
			}
			set
			{
				mTargetUseType = (UEAttackFlyUseType)Enum.Parse(typeof(UEAttackFlyUseType), value);
			}
		}

		[UEDisplayName("受击目标绑点名")]
		[UEEditorField(UEEditorFieldTypes.AttackTargetBindPoint)]
		public string TargetBindPoint
		{
			get
			{
				return mTargetBindPoint;
			}
			set
			{
				mTargetBindPoint = value;
			}
		}

		[UEDisplayName("是否跟随绑点")]
		public bool IsFollowBindPoint
		{
			get
			{
				return mIsFollowBindPoint;
			}
			set
			{
				mIsFollowBindPoint = value;
			}
		}

		[UEDisplayName("受击动作条名字")]
		public string ActionName
		{
			get
			{
				return mActionName;
			}
			set
			{
				mActionName = value;
			}
		}

		[UEDisplayName("是否播放受击闪白效果")]
		public bool IsHitShader
		{
			get
			{
				return mIsHitShader;
			}
			set
			{
				mIsHitShader = value;
			}
		}

		[UEDisplayName("受击闪白效果时间")]
		public float HitShaderTime
		{
			get
			{
				return mHitShaderTime;
			}
			set
			{
				mHitShaderTime = value;
			}
		}

		[UEDisplayName("受击范围(用于草等)")]
		public float ActionRange
		{
			get
			{
				return mActionRange;
			}
			set
			{
				mActionRange = value;
			}
		}

		[UEDisplayName("受击强度(用于草等)")]
		public float ActionStrength
		{
			get
			{
				return mActionStrength;
			}
			set
			{
				mActionStrength = value;
			}
		}

		[UEDisplayName("是否自身周围ture自身，false目标")]
		public bool MineAttacker
		{
			get
			{
				return mMineAttacker;
			}
			set
			{
				mMineAttacker = value;
			}
		}

		public UEAttackHitComponent()
			: base(UEAttackActionType.HitEffect)
		{
		}

		internal override void BeginAction()
		{
			if (!IsPlaying() && !base.Param.hidehiteffect)
			{
				base.Enable = true;
				if (FlyDelayTime > 0f)
				{
					mTriggerType = AttackActionTriggerType.Wait;
					mLocalTime = UEEngineRoot.RealTime.RealTime;
				}
				else
				{
					Trigger();
				}
			}
		}

		internal override void Update()
		{
			base.Update();
			if (base.Enable && mTriggerType == AttackActionTriggerType.Action && UEEngineRoot.RealTime.RealTime - mLocalTime >= MaxHitTime)
			{
				OnFinished();
			}
		}

		internal override void CheckTrigger()
		{
			if (mTriggerType == AttackActionTriggerType.Wait && UEEngineRoot.RealTime.RealTime - mLocalTime >= FlyDelayTime)
			{
				Trigger();
			}
		}

		internal override void OnTrigger()
		{
			base.OnTrigger();
			UEActorEntity uEActorEntity = base.TargetEntity as UEActorEntity;
			if (uEActorEntity == null)
			{
				OnFinished();
				return;
			}
			Vector3 vector = Vector3.zero;
			if (mTargetUseType != UEAttackFlyUseType.Self)
			{
				if (uEActorEntity != null)
				{
					vector = uEActorEntity.Position;
				}
				if (base.Param.UsingBeginTargetPos)
				{
					vector = base.Param.BeginTargetPos;
				}
				mEffectParam = new EffectParam();
				mEffectParam.Position = vector;
				mEffectParam.Name = EffectName;
				mEffectParam.EffectLv = base.Param.EffectLv;
				mEffectParam.StayType = base.Param.StayType;
				mEffectParam.Priority = base.Param.Priority;
				mEffectParam.CanRelease = false;
				mEffect = UEScene.AddSceneEffect(mEffectParam);
			}
			else
			{
				if (uEActorEntity.ResStatus != ResStatus.OK)
				{
					OnFinished();
					return;
				}
				if (string.Empty != mActionName)
				{
					UEActionParam param = new UEActionParam(mActionName);
					param.targetentityid = uEActorEntity.ID;
					param.shakecamera = false;
					param.restart = true;
					param.effectlv = base.Param.EffectLv;
					param.hideroleeffect = base.Param.HideRoleEffect;
					uEActorEntity.PlayAction(param);
				}
				if (!base.Param.HideRoleEffect)
				{
					Transform transform = uEActorEntity.transform;
					Quaternion rotation = Quaternion.identity;
					UEEntity emitterEntity = base.AttackAction.GetEmitterEntity();
					if (emitterEntity != null)
					{
						Transform transformByID = UEAttackActionEvent.GetTransformByID(uEActorEntity.ID, emitterEntity.ID, TargetBindPoint);
						if (null != transformByID)
						{
							transform = transformByID;
						}
						if (transform != null)
						{
							Vector3 vector2 = emitterEntity.Position - transform.position;
							if (!vector2.Equals(Vector3.zero))
							{
								rotation = Quaternion.LookRotation(vector2.normalized, Vector3.up);
							}
						}
					}
					mEffectParam = new EffectParam();
					mEffectParam.Name = EffectName;
					mEffectParam.FollowBindPoint = IsFollowBindPoint;
					mEffectParam.BindTransform = transform;
					mEffectParam.Rotation = rotation;
					mEffectParam.EffectLv = base.Param.EffectLv;
					mEffectParam.StayType = base.Param.StayType;
					mEffectParam.Priority = base.Param.Priority;
					mEffectParam.CanRelease = false;
					uEActorEntity.AddEffect(mEffectParam);
				}
			}
			if (!_Sound.PlaySound(uEActorEntity))
			{
				UELogMan.LogError("hit comp play sound error: " + _Sound.SoundPath + " att: " + base.AttackAction.Param.AttName);
			}
			if (mMineAttacker)
			{
				vector = ((base.EmitterEntity == null) ? Vector3.zero : base.EmitterEntity.Position);
			}
			if (mActionRange != 0f)
			{
				UEScnSkillAffectedObjParam param2 = new UEScnSkillAffectedObjParam(mActionRange, mActionStrength, vector);
				UEEngineRoot.Scene.OnSkillAffectedEvent(param2);
			}
			if (IsHitShader && !base.Param.HideRoleEffect)
			{
				uEActorEntity.Highlight(HitShaderTime);
			}
		}

		internal override bool CloneData(UEAttackActionComponent comp)
		{
			if (!base.CloneData(comp))
			{
				return false;
			}
			UEAttackHitComponent uEAttackHitComponent = comp as UEAttackHitComponent;
			if (uEAttackHitComponent == null)
			{
				return false;
			}
			EffectName = uEAttackHitComponent.EffectName;
			TargetBindPoint = uEAttackHitComponent.TargetBindPoint;
			TargetUseType = uEAttackHitComponent.TargetUseType;
			FlyDelayTime = uEAttackHitComponent.FlyDelayTime;
			MaxHitTime = uEAttackHitComponent.MaxHitTime;
			ActionName = uEAttackHitComponent.ActionName;
			IsHitShader = uEAttackHitComponent.IsHitShader;
			HitShaderTime = uEAttackHitComponent.HitShaderTime;
			ActionRange = uEAttackHitComponent.ActionRange;
			ActionStrength = uEAttackHitComponent.ActionStrength;
			MineAttacker = uEAttackHitComponent.MineAttacker;
			IsFollowBindPoint = uEAttackHitComponent.IsFollowBindPoint;
			return true;
		}

		internal override bool Save(UEBinaryFile fs)
		{
			if (!base.Save(fs))
			{
				return false;
			}
			EditSLBinary.SaveString(fs, EffectName);
			EditSLBinary.SaveString(fs, TargetBindPoint);
			EditSLBinary.SaveString(fs, TargetUseType);
			fs.Writer.Write(FlyDelayTime);
			fs.Writer.Write(MaxHitTime);
			EditSLBinary.SaveString(fs, ActionName);
			fs.Writer.Write(IsHitShader);
			fs.Writer.Write(HitShaderTime);
			fs.Writer.Write(ActionRange);
			fs.Writer.Write(ActionStrength);
			fs.Writer.Write(MineAttacker);
			fs.Writer.Write(IsFollowBindPoint);
			return true;
		}

		internal override bool Load(UEBinaryFile fs, uint version)
		{
			if (!base.Load(fs, version))
			{
				return false;
			}
			EffectName = EditSLBinary.LoadString(fs);
			TargetBindPoint = EditSLBinary.LoadString(fs);
			TargetUseType = EditSLBinary.LoadString(fs);
			FlyDelayTime = fs.Reader.ReadSingle();
			MaxHitTime = fs.Reader.ReadSingle();
			ActionName = EditSLBinary.LoadString(fs);
			IsHitShader = fs.Reader.ReadBoolean();
			HitShaderTime = fs.Reader.ReadSingle();
			ActionRange = fs.Reader.ReadSingle();
			ActionStrength = fs.Reader.ReadSingle();
			MineAttacker = fs.Reader.ReadBoolean();
			if (version > 1)
			{
				IsFollowBindPoint = fs.Reader.ReadBoolean();
			}
			return true;
		}

		internal override void PreLoad()
		{
			base.PreLoad();
			UEEngineRoot.EffectMan.PreCacheEffect(mEffectName, base.Param.Priority, base.Param.StayType);
		}

		internal void Trigger()
		{
			mTriggerType = AttackActionTriggerType.Action;
			OnTrigger();
			mLocalTime = UEEngineRoot.RealTime.RealTime;
		}

		internal override void OnFinished()
		{
			base.OnFinished();
			OnDestroy();
		}

		internal override void OnDestroy()
		{
			base.OnDestroy();
			_Sound.StopSound();
			if (mEffectParam != null)
			{
				mEffectParam.Destroy();
				mEffectParam = null;
			}
		}

		internal override void GetResAsset(HashSet<string> setRes)
		{
			if (mEffectName != string.Empty)
			{
				setRes.Add(mEffectName);
			}
		}

		internal override bool HasMissing()
		{
			return string.IsNullOrEmpty(mEffectName);
		}
	}
}
