using UnityEngine;

namespace UEEngine
{
	public class UEEffect : UEEntity
	{
		private UEEffectSetting _Setting;

		private bool mOriAutoDestroy;

		private Vector3 mOriScale = Vector3.one;

		private LineRenderer[] mCachedLR;

		private TrailRenderer[] mCachedTR;

		private static long mEffectUseMask;

		public EffectLV EffectLv { get; set; }

		public long UseMask { get; set; }

		public bool FollowBindPoint { get; set; }

		public bool CanRelease { get; private set; }

		public UEEffectSetting EffectSetting
		{
			get
			{
				return _Setting;
			}
			private set
			{
				_Setting = value;
			}
		}

		public UEEffect(string name)
			: base(name)
		{
			base.Layer = 9;
		}

		public UEEffect()
		{
			base.Layer = 9;
		}

		internal void SetReleaseState(bool canrelease)
		{
			CanRelease = canrelease;
		}

		internal void SetStayType(ASSET_STAY_TYPE staytype)
		{
			if (staytype == ASSET_STAY_TYPE.GAME_LIFE)
			{
				base.StayType = staytype;
			}
		}

		internal long AddUseMask()
		{
			UseMask = ++mEffectUseMask;
			return UseMask;
		}

		public void Begin()
		{
			base.Scale = mOriScale;
			SetVisible(true);
			mRendererVisible = true;
			if (base.GameObject != null)
			{
				UEGameObjectUtil.FixObjectShaders(base.GameObject);
			}
			if (null != _Setting)
			{
				_Setting.Init(EffectLv);
			}
		}

		public void Reset(Transform parent)
		{
			mRendererVisible = false;
			SetVisible(false);
			CanRelease = false;
			base.Parent = parent;
			if (mCachedLR == null)
			{
				return;
			}
			for (int i = 0; i < mCachedLR.Length; i++)
			{
				if (mCachedLR[i] != null)
				{
					mCachedLR[i].positionCount = 0;
				}
			}
			base.Layer = 9;
		}

		public void InitSetting()
		{
			if (null != _Setting)
			{
				_Setting.Init(EffectLv);
			}
			if (mCachedTR == null)
			{
				return;
			}
			for (int i = 0; i < mCachedTR.Length; i++)
			{
				if (mCachedTR[i] != null)
				{
					mCachedTR[i].Clear();
				}
			}
		}

		protected override void UpdateDebugAABB()
		{
		}

		protected override void SetScale(Vector3 scale)
		{
			if (base.GameObject != null)
			{
				base.GameObject.transform.localScale = scale;
			}
			mScale = scale;
		}

		protected override void SetParent(Transform parent)
		{
			if (FollowBindPoint)
			{
				base.SetParent(parent);
				return;
			}
			if (null != parent)
			{
				if (null != base.GameObject)
				{
					base.GameObject.transform.parent = parent;
				}
				mParent = parent;
			}
			base.Position = mPosition;
			base.Rotation = mRotation;
			base.Scale = mScale;
		}

		public void SetEffectParentToEffectPool(Transform parent)
		{
			if (null == parent)
			{
				base.Position = mPosition;
				base.Rotation = mRotation;
				return;
			}
			if (null == base.GameObject)
			{
				mParent = parent;
				return;
			}
			if (!base.GameObject.activeInHierarchy)
			{
				base.Visible = false;
			}
			base.GameObject.transform.parent = parent;
			base.Position = mPosition;
			base.Rotation = mRotation;
		}

		protected override void OnLoadSetParent()
		{
			if (mParent != null)
			{
				base.Parent = mParent;
				return;
			}
			base.Position = mPosition;
			base.Rotation = mRotation;
		}

		protected override bool OnLoadRes(string name)
		{
			if (!base.OnLoadRes(name))
			{
				return false;
			}
			if (base.GameObject != null)
			{
				UEGameObjectUtil.FixObjectShaders(base.GameObject);
			}
			_Setting = GetUnityComponent<UEEffectSetting>();
			if (_Setting != null)
			{
				_Setting.Init(EffectLv);
			}
			if (mCachedLR == null && base.GameObject != null)
			{
				mCachedLR = base.GameObject.GetComponentsInChildren<LineRenderer>(true);
			}
			if (mCachedTR == null && base.GameObject != null)
			{
				mCachedTR = base.GameObject.GetComponentsInChildren<TrailRenderer>(true);
			}
			mOriScale = mScale;
			return true;
		}

		protected override void SetAutoDestory()
		{
			UEEffectSetting component = mGameObject.GetComponent<UEEffectSetting>();
			if (null != component)
			{
				component.OnDestroyHandler = OnDestroyEffect;
			}
		}

		protected override void OnDestroyEffect()
		{
			if (CanRelease)
			{
				UEEngineRoot.EffectMan.CacheEffect(base.PathName, UseMask);
			}
			else
			{
				SetVisible(false);
			}
		}

		protected override void UpdateModelAABB()
		{
		}
	}
}
