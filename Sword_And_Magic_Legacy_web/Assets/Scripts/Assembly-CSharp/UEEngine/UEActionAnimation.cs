namespace UEEngine
{
	[UEActionTypeName(UEActionType.AnimationQueue)]
	[UEDisplayName("角色动作")]
	public class UEActionAnimation : UEActionComponent
	{
		public const string Format_AnimName = "ActionAnimName: ";

		public const string Format_AnimTime = "ActionAnimTime: ";

		protected string mAnim1 = string.Empty;

		protected float mAnimTime;

		protected bool mDynTime;

		protected bool mIsLoop;

		[UEPropertyShow(UEPropertyShowType.ReadOnly)]
		[UEEditorField(UEEditorFieldTypes.ActionAnimation)]
		[UEDisplayName("动作名")]
		public string Animation
		{
			get
			{
				return mAnim1;
			}
			set
			{
				mAnim1 = value;
				SetAnimName();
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
				SetAnimName();
			}
		}

		public UEActionAnimation()
			: base(UEActionType.AnimationQueue)
		{
		}

		internal override bool BeginAction()
		{
			base.BeginAction();
			PlayAnim();
			return true;
		}

		internal bool SynchronousMotion()
		{
			if (string.IsNullOrEmpty(Animation) || Animation == "null" || !mTriggered)
			{
				return false;
			}
			float num = mAnimTime - (base.LocalTime - base.TriggerTime);
			if (num < 0f)
			{
				num = 0f;
			}
			if (num == 0f && !base.EntityAct.IsLoop)
			{
				return false;
			}
			UEAnimationParam param = new UEAnimationParam(Animation);
			if (base.EntityAct.Param.playSpeed > 0f)
			{
				param.PlaySpeed = base.EntityAct.Param.playSpeed;
			}
			else if (base.EntityAct.Percent > 0f && !base.EntityAct.IsLoop)
			{
				param.PlayTime = num * base.EntityAct.Percent;
			}
			if (num > 0f && mAnimTime > 0f && !base.EntityAct.IsLoop)
			{
				param.Cliptime = num / mAnimTime;
			}
			param.IsLoop = base.EntityAct.IsLoop;
			UEEntityAnimationComponent component = base.Entity.GetComponent<UEEntityAnimationComponent>();
			if (component == null)
			{
				UELogMan.LogError("cant find animcomp");
				return false;
			}
			return component.SynchronousMotion(param);
		}

		private void PlayAnim()
		{
			if (string.IsNullOrEmpty(Animation) && !(Animation == "null"))
			{
				return;
			}
			UEActorEntity uEActorEntity = base.Entity as UEActorEntity;
			if (uEActorEntity != null)
			{
				UEAnimationParam param = new UEAnimationParam(Animation);
				if (base.EntityAct.Param.playSpeed > 0f)
				{
					param.PlaySpeed = base.EntityAct.Param.playSpeed;
				}
				else if (base.EntityAct.Percent > 0f)
				{
					param.PlayTime = mAnimTime * base.EntityAct.Percent;
				}
				param.Cliptime = base.EntityAct.Param.clipTime;
				param.IsLoop = base.EntityAct.IsLoop;
				uEActorEntity.PlayActionAnimation(param);
				base.Enable = true;
			}
		}

		internal override void OnDestroy()
		{
			base.OnDestroy();
			base.EntityAct.StopAnim(mAnim1);
		}

		internal override bool CloneData(UEActionComponent clone)
		{
			if (!base.CloneData(clone))
			{
				return false;
			}
			Animation = (clone as UEActionAnimation).Animation;
			AnimTime = (clone as UEActionAnimation).AnimTime;
			return true;
		}

		internal override bool HasMissing()
		{
			return string.IsNullOrEmpty(Animation);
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

		protected void SetAnimName()
		{
			if (UEEngineRoot.IsEditor && !string.IsNullOrEmpty(Animation) && !(Animation == "null"))
			{
				float animTimeByAnimName = base.EntityAct.GetAnimTimeByAnimName(Animation);
				if (animTimeByAnimName > 0f)
				{
					mAnimTime = animTimeByAnimName;
				}
				mIsLoop = base.EntityAct.IsAnimLoopOfAnimName(Animation);
				if (mDynTime)
				{
					base.EntityAct.SetLifeTimeByAnimName(animTimeByAnimName);
				}
			}
		}
	}
}
