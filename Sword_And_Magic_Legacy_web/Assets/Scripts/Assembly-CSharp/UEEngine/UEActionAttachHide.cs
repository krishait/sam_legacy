namespace UEEngine
{
	[UEDisplayName("挂件隐藏")]
	[UEActionTypeName(UEActionType.AttachVisible)]
	public class UEActionAttachHide : UEActionComponent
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

		public UEActionAttachHide()
			: base(UEActionType.AttachVisible)
		{
		}

		public void ResetHideAction()
		{
			if (mTriggered)
			{
				UEModel model = GetModel();
				if (model != null)
				{
					model.SetVisibleWithEntity(!mHide);
				}
			}
		}

		internal override bool BeginAction()
		{
			base.BeginAction();
			UEModel model = GetModel();
			if (model == null)
			{
				return false;
			}
			model.SetVisibleWithEntity(!mHide);
			base.Enable = false;
			return true;
		}

		internal override void OnDestroy()
		{
			base.OnDestroy();
			UEModel model = GetModel();
			if (model != null && mRecover)
			{
				model.SetVisibleWithEntity(mHide);
			}
		}

		internal override bool CloneData(UEActionComponent clone)
		{
			if (!base.CloneData(clone))
			{
				return false;
			}
			mHide = (clone as UEActionAttachHide).mHide;
			mRecover = (clone as UEActionAttachHide).mRecover;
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

		protected UEModel GetModel()
		{
			UEActorEntity uEActorEntity = base.Entity as UEActorEntity;
			if (uEActorEntity == null)
			{
				return null;
			}
			return uEActorEntity.Model;
		}
	}
}
