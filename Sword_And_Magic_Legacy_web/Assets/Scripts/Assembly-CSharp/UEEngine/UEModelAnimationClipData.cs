using System;
using UnityEngine;

namespace UEEngine
{
	[UEDisplayName("模型动作片段数据")]
	public class UEModelAnimationClipData
	{
		public const string Format_AnimClipName = "AnimClipName: ";

		public const string Format_Layer = "AnimLayer: ";

		public const string Format_Weight = "AnimWeight: ";

		public const string Format_FadeTime = "AnimFadeTime: ";

		public const string Format_MixType = "AnimMixType: ";

		protected string mAnimClipName = string.Empty;

		protected UEAnimationLayer mLayer = UEAnimationLayer.StandbyLayer;

		protected float mWeight = 1f;

		protected float mFadeTime = 0.3f;

		protected UEActionMixType mMixType;

		protected UEModelAnimationData mParent;

		[UEDisplayName("融合类型")]
		[UEPropertyShow(UEPropertyShowType.ReadOnly)]
		public string MixType
		{
			get
			{
				return mMixType.ToString();
			}
			set
			{
				mMixType = (UEActionMixType)Enum.Parse(typeof(UEActionMixType), value);
			}
		}

		[UEDisplayName("动作层级")]
		[UEPropertyShow(UEPropertyShowType.ReadOnly)]
		[UEEditorField(UEEditorFieldTypes.ModelSkinAnimClipLayer)]
		public string Layer
		{
			get
			{
				return mLayer.ToString();
			}
			set
			{
				mLayer = (UEAnimationLayer)Enum.Parse(typeof(UEAnimationLayer), value);
			}
		}

		[UEDisplayName("权重")]
		[UEPropertyShow(UEPropertyShowType.AnimClipWeightSlider)]
		public float Weight
		{
			get
			{
				return mWeight;
			}
			set
			{
				SetWeight(value);
			}
		}

		[UEPropertyShow(UEPropertyShowType.AnimClipSlider)]
		[UEDisplayName("淡入时间")]
		public float FadeTime
		{
			get
			{
				return mFadeTime;
			}
			set
			{
				mFadeTime = value;
			}
		}

		[UEPropertyShow(UEPropertyShowType.ReadOnly)]
		public string ClipName
		{
			get
			{
				return mAnimClipName;
			}
			set
			{
				mAnimClipName = value;
			}
		}

		internal UEAnimationLayer ActionLayer
		{
			get
			{
				return mLayer;
			}
		}

		public UEModelAnimationClipData(UEModelAnimationData parent)
		{
			mParent = parent;
		}

		internal UEActionMixType GetMixType()
		{
			return mMixType;
		}

		public UEModelAnimationData GetParent()
		{
			return mParent;
		}

		public void Clear()
		{
		}

		protected void SetWeight(float weight)
		{
			if (!(weight < 0f) && !(weight > 1f))
			{
				mWeight = weight;
			}
		}

		internal bool Clone(UEModelAnimationClipData data)
		{
			ClipName = data.ClipName;
			mLayer = data.mLayer;
			Weight = data.Weight;
			FadeTime = data.FadeTime;
			mMixType = data.mMixType;
			return true;
		}

		public bool Load(UEBinaryFile fs, uint version)
		{
			if (fs == null || fs.Reader == null)
			{
				return false;
			}
			if (version >= 4)
			{
				ClipName = EditSLBinary.LoadString(fs);
			}
			else
			{
				string text = EditSLBinary.LoadString(fs);
				string[] array = text.Split(new string[1] { "&" }, StringSplitOptions.RemoveEmptyEntries);
				if (array != null)
				{
					ClipName = array[array.Length - 1];
				}
			}
			switch (version)
			{
			default:
				mLayer = (UEAnimationLayer)fs.Reader.ReadInt32();
				Weight = fs.Reader.ReadSingle();
				FadeTime = fs.Reader.ReadSingle();
				mMixType = (UEActionMixType)fs.Reader.ReadInt32();
				break;
			case 11u:
				mLayer = (UEAnimationLayer)fs.Reader.ReadInt32();
				Weight = UEMathUtil.ConvertToFloat(fs.Reader.ReadInt32());
				FadeTime = UEMathUtil.ConvertToFloat(fs.Reader.ReadInt32());
				mMixType = (UEActionMixType)fs.Reader.ReadInt32();
				break;
			case 0u:
			case 1u:
			case 2u:
			case 3u:
			case 4u:
			case 5u:
			case 6u:
			case 7u:
			case 8u:
			case 9u:
			case 10u:
				Layer = EditSLBinary.LoadString(fs);
				Weight = fs.Reader.ReadSingle();
				FadeTime = fs.Reader.ReadSingle();
				MixType = EditSLBinary.LoadString(fs);
				break;
			}
			return true;
		}

		public bool Save(UEBinaryFile fs)
		{
			if (fs == null || fs.Writer == null)
			{
				return false;
			}
			EditSLBinary.SaveString(fs, ClipName);
			fs.Writer.Write((int)mLayer);
			fs.Writer.Write(Weight);
			fs.Writer.Write(FadeTime);
			fs.Writer.Write((int)mMixType);
			return true;
		}

		public bool SetExistAnimState(Animation anim)
		{
			if (null == anim)
			{
				return false;
			}
			AnimationState animationState = anim[ClipName];
			if (animationState.layer != (int)ActionLayer)
			{
				animationState.layer = (int)ActionLayer;
			}
			if (animationState.weight != Weight)
			{
				animationState.weight = Weight;
			}
			return true;
		}

		public bool SetAnimationStateInfo(Animation anim, AnimationClip clip, UEModelSkeleton sken)
		{
			if (null == anim || null == clip || sken == null)
			{
				return false;
			}
			anim.AddClip(clip, ClipName);
			anim.enabled = false;
			anim.enabled = true;
			AnimationState animationState = anim[ClipName];
			if (null == animationState)
			{
				return false;
			}
			animationState.layer = (int)ActionLayer;
			animationState.weight = Weight;
			if (mMixType != UEActionMixType.None)
			{
				sken.SetAnimMixTransform(animationState, mMixType);
			}
			return true;
		}
	}
}
