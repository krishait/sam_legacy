namespace UEEngine
{
	[UEActionDataTypeName(UEActionDataType.ActorEffect)]
	[UEDisplayName("角色特效")]
	public class UEActionRoleEffectData : UEActionData
	{
		private string mEffectName = string.Empty;

		private string mBindPoint = "default";

		private bool mDestroyByAction = true;

		private bool mAttachToActor = true;

		private EffectParam mEffectParam;

		[UEPropertyShow(UEPropertyShowType.ReadOnly)]
		[UEEditorField(UEEditorFieldTypes.NameOfObject)]
		[UEDisplayName("特效名字")]
		public string EffectName
		{
			get
			{
				return mEffectName;
			}
			set
			{
				mEffectName = value;
			}
		}

		[UEEditorField(UEEditorFieldTypes.BindPoint)]
		[UEDisplayName("角色绑点名")]
		[UEPropertyShow(UEPropertyShowType.ReadOnly)]
		public string BindPoint
		{
			get
			{
				return mBindPoint;
			}
			set
			{
				mBindPoint = value;
			}
		}

		[UEDisplayName("是否跟随动作条消失")]
		public bool DestroyByAction
		{
			get
			{
				return mDestroyByAction;
			}
			set
			{
				mDestroyByAction = value;
			}
		}

		[UEDisplayName("是否跟随角色")]
		public bool AttachToActor
		{
			get
			{
				return mAttachToActor;
			}
			set
			{
				mAttachToActor = value;
			}
		}

		public UEActionRoleEffectData()
			: base(UEActionType.ActorEffect)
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
			EffectName = EditSLBinary.LoadString(fs);
			BindPoint = EditSLBinary.LoadString(fs);
			DestroyByAction = fs.Reader.ReadBoolean();
			AttachToActor = fs.Reader.ReadBoolean();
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
			EditSLBinary.SaveString(fs, EffectName);
			EditSLBinary.SaveString(fs, BindPoint);
			fs.Writer.Write(DestroyByAction);
			fs.Writer.Write(AttachToActor);
			return true;
		}

		internal override bool CloneData(UEActionData clone)
		{
			if (!base.CloneData(clone))
			{
				return false;
			}
			EffectName = (clone as UEActionRoleEffectData).EffectName;
			BindPoint = (clone as UEActionRoleEffectData).BindPoint;
			DestroyByAction = (clone as UEActionRoleEffectData).DestroyByAction;
			AttachToActor = (clone as UEActionRoleEffectData).AttachToActor;
			return true;
		}
	}
}
