using UnityEngine;

namespace UEEngine
{
	public class UEAttackActionEvent
	{
		public enum MoveEventState
		{
			enumWait = 0,
			enumFlying = 1,
			enumHit = 2,
			enumFinished = 3
		}

		protected UEAttackActionComponent mParent;

		protected UEMoveMode mMode;

		protected UEAttackActionMoveBase mMove;

		protected long mCasterID;

		protected long mHostID;

		protected long mTargetID;

		protected Vector3 mCasterPos = Vector3.zero;

		protected Vector3 mTargetPos = Vector3.zero;

		protected float mdwDelayTime;

		protected float mdwCurSpan;

		protected float mfFlySpeed;

		protected float mfFlyAccSpeed;

		protected float mfMaxFlyTime;

		protected MoveEventState mState;

		protected string mEffectName = string.Empty;

		protected string mCasterBindPoint = string.Empty;

		protected string mTargetBindPoint = string.Empty;

		public UESoundParam SoundParam;

		protected UEEffect _HostEffect;

		protected EffectParam mEffectParam;

		public UEMoveMode Mode
		{
			get
			{
				return mMode;
			}
		}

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

		public long CasterID
		{
			get
			{
				return mCasterID;
			}
			set
			{
				mCasterID = value;
			}
		}

		public long TargetID
		{
			get
			{
				return mTargetID;
			}
			set
			{
				mTargetID = value;
			}
		}

		public Vector3 CasterPos
		{
			get
			{
				return mCasterPos;
			}
			set
			{
				mCasterPos = value;
			}
		}

		public Vector3 TargetPos
		{
			get
			{
				return mTargetPos;
			}
			set
			{
				mTargetPos = value;
			}
		}

		public float DelayTime
		{
			get
			{
				return mdwDelayTime;
			}
			set
			{
				mdwDelayTime = value;
			}
		}

		public string CasterBindPoint
		{
			set
			{
				mCasterBindPoint = value;
			}
		}

		public string TargetBindPoint
		{
			set
			{
				mTargetBindPoint = value;
			}
		}

		public float MaxFlyTime
		{
			set
			{
				mfMaxFlyTime = value;
			}
		}

		public EffectLV EffectLv { get; set; }

		public ASSET_STAY_TYPE StayType { get; set; }

		public LOADPRIORITY Priority { get; set; }

		public UEAttackActionEvent(UEAttackActionComponent parent, UEMoveMode mode)
		{
			mParent = parent;
			mMode = mode;
			mMove = UEAttackActionMoveBase.CreateMoveMethod(mode);
		}

		public void SetFlySpeed(float fSpeed, float acc = 0f)
		{
			mfFlySpeed = fSpeed;
			mfFlyAccSpeed = acc;
		}

		public void Clear()
		{
			mState = MoveEventState.enumFinished;
			mdwDelayTime = 0f;
			mdwCurSpan = 0f;
			mMove = null;
		}

		public void OnDestroy()
		{
			Clear();
			RemoveEffect();
		}

		public bool IsFinished()
		{
			return mState == MoveEventState.enumFinished;
		}

