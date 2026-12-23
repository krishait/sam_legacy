using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	public class UELogicActionBar : UEBaseComponent
	{
		private UEEntityActionData mActData;

		private UEActionParam mParam;

		private float mLocalTime;

		private float mActionLifeCycleTime;

		protected float mPercent;

		protected bool mForceStop;

		private List<UEActionBase> mListComponent = new List<UEActionBase>();

		internal UEActionParam Param
		{
			get
			{
				return mParam;
			}
		}

		internal Vector3 BeginCastPos { get; set; }

		internal Vector3 BeginTargetPos { get; set; }

		[UEEditorField(UEEditorFieldTypes.HasOneChild)]
		public UEEntityActionData ActionData
		{
			get
			{
				return mActData;
			}
			set
			{
				mActData = value;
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
				return mActData.ActionLayer;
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

		public UELogicActionBar(UEActionParam param, UEModel model)
		{
			mParam = param;
			base.Owner = model;
		}

		internal bool IsActionBar(string actname)
		{
			if (mActData == null)
			{
				return false;
			}
			return mActData.ActName.Equals(actname);
		}

		internal LOADPRIORITY GetPriority()
		{
			if (mActData == null)
			{
				return LOADPRIORITY.LOW;
			}
			return mActData.GetPriority();
		}

		internal bool IsLoop()
		{
			if (mActData == null)
			{
				return false;
			}
			return mActData.IsLoop;
		}

		public bool IsBranch(int branch)
		{
			if (mActData == null)
			{
				return true;
			}
			return mActData.IsBranch(branch);
		}

		public float GetActionLocalTime()
		{
			return mLocalTime;
		}

		internal bool SetActionData(UEEntityActionData data)
		{
			if (data == null)
			{
				return false;
			}
			mActData = data;
			mListComponent.Clear();
			for (int i = 0; i < data.LstData.Count; i++)
			{
				UEActionBase uEActionBase = UEActionBase.CreateActionBase(data.LstData[i].ActionType);
				if (uEActionBase != null)
				{
					uEActionBase.ActionBar = this;
					uEActionBase.SetData(data.LstData[i]);
					mListComponent.Add(uEActionBase);
				}
			}
			return true;
		}

		internal void StopAction()
		{
			DestroyActComponent();
			base.LifeOver = true;
		}

		internal override void OnDestroy()
		{
			base.OnDestroy();
			StopAction();
			ClearData();
		}

		internal override void Update()
		{
			base.Update();
			if (Entity == null || Entity.ResStatus != ResStatus.OK || ActionData == null || base.LifeOver || !base.Enable)
			{
				return;
			}
			mLocalTime = UEEngineRoot.RealTime.DeltaTime + mLocalTime;
			for (int i = 0; i < mListComponent.Count; i++)
			{
				UEActionBase uEActionBase = mListComponent[i];
				uEActionBase.LocalTime = mLocalTime;
				uEActionBase.Update();
			}
			if (!ActionData.IsLoop && mActionLifeCycleTime > 0f && mLocalTime >= mActionLifeCycleTime)
			{
				if (UEEngineRoot.IsEditor)
				{
					StopAction();
				}
				else
				{
					base.LifeOver = true;
				}
			}
		}

		internal void Reset()
		{
			DestroyActComponent(true);
			ClearData();
			base.LifeOver = false;
		}

		internal override void Start()
		{
			if (mActData == null)
			{
				return;
			}
			RecordPosition();
			mActionLifeCycleTime = UEActionDef.FixCorrectTime(mActData.LiftTime);
			mLocalTime = 0f;
			if (mPercent == 0f)
			{
				if (mParam.playTime > 0 && !UEMathUtil.FloatEqual(mActionLifeCycleTime, 0f))
				{
					mPercent = (float)mParam.playTime / mActionLifeCycleTime * 0.001f;
					mActionLifeCycleTime = (float)mParam.playTime * 0.001f;
				}
			}
			else
			{
				mActionLifeCycleTime *= mPercent;
			}
			for (int i = 0; i < mListComponent.Count; i++)
			{
				mListComponent[i].Start();
				mListComponent[i].LocalTime = mLocalTime;
				mListComponent[i].CheckTrigger();
			}
			base.LifeOver = false;
			if (OwnerModel != null && OwnerModel.ActionBarMan != null)
			{
				OwnerModel.ActionBarMan.OnActionChanged();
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
			UEAnimationLayer result = UEAnimationLayer.None;
			UEActorEntity uEActorEntity = Entity as UEActorEntity;
			if (ActionData == null)
			{
				return result;
			}
			return ActionData.GetHighestLayer(Entity as UEActorEntity);
		}

		internal void ClearData()
		{
			mActData = null;
			mActionLifeCycleTime = 0f;
			BeginCastPos = Vector3.zero;
			BeginTargetPos = Vector3.zero;
			LocalTime = 0f;
			mForceStop = false;
			mPercent = 0f;
		}

		public bool Load(UEBinaryFile fs, uint version)
		{
			mActData = new UEEntityActionData(this);
			return mActData.Load(fs, version);
		}

		public bool Save(UEBinaryFile fs)
		{
			if (fs == null || fs.Writer == null || mActData == null)
			{
				return false;
			}
			return mActData.Save(fs);
		}

		private void DestroyActComponent(bool onlyDestory = false)
		{
			for (int i = 0; i < mListComponent.Count; i++)
			{
				mListComponent[i].OnDestroy();
			}
			if (!onlyDestory)
			{
				mListComponent.Clear();
			}
		}

		internal void ChangeHanger()
		{
			for (int i = 0; i < mListComponent.Count; i++)
			{
				mListComponent[i].ChangeHanger();
			}
		}

		internal bool CheckAnim()
		{
			bool result = false;
			for (int i = 0; i < mListComponent.Count; i++)
			{
				UEAnimationAction uEAnimationAction = mListComponent[i] as UEAnimationAction;
				if (uEAnimationAction != null && uEAnimationAction.SynchronousMotion())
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
			for (int i = 0; i < mListComponent.Count; i++)
			{
				UEAnimationAction uEAnimationAction = mListComponent[i] as UEAnimationAction;
				if (uEAnimationAction != null)
				{
					UEActionAnimationData data = uEAnimationAction.GetData<UEActionAnimationData>();
					if (data != null)
					{
						flag &= component.ResetActionAnimSpeed(data.Animation, speed);
					}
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
			if (UEEngineRoot.IsEditor && mActData != null && !(0f >= time))
			{
				mActData.LiftTime = time;
			}
		}

		public bool CloneData(UELogicActionBar src)
		{
			if (ActionData == null)
			{
				ActionData = new UEEntityActionData(this);
			}
			ActionData.CloneData(src.ActionData);
			SetActionData(ActionData);
			return true;
		}

		public void SetEnable()
		{
			if (UEEngineRoot.IsEditor)
			{
				base.Enable = !base.Enable;
				(Entity as UEActorEntity).AnimationComp.PauseAnimation(base.Enable);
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

		public void AddAction(UEActionData data = null)
		{
			if (mActData == null)
			{
				mActData = new UEEntityActionData(this);
			}
			if (data == null)
			{
				data = UEActionData.CreateActionData(UEActionType.AnimationQueue);
			}
			mActData.AddActionData(data);
			SetActionData(mActData);
		}

		public UEActionData GetActionData(int nIndex)
		{
			if (ActionData == null)
			{
				return null;
			}
			return ActionData.GetActionData(nIndex);
		}

		internal T GetActionData<T>() where T : UEActionData
		{
			if (ActionData == null)
			{
				return (T)null;
			}
			return ActionData.GetActionData<T>();
		}

		public int GetDataCount()
		{
			if (ActionData == null)
			{
				return 0;
			}
			return ActionData.GetDataCount();
		}

		public void DelActionData(int nIndex)
		{
			if (ActionData != null)
			{
				if (nIndex < 0 || nIndex >= mListComponent.Count)
				{
					UELogMan.LogError("DelActionData error: " + nIndex);
					return;
				}
				mListComponent[nIndex].OnDestroy();
				mListComponent.RemoveAt(nIndex);
				ActionData.DelData(nIndex);
			}
		}
	}
}
