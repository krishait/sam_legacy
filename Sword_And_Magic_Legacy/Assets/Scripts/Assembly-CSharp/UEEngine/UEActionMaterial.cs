using System;
using UnityEngine;

namespace UEEngine
{
	[UEActionTypeName(UEActionType.Material)]
	[UEDisplayName("换材质")]
	public class UEActionMaterial : UEActionComponent
	{
		protected MaterialParam Param;

		protected UEMaterialType mMatType;

		protected bool mReStart;

		protected bool mContinued;

		protected uint mTotalTime;

		protected bool mCanPlay = true;

		protected bool mIsSilver;

		protected bool mIsFadeIn = true;

		protected Color mDissolveColor = Color.red;

		protected DissolveType mDissolveType;

		protected string mDissolveTexture;

		protected bool mHide;

		protected bool mAntiSolvent;

		protected bool misBuilding;

		[UEPropertyShow(UEPropertyShowType.ReadOnly)]
		[UEEditorField(UEEditorFieldTypes.MaterialType)]
		[UEDisplayName("材质类型")]
		public string MatType
		{
			get
			{
				return mMatType.ToString();
			}
			set
			{
				if (value != null)
				{
					mMatType = (UEMaterialType)Enum.Parse(typeof(UEMaterialType), value);
				}
			}
		}

		[UEDisplayName("是否永久持续")]
		public bool Continued
		{
			get
			{
				return mContinued;
			}
			set
			{
				mContinued = value;
			}
		}

		[UEDisplayName("是否重新开始")]
		public bool ReStart
		{
			get
			{
				return mReStart;
			}
			set
			{
				mReStart = value;
			}
		}

		[UEDisplayName("持续时间(豪秒)")]
		public uint TotalTime
		{
			get
			{
				return mTotalTime;
			}
			set
			{
				mTotalTime = value;
			}
		}

		[UEDisplayName("是否银怪")]
		public bool IsSilver
		{
			get
			{
				return mIsSilver;
			}
			set
			{
				mIsSilver = value;
			}
		}

		public UEActionMaterial()
			: base(UEActionType.Material)
		{
		}

		internal override bool BeginAction()
		{
			base.BeginAction();
			UEActorEntity uEActorEntity = base.Entity as UEActorEntity;
			if (uEActorEntity == null)
			{
				base.Enable = false;
				return false;
			}
			if (mMatType == UEMaterialType.GoldSilverRank)
			{
				uEActorEntity.MonsterRankChange(IsSilver, ReStart);
			}
			else if (mMatType == UEMaterialType.Gray)
			{
				uEActorEntity.ChangeToGray(true, ReStart);
			}
			else if (mMatType == UEMaterialType.HighLight)
			{
				uEActorEntity.Highlight((float)TotalTime / 1000f);
			}
			else if (mMatType == UEMaterialType.Invincible)
			{
				uEActorEntity.Invincible();
			}
			else if (mMatType == UEMaterialType.Transparent)
			{
				uEActorEntity.Transparent(true, ReStart);
			}
			else if (mMatType == UEMaterialType.Fade)
			{
				uEActorEntity.Fade(TotalTime, mIsFadeIn, ReStart);
			}
			base.Enable = false;
			return true;
		}

		internal override void OnDestroy()
		{
			base.OnDestroy();
		}

		internal override bool CloneData(UEActionComponent clone)
		{
			if (!base.CloneData(clone))
			{
				return false;
			}
			mMatType = (clone as UEActionMaterial).mMatType;
			ReStart = (clone as UEActionMaterial).ReStart;
			Continued = (clone as UEActionMaterial).Continued;
			TotalTime = (clone as UEActionMaterial).TotalTime;
			IsSilver = (clone as UEActionMaterial).IsSilver;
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
			mMatType = (UEMaterialType)fs.Reader.ReadInt32();
			ReStart = fs.Reader.ReadBoolean();
			Continued = fs.Reader.ReadBoolean();
			TotalTime = fs.Reader.ReadUInt32();
			IsSilver = fs.Reader.ReadBoolean();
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
			fs.Writer.Write((int)mMatType);
			fs.Writer.Write(ReStart);
			fs.Writer.Write(Continued);
			fs.Writer.Write(TotalTime);
			fs.Writer.Write(IsSilver);
			return true;
		}
	}
}
