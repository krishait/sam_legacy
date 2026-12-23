using System.Collections.Generic;

namespace UEEngine
{
	public class UELogicActionBarChannel
	{
		protected const int MaxQueuedNum = 3;

		protected UEACTIONLAYER mLayer;

		protected UELogicActionBar mActiveAct;

		protected List<UELogicActionBar> mQueuedActs = new List<UELogicActionBar>();

		protected UELogicActionBarMan mParent;

		public UELogicActionBar CacheAct { get; set; }

		public UELogicActionBar ActiveAct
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

		public List<UELogicActionBar> QueuedActs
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

		public UELogicActionBarChannel(UEACTIONLAYER layer, UELogicActionBarMan parent)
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
			return mActiveAct.IsActionBar(actname);
		}

		public bool CanAddToQueueAction(string actname)
		{
			if (mQueuedActs.Count >= 3)
			{
				return false;
			}
			UELogicActionBar uELogicActionBar = ((mQueuedActs.Count <= 0) ? null : mQueuedActs[mQueuedActs.Count - 1]);
			if (uELogicActionBar != null && uELogicActionBar.IsActionBar(actname))
			{
				UELogMan.LogError("Do not queue the same action more than once! channel: " + mLayer);
				return false;
			}
			return true;
		}

		public bool QueueAction(UELogicActionBar act)
		{
			if (act == null)
			{
				return false;
			}
			if (mQueuedActs.Count >= 3)
			{
				return false;
			}
			UELogicActionBar uELogicActionBar = ((mQueuedActs.Count <= 0) ? null : mQueuedActs[mQueuedActs.Count - 1]);
			if (uELogicActionBar != null && uELogicActionBar.IsActionBar(act.ActionData.ActName))
			{
				UELogMan.LogError("Do not queue the same action more than once! channel: " + mLayer);
				return false;
			}
			mQueuedActs.Add(act);
			return true;
		}

		public bool PlayAction(UELogicActionBar act, bool restart = false)
		{
			if (act == null || act.ActionData == null)
			{
				UELogMan.LogError("play action actionbar is null! channel: " + mLayer);
				return false;
			}
			if (mActiveAct != null && mActiveAct.IsActionBar(act.ActionData.ActName) && !restart)
			{
				return true;
			}
			OnDestroy();
			if (!mParent.IsEntityLoaded())
			{
				if (CacheAct != null && CacheAct.IsActionBar(act.ActionData.ActName))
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
				if (CacheAct.IsActionBar(name))
				{
					CacheAct.StopAction();
					CacheAct = null;
					OnActionChanged();
				}
				return true;
			}
			if (mActiveAct != null && mActiveAct.IsActionBar(name))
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
				UELogicActionBar cacheAct = CacheAct;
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
