namespace UEEngine
{
	public class UEAttachSurroundAction : UEActionBase
	{
		protected bool mCanChangeHanger;

		public UEAttachSurroundAction()
			: base(UEActionType.AttachSurround)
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
				UEActionAttachSurroundData data = GetData<UEActionAttachSurroundData>();
				if (uEModel != null && data != null)
				{
					uEModel.ChangeAttacherHangPoint(data.AttachName, "CC_Stand", data.AttachNode, ATTACH_FOLLOW_TYPE.SURROUND);
				}
			}
		}
	}
}
