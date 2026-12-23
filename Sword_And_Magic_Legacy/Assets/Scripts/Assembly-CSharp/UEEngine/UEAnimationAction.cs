namespace UEEngine
{
	public class UEAnimationAction : UEActionBase
	{
		public UEAnimationAction()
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
			UEActionAnimationData data = GetData<UEActionAnimationData>();
			if (data == null || string.IsNullOrEmpty(data.Animation) || data.Animation == "null" || !mTriggered)
			{
				return false;
			}
			float num = data.AnimTime - (base.LocalTime - base.PlayTriggerTime);
			if (num < 0f)
			{
				num = 0f;
			}
			if (num == 0f && !base.ActionBar.IsLoop())
			{
				return false;
			}
			UEAnimationParam param = new UEAnimationParam(data.Animation);
			if (base.ActionBar.Param.playSpeed > 0f)
			{
				param.PlaySpeed = base.ActionBar.Param.playSpeed;
			}
			else if (base.ActionBar.Percent > 0f && !base.ActionBar.IsLoop())
			{
				param.PlayTime = num * base.ActionBar.Percent;
			}
			if (num > 0f && data.AnimTime > 0f && !base.ActionBar.IsLoop())
			{
				param.Cliptime = num / data.AnimTime;
			}
			param.IsLoop = base.ActionBar.IsLoop();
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
			UEActionAnimationData data = GetData<UEActionAnimationData>();
			if (data == null || (string.IsNullOrEmpty(data.Animation) && !(data.Animation == "null")))
			{
				return;
			}
			UEActorEntity uEActorEntity = base.Entity as UEActorEntity;
			if (uEActorEntity != null)
			{
				UEAnimationParam param = new UEAnimationParam(data.Animation);
				if (base.ActionBar.Param.playSpeed > 0f)
				{
					param.PlaySpeed = base.ActionBar.Param.playSpeed;
				}
				else if (base.ActionBar.Percent > 0f)
				{
					param.PlayTime = data.AnimTime * base.ActionBar.Percent;
				}
				param.Cliptime = base.ActionBar.Param.clipTime;
				param.IsLoop = base.ActionBar.IsLoop();
				uEActorEntity.PlayActionAnimation(param);
				base.Enable = true;
			}
		}

		internal override void OnDestroy()
		{
			base.OnDestroy();
			UEActionAnimationData data = GetData<UEActionAnimationData>();
			if (data != null)
			{
				base.ActionBar.StopAnim(data.Animation);
			}
		}

		internal override bool HasMissing()
		{
			UEActionAnimationData data = GetData<UEActionAnimationData>();
			if (data == null)
			{
				return false;
			}
			return string.IsNullOrEmpty(data.Animation);
		}

		protected void SetAnimName()
		{
			if (!UEEngineRoot.IsEditor)
			{
				return;
			}
			UEActionAnimationData data = GetData<UEActionAnimationData>();
			if (data != null && !string.IsNullOrEmpty(data.Animation) && !(data.Animation == "null"))
			{
				float animTimeByAnimName = base.ActionBar.GetAnimTimeByAnimName(data.Animation);
				if (animTimeByAnimName > 0f)
				{
					data.AnimTime = animTimeByAnimName;
				}
				data.IsLoop = base.ActionBar.IsAnimLoopOfAnimName(data.Animation).ToString();
				if (data.DynTime)
				{
					base.ActionBar.SetLifeTimeByAnimName(animTimeByAnimName);
				}
			}
		}
	}
}
