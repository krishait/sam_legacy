namespace UEEngine
{
	public class UEBaseComponent
	{
		protected bool mEnable = true;

		protected bool mLifeOver;

		protected long mGUID;

		protected object mOwner;

		private static long msGUID;

		internal object Owner
		{
			get
			{
				return mOwner;
			}
			set
			{
				mOwner = value;
			}
		}

		internal long GUID
		{
			get
			{
				return mGUID;
			}
		}

		internal bool Enable
		{
			get
			{
				return mEnable;
			}
			set
			{
				SetEnable(value);
			}
		}

		internal bool LifeOver
		{
			get
			{
				return mLifeOver;
			}
			set
			{
				mLifeOver = value;
			}
		}

		public UEBaseComponent()
		{
			mGUID = ++msGUID;
		}

		internal virtual void Update()
		{
		}

		public virtual void LateUpdate()
		{
		}

		internal virtual void Start()
		{
		}

		internal virtual void OnDestroy()
		{
		}

		private void SetEnable(bool bEnable)
		{
			if (mEnable != bEnable)
			{
				mEnable = bEnable;
				if (mEnable)
				{
					OnEnabled();
				}
				else
				{
					OnDisabled();
				}
			}
		}

		protected virtual void OnEnabled()
		{
		}

		protected virtual void OnDisabled()
		{
		}
	}
}
