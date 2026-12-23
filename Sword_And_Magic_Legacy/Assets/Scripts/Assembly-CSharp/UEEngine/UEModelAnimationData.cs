using System;
using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	[UEDisplayName("模型动作数据")]
	public class UEModelAnimationData
	{
		public const string Format_AnimName = "AnimName: ";

		public const string Format_IsSplitAnim = "IsSplitAnim: ";

		public const string Format_ChildCount = "ChildCount: ";

		protected string mAnimName = string.Empty;

		protected string mAnimDataClipName = string.Empty;

		protected bool mIsSplitAnim;

		protected float mAnimLength;

		private List<UEModelAnimationClipData> mAnimList = new List<UEModelAnimationClipData>();

		protected UEModelAnimation mParent;

		protected bool mSearchDisplay;

		[UEEditorField(UEEditorFieldTypes.UnEditable)]
		public UEModelAnimation Parent
		{
			get
			{
				return mParent;
			}
		}

		[UEDisplayName("动作名字")]
		[UEPropertyShow(UEPropertyShowType.ReadOnly)]
		[UEEditorField(UEEditorFieldTypes.NameOfObject)]
		public string AnimName
		{
			get
			{
				return mAnimName;
			}
			set
			{
				SetPathName(value);
			}
		}

		[UEDisplayName("动作长度")]
		[UEPropertyShow(UEPropertyShowType.ReadOnly)]
		public float AnimLength
		{
			get
			{
				return mAnimLength;
			}
			set
			{
				mAnimLength = value;
			}
		}

		[UEDisplayName("是否上下身分离")]
		public bool IsSplitAnim
		{
			get
			{
				return mIsSplitAnim;
			}
			set
			{
				if (value != mIsSplitAnim)
				{
					mIsSplitAnim = value;
					CreateClipData(mIsSplitAnim);
					SetPathName(mAnimName);
				}
			}
		}

		[UEEditorField(UEEditorFieldTypes.UnEditable)]
		public string AnimDataClipName
		{
			get
			{
				return mAnimDataClipName;
			}
		}

		[UEDisplayName("动作片段列表")]
		[UEEditorField(UEEditorFieldTypes.HasChildren)]
		public List<UEModelAnimationClipData> AnimList
		{
			get
			{
				return mAnimList;
			}
			set
			{
				mAnimList = value;
			}
		}

		public UEModelAnimationData(UEModelAnimation parent)
		{
			mParent = parent;
			mSearchDisplay = true;
		}

		internal UEAnimationLayer GetAnimLayer()
		{
			UEAnimationLayer uEAnimationLayer = UEAnimationLayer.None;
			if (IsSplitAnim)
			{
				for (int i = 0; i < mAnimList.Count; i++)
				{
					if (mAnimList[i].GetMixType() == UEActionMixType.UpMix)
					{
						uEAnimationLayer = mAnimList[i].ActionLayer;
					}
				}
			}
			else
			{
				for (int j = 0; j < mAnimList.Count; j++)
				{
					if (uEAnimationLayer < mAnimList[j].ActionLayer)
					{
						uEAnimationLayer = mAnimList[j].ActionLayer;
					}
				}
			}
			return uEAnimationLayer;
		}

		public bool SetAnimDataState()
		{
			if (string.IsNullOrEmpty(AnimName))
			{
				return false;
			}
			Animation parasitiferAnimation = mParent.GetParasitiferAnimation();
			if (null == parasitiferAnimation)
			{
				return false;
			}
			UEModelSkeleton skeleton = mParent.GetSkeleton();
			if (skeleton == null)
			{
				return false;
			}
			if (mIsSplitAnim)
			{
				return SetSplitState(parasitiferAnimation, skeleton);
			}
			return SetNotSplitState(parasitiferAnimation, skeleton);
		}

		private bool SetNotSplitState(Animation owneranim, UEModelSkeleton sken)
		{
			if (AnimList.Count == 0)
			{
				return false;
			}
			AnimationClip clip = owneranim.GetClip(AnimList[0].ClipName);
			if (null == clip)
			{
				clip = UEEngineRoot.ResMgrImp.GetAsset(AnimName) as AnimationClip;
				if (null == clip)
				{
					return false;
				}
				return AnimList[0].SetAnimationStateInfo(owneranim, clip, sken);
			}
			AnimList[0].SetExistAnimState(owneranim);
			return true;
		}

		private bool SetSplitState(Animation owneranim, UEModelSkeleton sken)
		{
			if (AnimList.Count < 2)
			{
				return false;
			}
			bool flag = true;
			for (int i = 0; i < AnimList.Count; i++)
			{
				AnimationClip clip = owneranim.GetClip(AnimList[i].ClipName);
				if (null == clip)
				{
					string mixAnimName = GetMixAnimName(AnimList[i].GetMixType());
					clip = UEEngineRoot.ResMgrImp.GetAsset(mixAnimName) as AnimationClip;
					flag = !(null == clip) && (flag & AnimList[i].SetAnimationStateInfo(owneranim, clip, sken));
				}
				else
				{
					AnimList[i].SetExistAnimState(owneranim);
				}
			}
			return flag;
		}

		private string GetMixAnimName(UEActionMixType type)
		{
			string animName = AnimName;
			if (!UEEngineRoot.LoadFromBundle)
			{
				return animName;
			}
			return animName;
		}

		public void CreateClipData(bool issplit)
		{
			Clear();
			mIsSplitAnim = issplit;
			UEModelAnimationClipData uEModelAnimationClipData = new UEModelAnimationClipData(this);
			if (!issplit)
			{
				uEModelAnimationClipData.MixType = UEActionMixType.None.ToString();
				AnimList.Add(uEModelAnimationClipData);
				return;
			}
			uEModelAnimationClipData.MixType = UEActionMixType.UpMix.ToString();
			AnimList.Add(uEModelAnimationClipData);
			uEModelAnimationClipData = new UEModelAnimationClipData(this);
			uEModelAnimationClipData.MixType = UEActionMixType.DownMix.ToString();
			AnimList.Add(uEModelAnimationClipData);
		}

		internal bool Clone(UEModelAnimationData data)
		{
			mAnimName = data.mAnimName;
			mAnimDataClipName = data.mAnimDataClipName;
			mIsSplitAnim = data.mIsSplitAnim;
			mAnimLength = data.mAnimLength;
			AnimList.Clear();
			for (int i = 0; i < data.AnimList.Count; i++)
			{
				UEModelAnimationClipData uEModelAnimationClipData = new UEModelAnimationClipData(this);
				if (uEModelAnimationClipData.Clone(data.AnimList[i]))
				{
					AnimList.Add(uEModelAnimationClipData);
				}
			}
			return true;
		}

		public bool Load(UEBinaryFile fs, uint version)
		{
			if (fs == null || fs.Reader == null)
			{
				return false;
			}
			mAnimName = EditSLBinary.LoadString(fs);
			if (version >= 11)
			{
				mAnimDataClipName = EditSLBinary.LoadString(fs);
			}
			else
			{
				SetAnimClipName(mAnimName);
			}
			SetClipLength();
			mIsSplitAnim = fs.Reader.ReadBoolean();
			AnimList.Clear();
			int num = fs.Reader.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				UEModelAnimationClipData uEModelAnimationClipData = new UEModelAnimationClipData(this);
				uEModelAnimationClipData.Load(fs, version);
				AnimList.Add(uEModelAnimationClipData);
			}
			return true;
		}

		public bool Save(UEBinaryFile fs)
		{
			if (fs == null || fs.Writer == null)
			{
				return false;
			}
			EditSLBinary.SaveString(fs, AnimName);
			SetAnimClipName(AnimName);
			EditSLBinary.SaveString(fs, mAnimDataClipName);
			fs.Writer.Write(IsSplitAnim);
			int count = AnimList.Count;
			fs.Writer.Write(count);
			for (int i = 0; i < count; i++)
			{
				AnimList[i].Save(fs);
			}
			return true;
		}

		internal bool IsClipNameValid(string clipname)
		{
			if (mIsSplitAnim)
			{
				return clipname == mAnimDataClipName;
			}
			for (int i = 0; i < AnimList.Count; i++)
			{
				if (AnimList[0].ClipName == clipname)
				{
					return true;
				}
			}
			return false;
		}

		public void Clear()
		{
			AnimList.Clear();
		}

		public string GetAnimNamePath()
		{
			return mAnimName;
		}

		public void PlayAnim()
		{
			if (mParent != null && UEEngineRoot.IsEditor)
			{
				UEActorEntity uEActorEntity = mParent.UEModel.Entity as UEActorEntity;
				if (uEActorEntity != null)
				{
					UEAnimationParam param = new UEAnimationParam(mAnimDataClipName);
					uEActorEntity.PlayActionAnimation(param);
				}
			}
		}

		internal bool NeedRelativeName(string path)
		{
			if (path.Contains("Model&") || path.Contains("MapRes&"))
			{
				return true;
			}
			return false;
		}

		protected void SetPathName(string pathname)
		{
			if (string.IsNullOrEmpty(pathname))
			{
				return;
			}
			SetAnimClipName(pathname);
			SetClipLength();
			if (AnimList.Count > 0)
			{
				if (!mIsSplitAnim)
				{
					AnimList[0].ClipName = mAnimDataClipName;
				}
				else if (AnimList.Count > 1)
				{
					AnimList[0].ClipName = mAnimDataClipName + "_mixup";
					AnimList[1].ClipName = mAnimDataClipName + "_nixdown";
				}
			}
		}

		protected void SetAnimClipName(string pathname)
		{
			mAnimName = pathname;
			string[] array = mAnimName.Split(new string[1] { "&" }, StringSplitOptions.RemoveEmptyEntries);
			if (array != null)
			{
				mAnimDataClipName = array[array.Length - 1];
			}
		}

		protected void SetClipLength()
		{
			if (UEEngineRoot.IsEditor && mParent != null && UEEngineRoot.ResMgr != null)
			{
				AnimationClip animationClip = UEEngineRoot.ResMgr.GetObjectInResources(GetAnimNamePath()) as AnimationClip;
				if (null != animationClip)
				{
					mAnimLength = animationClip.length;
				}
			}
		}

		public void SearchName(string searchpar)
		{
			if (string.IsNullOrEmpty(searchpar))
			{
				mSearchDisplay = true;
				return;
			}
			string text = AnimDataClipName.ToLower();
			mSearchDisplay = text.Contains(searchpar);
		}

		public bool isShow()
		{
			return mSearchDisplay;
		}
	}
}
