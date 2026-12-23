namespace UEEngine
{
	[UEDisplayName("Att文件")]
	[UEActionDataTypeName(UEActionDataType.AttackAction)]
	public class UEActionAttackActionData : UEActionData
	{
		private string mAttackActionName = string.Empty;

		private bool mUsingBeginTargetPos;

		[UEEditorField(UEEditorFieldTypes.NameOfObject)]
		[UEDisplayName("att文件名")]
		public string AttackActionName
		{
			get
			{
				return mAttackActionName;
			}
			set
			{
				mAttackActionName = value;
			}
		}

		[UEDisplayName("是否使用开始时目标位置")]
		public bool UsingBeginTargetPos
		{
			get
			{
				return mUsingBeginTargetPos;
			}
			set
			{
				mUsingBeginTargetPos = value;
			}
		}

		public UEActionAttackActionData()
			: base(UEActionType.AttackAction)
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
			AttackActionName = EditSLBinary.LoadString(fs);
			if (version > 8)
			{
				UsingBeginTargetPos = fs.Reader.ReadBoolean();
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
			EditSLBinary.SaveString(fs, AttackActionName);
			fs.Writer.Write(UsingBeginTargetPos);
			return true;
		}

		internal override bool CloneData(UEActionData clone)
		{
			if (!base.CloneData(clone))
			{
				return false;
			}
			AttackActionName = (clone as UEActionAttackActionData).AttackActionName;
			UsingBeginTargetPos = (clone as UEActionAttackActionData).UsingBeginTargetPos;
			return true;
		}
	}
}
