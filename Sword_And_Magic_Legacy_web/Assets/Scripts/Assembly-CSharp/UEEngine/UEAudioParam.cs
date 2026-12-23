namespace UEEngine
{
	public class UEAudioParam
	{
		protected bool mLoop;

		protected float mPitch = 1f;

		protected float mVolume = 1f;

		protected float mVolumeScale = 1f;

		protected float mVolumeScaleOuter = 1f;

		protected float mLevel3D = 1f;

		protected float mMinDistance = 10f;

		protected float mMaxDistance = 30f;

		protected int mPriority = 128;

		private bool mMute;

		public bool Dirty { get; set; }

		public float FadeTime { get; set; }

		public float FadeBeginVolum { get; set; }

		public float FadeEndVolum { get; set; }

		public bool Mute
		{
			get
			{
				return mMute;
			}
			set
			{
				if (mMute != value)
				{
					mMute = value;
					Dirty = true;
				}
			}
		}

		public bool Loop
		{
			get
			{
				return mLoop;
			}
			set
			{
				if (mLoop != value)
				{
					mLoop = value;
					Dirty = true;
				}
			}
		}

		public float Pitch
		{
			get
			{
				return mPitch;
			}
			set
			{
				if (mPitch != value)
				{
					mPitch = value;
					Dirty = true;
				}
			}
		}

		public float Volume
		{
			get
			{
				return mVolume;
			}
			set
			{
				if (mVolume != value)
				{
					mVolume = value;
					Dirty = true;
				}
			}
		}

		public float VolumeScale
		{
			get
			{
				return mVolumeScale;
			}
			set
			{
				if (mVolumeScale != value)
				{
					mVolumeScale = value;
					Dirty = true;
				}
			}
		}

		public float VolumeScaleOuter
		{
			get
			{
				return mVolumeScaleOuter;
			}
			set
			{
				if (mVolumeScaleOuter != value)
				{
					mVolumeScaleOuter = value;
					Dirty = true;
				}
			}
		}

		internal float InnerVolume
		{
			get
			{
				return mVolume * mVolumeScale;
			}
		}

		internal float RealVolume
		{
			get
			{
				return mVolume * mVolumeScale * mVolumeScaleOuter;
			}
		}

		public float Level3D
		{
			get
			{
				return mLevel3D;
			}
			set
			{
				if (mLevel3D != value)
				{
					mLevel3D = value;
					Dirty = true;
				}
			}
		}

		public int Priority
		{
			get
			{
				return mPriority;
			}
			set
			{
				if (mPriority != value)
				{
					mPriority = value;
					Dirty = true;
				}
			}
		}

		public float MinDistance
		{
			get
			{
				return mMinDistance;
			}
			set
			{
				if (mMinDistance != value)
				{
					mMinDistance = value;
					Dirty = true;
				}
			}
		}

		public float MaxDistance
		{
			get
			{
				return mMaxDistance;
			}
			set
			{
				if (mMaxDistance != value)
				{
					mMaxDistance = value;
					Dirty = true;
				}
			}
		}

		public void Reset()
		{
			mLoop = false;
			mPitch = 1f;
			mVolume = 1f;
			mVolumeScale = 1f;
			mVolumeScaleOuter = 1f;
			mLevel3D = 0f;
			mMinDistance = 10f;
			mMaxDistance = 30f;
			mPriority = 128;
			mMute = false;
		}
	}
}
