using System.Collections.Generic;

namespace UEEngine
{
	public abstract class UEActionComponent : UEBaseComponent
	{
		public const string Format_TriggerTime = "TriggerTime: ";

		protected float _TriggerTime;

		protected float _CurrTime;

		internal bool mTriggered;

		protected UEActionType _ActionType;

		protected UEEntityAction mEntityAct;

		[UEDisplayName("触发时间点")]
		[UEPropertyShow(UEPropertyShowType.ActionTimeSlider)]
		public float TriggerTime
		{
			get
			{
				return _TriggerTime;
			}
			set
			{
				_TriggerTime = value;
			}
		}

		internal float LocalTime
		{
			get
			{
				return _CurrTime;
			}
			set
			{
				_CurrTime = value;
			}
		}

		[UEEditorField(UEEditorFieldTypes.UnEditable)]
		public UEEntityAction EntityAct
		{
			get
			{
				return mEntityAct;
			}
			set
			{
				mEntityAct = value;
			}
		}

		public UEEntity Entity
		{
			get
			{
				return mEntityAct.Entity;
			}
		}

		internal UEActionType ActionType
		{
			get
			{
				return _ActionType;
			}
		}

		public UEActionComponent(UEActionType type)
		{
			_ActionType = type;
		}

		internal override void Start()
		{
			base.Start();
			if (EntityAct.Percent > 0f)
			{
				_TriggerTime *= EntityAct.Percent;
			}
		}

		internal override void OnDestroy()
		{
			base.OnDestroy();
			mTriggered = false;
			base.Enable = false;
			_CurrTime = 0f;
		}

		internal override void Update()
		{
			base.Update();
			if (base.Enable)
			{
				CheckTrigger();
			}
		}

		internal void CheckTrigger()
		{
			if (!(LocalTime < TriggerTime) && !mTriggered)
			{
				base.Enable = true;
				mTriggered = true;
				BeginAction();
			}
		}

		internal virtual void ChangeHanger()
		{
		}

		internal virtual bool CloneData(UEActionComponent clone)
		{
			TriggerTime = clone.TriggerTime;
			return true;
		}

		internal virtual bool BeginAction()
		{
			if (!CanPlay())
			{
				return false;
			}
			return true;
		}

		internal virtual void PreLoad(LOADPRIORITY priority = LOADPRIORITY.NORMAL, ASSET_STAY_TYPE staytype = ASSET_STAY_TYPE.USE_LIFE)
		{
		}

		internal virtual void GetRes(HashSet<string> setRes)
		{
		}

		internal virtual void GetResAsset(HashSet<string> setRes)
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

		internal virtual bool CanPlay()
		{
			if (Entity == null || !Entity.IsLoaded())
			{
				return false;
			}
			return Entity.Visible;
		}

		internal virtual bool HasMissing()
		{
			return false;
		}

		public static UEActionComponent CreateActionComp(UEActionType type)
		{
			UEActionComponent result = null;
			switch (type)
			{
			case UEActionType.SceneEffect:
				result = new UEActionSceneEffect();
				break;
			case UEActionType.ActorEffect:
				result = new UEActionRoleEffect();
				break;
			case UEActionType.ActionSound:
				result = new UEActionSoundComp();
				break;
			case UEActionType.AnimationQueue:
				result = new UEActionAnimation();
				break;
			case UEActionType.StartOpration:
				result = new UEActionStartOpration();
				break;
			case UEActionType.CameraShake:
				result = new UEActionCameraShake();
				break;
			case UEActionType.AttackAction:
				result = new UEActAttackAction();
				break;
			case UEActionType.AttachVisible:
				result = new UEActionAttachHide();
				break;
			case UEActionType.CameraCurve:
				result = new UEActionCameraAnimation();
				break;
			case UEActionType.AttachSurround:
				result = new UEActionAttachSurround();
				break;
			case UEActionType.AttachHoming:
				result = new UEActionAttachHoming();
				break;
			}
			return result;
		}
	}
}
