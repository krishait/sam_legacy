namespace UEEngine
{
	public abstract class UEActionData
	{
		protected float mTriggerTime;

		protected UEActionType mActionType;

		[UEPropertyShow(UEPropertyShowType.ActionTimeSlider)]
		[UEDisplayName("触发时间点")]
		public float TriggerTime
		{
			get
			{
				return mTriggerTime;
			}
			set
			{
				mTriggerTime = value;
			}
		}

		[UEEditorField(UEEditorFieldTypes.UnEditable)]
		public UEEntityActionData EntityActionData { get; set; }

		internal UEActionType ActionType
		{
			get
			{
				return mActionType;
			}
		}

		public UEActionData(UEActionType type)
		{
			mActionType = type;
		}

		internal virtual void Release()
		{
		}

		public virtual bool Load(UEBinaryFile fs, uint version)
		{
			if (fs == null || fs.Reader == null)
			{
				return false;
			}
			if (version == 11)
			{
				int num = fs.Reader.ReadInt32();
				TriggerTime = UEMathUtil.ConvertToFloat(num);
			}
			else
			{
				TriggerTime = fs.Reader.ReadSingle();
			}
			return true;
		}

		public virtual bool Save(UEBinaryFile fs)
		{
			if (fs == null || fs.Writer == null)
			{
				return false;
			}
			fs.Writer.Write(TriggerTime);
			return true;
		}

		internal virtual bool CloneData(UEActionData src)
		{
			TriggerTime = src.TriggerTime;
			return true;
		}

		public static UEActionData CreateActionData(UEActionType type)
		{
			UEActionData result = null;
			switch (type)
			{
			case UEActionType.SceneEffect:
				result = new UEActionSceneEffectData();
				break;
			case UEActionType.ActorEffect:
				result = new UEActionRoleEffectData();
				break;
			case UEActionType.ActionSound:
				result = new UEActionSoundCompData();
				break;
			case UEActionType.AnimationQueue:
				result = new UEActionAnimationData();
				break;
			case UEActionType.StartOpration:
				result = new UEActionStartOprationData();
				break;
			case UEActionType.CameraShake:
				result = new UEActionCameraShakeData();
				break;
			case UEActionType.AttackAction:
				result = new UEActionAttackActionData();
				break;
			case UEActionType.AttachVisible:
				result = new UEActionAttachHideData();
				break;
			case UEActionType.AttachSurround:
				result = new UEActionAttachSurroundData();
				break;
			case UEActionType.AttachHoming:
				result = new UEActionAttachHomingData();
				break;
			}
			return result;
		}
	}
}
