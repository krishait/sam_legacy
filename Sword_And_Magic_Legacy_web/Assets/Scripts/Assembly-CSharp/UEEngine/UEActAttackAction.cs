namespace UEEngine
{
	[UEActionTypeName(UEActionType.AttackAction)]
	[UEDisplayName("Att文件")]
	public class UEActAttackAction : UEActionComponent
	{
		public const string Format_AttackActionName = "AttackActionName: ";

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

		public UEActAttackAction()
			: base(UEActionType.AttackAction)
		{
		}

		internal override bool BeginAction()
		{
			if (!base.BeginAction())
			{
				return false;
			}
			if (!base.EntityAct.Param.showeffect)
			{
				base.Enable = false;
				return true;
			}
			long targetentityid = base.EntityAct.Param.targetentityid;
			if (targetentityid == 0)
			{
				base.Enable = false;
				return false;
			}
			UEAttackActionParam param = new UEAttackActionParam
			{
				HideRoleEffect = base.EntityAct.Param.hideroleeffect,
				EffectLv = base.EntityAct.Param.effectlv,
				CastEntityID = base.Entity.ID,
				TargetEntityID = targetentityid,
				AttName = AttackActionName,
				TargetPos = base.EntityAct.Param.targetPos,
				BeginTargetPos = base.EntityAct.BeginTargetPos,
				UsingBeginTargetPos = UsingBeginTargetPos,
				StayType = base.Entity.StayType,
				hidehiteffect = base.EntityAct.Param.hidehiteffect
			};
			UEAttackAction uEAttackAction = UEEngineRoot.UEAttackActionMan.AddAttackAction(param);
			return true;
		}

		internal override bool CloneData(UEActionComponent clone)
		{
			if (!base.CloneData(clone))
			{
				return false;
			}
			AttackActionName = (clone as UEActAttackAction).AttackActionName;
			UsingBeginTargetPos = (clone as UEActAttackAction).UsingBeginTargetPos;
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

		internal override void PreLoad(LOADPRIORITY priority = LOADPRIORITY.NORMAL, ASSET_STAY_TYPE staytype = ASSET_STAY_TYPE.USE_LIFE)
		{
			UEAttackActionParam param = new UEAttackActionParam
			{
				AttName = AttackActionName,
				StayType = staytype,
				Priority = priority
			};
			UEEngineRoot.UEAttackActionMan.PreLoad(param);
		}
	}
}
