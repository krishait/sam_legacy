namespace UEEngine
{
	[UEActionDataTypeName(UEActionDataType.AnimationQueue)]
	[UEDisplayName("角色动作")]
	public class UEActionAnimationData : UEActionData
	{
		protected string mAnim1 = string.Empty;

		protected float mAnimTime;

		protected bool mDynTime;

		protected bool mIsLoop;

		[UEDisplayName("动作名")]
		[UEEditorField(UEEditorFieldTypes.ActionAnimation)]
		[UEPropertyShow(UEPropertyShowType.ReadOnly)]
		public string Animation
		{
			get
			{
				return mAnim1;
			}
			set
			{
				mAnim1 = value;
			}
		}

		[UEPropertyShow(UEPropertyShowType.ReadOnly)]
		[UEDisplayName("动作资源是否循环")]
		public string IsLoop
		{
			get
			{
				return mIsLoop.ToString();
			}
			set
			{
				mIsLoop = bool.Parse(value);
			}
		}

		[UEPropertyShow(UEPropertyShowType.ReadOnly)]
		[UEDisplayName("动作时间")]
		public float AnimTime
		{
			get
			{
				return mAnimTime;
			}
			set
			{
				mAnimTime = value;
			}
		}

		[UEDisplayName("是否同步动作条时间")]
		public bool DynTime
		{
			get
			{
				return mDynTime;
			}
			set
			{
				mDynTime = value;
			}
		}

		public UEActionAnimationData()
			: base(UEActionType.AnimationQueue)
		{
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
			Animation = EditSLBinary.LoadString(fs);
			if (version == 11)
			{
				AnimTime = UEMathUtil.ConvertToFloat(fs.Reader.ReadInt32());
			}
			else
			{
				AnimTime = fs.Reader.ReadSingle();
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
			EditSLBinary.SaveString(fs, Animation);
			fs.Writer.Write(AnimTime);
			return true;
		}

		internal override bool CloneData(UEActionData clone)
		{
			if (!base.CloneData(clone))
			{
				return false;
			}
			Animation = (clone as UEActionAnimationData).Animation;
			AnimTime = (clone as UEActionAnimationData).AnimTime;
			return true;
		}
	}
}
