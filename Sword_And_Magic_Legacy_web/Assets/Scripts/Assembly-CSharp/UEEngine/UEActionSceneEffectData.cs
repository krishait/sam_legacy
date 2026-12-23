using UnityEngine;

namespace UEEngine
{
	[UEActionDataTypeName(UEActionDataType.SceneEffect)]
	[UEDisplayName("场景特效")]
	public class UEActionSceneEffectData : UEActionData
	{
		private string mEffectName = string.Empty;

		private Vector3 mOffSet;

		private Vector3 mRot;

		private bool mbOffsetFollow = true;

		private bool mbRotFollow;

		private EffectParam mEffectParam;

		[UEPropertyShow(UEPropertyShowType.ReadOnly)]
		[UEEditorField(UEEditorFieldTypes.NameOfObject)]
		[UEDisplayName("特效名称")]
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

		public UEActionSceneEffectData()
			: base(UEActionType.SceneEffect)
		{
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

		internal override bool CloneData(UEActionData clone)
		{
			if (!base.CloneData(clone))
			{
				return false;
			}
			EffectName = (clone as UEActionSceneEffectData).EffectName;
			Offset = (clone as UEActionSceneEffectData).Offset;
			Rot = (clone as UEActionSceneEffectData).Rot;
			OffsetFollow = (clone as UEActionSceneEffectData).OffsetFollow;
			RotFollow = (clone as UEActionSceneEffectData).RotFollow;
			SetToGround = (clone as UEActionSceneEffectData).SetToGround;
			UsingBeginCastPos = (clone as UEActionSceneEffectData).UsingBeginCastPos;
			return true;
		}
	}
}
