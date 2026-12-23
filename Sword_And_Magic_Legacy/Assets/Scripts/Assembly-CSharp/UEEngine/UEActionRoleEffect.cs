using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	[UEDisplayName("角色特效")]
	[UEActionTypeName(UEActionType.ActorEffect)]
	public class UEActionRoleEffect : UEActionComponent
	{
		public const string Format_EffectName = "EffectName: ";

		public const string Format_BindPoint = "BindPoint: ";

		public const string Format_DelByAction = "DelByAction: ";

		public const string Format_AttachToActor = "AttachToActor: ";

		private string mEffectName = string.Empty;

		private string mBindPoint = "default";

		private bool mDestroyByAction = true;

		private bool mAttachToActor = true;

		private EffectParam mEffectParam;

		[UEDisplayName("特效名字")]
		[UEEditorField(UEEditorFieldTypes.NameOfObject)]
		[UEPropertyShow(UEPropertyShowType.ReadOnly)]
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

		[UEDisplayName("角色绑点名")]
		[UEEditorField(UEEditorFieldTypes.BindPoint)]
		[UEPropertyShow(UEPropertyShowType.ReadOnly)]
		public string BindPoint
		{
			get
			{
				return mBindPoint;
			}
			set
			{
				mBindPoint = value;
			}
		}

		[UEDisplayName("是否跟随动作条消失")]
		public bool DestroyByAction
		{
			get
			{
				return mDestroyByAction;
			}
			set
			{
				mDestroyByAction = value;
			}
		}

		[UEDisplayName("是否跟随角色")]
		public bool AttachToActor
		{
			get
			{
				return mAttachToActor;
			}
			set
			{
				mAttachToActor = value;
			}
		}

		public UEActionRoleEffect()
			: base(UEActionType.ActorEffect)
		{
		}

		internal override bool BeginAction()
		{
			if (!base.BeginAction())
			{
				return false;
			}
			if (!base.EntityAct.Param.showeffect)
			{
				base.Enable = false;
				return true;
			}
			mEffectParam = new EffectParam();
			mEffectParam.Name = EffectName;
			mEffectParam.EffectLv = base.EntityAct.Param.effectlv;
			mEffectParam.StayType = base.Entity.StayType;
			mEffectParam.CanRelease = !mDestroyByAction;
			if (!AttachToActor)
			{
				Transform bindPoint = base.Entity.GetBindPoint(BindPoint);
				if (null != bindPoint)
				{
					mEffectParam.Rotation = bindPoint.rotation;
					mEffectParam.Position = bindPoint.position;
				}
				UEScene.AddSceneEffect(mEffectParam);
			}
			else
			{
				mEffectParam.BindPoint = BindPoint;
				base.Entity.AddEffect(mEffectParam);
			}
			base.Enable = false;
			return true;
		}

		internal override bool CloneData(UEActionComponent clone)
		{
			if (!base.CloneData(clone))
			{
				return false;
			}
			EffectName = (clone as UEActionRoleEffect).EffectName;
			BindPoint = (clone as UEActionRoleEffect).BindPoint;
			DestroyByAction = (clone as UEActionRoleEffect).DestroyByAction;
			AttachToActor = (clone as UEActionRoleEffect).AttachToActor;
			return true;
		}

		internal override void PreLoad(LOADPRIORITY priority = LOADPRIORITY.NORMAL, ASSET_STAY_TYPE staytype = ASSET_STAY_TYPE.USE_LIFE)
		{
			UEEngineRoot.EffectMan.PreCacheEffect(mEffectName, priority, staytype);
		}

		internal override void OnDestroy()
		{
			base.OnDestroy();
			if (mEffectParam != null)
			{
				if (mEffectParam.Effect == null)
				{
					UELogMan.LogError("remove effect error: Effect is null" + mEffectName);
				}
				else if (!mEffectParam.CanLeave(mDestroyByAction))
				{
					mEffectParam.Destroy();
				}
				else
				{
					mEffectParam.SetEffectParentToEffectPool();
					mEffectParam.Effect = null;
				}
				mEffectParam = null;
			}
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
			if (string.IsNullOrEmpty(mEffectName))
			{
				return true;
			}
			Object objectInResources = UEEngineRoot.ResMgr.GetObjectInResources(mEffectName);
			return objectInResources == null;
		}

		public override bool Load(UEBinaryFile fs, uint version)
		{
			if (fs == null || fs.Reader == null)
			{
				return false;
			}
			if (!base.Load(fs, version))
			{
				return false;
			}
			EffectName = EditSLBinary.LoadString(fs);
			BindPoint = EditSLBinary.LoadString(fs);
			DestroyByAction = fs.Reader.ReadBoolean();
			AttachToActor = fs.Reader.ReadBoolean();
			return true;
		}

		public override bool Save(UEBinaryFile fs)
		{
			if (fs == null || fs.Writer == null)
			{
				return false;
			}
			if (!base.Save(fs))
			{
				return false;
			}
			EditSLBinary.SaveString(fs, EffectName);
			EditSLBinary.SaveString(fs, BindPoint);
			fs.Writer.Write(DestroyByAction);
			fs.Writer.Write(AttachToActor);
			return true;
		}
	}
}
