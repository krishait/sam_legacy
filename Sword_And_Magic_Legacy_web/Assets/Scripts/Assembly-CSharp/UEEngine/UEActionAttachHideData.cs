namespace UEEngine
{
	[UEDisplayName("挂件隐藏")]
	[UEActionDataTypeName(UEActionDataType.AttachVisible)]
	public class UEActionAttachHideData : UEActionData
	{
		protected bool mRecover = true;

		protected bool mHide = true;

		[UEDisplayName("是否隐藏挂件")]
		public bool Hide
		{
			get
			{
				return mHide;
			}
			set
			{
				mHide = value;
			}
		}

		[UEDisplayName("是否结束时恢复隐藏的挂件")]
		public bool Recover
		{
			get
			{
				return mRecover;
			}
			set
			{
				mRecover = value;
			}
		}

		public UEActionAttachHideData()
			: base(UEActionType.AttachVisible)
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
			mHide = fs.Reader.ReadBoolean();
			mRecover = fs.Reader.ReadBoolean();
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
			fs.Writer.Write(mHide);
			fs.Writer.Write(mRecover);
			return true;
		}

		internal override bool CloneData(UEActionData clone)
		{
			if (!base.CloneData(clone))
			{
				return false;
			}
			mHide = (clone as UEActionAttachHideData).mHide;
			mRecover = (clone as UEActionAttachHideData).mRecover;
			return true;
		}
	}
}
