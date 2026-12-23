namespace UEEngine
{
	[UEActionTypeName(UEActionType.StartOpration)]
	[UEDisplayName("起始换武器")]
	public class UEActionStartOpration : UEActionComponent
	{
		public const string Format_AttachName = "AttachName: ";

		public const string Format_AttachedNode = "AttachedNode: ";

		public const string Format_AttachNode = "AttachNode: ";

		protected string mAttachName = "RightHand";

		protected string mAttachedNode = "HH_RightHandWeapon";

		protected string mAttachNode = "CC_Weapon";

		protected bool mCanChangeHanger;

		[UEPropertyShow(UEPropertyShowType.ReadOnly)]
		[UEEditorField(UEEditorFieldTypes.AttachHanger)]
		[UEDisplayName("挂件名称")]
		public string AttachName
		{
			get
			{
				return mAttachName;
			}
			set
			{
				mAttachName = value;
			}
		}

		[UEDisplayName("CC挂点名称")]
		public string AttachNode
		{
			get
			{
				return mAttachNode;
			}
			set
			{
				mAttachNode = value;
			}
		}

		[UEDisplayName("HH挂点名称")]
		public string AttachedNode
		{
			get
			{
				return mAttachedNode;
			}
			set
			{
				mAttachedNode = value;
			}
		}

		public UEActionStartOpration()
			: base(UEActionType.StartOpration)
		{
		}

		internal override void ChangeHanger()
		{
			mCanChangeHanger = true;
			if (mTriggered)
			{
				ChangeAttacherHangPoint();
				mCanChangeHanger = false;
			}
		}

		internal override bool BeginAction()
		{
			base.BeginAction();
			if (mCanChangeHanger)
			{
				ChangeAttacherHangPoint();
			}
			return true;
		}

		internal override void OnDestroy()
		{
			base.OnDestroy();
			mCanChangeHanger = false;
		}

		internal void ChangeAttacherHangPoint()
		{
			if (base.Entity != null)
			{
				UEModel uEModel = base.EntityAct.Owner as UEModel;
				if (uEModel != null)
				{
					uEModel.ChangeAttacherHangPoint(AttachName, AttachedNode, AttachNode);
				}
			}
		}

		internal override bool CloneData(UEActionComponent clone)
		{
			if (!base.CloneData(clone))
			{
				return false;
			}
			AttachName = (clone as UEActionStartOpration).AttachName;
			AttachedNode = (clone as UEActionStartOpration).AttachedNode;
			AttachNode = (clone as UEActionStartOpration).AttachNode;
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
			AttachName = EditSLBinary.LoadString(fs);
			AttachedNode = EditSLBinary.LoadString(fs);
			AttachNode = EditSLBinary.LoadString(fs);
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
			EditSLBinary.SaveString(fs, AttachName);
			EditSLBinary.SaveString(fs, AttachedNode);
			EditSLBinary.SaveString(fs, AttachNode);
			return true;
		}
	}
}
