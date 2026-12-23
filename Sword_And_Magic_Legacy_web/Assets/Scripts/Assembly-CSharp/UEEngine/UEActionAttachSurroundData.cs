namespace UEEngine
{
	[UEActionDataTypeName(UEActionDataType.AttachSurround)]
	[UEDisplayName("武器环绕")]
	public class UEActionAttachSurroundData : UEActionData
	{
		protected string mAttachName = "RightHand";

		protected string mAttachedNode = "HH_FuKong004";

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

		public UEActionAttachSurroundData()
			: base(UEActionType.AttachSurround)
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

		internal override bool CloneData(UEActionData clone)
		{
			if (!base.CloneData(clone))
			{
				return false;
			}
			AttachName = (clone as UEActionAttachSurroundData).AttachName;
			AttachedNode = (clone as UEActionAttachSurroundData).AttachedNode;
			AttachNode = (clone as UEActionAttachSurroundData).AttachNode;
			return true;
		}
	}
}
