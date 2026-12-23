using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	[UEDisplayName("链条效果")]
	[UEAttackActionTypeName(UEAttackActionType.IronChainEffect)]
	public class UEAttackIronChainComponent : UEAttackActionComponent
	{
		public const string Format_EffectName = "EffectName: ";

		public const string Format_EmitterBindPoint = "EmitterBindPoint: ";

		public const string Format_TargetBindPoint = "TargetBindPoint: ";

		public const string Format_AttachToActor = "AttachToActor: ";

		public const string Format_FlyDelayTime = "FlyDelayTime: ";

		public const string Format_MaxHitTime = "MaxHitTime: ";

		protected string mEffectName = string.Empty;

		protected string mLightEffectName = string.Empty;

		protected string mEmitterBindPoint = "default";

		protected string mTargetBindPoint = "default";

		protected float mMaxHitTime;

		protected float _IronStartWidth = 0.2f;

		protected float _IronEndWidth = 0.2f;

		protected float _IronSetpLength = 1f;

		protected float _MoveTime = 0.4f;

		protected UEIronChain _IronChain;

		protected UELightningChain _LightChain;

		protected Transform _TargetTr;

		protected Transform _EmitterTr;

		protected UEChainParam mParam;

		private float irontime;

		private float lighttime;

		[UEDisplayName("链条材质的路径名")]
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

		[UEDisplayName("闪电链材质的路径名")]
		[UEEditorField(UEEditorFieldTypes.NameOfObject)]
		public string LightEffectName
		{
			get
			{
				return mLightEffectName;
			}
			set
			{
				mLightEffectName = value;
			}
		}

		[UEDisplayName("开始端宽度(米)")]
		public float IronStartWidth
		{
			get
			{
				return _IronStartWidth;
			}
			set
			{
				if (!(value <= 0f))
				{
					_IronStartWidth = value;
					UpdateIronChain();
				}
			}
		}

		[UEDisplayName("结尾端宽度(米)")]
		public float IronEndWidth
		{
			get
			{
				return _IronEndWidth;
			}
			set
			{
				if (!(value <= 0f))
				{
					_IronEndWidth = value;
					UpdateIronChain();
				}
			}
		}

		[UEDisplayName("贴图分段系数(距离/系数是分段数)")]
		public float IronSetpLength
		{
			get
			{
				return _IronSetpLength;
			}
			set
			{
				if (!(value <= 0f))
				{
					_IronSetpLength = value;
					UpdateIronChain();
				}
			}
		}

		[UEDisplayName("目标绑点")]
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

		[UEEditorField(UEEditorFieldTypes.AttackTargetBindPoint)]
		[UEDisplayName("开始绑点")]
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

		[UEDisplayName("最大持续时间(秒)")]
		public float MaxHitTime
		{
			get
			{
				return mMaxHitTime;
			}
			set
			{
				mMaxHitTime = value;
			}
		}

		[UEDisplayName("移动时间(秒)")]
		public float MoveTime
		{
			get
			{
				return _MoveTime;
			}
			set
			{
				_MoveTime = value;
				UpdateIronChain();
			}
		}

		public UEAttackIronChainComponent()
			: base(UEAttackActionType.IronChainEffect)
		{
			mParam = default(UEChainParam);
		}

		internal override void BeginAction()
		{
			if (!IsPlaying())
			{
				base.Enable = true;
				Trigger();
			}
		}

		internal override void Update()
		{
			base.Update();
			if (!base.Enable || mTriggerType != AttackActionTriggerType.Action)
			{
				return;
			}
			if (null == _TargetTr || null == _EmitterTr)
			{
				OnFinished();
				return;
			}
			if (null != _IronChain && null != _LightChain)
			{
				mParam.StartPos = _EmitterTr.transform.position;
				mParam.EndPos = _TargetTr.transform.position;
				_IronChain.UpdateInfo(mParam);
				_LightChain.UpdateInfo(mParam);
			}
			if (MaxHitTime != 0f && UEEngineRoot.RealTime.RealTime - mLocalTime >= MaxHitTime)
			{
				OnFinished();
			}
		}

		internal override void CheckTrigger()
		{
			if (mTriggerType == AttackActionTriggerType.Wait)
			{
				Trigger();
			}
		}

		internal override void OnTrigger()
		{
			base.OnTrigger();
			UEActorEntity uEActorEntity = base.TargetEntity as UEActorEntity;
			UEActorEntity uEActorEntity2 = base.EmitterEntity as UEActorEntity;
			if (uEActorEntity == null || uEActorEntity2 == null)
			{
				OnFinished();
				return;
			}
			_TargetTr = UEAttackActionEvent.GetTransformByID(uEActorEntity.ID, uEActorEntity2.ID, TargetBindPoint);
			if (null == _TargetTr)
			{
				_TargetTr = uEActorEntity.GetModelTransform(TargetBindPoint);
			}
			_EmitterTr = uEActorEntity2.GetModelTransform(EmitterBindPoint);
			if (null == _TargetTr || null == _EmitterTr)
			{
				OnFinished();
				return;
			}
			mParam.StartPos = _EmitterTr.position;
			mParam.EndPos = _TargetTr.position;
			if (_IronChain == null)
			{
				GameObject gameObject = UEGameObjectUtil.NewGameObject("IronObj");
				_IronChain = gameObject.AddComponent<UEIronChain>();
				_IronChain.Begin(mParam);
			}
			if (null == _LightChain)
			{
				GameObject gameObject2 = UEGameObjectUtil.NewGameObject("LightObj");
				_LightChain = gameObject2.AddComponent<UELightningChain>();
				_LightChain.Begin(mParam);
			}
			irontime = Time.realtimeSinceStartup;
			if (!string.IsNullOrEmpty(EffectName))
			{
				UEEngineRoot.ResMgr.GetAsset(EffectName, OnLoadMaterial, base.Param.Priority, base.Param.StayType);
			}
			lighttime = Time.realtimeSinceStartup;
			if (!string.IsNullOrEmpty(LightEffectName))
			{
				UEEngineRoot.ResMgr.GetAsset(LightEffectName, OnLoadLightChainMaterial, base.Param.Priority, base.Param.StayType);
			}
		}

		private void OnLoadMaterial(string name, object obj)
		{
			if (null == _IronChain)
			{
				OnFinished();
				return;
			}
			Material mat = obj as Material;
			if (mat == null)
			{
				Shader s = UEMacroConf.GetShader("UE/Effect/Effect_blend_uvAni") ?? Shader.Find("UE/Effect/Effect_blend_uvAni") ?? Shader.Find("UE/Effect/Effect_blend");
				if (s != null)
				{
					mat = new Material(s);
				}
			}
			if (mat != null)
			{
				_IronChain.SetMaterial(mat);
			}
			else
			{
				OnFinished();
			}
		}

		private void OnLoadLightChainMaterial(string name, object obj)
		{
			if (null != _LightChain)
			{
				Material mat = obj as Material;
				if (mat == null)
				{
					Shader s = UEMacroConf.GetShader("UE/Effect/Effect_blend") ?? Shader.Find("UE/Effect/Effect_blend");
					if (s != null)
					{
						mat = new Material(s);
					}
				}
				if (mat != null)
				{
					_LightChain.SetMaterial(mat);
				}
			}
		}

		internal override bool CloneData(UEAttackActionComponent comp)
		{
			if (!base.CloneData(comp))
			{
				return false;
			}
			UEAttackIronChainComponent uEAttackIronChainComponent = comp as UEAttackIronChainComponent;
			if (uEAttackIronChainComponent == null)
			{
				return false;
			}
			EffectName = uEAttackIronChainComponent.EffectName;
			LightEffectName = uEAttackIronChainComponent.LightEffectName;
			IronStartWidth = uEAttackIronChainComponent.IronStartWidth;
			IronEndWidth = uEAttackIronChainComponent.IronEndWidth;
			IronSetpLength = uEAttackIronChainComponent.IronSetpLength;
			EmitterBindPoint = uEAttackIronChainComponent.EmitterBindPoint;
			TargetBindPoint = uEAttackIronChainComponent.TargetBindPoint;
			MaxHitTime = uEAttackIronChainComponent.MaxHitTime;
			MoveTime = uEAttackIronChainComponent.MoveTime;
			mParam.StartWidth = IronStartWidth;
			mParam.EndWidth = IronEndWidth;
			mParam.SetpLength = IronSetpLength;
			mParam.MoveTime = MoveTime;
			return true;
		}

		internal override bool Save(UEBinaryFile fs)
		{
			if (!base.Save(fs))
			{
				return false;
			}
			EditSLBinary.SaveString(fs, EffectName);
			EditSLBinary.SaveString(fs, LightEffectName);
			fs.Writer.Write(IronStartWidth);
			fs.Writer.Write(IronEndWidth);
			fs.Writer.Write(IronSetpLength);
			EditSLBinary.SaveString(fs, EmitterBindPoint);
			EditSLBinary.SaveString(fs, TargetBindPoint);
			fs.Writer.Write(MaxHitTime);
			fs.Writer.Write(_MoveTime);
			return true;
		}

		internal override bool Load(UEBinaryFile fs, uint version)
		{
			if (!base.Load(fs, version))
			{
				return false;
			}
			EffectName = EditSLBinary.LoadString(fs);
			LightEffectName = EditSLBinary.LoadString(fs);
			IronStartWidth = fs.Reader.ReadSingle();
			IronEndWidth = fs.Reader.ReadSingle();
			if (version > 2)
			{
				IronSetpLength = fs.Reader.ReadSingle();
			}
			else
			{
				IronSetpLength = fs.Reader.ReadInt32();
			}
			EmitterBindPoint = EditSLBinary.LoadString(fs);
			TargetBindPoint = EditSLBinary.LoadString(fs);
			MaxHitTime = fs.Reader.ReadSingle();
			MoveTime = fs.Reader.ReadSingle();
			mParam.StartWidth = IronStartWidth;
			mParam.EndWidth = IronEndWidth;
			mParam.SetpLength = IronSetpLength;
			mParam.MoveTime = MoveTime;
			return true;
		}

		internal override void PreLoad()
		{
			base.PreLoad();
			UEEngineRoot.ResMgrImp.PreloadAsset(mEffectName, null, base.Param.Priority, base.Param.StayType);
			UEEngineRoot.ResMgrImp.PreloadAsset(LightEffectName, null, base.Param.Priority, base.Param.StayType);
		}

		internal void Trigger()
		{
			mTriggerType = AttackActionTriggerType.Action;
			OnTrigger();
			mLocalTime = UEEngineRoot.RealTime.RealTime;
		}

		internal override void OnFinished()
		{
			base.OnFinished();
			OnDestroy();
		}

		internal override void OnDestroy()
		{
			ClearResources();
			base.OnDestroy();
		}

		private void ClearResources()
		{
			if (mTriggerType <= AttackActionTriggerType.Wait)
			{
				return;
			}
			UEEngineRoot.ResMgr.ReleaseAssetCallback(EffectName, OnLoadMaterial);
			UEEngineRoot.ResMgr.ReleaseAssetCallback(LightEffectName, OnLoadLightChainMaterial);
			if (null != _IronChain)
			{
				UEGameObjectUtil.Destroy(_IronChain.gameObject);
				if (_IronChain.mLineRender != null)
				{
					UEEngineRoot.ResMgr.ReleaseAsset(EffectName);
				}
				_IronChain = null;
			}
			if (null != _LightChain)
			{
				UEGameObjectUtil.Destroy(_LightChain.gameObject);
				if (_LightChain.mLineRender != null)
				{
					UEEngineRoot.ResMgr.ReleaseAsset(LightEffectName);
				}
				_LightChain = null;
			}
			_TargetTr = null;
			_EmitterTr = null;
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
			return string.IsNullOrEmpty(mEffectName) || string.IsNullOrEmpty(LightEffectName);
		}

		private void UpdateIronChain()
		{
			if (mParam.StartWidth != _IronStartWidth || mParam.EndWidth != _IronEndWidth || mParam.SetpLength != _IronSetpLength || mParam.MoveTime != MoveTime)
			{
				mParam.StartWidth = _IronStartWidth;
				mParam.EndWidth = _IronEndWidth;
				mParam.SetpLength = _IronSetpLength;
				mParam.MoveTime = MoveTime;
				if (null != _IronChain)
				{
					_IronChain.UpdateInfo(mParam);
				}
				if (null != _LightChain)
				{
					_LightChain.UpdateInfo(mParam);
				}
			}
		}
	}
}
