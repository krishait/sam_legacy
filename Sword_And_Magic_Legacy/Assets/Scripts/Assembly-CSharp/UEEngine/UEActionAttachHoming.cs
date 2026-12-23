namespace UEEngine
{
	[UEActionTypeName(UEActionType.AttachHoming)]
	[UEDisplayName("武器回归手部")]
	public class UEActionAttachHoming : UEActionComponent
	{
		protected string mAttachName = "RightHand";

		protected string mAttachedNode = "HH_RightHandWeapon";

		protected string mAttachNode = "CC_Weapon";

		protected bool mCanChangeHanger;

		[UEDisplayName("挂件名称")]
		[UEPropertyShow(UEPropertyShowType.ReadOnly)]
		[UEEditorField(UEEditorFieldTypes.AttachHanger)]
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

		public UEActionAttachHoming()
			: base(UEActionType.AttachHoming)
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
					uEModel.ChangeAttacherHangPoint(AttachName, AttachedNode, AttachNode, ATTACH_FOLLOW_TYPE.FLOAT);
				}
			}
		}

		internal override bool CloneData(UEActionComponent clone)
		{
			if (!base.CloneData(clone))
			{
				return false;
			}
			AttachName = (clone as UEActionAttachHoming).AttachName;
			AttachedNode = (clone as UEActionAttachHoming).AttachedNode;
			AttachNode = (clone as UEActionAttachHoming).AttachNode;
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
