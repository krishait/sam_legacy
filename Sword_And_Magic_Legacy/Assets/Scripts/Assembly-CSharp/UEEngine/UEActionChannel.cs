using System.Collections.Generic;

namespace UEEngine
{
	public class UEActionChannel
	{
		protected const int MaxQueuedNum = 3;

		protected UEACTIONLAYER mLayer;

		protected UEEntityAction mActiveAct;

		protected List<UEEntityAction> mQueuedActs = new List<UEEntityAction>();

		protected UEActionMan mParent;

		public UEEntityAction CacheAct { get; set; }

		public UEEntityAction ActiveAct
		{
			get
			{
				return mActiveAct;
			}
			set
			{
				mActiveAct = value;
			}
		}

		public List<UEEntityAction> QueuedActs
		{
			get
			{
				return mQueuedActs;
			}
			set
			{
				mQueuedActs = value;
			}
		}

		public UEACTIONLAYER Layer
		{
			get
			{
				return mLayer;
			}
			set
			{
				mLayer = value;
			}
		}

		public UEActionChannel(UEACTIONLAYER layer, UEActionMan parent)
		{
			mLayer = layer;
			mParent = parent;
		}

		public void OnDestroy()
		{
			if (CacheAct != null)
			{
				CacheAct.StopAction();
				CacheAct = null;
			}
			if (mActiveAct != null)
			{
				mActiveAct.OnDestroy();
				mActiveAct = null;
			}
			RemoveQueuedActs();
		}

		public void StopAllAction()
		{
			if (CacheAct != null)
			{
				CacheAct.StopAction();
				CacheAct = null;
				OnActionChanged();
			}
			if (mActiveAct != null)
			{
				mActiveAct.StopAction();
				mActiveAct = null;
				OnActionChanged();
			}
			RemoveQueuedActs();
		}

		public bool IsActionPlaying(string actname)
		{
			if (mActiveAct == null)
			{
				return false;
			}
			return mActiveAct.ActName == actname;
		}

		public bool CanAddToQueueAction(string actname)
		{
			if (mQueuedActs.Count >= 3)
			{
				return false;
			}
			UEEntityAction uEEntityAction = ((mQueuedActs.Count <= 0) ? null : mQueuedActs[mQueuedActs.Count - 1]);
			if (uEEntityAction != null && uEEntityAction.ActName.Equals(actname))
			{
				return false;
			}
			return true;
		}

		public bool QueueAction(UEEntityAction act)
		{
			if (act == null)
			{
				return false;
			}
			if (mQueuedActs.Count >= 3)
			{
				return false;
			}
			UEEntityAction uEEntityAction = ((mQueuedActs.Count <= 0) ? null : mQueuedActs[mQueuedActs.Count - 1]);
			if (uEEntityAction != null && uEEntityAction.ActName == act.ActName)
			{
				return false;
			}
			mQueuedActs.Add(act);
			return true;
		}

		public bool PlayAction(UEEntityAction act, bool restart = false)
		{
			if (act == null)
			{
				return false;
			}
			if (mActiveAct != null && mActiveAct.ActName == act.ActName && !restart)
			{
				return true;
			}
			OnDestroy();
			if (!mParent.IsEntityLoaded())
			{
				if (CacheAct != null && CacheAct.ActName == act.ActName)
				{
					return true;
				}
				CacheAct = act;
				return true;
			}
			mActiveAct = act;
			mActiveAct.Start();
			return true;
		}

		public bool StopAction(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				return false;
			}
			if (CacheAct != null)
			{
				if (CacheAct.ActName == name)
				{
					CacheAct.StopAction();
					CacheAct = null;
					OnActionChanged();
				}
				return true;
			}
			if (mActiveAct != null && mActiveAct.ActName == name)
			{
				mActiveAct.StopAction();
				mActiveAct = null;
				OnActionChanged();
			}
			if (mActiveAct == null && mQueuedActs.Count > 0)
			{
				mActiveAct = mQueuedActs[0];
				mActiveAct.Start();
				mQueuedActs.RemoveAt(0);
			}
			return true;
		}

		public void StartCacheAction()
		{
			if (CacheAct != null)
			{
				UEEntityAction cacheAct = CacheAct;
				CacheAct = null;
				PlayAction(cacheAct);
			}
		}

		public void RemoveQueuedActs()
		{
			for (int i = 0; i < mQueuedActs.Count; i++)
			{
				mQueuedActs[i].OnDestroy();
			}
			mQueuedActs.Clear();
		}

		public void Update()
		{
			if (mActiveAct != null)
			{
				mActiveAct.Update();
				if (mActiveAct.LifeOver)
				{
					mActiveAct.OnDestroy();
					mActiveAct = null;
					OnActionChanged();
				}
			}
			if (mActiveAct == null && mQueuedActs.Count > 0)
			{
				mActiveAct = mQueuedActs[0];
				mActiveAct.Start();
				mQueuedActs.RemoveAt(0);
			}
		}

		protected void OnActionChanged()
		{
			if (mParent != null)
			{
				mParent.OnActionChanged();
			}
		}
	}
}
