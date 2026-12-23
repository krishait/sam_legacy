using System;
using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	[UEAttackActionTypeName(UEAttackActionType.FlyEffect)]
	[UEDisplayName("飞行效果")]
	public class UEAttackFlyComponent : UEAttackActionComponent
	{
		public static Dictionary<string, string> AttackFlyTypeDic = new Dictionary<string, string>
		{
			{ "enumLinearMove", "直线飞行" },
			{ "enumAccMove", "加速飞行" },
			{ "enumCustomMeteoricMove", "流星雨飞行" }
		};

		public static Dictionary<string, string> AttackFlyTargetTypeDic = new Dictionary<string, string>
		{
			{ "EmitterToTarget", "自身到目标" },
			{ "TargetToEmitter", "目标到自身" }
		};

		public static Dictionary<string, string> AttackFlyUseTypeDic = new Dictionary<string, string>
		{
			{ "Self", "自身点" },
			{ "Scene", "场景点" }
		};

		public const string Format_EffectName = "EffectName: ";

		public const string Format_EmitterUseType = "EmitterUseType: ";

		public const string Format_EmitterBindPoint = "EmitterBindPoint: ";

		public const string Format_TargetUseType = "TargetUseType: ";

		public const string Format_TargetBindPoint = "TargetBindPoint: ";

		public const string Format_FlyType = "FlyType: ";

		public const string Format_FlyTargetType = "FlyTargetType: ";

		public const string Format_FlyCount = "FlyCount: ";

		public const string Format_FlyDelayTime = "FlyDelayTime: ";

		public const string Format_FlySpeed = "FlySpeed: ";

		public const string Format_FlyAcc = "FlyAcc: ";

		public const string Format_FlyMaxTime = "FlyMaxTime: ";

		protected string mEffectName = string.Empty;

		protected string mEmitterUseType = UEAttackFlyUseType.Self.ToString();

		protected string mEmitterBindPoint = "default";

		protected string mTargetUseType = UEAttackFlyUseType.Self.ToString();

		protected string mTargetBindPoint = "default";

		protected string mFlyType = UEMoveMode.enumLinearMove.ToString();

		protected string mFlyTargetType = UEAttackFlyTargetType.EmitterToTarget.ToString();

		protected int mFlyCount = 1;

		protected float mFlyDelayTime;

		protected float mfFlySpeed = 1f;

		protected float mFlyAcc;

		protected float mFlyMaxTime = 2f;

		[UEDisplayName("特效名字")]
		[UEEditorField(UEEditorFieldTypes.NameOfObject)]
		public string EffectName
		{
			get
			{
				return mEffectName;
			}
			set
			{
				mEffectName = value;
			}
		}

		[UEDisplayName("飞行数量")]
		public int FlyCount
		{
			get
			{
				return mFlyCount;
			}
			set
			{
				mFlyCount = value;
			}
		}

		[UEDisplayName("延迟时间(多个时用)(秒)")]
		public float FlyDelayTime
		{
			get
			{
				return mFlyDelayTime;
			}
			set
			{
				mFlyDelayTime = value;
			}
		}

		[UEDisplayName("飞行速度（米/秒）")]
		public float FlySpeed
		{
			get
			{
				return mfFlySpeed;
			}
			set
			{
				mfFlySpeed = value;
			}
		}

		[UEDisplayName("最大飞行时间（秒）")]
		public float FlyMaxTime
		{
			get
			{
				return mFlyMaxTime;
			}
			set
			{
				mFlyMaxTime = value;
			}
		}

		[UEDisplayName("自身点")]
		[UEEditorField(UEEditorFieldTypes.AttackFlyUseType)]
		public string EmitterUseType
		{
			get
			{
				return mEmitterUseType;
			}
			set
			{
				mEmitterUseType = value;
			}
		}

		[UEDisplayName("自身骨骼绑点名")]
		[UEEditorField(UEEditorFieldTypes.AttackEmitterBindPoint)]
		public string EmitterBindPoint
		{
			get
			{
				return mEmitterBindPoint;
			}
			set
			{
				mEmitterBindPoint = value;
			}
		}

		[UEDisplayName("目标点")]
		[UEEditorField(UEEditorFieldTypes.AttackFlyUseType)]
		public string TargetUseType
		{
			get
			{
				return mTargetUseType;
			}
			set
			{
				mTargetUseType = value;
			}
		}

		[UEDisplayName("目标骨骼绑点名")]
		[UEEditorField(UEEditorFieldTypes.AttackTargetBindPoint)]
		public string TargetBindPoint
		{
			get
			{
				return mTargetBindPoint;
			}
			set
			{
				mTargetBindPoint = value;
			}
		}

		[UEDisplayName("飞行曲线方式")]
		[UEEditorField(UEEditorFieldTypes.AttackFlyType)]
		public string FlyType
		{
			get
			{
				return mFlyType;
			}
			set
			{
				mFlyType = value;
			}
		}

		[UEDisplayName("飞行方式")]
		[UEEditorField(UEEditorFieldTypes.AttackFlyTargetType)]
		public string FlyTargetType
		{
			get
			{
				return mFlyTargetType;
			}
			set
			{
				mFlyTargetType = value;
			}
		}

		[UEDisplayName("飞行加速度（米/秒）")]
		public float FlyAcc
		{
			get
			{
				return mFlyAcc;
			}
			set
			{
				mFlyAcc = value;
			}
		}

		public UEAttackFlyComponent()
			: base(UEAttackActionType.FlyEffect)
		{
		}

		internal override void Update()
		{
			base.Update();
			if (!base.Enable || mMoveList.Count <= 0)
			{
				return;
			}
			bool flag = true;
			for (int i = 0; i < mMoveList.Count; i++)
			{
				mMoveList[i].TickMove(UEEngineRoot.RealTime.DeltaTime);
				if (!mMoveList[i].IsFinished())
				{
					flag = false;
				}
			}
			if (flag)
			{
				mMoveList.Clear();
				OnFinished();
			}
		}

		internal override void OnTrigger()
		{
			base.OnTrigger();
			if (FlyCount == 0)
			{
				OnFinished();
				return;
			}
			ClearEvent();
			for (int i = 0; i < FlyCount; i++)
			{
				FlyToTarget(i);
			}
		}

		internal override bool CloneData(UEAttackActionComponent comp)
		{
			if (!base.CloneData(comp))
			{
				return false;
			}
			UEAttackFlyComponent uEAttackFlyComponent = comp as UEAttackFlyComponent;
			if (uEAttackFlyComponent == null)
			{
				return false;
			}
			EffectName = uEAttackFlyComponent.EffectName;
			EmitterBindPoint = uEAttackFlyComponent.EmitterBindPoint;
			EmitterUseType = uEAttackFlyComponent.EmitterUseType;
			TargetBindPoint = uEAttackFlyComponent.TargetBindPoint;
			TargetUseType = uEAttackFlyComponent.TargetUseType;
			FlyType = uEAttackFlyComponent.FlyType;
			FlyTargetType = uEAttackFlyComponent.FlyTargetType;
			FlyCount = uEAttackFlyComponent.FlyCount;
			FlyDelayTime = uEAttackFlyComponent.FlyDelayTime;
			FlySpeed = uEAttackFlyComponent.FlySpeed;
			FlyAcc = uEAttackFlyComponent.FlyAcc;
			FlyMaxTime = uEAttackFlyComponent.FlyMaxTime;
			return true;
		}

		internal override bool Save(UEBinaryFile fs)
		{
			if (!base.Save(fs))
			{
				return false;
			}
			EditSLBinary.SaveString(fs, EffectName);
			EditSLBinary.SaveString(fs, EmitterBindPoint);
			EditSLBinary.SaveString(fs, EmitterUseType);
			EditSLBinary.SaveString(fs, TargetBindPoint);
			EditSLBinary.SaveString(fs, TargetUseType);
			EditSLBinary.SaveString(fs, FlyType);
			EditSLBinary.SaveString(fs, FlyTargetType);
			fs.Writer.Write(FlyCount);
			fs.Writer.Write(FlyDelayTime);
			fs.Writer.Write(FlySpeed);
			fs.Writer.Write(FlyAcc);
			fs.Writer.Write(FlyMaxTime);
			return true;
		}

		internal override bool Load(UEBinaryFile fs, uint version)
		{
			if (!base.Load(fs, version))
			{
				return false;
			}
			EffectName = EditSLBinary.LoadString(fs);
			EmitterBindPoint = EditSLBinary.LoadString(fs);
			EmitterUseType = EditSLBinary.LoadString(fs);
			TargetBindPoint = EditSLBinary.LoadString(fs);
			TargetUseType = EditSLBinary.LoadString(fs);
			FlyType = EditSLBinary.LoadString(fs);
			FlyTargetType = EditSLBinary.LoadString(fs);
			FlyCount = fs.Reader.ReadInt32();
			FlyDelayTime = fs.Reader.ReadSingle();
			FlySpeed = fs.Reader.ReadSingle();
			FlyAcc = fs.Reader.ReadSingle();
			FlyMaxTime = fs.Reader.ReadSingle();
			return true;
		}

		internal override void PreLoad()
		{
			base.PreLoad();
			UEEngineRoot.EffectMan.PreCacheEffect(mEffectName, base.Param.Priority, base.Param.StayType);
		}

		internal override void GetResAsset(HashSet<string> setRes)
		{
			if (mEffectName != string.Empty)
			{
				setRes.Add(mEffectName);
			}
		}

		internal override bool HasMissing()
		{
			return string.IsNullOrEmpty(mEffectName);
		}

		protected void FlyToTarget(int index)
		{
			long num = 0L;
			long num2 = 0L;
			if (base.AttackAction == null)
			{
				return;
			}
			UEMoveMode mode = (UEMoveMode)Enum.Parse(typeof(UEMoveMode), mFlyType);
			UEAttackActionEvent uEAttackActionEvent = new UEAttackActionEvent(this, mode);
			string text = EmitterUseType;
			string text2 = TargetUseType;
			if (mFlyTargetType == Enum.GetName(typeof(UEAttackFlyTargetType), UEAttackFlyTargetType.EmitterToTarget))
			{
				num = base.Param.CastEntityID;
				num2 = base.Param.TargetEntityID;
				uEAttackActionEvent.CasterBindPoint = EmitterBindPoint;
				uEAttackActionEvent.TargetBindPoint = TargetBindPoint;
			}
			else
			{
				num2 = base.Param.CastEntityID;
				num = base.Param.TargetEntityID;
				text = TargetUseType;
				text2 = EmitterUseType;
				uEAttackActionEvent.CasterBindPoint = TargetBindPoint;
				uEAttackActionEvent.TargetBindPoint = EmitterBindPoint;
			}
			uEAttackActionEvent.Priority = base.Param.Priority;
			uEAttackActionEvent.StayType = base.Param.StayType;
			uEAttackActionEvent.EffectName = EffectName;
			if (text == UEAttackFlyUseType.Self.ToString())
			{
				uEAttackActionEvent.CasterID = num;
			}
			else
			{
				Vector3 vPos = Vector3.zero;
				if (UEAttackActionEvent.GetPositionByID(num, ref vPos, vPos))
				{
					uEAttackActionEvent.CasterPos = vPos;
				}
			}
			if (text2 == UEAttackFlyUseType.Self.ToString())
			{
				uEAttackActionEvent.TargetID = num2;
			}
			else
			{
				uEAttackActionEvent.TargetPos = base.Param.TargetPos;
			}
			uEAttackActionEvent.DelayTime = (float)index * FlyDelayTime;
			uEAttackActionEvent.SetFlySpeed(FlySpeed, FlyAcc);
			uEAttackActionEvent.MaxFlyTime = FlyMaxTime;
			uEAttackActionEvent.SoundParam = _Sound;
			uEAttackActionEvent.EffectLv = base.Param.EffectLv;
			mMoveList.Add(uEAttackActionEvent);
		}
	}
}
