using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace UEEngine
{
	public class UEActionMan
	{
		protected Dictionary<UEACTIONLAYER, UEActionChannel> mActionChannelMap = new Dictionary<UEACTIONLAYER, UEActionChannel>();

		protected List<UEEntityAction> mManActionList = new List<UEEntityAction>();

		protected UEModel mParent;

		protected UEEntityAction mCurActiveAct;

		protected bool mActionChanged;

		protected Dictionary<UEACTIONLAYER, bool> mStopLayers = new Dictionary<UEACTIONLAYER, bool>();

		protected string mCurSearchText = string.Empty;

		protected string mSearchText = string.Empty;

		protected Dictionary<int, int> searchIndexToRealIndex = new Dictionary<int, int>();

		internal UEEntityAction CurAvtiveAct
		{
			get
			{
				return mCurActiveAct;
			}
			set
			{
				mCurActiveAct = value;
			}
		}

		public UEModel Parent
		{
			get
			{
				return mParent;
			}
			set
			{
				mParent = value;
			}
		}

		public List<UEEntityAction> ActionList
		{
			get
			{
				return mManActionList;
			}
			set
			{
				mManActionList = value;
			}
		}

		public bool ActionChanged
		{
			get
			{
				return mActionChanged;
			}
			set
			{
				mActionChanged = value;
			}
		}

		public UEActionMan(UEModel actor)
		{
			mParent = actor;
		}

		internal bool IsEntityLoaded()
		{
			if (mParent == null)
			{
				return false;
			}
			if (mParent.Entity == null)
			{
				return false;
			}
			return mParent.Entity.IsLoaded();
		}

		public List<string> GetAnimLstForAction(string animname, string layer)
		{
			List<string> animationClipList = mParent.GetAnimationClipList();
			for (int i = 0; i < mManActionList.Count; i++)
			{
				UEActionAnimation actionComponent = mManActionList[i].GetActionComponent<UEActionAnimation>();
				if (actionComponent != null && (!(actionComponent.Animation == animname) || !(layer != actionComponent.EntityAct.Layer)) && animationClipList.Contains(actionComponent.Animation))
				{
					animationClipList.Remove(actionComponent.Animation);
				}
			}
			return animationClipList;
		}

		internal Dictionary<UEACTIONLAYER, UEActionChannel> GetActionChannelMap()
		{
			return mActionChannelMap;
		}

		public UEEntityAction PlayAct(int index, UEActorEntity target, ref UEEntityAction oriaction, EffectLV effectlv = EffectLV.NORMAL)
		{
			if (!UEEngineRoot.IsEditor)
			{
				return null;
			}
			UEEntityAction actionInList = GetActionInList(index);
			if (actionInList == null)
			{
				return null;
			}
			UEActionParam param = new UEActionParam(actionInList.ActName);
			param.restart = false;
			param.shakecamera = true;
			param.effectlv = effectlv;
			param.targetentityid = target.ID;
			Vector3 vPos = Vector3.zero;
			UEAttackActionEvent.GetPositionByID(target.ID, ref vPos, vPos);
			param.targetPos = vPos;
			PlayAction(param);
			oriaction = actionInList;
			return GetAction(param.actName);
		}

		public UEEntityAction PlayAct(UEActionParam param, ref UEEntityAction oriaction)
		{
			if (!UEEngineRoot.IsEditor)
			{
				return null;
			}
			if (string.IsNullOrEmpty(param.actName))
			{
				return null;
			}
			UEEntityAction actionInList = GetActionInList(param.actName);
			if (actionInList == null)
			{
				return null;
			}
			UEActionChannel value = null;
			if (!mActionChannelMap.TryGetValue(actionInList.ActionLayer, out value))
			{
				value = new UEActionChannel(actionInList.ActionLayer, this);
				mActionChannelMap.Add(actionInList.ActionLayer, value);
			}
			else
			{
				value.OnDestroy();
			}
			if (value == null)
			{
				return null;
			}
			param.shakecamera = true;
			UEEntityAction uEEntityAction = new UEEntityAction(param, mParent);
			uEEntityAction.CloneData(actionInList);
			uEEntityAction.LifeOver = true;
			if (uEEntityAction.ListComponent.Count == 0)
			{
				uEEntityAction.OnDestroy();
				return null;
			}
			if (!PlayChannelAction(value, uEEntityAction, param.restart))
			{
				uEEntityAction.OnDestroy();
				return null;
			}
			oriaction = actionInList;
			return GetAction(param.actName);
		}

		public UEEntityAction QueueAction(int index, UEActorEntity target)
		{
			if (!UEEngineRoot.IsEditor)
			{
				return null;
			}
			UEEntityAction actionInList = GetActionInList(index);
			if (actionInList == null)
			{
				return null;
			}
			UEActionParam param = new UEActionParam(actionInList.ActName);
			param.targetentityid = target.ID;
			QueueAction(param);
			return actionInList;
		}

		public void StopAction(int index)
		{
			if (UEEngineRoot.IsEditor)
			{
				UEEntityAction actionInList = GetActionInList(index);
				if (actionInList != null)
				{
					StopChannelAction(actionInList.ActionLayer);
				}
			}
		}

		public bool PreLoadByBranch(int branch, LOADPRIORITY priority = LOADPRIORITY.NORMAL, ASSET_STAY_TYPE staytype = ASSET_STAY_TYPE.USE_LIFE)
		{
			if (ActionList.Count == 0)
			{
				return false;
			}
			ActionList.Sort(UEEntityAction.SortByPriority);
			for (int i = 0; i < ActionList.Count; i++)
			{
				if (ActionList[i].IsBranch(branch))
				{
					ActionList[i].PreLoad(ActionList[i].GetPriority(), staytype);
				}
			}
			return true;
		}

		public bool PreLoad(string actname)
		{
			if (string.IsNullOrEmpty(actname))
			{
				return false;
			}
			UEEntityAction actionInList = GetActionInList(actname);
			if (actionInList == null)
			{
				actionInList.PreLoad();
			}
			return true;
		}

		public bool PlayAction(UEActionParam param)
		{
			if (string.IsNullOrEmpty(param.actName))
			{
				return false;
			}
			UEEntityAction actionInList = GetActionInList(param.actName);
			if (actionInList == null)
			{
				return false;
			}
			UEACTIONLAYER actionLayer = actionInList.ActionLayer;
			UEActionChannel value = null;
			if (!mActionChannelMap.TryGetValue(actionLayer, out value))
			{
				value = new UEActionChannel(actionLayer, this);
				mActionChannelMap.Add(actionLayer, value);
			}
			if (!param.restart && value.IsActionPlaying(param.actName))
			{
				return false;
			}
			UEEntityAction uEEntityAction = new UEEntityAction(param, mParent);
			uEEntityAction.CloneData(actionInList);
			uEEntityAction.Percent = ((param.playSpeed != 0f) ? (1f / param.playSpeed) : 0f);
			uEEntityAction.LifeOver = true;
			if (uEEntityAction.ListComponent.Count == 0)
			{
				uEEntityAction.OnDestroy();
				return false;
			}
			if (!PlayChannelAction(value, uEEntityAction, param.restart))
			{
				uEEntityAction.OnDestroy();
				return false;
			}
			return true;
		}

		public bool QueueAction(UEActionParam param)
		{
			if (string.IsNullOrEmpty(param.actName))
			{
				return false;
			}
			UEEntityAction actionInList = GetActionInList(param.actName);
			if (actionInList == null)
			{
				UELogMan.LogMsg("QueueAction no action of name: " + param.actName + " entity:" + Parent.Entity.PathName + " guid:" + Parent.Entity.GUID);
				return false;
			}
			UEACTIONLAYER actionLayer = actionInList.ActionLayer;
			UEActionChannel value = null;
			if (!mActionChannelMap.TryGetValue(actionLayer, out value))
			{
				value = new UEActionChannel(actionLayer, this);
				mActionChannelMap.Add(actionLayer, value);
			}
			if (value == null || !value.CanAddToQueueAction(param.actName))
			{
				return false;
			}
			UEEntityAction uEEntityAction = new UEEntityAction(param, mParent);
			uEEntityAction.CloneData(actionInList);
			uEEntityAction.LifeOver = true;
			if (uEEntityAction.ListComponent.Count == 0)
			{
				uEEntityAction.OnDestroy();
				return false;
			}
			if (!QueueChannelAction(value, uEEntityAction))
			{
				uEEntityAction.OnDestroy();
				return false;
			}
			return true;
		}

		public UEEntityAction GetAction(string actname)
		{
			if (string.IsNullOrEmpty(actname))
			{
				return null;
			}
			Dictionary<UEACTIONLAYER, UEActionChannel>.Enumerator enumerator = mActionChannelMap.GetEnumerator();
			while (enumerator.MoveNext())
			{
				UEActionChannel value = enumerator.Current.Value;
				if (value != null && value.IsActionPlaying(actname))
				{
					return value.ActiveAct;
				}
			}
			return null;
		}

		public bool StopActionByName(string name)
		{
			Dictionary<UEACTIONLAYER, UEActionChannel>.Enumerator enumerator = mActionChannelMap.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.Value != null)
				{
					enumerator.Current.Value.StopAction(name);
				}
			}
			return true;
		}

		public void StopChannelAction(UEACTIONLAYER layer)
		{
			if (mActionChannelMap.ContainsKey(layer))
			{
				mActionChannelMap[layer].StopAllAction();
			}
		}

		public void StopChannelActionForce(UEACTIONLAYER layer)
		{
			if (mStopLayers.ContainsKey(layer))
			{
				mStopLayers[layer] = true;
			}
			else
			{
				mStopLayers.Add(layer, true);
			}
			if (mActionChannelMap.ContainsKey(layer))
			{
				mActionChannelMap[layer].StopAllAction();
			}
		}

		public void RecoverChannelActionForce(UEACTIONLAYER layer)
		{
			if (mStopLayers.ContainsKey(layer))
			{
				mStopLayers[layer] = false;
			}
			else
			{
				mStopLayers.Add(layer, false);
			}
		}

		internal void StopAllChannelAction()
		{
			Dictionary<UEACTIONLAYER, UEActionChannel>.Enumerator enumerator = mActionChannelMap.GetEnumerator();
			while (enumerator.MoveNext())
			{
				enumerator.Current.Value.StopAllAction();
			}
		}

		internal void StopChannelExceptDeath()
		{
			Dictionary<UEACTIONLAYER, UEActionChannel>.Enumerator enumerator = mActionChannelMap.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.Key != UEACTIONLAYER.DEATH_LAYER)
				{
					enumerator.Current.Value.StopAllAction();
				}
			}
		}

		internal void Update()
		{
			UpdateActionChannels();
			if (mActionChanged)
			{
				OnActionChanged();
				mActionChanged = false;
			}
		}

		internal void DoChangeHanger()
		{
			if (mCurActiveAct != null)
			{
				mCurActiveAct.ChangeHanger();
			}
		}

		internal void OnActionChanged()
		{
			UEEntityAction curActiveChannelAction = GetCurActiveChannelAction();
			if (curActiveChannelAction != mCurActiveAct)
			{
				mCurActiveAct = curActiveChannelAction;
				DoChangeHanger();
				CheckAnimation();
			}
		}

		public void ResetHideAction()
		{
			if (mCurActiveAct != null)
			{
				mCurActiveAct.ResetHideAction();
			}
		}

		public void CheckAnimation()
		{
			if (mCurActiveAct != null && !mCurActiveAct.CheckAnim())
			{
			}
		}

		public UEEntityAction GetCurActiveChannelAction()
		{
			UEEntityAction uEEntityAction = null;
			Dictionary<UEACTIONLAYER, UEActionChannel>.Enumerator enumerator = mActionChannelMap.GetEnumerator();
			while (enumerator.MoveNext())
			{
				UEEntityAction uEEntityAction2 = ((enumerator.Current.Value == null) ? null : enumerator.Current.Value.ActiveAct);
				if (uEEntityAction2 == null)
				{
					continue;
				}
				if (uEEntityAction == null)
				{
					uEEntityAction = uEEntityAction2;
					continue;
				}
				UEAnimationLayer highestLayer = uEEntityAction.GetHighestLayer();
				UEAnimationLayer highestLayer2 = uEEntityAction2.GetHighestLayer();
				if (highestLayer2 > highestLayer)
				{
					uEEntityAction = uEEntityAction2;
				}
				else if (highestLayer2 == highestLayer && uEEntityAction.LocalTime > uEEntityAction2.LocalTime)
				{
					uEEntityAction = uEEntityAction2;
				}
			}
			return uEEntityAction;
		}

		internal void OnEntityLoaded(UEEntityMessageParam param)
		{
			if (param.LoadType == UEMODEL_TYPE.ENTITY)
			{
				StartCacheAction();
			}
		}

		public void StartCacheAction()
		{
			Dictionary<UEACTIONLAYER, UEActionChannel>.Enumerator enumerator = mActionChannelMap.GetEnumerator();
			while (enumerator.MoveNext())
			{
				enumerator.Current.Value.StartCacheAction();
			}
		}

		internal void Destroy()
		{
			mManActionList = null;
			Dictionary<UEACTIONLAYER, UEActionChannel>.Enumerator enumerator = mActionChannelMap.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.Value != null)
				{
					enumerator.Current.Value.OnDestroy();
				}
			}
			mActionChannelMap.Clear();
			mStopLayers.Clear();
		}

		protected bool PlayChannelAction(UEActionChannel channel, UEEntityAction action, bool restart = false)
		{
			if (channel == null || action == null)
			{
				return false;
			}
			bool value = false;
			mStopLayers.TryGetValue(channel.Layer, out value);
			if (value)
			{
				return true;
			}
			return channel.PlayAction(action, restart);
		}

		protected bool QueueChannelAction(UEActionChannel channel, UEEntityAction action)
		{
			if (channel == null || action == null)
			{
				return false;
			}
			return channel.QueueAction(action);
		}

		public List<string> GetActionNameListByFilter()
		{
			List<string> list = new List<string>();
			if (ActionList == null)
			{
				return list;
			}
			searchIndexToRealIndex.Clear();
			for (int i = 0; i < ActionList.Count; i++)
			{
				if (string.IsNullOrEmpty(mSearchText) || ActionList[i].ActName.ToLower().Contains(mSearchText))
				{
					list.Add(ActionList[i].ActName);
					searchIndexToRealIndex[list.Count - 1] = i;
				}
			}
			return list;
		}

		public void DoSearch()
		{
			mSearchText = mCurSearchText;
		}

		public void SetSearchText(string text)
		{
			mCurSearchText = text;
		}

		public string GetSearchText()
		{
			return mCurSearchText;
		}

		public int GetSearchIndexToRealIndex(int index)
		{
			if (searchIndexToRealIndex.Count == 0)
			{
				GetActionNameListByFilter();
			}
			if (index >= 0 && index < searchIndexToRealIndex.Count)
			{
				return searchIndexToRealIndex[index];
			}
			return -1;
		}

		public void AddAction(UEEntityAction action)
		{
			action.Owner = mParent;
			UEActionAnimation comp = new UEActionAnimation();
			action.AddActionComponent(comp);
			ActionList.Add(action);
		}

		public void RemoveAction(int index)
		{
			if (index >= 0 && index < ActionList.Count)
			{
				ActionList.RemoveAt(index);
			}
		}

		public UEEntityAction GetActionInList(int index)
		{
			if (index >= 0 && index < ActionList.Count)
			{
				return ActionList[index];
			}
			return null;
		}

		protected UEEntityAction GetActionInList(string name)
		{
			for (int i = 0; i < ActionList.Count; i++)
			{
				if (ActionList[i].ActName == name)
				{
					return ActionList[i];
				}
			}
			return null;
		}

		internal bool CloneData(UEActionMan man)
		{
			ActionList = man.ActionList;
			return true;
		}

		public bool Load(UEBinaryFile fs, uint version)
		{
			if (fs == null || fs.Reader == null)
			{
				return false;
			}
			if (ActionList == null)
			{
				ActionList = new List<UEEntityAction>();
			}
			ActionList.Clear();
			int num = fs.Reader.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				UEEntityAction uEEntityAction = new UEEntityAction(default(UEActionParam), mParent);
				if (uEEntityAction.Load(fs, version))
				{
					ActionList.Add(uEEntityAction);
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
			int count = ActionList.Count;
			fs.Writer.Write(count);
			for (int i = 0; i < count; i++)
			{
				ActionList[i].Save(fs);
			}
			return true;
		}

		private void UpdateActionChannels()
		{
			try
			{
				Dictionary<UEACTIONLAYER, UEActionChannel>.Enumerator enumerator = mActionChannelMap.GetEnumerator();
				while (enumerator.MoveNext())
				{
					enumerator.Current.Value.Update();
				}
			}
			catch (Exception ex)
			{
				string text = ((Parent != null) ? Parent.GetModelPath() : string.Empty);
				long num = 0L;
				if (Parent != null && Parent.Entity != null)
				{
					num = Parent.Entity.GUID;
				}
				UELogMan.LogError("UpdateActionChannels: " + mActionChannelMap.Count + " model: " + text + " entity: " + num);
				UELogMan.LogException(ex);
			}
		}

		public static int DecSortAction(UEEntityAction left, UEEntityAction right)
		{
			return -IncSortAction(left, right);
		}

		public static int IncSortAction(UEEntityAction left, UEEntityAction right)
		{
			if (left == null || right == null || string.IsNullOrEmpty(left.ActName) || string.IsNullOrEmpty(right.ActName))
			{
				return 1;
			}
			int length = left.ActName.Length;
			int length2 = right.ActName.Length;
			int num = Math.Min(length, length2);
			for (int i = 0; i < num; i++)
			{
				int spellByOneChar = GetSpellByOneChar(left.ActName[i]);
				int spellByOneChar2 = GetSpellByOneChar(right.ActName[i]);
				if (spellByOneChar > spellByOneChar2)
				{
					return 1;
				}
				if (spellByOneChar < spellByOneChar2)
				{
					return -1;
				}
			}
			if (length < length2)
			{
				return -1;
			}
			if (length == length2)
			{
				return 0;
			}
			return 1;
		}

		public static int GetSpellByOneChar(char onechar)
		{
			string s = onechar.ToString();
			byte[] bytes = Encoding.Default.GetBytes(s);
			if (bytes.Length > 1)
			{
				int num = bytes[0];
				int num2 = bytes[1];
				int num3 = (num << 8) + num2;
				int[] array = new int[26]
				{
					45217, 45253, 45761, 46318, 46826, 47010, 47297, 47614, 48119, 48119,
					49062, 49324, 49896, 50371, 50614, 50622, 50906, 51387, 51446, 52218,
					52698, 52698, 52698, 52980, 53689, 54481
				};
				for (int i = 0; i < 26; i++)
				{
					int num4 = 55290;
					if (i != 25)
					{
						num4 = array[i + 1];
					}
					if (array[i] <= num3 && num3 < num4)
					{
						return i + 200;
					}
				}
				return 0;
			}
			if (bytes[0] > 94 && bytes[0] < 123)
			{
				return bytes[0] - 32;
			}
			return bytes[0];
		}
	}
}
