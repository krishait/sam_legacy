namespace UEEngine
{
	public class UEAttachHideAction : UEActionBase
	{
		public UEAttachHideAction()
			: base(UEActionType.AttachVisible)
		{
		}

		internal override bool BeginAction()
		{
			base.BeginAction();
			UEModel model = GetModel();
			UEActionAttachHideData data = GetData<UEActionAttachHideData>();
			if (model == null || data == null)
			{
				return false;
			}
			model.SetVisibleWithEntity(!data.Hide);
			base.Enable = false;
			return true;
		}

		internal override void OnDestroy()
		{
			base.OnDestroy();
			UEModel model = GetModel();
			UEActionAttachHideData data = GetData<UEActionAttachHideData>();
			if (model != null && data != null && data.Recover)
			{
				model.SetVisibleWithEntity(data.Hide);
			}
		}

		protected UEModel GetModel()
		{
			UEActorEntity uEActorEntity = base.Entity as UEActorEntity;
			if (uEActorEntity == null)
			{
				return null;
			}
			return uEActorEntity.Model;
		}
	}
}
