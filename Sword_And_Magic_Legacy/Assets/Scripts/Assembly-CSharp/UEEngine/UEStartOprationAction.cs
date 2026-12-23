namespace UEEngine
{
	public class UEStartOprationAction : UEActionBase
	{
		protected bool mCanChangeHanger;

		public UEStartOprationAction()
			: base(UEActionType.StartOpration)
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
				UEActionStartOprationData data = GetData<UEActionStartOprationData>();
				if (uEModel == null || data == null)
				{
					UELogMan.LogError(string.Concat("ChangeAttacherHangPoint error: model: ", uEModel, " data: ", data));
				}
				else
				{
					uEModel.ChangeAttacherHangPoint(data.AttachName, data.AttachedNode, data.AttachNode);
				}
			}
		}
	}
}
