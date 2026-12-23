using System;
using System.Collections.Generic;

namespace UEEngine
{
	public abstract class UEAttackActionComponent : UEBaseComponent
	{
		public const string Format_MoveCount = "MoveCount: ";

		public const string Format_Version = "Version: ";

		protected int mVersion;

		protected UEAttackActionType _AttackType;

		protected UEAttackAction mAttackAct;

		protected AttackActionTriggerType mTriggerType;

		protected float mLocalTime;

		protected List<UEAttackActionEvent> mMoveList = new List<UEAttackActionEvent>();

		protected UEAttackActionMoveParam mMoveParam;

		protected Action<UEAttackActionComponent> mFinishCallback;

		protected UESoundParam _Sound;

		[UEEditorField(UEEditorFieldTypes.HasOneChild)]
		public UESoundParam Sound
		{
			get
			{
				return _Sound;
			}
			set
			{
				_Sound = value;
			}
		}

		internal UEAttackActionType AttackType
		{
			get
			{
				return _AttackType;
			}
		}

		internal Action<UEAttackActionComponent> FinishCallback
		{
			get
			{
				return mFinishCallback;
			}
			set
			{
				mFinishCallback = value;
			}
		}

		[UEEditorField(UEEditorFieldTypes.UnEditable)]
		public UEAttackAction AttackAction
		{
			get
			{
				return mAttackAct;
			}
			set
			{
				mAttackAct = value;
			}
		}

		internal AttackActionTriggerType TriggerType
		{
			get
			{
				return mTriggerType;
			}
			set
			{
				mTriggerType = value;
			}
		}

		internal UEEntity TargetEntity
		{
			get
			{
				if (mAttackAct == null)
				{
					return null;
				}
				return mAttackAct.GetTargetEntity();
			}
		}

		internal UEEntity EmitterEntity
		{
			get
			{
				if (mAttackAct == null)
				{
					return null;
				}
				return mAttackAct.GetEmitterEntity();
			}
		}

		internal float LocalTime
		{
			get
			{
				return mLocalTime;
			}
			set
			{
				mLocalTime = value;
			}
		}

		internal UEAttackActionParam Param
		{
			get
			{
				return mAttackAct.Param;
			}
		}

		public UEAttackActionComponent(UEAttackActionType type)
		{
			_AttackType = type;
			_Sound = new UESoundParam();
		}

		internal virtual void Reset()
		{
			base.Enable = false;
			mTriggerType = AttackActionTriggerType.None;
			mFinishCallback = null;
		}

		internal override void Start()
		{
			base.Start();
			Reset();
		}

		internal override void Update()
		{
			if (base.Enable)
			{
				CheckTrigger();
			}
		}

		internal override void OnDestroy()
		{
			base.OnDestroy();
			ClearEvent();
			Reset();
		}

		internal virtual void OnFinished()
		{
			mTriggerType = AttackActionTriggerType.Finish;
			if (mFinishCallback != null)
			{
				mFinishCallback(this);
				mFinishCallback = null;
			}
		}

		internal void ClearEvent()
		{
			for (int i = 0; i < mMoveList.Count; i++)
			{
				mMoveList[i].OnDestroy();
			}
			mMoveList.Clear();
		}

		internal bool IsPlaying()
		{
			return mTriggerType == AttackActionTriggerType.Action || mTriggerType == AttackActionTriggerType.Wait;
		}

		internal virtual bool CloneData(UEAttackActionComponent comp)
		{
			if (comp == null)
			{
				return false;
			}
			return _Sound.CloneData(comp._Sound);
		}

		internal virtual bool Save(UEBinaryFile fs)
		{
			if (fs == null)
			{
				return false;
			}
			_Sound.Save(fs);
			return true;
		}

		internal virtual bool Load(UEBinaryFile fs, uint version)
		{
			if (fs == null)
			{
				return false;
			}
			return _Sound.Load(fs, version);
		}

		internal virtual bool HasMissing()
		{
			return false;
		}

		internal virtual void BeginAction()
		{
			if (!IsPlaying())
			{
				base.Enable = true;
				mTriggerType = AttackActionTriggerType.Wait;
			}
		}

		internal virtual void CheckTrigger()
		{
			if (base.Enable && mTriggerType == AttackActionTriggerType.Wait)
			{
				mTriggerType = AttackActionTriggerType.Action;
				OnTrigger();
			}
		}

		internal virtual void OnTrigger()
		{
		}

		internal virtual void PreLoad()
		{
			if (_Sound != null)
			{
				_Sound.PreLoad();
			}
		}

		internal virtual void GetRes(HashSet<string> setRes)
		{
		}

		internal abstract void GetResAsset(HashSet<string> setRes);

		public static UEAttackActionComponent CreateAttackActionComp(UEAttackActionType type)
		{
			UEAttackActionComponent result = null;
			switch (type)
			{
			case UEAttackActionType.FlyEffect:
				result = new UEAttackFlyComponent();
				break;
			case UEAttackActionType.HitEffect:
				result = new UEAttackHitComponent();
				break;
			case UEAttackActionType.FlyBackEffect:
				result = new UEAttackFlyBackComponent();
				break;
			case UEAttackActionType.IronChainEffect:
				result = new UEAttackIronChainComponent();
				break;
			}
			return result;
		}
	}
}
