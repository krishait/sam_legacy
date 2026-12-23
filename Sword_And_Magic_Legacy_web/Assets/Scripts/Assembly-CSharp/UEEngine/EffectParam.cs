using UnityEngine;

namespace UEEngine
{
	public class EffectParam
	{
		public UEEffect Effect;

		public string Name = string.Empty;

		public string BindPoint = "default";

		public bool FollowBindPoint = true;

		public Transform BindTransform;

		public EffectLV EffectLv;

		public ASSET_STAY_TYPE StayType;

		public LOADPRIORITY Priority = LOADPRIORITY.NORMAL;

		public Quaternion Rotation = Quaternion.identity;

		public Vector3 Position;

		public float Scale = 1f;

		public bool CanRelease;

		private long mEffectUseMask = -1L;

		public UEEffect AddSceneEffect()
		{
			Effect = UEEngineRoot.EffectMan.LoadEffect(Name, EffectLv, Priority, StayType);
			if (Effect == null)
			{
				mEffectUseMask = -1L;
				return null;
			}
			Effect.SetReleaseState(CanRelease);
			Effect.FollowBindPoint = false;
			Effect.Position = Position;
			if (Rotation != Quaternion.identity)
			{
				Effect.Rotation = Rotation;
			}
			SetEffectParentToEffectPool();
			Effect.InitSetting();
			mEffectUseMask = Effect.UseMask;
			return Effect;
		}

		public void SetEffectParentToEffectPool()
		{
			if (null != UEEngineRoot.EffectMan.PoolManObj && Effect != null)
			{
				Effect.SetEffectParentToEffectPool(UEEngineRoot.EffectMan.PoolManObj.transform);
			}
		}

		public long GetEffect(UEEntity entity, EffectLV lv, bool needload = true)
		{
			Effect = UEEngineRoot.EffectMan.LoadEffect(Name, lv, Priority, StayType);
			if (needload)
			{
				ApplyEffectInfo(entity);
			}
			if (Effect != null)
			{
				Effect.SetReleaseState(CanRelease);
				mEffectUseMask = Effect.UseMask;
			}
			return mEffectUseMask;
		}

		public void ApplyEffectInfo(UEEntity entity)
		{
			if (Effect == null || entity == null)
			{
				UELogMan.LogError("get effect error: " + Name);
				return;
			}
			Transform transform = BindTransform;
			if (null == transform)
			{
				transform = entity.GetBindPoint(BindPoint);
			}
			if (null != transform)
			{
				Effect.Position = transform.position;
			}
			else
			{
				Effect.Position = entity.Position;
			}
			Effect.FollowBindPoint = FollowBindPoint;
			if (FollowBindPoint)
			{
				Effect.Parent = transform;
			}
			else
			{
				if (null != UEEngineRoot.EffectMan.PoolManObj)
				{
					Effect.Parent = UEEngineRoot.EffectMan.PoolManObj.transform;
				}
				if (!Rotation.Equals(Quaternion.identity))
				{
					Effect.Rotation = Rotation;
				}
			}
			Effect.InitSetting();
		}

		public bool IsEffect(long id)
		{
			return mEffectUseMask == id;
		}

		public bool CanLeave(bool destroybyaction)
		{
			if (Effect == null || destroybyaction)
			{
				return false;
			}
			UEEffectSetting effectSetting = Effect.EffectSetting;
			if (effectSetting == null)
			{
				return false;
			}
			return effectSetting.AutoDestory;
		}

		public void Destroy()
		{
			if (Effect != null && UEEngineRoot.EffectMan != null)
			{
				UEEngineRoot.EffectMan.CacheEffect(Name, mEffectUseMask);
				Effect = null;
			}
		}
	}
}