		public void TickMove(float dwDeltaTime)
		{
			mdwCurSpan += dwDeltaTime;
			if (mState == MoveEventState.enumFinished)
			{
				return;
			}
			Vector3 vPos = Vector3.zero;
			Vector3 vPos2 = Vector3.zero;
			if (mEffectParam != null && mEffectParam.Effect != null)
			{
				vPos = mEffectParam.Effect.Position;
			}
			if (mTargetID != 0)
			{
				if (!GetPositionByID(mTargetID, ref vPos2, mMove.GetPos(), mTargetBindPoint))
				{
					HitTarget();
					return;
				}
			}
			else
			{
				vPos2 = mTargetPos;
			}
			if (mState == MoveEventState.enumWait)
			{
				if (mdwCurSpan < mdwDelayTime)
				{
					return;
				}
				if (mCasterID != 0)
				{
					if (!GetPositionByID(mCasterID, ref vPos, mMove.GetPos(), mCasterBindPoint))
					{
						HitTarget();
						return;
					}
				}
				else
				{
					vPos = mCasterPos;
				}
				mEffectParam = new EffectParam();
				mEffectParam.Name = EffectName;
				mEffectParam.Position = vPos;
				mEffectParam.EffectLv = EffectLv;
				mEffectParam.StayType = StayType;
				mEffectParam.Priority = Priority;
				mEffectParam.CanRelease = false;
				_HostEffect = UEScene.AddSceneEffect(mEffectParam);
				if (SoundParam != null)
				{
					SoundParam.PlaySound(_HostEffect);
					if (!SoundParam.PlaySound(_HostEffect))
					{
						UELogMan.LogError("att fly comp play sound error: " + SoundParam.SoundPath + " att: " + mEffectParam.Name);
					}
				}
				mState = MoveEventState.enumFlying;
				mMove.SetFlySpeed(mfFlySpeed);
				mMove.SetFlyAccSpeed(mfFlyAccSpeed);
				mMove.SetMaxFlyTime(mfMaxFlyTime);
				mMove.StartMove(vPos, vPos2);
			}
			else if (mMove.TickMove(dwDeltaTime, vPos, vPos2))
			{
				HitTarget();
			}
			else
			{
				SetTransform(mMove.GetPos(), mMove.GetMoveDir());
			}
		}

		internal void HitTarget()
		{
			mState = MoveEventState.enumFinished;
			RemoveEffect();
		}

		private void RemoveEffect()
		{
			_HostEffect = null;
			if (mEffectParam != null)
			{
				mEffectParam.Destroy();
			}
			mEffectParam = null;
		}

		public static Transform GetTransformByID(long id, long castid, string bindpoint)
		{
			Transform result = null;
			if (id == 0 || castid == 0 || UEEngineRoot.Scene == null)
			{
				return result;
			}
			UEEntity entityByID = UEEngineRoot.Scene.GetEntityByID(id);
			if (entityByID == null)
			{
				return result;
			}
			UEEntity entityByID2 = UEEngineRoot.Scene.GetEntityByID(castid);
			if (entityByID2 == null)
			{
				return result;
			}
			if (bindpoint != "default")
			{
				UEActorEntity uEActorEntity = entityByID as UEActorEntity;
				if (uEActorEntity == null || uEActorEntity.Model == null)
				{
					return result;
				}
				if (bindpoint == "RangeBJ")
				{
					return uEActorEntity.Model.GetNearestBJHangPoint(entityByID2.Position);
				}
				return uEActorEntity.Model.GetSkeletonTransform(bindpoint);
			}
			return result;
		}

		public static bool GetPositionByID(long id, ref Vector3 vPos, Vector3 movepos, string bindpoint = "default")
		{
			if (id == 0 || UEEngineRoot.Scene == null)
			{
				return false;
			}
			UEEntity entityByID = UEEngineRoot.Scene.GetEntityByID(id);
			if (entityByID == null)
			{
				return false;
			}
			if (bindpoint != "default")
			{
				UEActorEntity uEActorEntity = entityByID as UEActorEntity;
				if (uEActorEntity == null || uEActorEntity.Model == null)
				{
					return false;
				}
				if (bindpoint == "RangeBJ")
				{
					Transform nearestBJHangPoint = uEActorEntity.Model.GetNearestBJHangPoint(movepos);
					if (null != nearestBJHangPoint)
					{
						vPos = nearestBJHangPoint.position;
					}
				}
				else
				{
					Transform skeletonTransform = uEActorEntity.Model.GetSkeletonTransform(bindpoint);
					if (null != skeletonTransform)
					{
						vPos = skeletonTransform.position;
					}
				}
			}
			else
			{
				vPos = entityByID.Position;
			}
			return true;
		}

		internal void SetTransform(Vector3 pos, Vector3 rot)
		{
			if (_HostEffect != null)
			{
				_HostEffect.Position = pos;
				_HostEffect.Direction = rot;
			}
		}
	}
}
