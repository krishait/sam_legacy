using System.Collections.Generic;

namespace UEEngine
{
	public abstract class UEActionBase
	{
		protected float mCurrTime;

		internal bool mTriggered;

		protected UEActionType mActionType;

		protected UELogicActionBar mActionBar;

		[UEEditorField(UEEditorFieldTypes.HasOneChild)]
		public UEActionData ActionData { get; set; }

		internal bool Enable { get; set; }

		internal float PlayTriggerTime { get; set; }

		internal float LocalTime
		{
			get
			{
				return mCurrTime;
			}
			set
			{
				mCurrTime = value;
			}
		}

		[UEEditorField(UEEditorFieldTypes.UnEditable)]
		public UELogicActionBar ActionBar
		{
			get
			{
				return mActionBar;
			}
			set
			{
				mActionBar = value;
			}
		}

		public UEEntity Entity
		{
			get
			{
				if (mActionBar == null)
				{
					return null;
				}
				return mActionBar.Entity;
			}
		}

		public UEActionBase(UEActionType type)
		{
			mActionType = type;
		}

		public void CreateActionData()
		{
			UEActionData data = UEActionData.CreateActionData(mActionType);
			SetData(data);
		}

		internal T GetData<T>() where T : UEActionData
		{
			return ActionData as T;
		}

		internal virtual void SetData(UEActionData data)
		{
			ActionData = data;
		}

		internal virtual void Start()
		{
			PlayTriggerTime = ActionData.TriggerTime;
			if (ActionBar.Percent > 0f)
			{
				PlayTriggerTime *= ActionBar.Percent;
			}
		}

		internal virtual bool BeginAction()
		{
			if (!CanPlay())
			{
				return false;
			}
			return true;
		}

		internal virtual void OnDestroy()
		{
			ActionData = null;
			mActionBar = null;
			mTriggered = false;
			Enable = false;
			mCurrTime = 0f;
		}

		internal virtual void Update()
		{
			if (Enable)
			{
				CheckTrigger();
			}
		}

		internal void CheckTrigger()
		{
			if (!(LocalTime < PlayTriggerTime) && !mTriggered)
			{
				Enable = true;
				mTriggered = true;
				BeginAction();
			}
		}

		internal virtual void ChangeHanger()
		{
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

		public static UEActionBase CreateActionBase(UEActionType type)
		{
			UEActionBase result = null;
			switch (type)
			{
			case UEActionType.SceneEffect:
				result = new UESceneEffectAction();
				break;
			case UEActionType.ActorEffect:
				result = new UERoleEffectAction();
				break;
			case UEActionType.ActionSound:
				result = new UESoundCompAction();
				break;
			case UEActionType.AnimationQueue:
				result = new UEAnimationAction();
				break;
			case UEActionType.StartOpration:
				result = new UEStartOprationAction();
				break;
			case UEActionType.CameraShake:
				result = new UECameraShakeAction();
				break;
			case UEActionType.AttackAction:
				result = new UEAttAction();
				break;
			case UEActionType.AttachVisible:
				result = new UEAttachHideAction();
				break;
			case UEActionType.AttachSurround:
				result = new UEAttachSurroundAction();
				break;
			case UEActionType.AttachHoming:
				result = new UEAttachHomingAction();
				break;
			}
			return result;
		}
	}
}
