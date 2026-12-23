using System;
using System.Collections.Generic;

namespace UEEngine
{
	public class UEEntityActionData
	{
		protected int mVersion;

		private string mActName;

		private float mLifeTime = 3f;

		private UEACTIONLAYER mLayer;

		private bool mIsLoop;

		private LOADPRIORITY mPriority = LOADPRIORITY.NORMAL;

		private int mBranch;

		private List<UEActionData> mLstData = new List<UEActionData>();

		[UEDisplayName("版本号")]
		[UEPropertyShow(UEPropertyShowType.ReadOnly)]
		public int Version
		{
			get
			{
				return mVersion;
			}
			set
			{
				mVersion = value;
			}
		}

		[UEDisplayName("动作条的名字")]
		public string ActName
		{
			get
			{
				return mActName;
			}
			set
			{
				mActName = value;
			}
		}

		[UEDisplayName("动作逻辑层")]
		[UEPropertyShow(UEPropertyShowType.ReadOnly)]
		[UEEditorField(UEEditorFieldTypes.ActionLayer)]
		public string Layer
		{
			get
			{
				return mLayer.ToString();
			}
			set
			{
				if (Enum.IsDefined(typeof(UEACTIONLAYER), value))
				{
					mLayer = (UEACTIONLAYER)Enum.Parse(typeof(UEACTIONLAYER), value);
				}
			}
		}

		[UEDisplayName("持续时间")]
		public float LiftTime
		{
			get
			{
				return mLifeTime;
			}
			set
			{
				mLifeTime = value;
			}
		}

		[UEDisplayName("是否循环动作")]
		public bool IsLoop
		{
			get
			{
				return mIsLoop;
			}
			set
			{
				mIsLoop = value;
			}
		}

		[UEPropertyShow(UEPropertyShowType.ReadOnly)]
		[UEDisplayName("系别")]
		[UEEditorField(UEEditorFieldTypes.ActionBranch)]
		public string Branch
		{
			get
			{
				return mBranch.ToString();
			}
			set
			{
				mBranch = int.Parse(value);
			}
		}

		[UEDisplayName("优先级")]
		[UEEditorField(UEEditorFieldTypes.ActionPriority)]
		[UEPropertyShow(UEPropertyShowType.ReadOnly)]
		public string Priority
		{
			get
			{
				return mPriority.ToString();
			}
			set
			{
				mPriority = (LOADPRIORITY)Enum.Parse(typeof(LOADPRIORITY), value);
			}
		}

		[UEDisplayName("如果有2个及以上动作的时候一定要注意动作的协接时间，前一个动作的结束时间和下一个动作的开始播放时间的匹配问题")]
		[UEPropertyShow(UEPropertyShowType.ShowHelpBoxDesc)]
		public string Explain { get; set; }

		[UEEditorField(UEEditorFieldTypes.HasChildren)]
		public List<UEActionData> LstData
		{
			get
			{
				return mLstData;
			}
			set
			{
				mLstData = value;
			}
		}

		[UEEditorField(UEEditorFieldTypes.UnEditable)]
		public UELogicActionBar ActionBar { get; set; }

		internal UEACTIONLAYER ActionLayer
		{
			get
			{
				return mLayer;
			}
		}

		public UEEntityActionData(UELogicActionBar actionbar)
		{
			ActionBar = actionbar;
		}

		internal LOADPRIORITY GetPriority()
		{
			return mPriority;
		}

		public bool IsBranch(int branch)
		{
			if (branch == -1 || mBranch == -1)
			{
				return true;
			}
			return branch == mBranch;
		}

		public void AddActionData(UEActionData comp)
		{
			LstData.Add(comp);
		}

		public UEActionData GetActionData(int nIndex)
		{
			return LstData[nIndex];
		}

		internal T GetActionData<T>() where T : UEActionData
		{
			for (int i = 0; i < LstData.Count; i++)
			{
				UEActionData uEActionData = LstData[i];
				T val = uEActionData as T;
				if (val != null)
				{
					return val;
				}
			}
			return (T)null;
		}

		public int GetDataCount()
		{
			return LstData.Count;
		}

		public void DelData(int nIndex)
		{
			LstData.RemoveAt(nIndex);
		}

		public UEAnimationLayer GetHighestLayer(UEActorEntity act)
		{
			UEAnimationLayer uEAnimationLayer = UEAnimationLayer.None;
			if (act == null || act.Model == null)
			{
				return uEAnimationLayer;
			}
			UEModelAnimation modelAnimation = act.Model.ModelAnimation;
			if (modelAnimation == null)
			{
				return uEAnimationLayer;
			}
			for (int i = 0; i < mLstData.Count; i++)
			{
				UEActionAnimationData uEActionAnimationData = mLstData[i] as UEActionAnimationData;
				if (uEActionAnimationData != null)
				{
					UEAnimationLayer animLayerByName = modelAnimation.GetAnimLayerByName(uEActionAnimationData.Animation);
					if (uEAnimationLayer < animLayerByName)
					{
						uEAnimationLayer = animLayerByName;
					}
				}
			}
			return uEAnimationLayer;
		}

		public bool Load(UEBinaryFile fs, uint version)
		{
			if (fs == null || fs.Reader == null)
			{
				return false;
			}
			LstData.Clear();
			mVersion = fs.Reader.ReadInt32();
			if (version >= 11)
			{
				mLayer = (UEACTIONLAYER)fs.Reader.ReadInt32();
			}
			else
			{
				Layer = EditSLBinary.LoadString(fs);
			}
			ActName = EditSLBinary.LoadString(fs);
			mLifeTime = fs.Reader.ReadSingle();
			IsLoop = fs.Reader.ReadBoolean();
			if (version > 5)
			{
				mBranch = fs.Reader.ReadInt32();
			}
			if (version > 6)
			{
				mPriority = (LOADPRIORITY)fs.Reader.ReadInt32();
			}
			int num = fs.Reader.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				UEActionType type = (UEActionType)fs.Reader.ReadInt32();
				UEActionData uEActionData = UEActionData.CreateActionData(type);
				if (uEActionData != null && uEActionData.Load(fs, version))
				{
					uEActionData.EntityActionData = this;
					LstData.Add(uEActionData);
				}
			}
			return true;
		}

		public bool Save(UEBinaryFile fs)
		{
			if (fs == null || fs.Writer == null)
			{
				return false;
			}
			fs.Writer.Write(mVersion);
			fs.Writer.Write((int)mLayer);
			EditSLBinary.SaveString(fs, ActName);
			fs.Writer.Write(mLifeTime);
			fs.Writer.Write(IsLoop);
			fs.Writer.Write(mBranch);
			fs.Writer.Write((int)mPriority);
			int count = LstData.Count;
			fs.Writer.Write(count);
			for (int i = 0; i < count; i++)
			{
				fs.Writer.Write((int)LstData[i].ActionType);
				LstData[i].Save(fs);
			}
			return true;
		}

		public bool CloneData(UEEntityActionData src)
		{
			mVersion = src.mVersion;
			ActName = src.ActName;
			mLifeTime = src.mLifeTime;
			Layer = src.Layer;
			IsLoop = src.IsLoop;
			mBranch = src.mBranch;
			Priority = src.Priority;
			mLstData.Clear();
			for (int i = 0; i < src.LstData.Count; i++)
			{
				UEActionData uEActionData = UEActionData.CreateActionData(src.LstData[i].ActionType);
				if (uEActionData != null && uEActionData.CloneData(src.LstData[i]))
				{
					uEActionData.EntityActionData = this;
					mLstData.Add(uEActionData);
				}
			}
			return true;
		}
	}
}
