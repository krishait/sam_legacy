namespace UEEngine
{
	[UEActionDataTypeName(UEActionDataType.StartOpration)]
	[UEDisplayName("起始换武器")]
	public class UEActionStartOprationData : UEActionData
	{
		protected string mAttachName = "RightHand";

		protected string mAttachedNode = "HH_RightHandWeapon";

		protected string mAttachNode = "CC_Weapon";

		protected bool mCanChangeHanger;

		[UEEditorField(UEEditorFieldTypes.AttachHanger)]
		[UEPropertyShow(UEPropertyShowType.ReadOnly)]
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

		public UEActionStartOprationData()
			: base(UEActionType.StartOpration)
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
			AttachName = (clone as UEActionStartOprationData).AttachName;
			AttachedNode = (clone as UEActionStartOprationData).AttachedNode;
			AttachNode = (clone as UEActionStartOprationData).AttachNode;
			return true;
		}
	}
}
