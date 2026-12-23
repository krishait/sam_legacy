using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	[UEActionTypeName(UEActionType.SceneEffect)]
	[UEDisplayName("场景特效")]
	public class UEActionSceneEffect : UEActionComponent
	{
		public const string Format_EffectName = "EffectName: ";

		public const string Format_Offset = "Offset: ";

		public const string Format_Rot = "Rot: ";

		public const string Format_OffsetFollow = "OffsetFollow: ";

		public const string Format_RotFollow = "RotFollow: ";

		private string mEffectName = string.Empty;

		private Vector3 mOffSet;

		private Vector3 mRot;

		private bool mbOffsetFollow = true;

		private bool mbRotFollow;

		private EffectParam mEffectParam;

		[UEPropertyShow(UEPropertyShowType.ReadOnly)]
		[UEDisplayName("特效名称")]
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

		[UEDisplayName("如果选择跟随角色位移则用当前角色的矩阵计算输入的偏移量+当前位置，否则用输入的位移加当前位置")]
		[UEPropertyShow(UEPropertyShowType.ShowHelpBoxDesc)]
		public string OffsetFollowDesc { get; set; }

		[UEDisplayName("偏移")]
		public Vector3 Offset
		{
			get
			{
				return mOffSet;
			}
			set
			{
				mOffSet = value;
			}
		}

		[UEDisplayName("跟随角色位移")]
		public bool OffsetFollow
		{
			get
			{
				return mbOffsetFollow;
			}
			set
			{
				mbOffsetFollow = value;
			}
		}

		[UEDisplayName("如果选择随角色旋转则用当前角色的旋转，否则用输入的旋转")]
		[UEPropertyShow(UEPropertyShowType.ShowHelpBoxDesc)]
		public string RotFollowDesc { get; set; }

		[UEDisplayName("旋转")]
		public Vector3 Rot
		{
			get
			{
				return mRot;
			}
			set
			{
				mRot = value;
			}
		}

		[UEDisplayName("跟随角色旋转")]
		public bool RotFollow
		{
			get
			{
				return mbRotFollow;
			}
			set
			{
				mbRotFollow = value;
			}
		}

		[UEDisplayName("贴地面，不跟随角色的位置")]
		public bool SetToGround { get; set; }

		[UEDisplayName("如果开启下面的使用初始位置时，则上面的跟随旋转和跟随移动都无效")]
		[UEPropertyShow(UEPropertyShowType.ShowHelpBoxDesc)]
		public string UsingCastPosDesc { get; set; }

		[UEDisplayName("是否用开始时位置")]
		public bool UsingBeginCastPos { get; set; }

		public UEActionSceneEffect()
			: base(UEActionType.SceneEffect)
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
			Vector3 zero = Vector3.zero;
			Quaternion identity = Quaternion.identity;
			if (UsingBeginCastPos)
			{
				zero = base.EntityAct.BeginCastPos;
				identity = Quaternion.Euler(Rot);
			}
			else
			{
				UEEntity entity = base.Entity;
				Vector3 vector = Offset;
				if (OffsetFollow)
				{
					Matrix4x4 matrix4x = Matrix4x4.TRS(Vector3.zero, entity.Rotation, new Vector3(1f, 1f, 1f));
					vector = matrix4x * vector;
				}
				zero = entity.Position + vector;
				identity = ((!RotFollow) ? Quaternion.Euler(Rot) : (entity.Rotation * Quaternion.Euler(Rot)));
			}
			if (SetToGround)
			{
				zero.y = base.Entity.Scene.GetGroundHeight(zero);
			}
			mEffectParam = new EffectParam();
			mEffectParam.Name = EffectName;
			mEffectParam.EffectLv = base.EntityAct.Param.effectlv;
			mEffectParam.Rotation = identity;
			mEffectParam.Position = zero;
			mEffectParam.StayType = base.Entity.StayType;
			mEffectParam.CanRelease = false;
			UEScene.AddSceneEffect(mEffectParam);
			base.Enable = false;
			return true;
		}

		internal override void OnDestroy()
		{
			base.OnDestroy();
			if (mEffectParam != null)
			{
				mEffectParam.Destroy();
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

		internal override void PreLoad(LOADPRIORITY priority = LOADPRIORITY.NORMAL, ASSET_STAY_TYPE staytype = ASSET_STAY_TYPE.USE_LIFE)
		{
			UEEngineRoot.EffectMan.PreCacheEffect(mEffectName, priority, staytype);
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

		internal override bool CloneData(UEActionComponent clone)
		{
			if (!base.CloneData(clone))
			{
				return false;
			}
			EffectName = (clone as UEActionSceneEffect).EffectName;
			Offset = (clone as UEActionSceneEffect).Offset;
			Rot = (clone as UEActionSceneEffect).Rot;
			OffsetFollow = (clone as UEActionSceneEffect).OffsetFollow;
			RotFollow = (clone as UEActionSceneEffect).RotFollow;
			SetToGround = (clone as UEActionSceneEffect).SetToGround;
			UsingBeginCastPos = (clone as UEActionSceneEffect).UsingBeginCastPos;
			return true;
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
			Offset = EditSLBinary.LoadVector3(fs);
			Rot = EditSLBinary.LoadVector3(fs);
			OffsetFollow = fs.Reader.ReadBoolean();
			RotFollow = fs.Reader.ReadBoolean();
			if (version > 4)
			{
				SetToGround = fs.Reader.ReadBoolean();
			}
			if (version > 8)
			{
				UsingBeginCastPos = fs.Reader.ReadBoolean();
			}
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
			EditSLBinary.SaveVector3(fs, Offset);
			EditSLBinary.SaveVector3(fs, Rot);
			fs.Writer.Write(OffsetFollow);
			fs.Writer.Write(RotFollow);
			fs.Writer.Write(SetToGround);
			fs.Writer.Write(UsingBeginCastPos);
			return true;
		}
	}
}
