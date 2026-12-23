using System;
using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	public class UEEntityAction : UEBaseComponent
	{
		public const string Format_Version = "ActionVersion: ";

		public const string Format_ChildCount = "ChildCount: ";

		public const string Format_ActionName = "ActionName: ";

		public const string Format_LifeTime = "LifeTime: ";

		public const string Format_CompType = "CompType: ";

		public const string Format_Layer = "Layer: ";

		public const string Format_Loop = "Loop: ";

		protected int mVersion;

		private string mActName = string.Empty;

		private float mLifeTime = 3f;

		private UEACTIONLAYER mLayer;

		private bool mIsLoop;

		private int mBranch;

		private LOADPRIORITY mPriority = LOADPRIORITY.NORMAL;

		private UEActionParam mParam;

		private float mLocalTime;

		protected float mPercent;

		protected bool mForceStop;

		private List<UEActionComponent> mListComponent = new List<UEActionComponent>();

		internal UEActionParam Param
		{
			get
			{
				return mParam;
			}
		}

		internal Vector3 BeginCastPos { get; set; }

		internal Vector3 BeginTargetPos { get; set; }

		[UEPropertyShow(UEPropertyShowType.ReadOnly)]
		[UEDisplayName("版本号")]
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

		[UEPropertyShow(UEPropertyShowType.ReadOnly)]
		[UEDisplayName("优先级")]
		[UEEditorField(UEEditorFieldTypes.ActionPriority)]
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

		internal float Percent
		{
			get
			{
				return mPercent;
			}
			set
			{
				mPercent = value;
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

		[UEDisplayName("如果有2个及以上动作的时候一定要注意动作的协接时间，前一个动作的结束时间和下一个动作的开始播放时间的匹配问题")]
		[UEPropertyShow(UEPropertyShowType.ShowHelpBoxDesc)]
		public string Explain { get; set; }

		[UEEditorField(UEEditorFieldTypes.HasChildren)]
		public List<UEActionComponent> ListComponent
		{
			get
			{
				return mListComponent;
			}
			set
			{
				mListComponent = value;
			}
		}

		internal UEModel OwnerModel
		{
			get
			{
				return base.Owner as UEModel;
			}
		}

		internal UEACTIONLAYER ActionLayer
		{
			get
			{
				return mLayer;
			}
		}

		internal UEEntity Entity
		{
			get
			{
				if (base.Owner == null)
				{
					return null;
				}
				return (base.Owner as UEModel).Entity;
			}
		}

		public UEEntityAction(UEActionParam param, UEModel model)
		{
			mParam = param;
			base.Owner = model;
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

		public float GetActionLocalTime()
		{
			return mLocalTime;
		}

		public void AddActionComponent(UEActionComponent comp)
		{
			comp.EntityAct = this;
			ListComponent.Add(comp);
		}

		public UEActionComponent GetActionComponent(int nIndex)
		{
			return ListComponent[nIndex];
		}

		internal T GetActionComponent<T>() where T : UEActionComponent
		{
			for (int i = 0; i < ListComponent.Count; i++)
			{
				UEActionComponent uEActionComponent = ListComponent[i];
				T val = uEActionComponent as T;
				if (val != null)
				{
					return val;
				}
			}
			return (T)null;
		}

		public int GetComponentCount()
		{
			return ListComponent.Count;
		}

		public void DelComponent(int nIndex)
		{
			ListComponent.RemoveAt(nIndex);
		}

		public bool Load(UEBinaryFile fs, uint version)
		{
			if (fs == null || fs.Reader == null)
			{
				return false;
			}
			ListComponent.Clear();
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
				UEActionComponent uEActionComponent = UEActionComponent.CreateActionComp(type);
				if (uEActionComponent != null)
				{
					uEActionComponent.EntityAct = this;
					try
					{
						if (uEActionComponent.Load(fs, version))
						{
							ListComponent.Add(uEActionComponent);
						}
					}
					catch (System.Exception ex)
					{
						UELogMan.LogError(string.Format("Failed to load action component {0} for act {1}: {2}", type, ActName, ex.Message));
						break;
					}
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
			int count = ListComponent.Count;
			fs.Writer.Write(count);
			for (int i = 0; i < count; i++)
			{
				fs.Writer.Write((int)ListComponent[i].ActionType);
				ListComponent[i].Save(fs);
			}
			return true;
		}

		internal void StopAction()
		{
			mForceStop = true;
			Stop();
		}

		internal override void OnDestroy()
		{
			base.OnDestroy();
			Stop();
		}

		internal override void Update()
		{
			base.Update();
			if (Entity == null || Entity.ResStatus != ResStatus.OK || base.LifeOver || !base.Enable)
			{
				return;
			}
			mLocalTime = UEEngineRoot.RealTime.DeltaTime + mLocalTime;
			for (int i = 0; i < mListComponent.Count; i++)
			{
				UEActionComponent uEActionComponent = mListComponent[i];
				uEActionComponent.LocalTime = mLocalTime;
				uEActionComponent.Update();
			}
			if (!IsLoop && mLifeTime > 0f && mLocalTime >= mLifeTime)
			{
				if (UEEngineRoot.IsEditor)
				{
					Stop();
				}
				else
				{
					base.LifeOver = true;
				}
			}
		}

		public void ResetHideAction()
		{
			for (int i = 0; i < mListComponent.Count; i++)
			{
				if (mListComponent[i].ActionType == UEActionType.AttachVisible)
				{
					(mListComponent[i] as UEActionAttachHide).ResetHideAction();
					break;
				}
			}
		}

		internal void Reset()
		{
			DestroyActComponent(true);
			BeginCastPos = Vector3.zero;
			BeginTargetPos = Vector3.zero;
			LocalTime = 0f;
			base.LifeOver = false;
			mForceStop = false;
			mPercent = 0f;
		}

		internal override void Start()
		{
			RecordPosition();
			mLifeTime = UEActionDef.FixCorrectTime(mLifeTime);
			mLocalTime = 0f;
			if (mPercent == 0f)
			{
				if (mParam.playTime > 0 && !UEMathUtil.FloatEqual(mLifeTime, 0f))
				{
					mPercent = (float)mParam.playTime / mLifeTime * 0.001f;
					mLifeTime = (float)mParam.playTime * 0.001f;
				}
			}
			else
			{
				mLifeTime *= mPercent;
			}
			for (int i = 0; i < mListComponent.Count; i++)
			{
				mListComponent[i].Start();
				mListComponent[i].LocalTime = mLocalTime;
				mListComponent[i].CheckTrigger();
			}
			base.LifeOver = false;
			if (OwnerModel != null && OwnerModel.ActionMan != null)
			{
				OwnerModel.ActionMan.OnActionChanged();
			}
		}

		internal void RecordPosition()
		{
			BeginCastPos = Entity.Position;
			if (Param.targetentityid != 0)
			{
				UEEntity entityByID = UEEngineRoot.Scene.GetEntityByID(Param.targetentityid);
				if (entityByID != null)
				{
					BeginTargetPos = entityByID.Position;
				}
			}
		}

		public void Stop()
		{
			DestroyActComponent();
			BeginCastPos = Vector3.zero;
			BeginTargetPos = Vector3.zero;
			LocalTime = 0f;
			mForceStop = false;
			mPercent = 0f;
			base.LifeOver = true;
		}

		public bool HasMissing()
		{
			bool result = false;
			for (int i = 0; i < mListComponent.Count; i++)
			{
				if (mListComponent[i].HasMissing())
				{
					result = true;
					break;
				}
			}
			return result;
		}

		public UEAnimationLayer GetHighestLayer()
		{
			UEAnimationLayer uEAnimationLayer = UEAnimationLayer.None;
			UEActorEntity uEActorEntity = Entity as UEActorEntity;
			if (uEActorEntity == null || uEActorEntity.Model == null)
			{
				return uEAnimationLayer;
			}
			UEModelAnimation modelAnimation = uEActorEntity.Model.ModelAnimation;
			if (modelAnimation == null)
			{
				return uEAnimationLayer;
			}
			for (int i = 0; i < mListComponent.Count; i++)
			{
				UEActionAnimation uEActionAnimation = mListComponent[i] as UEActionAnimation;
				if (uEActionAnimation != null)
				{
					UEAnimationLayer animLayerByName = modelAnimation.GetAnimLayerByName(uEActionAnimation.Animation);
					if (uEAnimationLayer < animLayerByName)
					{
						uEAnimationLayer = animLayerByName;
					}
				}
			}
			return uEAnimationLayer;
		}

		public void SetEnable()
		{
			if (UEEngineRoot.IsEditor)
			{
				base.Enable = !base.Enable;
				(Entity as UEActorEntity).AnimationComp.PauseAnimation(base.Enable);
			}
		}

		public bool CloneData(UEEntityAction src)
		{
			ListComponent.Clear();
			mVersion = src.mVersion;
			ActName = src.ActName;
			mLifeTime = src.mLifeTime;
			Layer = src.Layer;
			IsLoop = src.IsLoop;
			mBranch = src.mBranch;
			Priority = src.Priority;
			for (int i = 0; i < src.ListComponent.Count; i++)
			{
				UEActionComponent uEActionComponent = UEActionComponent.CreateActionComp(src.ListComponent[i].ActionType);
				if (uEActionComponent != null)
				{
					uEActionComponent.EntityAct = this;
					if (uEActionComponent.CloneData(src.ListComponent[i]))
					{
						ListComponent.Add(uEActionComponent);
					}
				}
			}
			return true;
		}

		public void PreLoad(LOADPRIORITY priority = LOADPRIORITY.NORMAL, ASSET_STAY_TYPE staytype = ASSET_STAY_TYPE.USE_LIFE)
		{
			if (staytype < Entity.StayType)
			{
				staytype = Entity.StayType;
			}
			for (int i = 0; i < ListComponent.Count; i++)
			{
				ListComponent[i].PreLoad(priority, staytype);
			}
		}

		private void DestroyActComponent(bool onlyDestory = false)
		{
			for (int i = 0; i < ListComponent.Count; i++)
			{
				ListComponent[i].OnDestroy();
			}
			if (!onlyDestory)
			{
				ListComponent.Clear();
			}
		}

		internal void GetRes(HashSet<string> setRes)
		{
			for (int i = 0; i < ListComponent.Count; i++)
			{
				ListComponent[i].GetRes(setRes);
			}
		}

		internal void GetResAsset(HashSet<string> setRes)
		{
			for (int i = 0; i < ListComponent.Count; i++)
			{
				ListComponent[i].GetResAsset(setRes);
			}
		}

		internal void ChangeHanger()
		{
			for (int i = 0; i < ListComponent.Count; i++)
			{
				ListComponent[i].ChangeHanger();
			}
		}

		internal bool CheckAnim()
		{
			bool result = false;
			for (int i = 0; i < ListComponent.Count; i++)
			{
				UEActionAnimation uEActionAnimation = ListComponent[i] as UEActionAnimation;
				if (uEActionAnimation != null && uEActionAnimation.SynchronousMotion())
				{
					result = true;
				}
			}
			return result;
		}

		internal bool ResetAnimSpeed(float speed)
		{
			UEEntityAnimationComponent component = Entity.GetComponent<UEEntityAnimationComponent>();
			if (component == null)
			{
				return false;
			}
			bool flag = true;
			for (int i = 0; i < ListComponent.Count; i++)
			{
				UEActionAnimation uEActionAnimation = ListComponent[i] as UEActionAnimation;
				if (uEActionAnimation != null)
				{
					flag &= component.ResetActionAnimSpeed(uEActionAnimation.Animation, speed);
				}
			}
			return flag;
		}

		internal void StopAnim(string name)
		{
			UEEntityAnimationComponent component = Entity.GetComponent<UEEntityAnimationComponent>();
			if (component != null)
			{
				component.StopActionAnimation(name);
			}
		}

		public List<string> GetAnimationClipPathNameList()
		{
			UEModel component = Entity.GetComponent<UEModel>();
			if (component == null)
			{
				return null;
			}
			return component.GetAnimationClipPathNameList();
		}

		public List<string> GetAnimationClipNameList()
		{
			UEModel component = Entity.GetComponent<UEModel>();
			if (component == null)
			{
				return null;
			}
			return component.GetAnimationClipList();
		}

		internal void SetLifeTimeByAnimName(float time)
		{
			if (UEEngineRoot.IsEditor && !(0f >= time))
			{
				mLifeTime = time;
			}
		}

		internal float GetAnimTimeByAnimName(string name)
		{
			UEModel uEModel = base.Owner as UEModel;
			if (uEModel == null)
			{
				return 0f;
			}
			UEModelAnimationData animDataByClipName = uEModel.GetAnimDataByClipName(name);
			if (animDataByClipName == null)
			{
				return 0f;
			}
			UEResourceMan resMgr = UEEngineRoot.ResMgr;
			if (resMgr == null)
			{
				return 0f;
			}
			AnimationClip animationClip = resMgr.GetObjectInResources(animDataByClipName.GetAnimNamePath()) as AnimationClip;
			if (null != animationClip)
			{
				return animationClip.length;
			}
			return 0f;
		}

		internal bool IsAnimLoopOfAnimName(string name)
		{
			UEModel uEModel = base.Owner as UEModel;
			if (uEModel == null)
			{
				return false;
			}
			UEModelAnimationData animDataByClipName = uEModel.GetAnimDataByClipName(name);
			if (animDataByClipName == null)
			{
				return false;
			}
			UEResourceMan resMgr = UEEngineRoot.ResMgr;
			if (resMgr == null)
			{
				return false;
			}
			AnimationClip animationClip = resMgr.GetObjectInResources(animDataByClipName.GetAnimNamePath()) as AnimationClip;
			if (null != animationClip)
			{
				return animationClip.wrapMode == WrapMode.Loop;
			}
			return false;
		}

		public static int SortByPriority(UEEntityAction left, UEEntityAction right)
		{
			if (left.mPriority > right.mPriority)
			{
				return -1;
			}
			return 1;
		}
	}
}
