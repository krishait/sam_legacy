namespace UEEngine
{
	public class UEAttachHomingAction : UEActionBase
	{
		protected bool mCanChangeHanger;

		public UEAttachHomingAction()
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
				UEModel uEModel = base.ActionBar.Owner as UEModel;
				UEActionAttachHomingData data = GetData<UEActionAttachHomingData>();
				if (uEModel != null && data != null)
				{
					uEModel.ChangeAttacherHangPoint(data.AttachName, data.AttachedNode, data.AttachNode, ATTACH_FOLLOW_TYPE.FLOAT);
				}
			}
		}
	}
}
