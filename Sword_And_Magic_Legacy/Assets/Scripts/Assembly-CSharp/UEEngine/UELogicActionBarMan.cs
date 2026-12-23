using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace UEEngine
{
	public class UELogicActionBarMan
	{
		protected Dictionary<UEACTIONLAYER, UELogicActionBarChannel> mActionChannelMap = new Dictionary<UEACTIONLAYER, UELogicActionBarChannel>();

		protected List<UELogicActionBar> mManActionList = new List<UELogicActionBar>();

		protected UEModel mParent;

		protected UELogicActionBar mCurActiveAct;

		protected bool mActionChanged;

		internal UELogicActionBar CurAvtiveAct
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

		public List<UELogicActionBar> ActionList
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

		public UELogicActionBarMan(UEModel actor)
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

		internal Dictionary<UEACTIONLAYER, UELogicActionBarChannel> GetActionChannelMap()
		{
			return mActionChannelMap;
		}

		public UELogicActionBar PlayAct(int index, UEActorEntity target, ref UELogicActionBar oriaction, EffectLV effectlv = EffectLV.NORMAL)
		{
			if (!UEEngineRoot.IsEditor)
			{
				return null;
			}
			UELogicActionBar actionInList = GetActionInList(index);
			if (actionInList == null || actionInList.ActionData == null)
			{
				return null;
			}
			UEActionParam param = new UEActionParam(actionInList.ActionData.ActName);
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

		public UELogicActionBar PlayAct(UEActionParam param, ref UELogicActionBar oriaction)
		{
			if (!UEEngineRoot.IsEditor)
			{
				return null;
			}
			if (string.IsNullOrEmpty(param.actName))
			{
				return null;
			}
			UELogicActionBar actionInList = GetActionInList(param.actName);
			if (actionInList == null || actionInList.ActionData == null)
			{
				return null;
			}
			UELogicActionBarChannel value = null;
			if (!mActionChannelMap.TryGetValue(actionInList.ActionLayer, out value))
			{
				value = new UELogicActionBarChannel(actionInList.ActionLayer, this);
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
			UELogicActionBar uELogicActionBar = new UELogicActionBar(param, mParent);
			uELogicActionBar.SetActionData(actionInList.ActionData);
			uELogicActionBar.LifeOver = true;
			if (!PlayChannelAction(value, uELogicActionBar, param.restart))
			{
				uELogicActionBar.OnDestroy();
				return null;
			}
			oriaction = actionInList;
			return GetAction(param.actName);
		}

		public UELogicActionBar QueueAction(int index, UEActorEntity target)
		{
			if (!UEEngineRoot.IsEditor)
			{
				return null;
			}
			UELogicActionBar actionInList = GetActionInList(index);
			if (actionInList == null || actionInList.ActionData == null)
			{
				return null;
			}
			UEActionParam param = new UEActionParam(actionInList.ActionData.ActName);
			param.targetentityid = target.ID;
			QueueAction(param);
			return actionInList;
		}

		public void StopAction(int index)
		{
			if (UEEngineRoot.IsEditor)
			{
				UELogicActionBar actionInList = GetActionInList(index);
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
			return true;
		}

		public bool PreLoad(string actname)
		{
			if (string.IsNullOrEmpty(actname))
			{
				return false;
			}
			return true;
		}

		public bool PlayAction(UEActionParam param)
		{
			if (string.IsNullOrEmpty(param.actName))
			{
				return false;
			}
			UELogicActionBar actionInList = GetActionInList(param.actName);
			if (actionInList == null)
			{
				return false;
			}
			UEACTIONLAYER actionLayer = actionInList.ActionLayer;
			UELogicActionBarChannel value = null;
			if (!mActionChannelMap.TryGetValue(actionLayer, out value))
			{
				value = new UELogicActionBarChannel(actionLayer, this);
				mActionChannelMap.Add(actionLayer, value);
			}
			if (!param.restart && value.IsActionPlaying(param.actName))
			{
				return false;
			}
			UELogicActionBar uELogicActionBar = new UELogicActionBar(param, mParent);
			if (!uELogicActionBar.SetActionData(actionInList.ActionData))
			{
				uELogicActionBar.OnDestroy();
				return false;
			}
			uELogicActionBar.Percent = ((param.playSpeed != 0f) ? (1f / param.playSpeed) : 0f);
			uELogicActionBar.LifeOver = true;
			if (!PlayChannelAction(value, uELogicActionBar, param.restart))
			{
				uELogicActionBar.OnDestroy();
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
			UELogicActionBar actionInList = GetActionInList(param.actName);
			if (actionInList == null)
			{
				UELogMan.LogMsg("QueueAction no action of name: " + param.actName + " entity:" + Parent.Entity.PathName + " guid:" + Parent.Entity.GUID);
				return false;
			}
			UEACTIONLAYER actionLayer = actionInList.ActionLayer;
			UELogicActionBarChannel value = null;
			if (!mActionChannelMap.TryGetValue(actionLayer, out value))
			{
				value = new UELogicActionBarChannel(actionLayer, this);
				mActionChannelMap.Add(actionLayer, value);
			}
			if (value == null || !value.CanAddToQueueAction(param.actName))
			{
				return false;
			}
			UELogicActionBar uELogicActionBar = new UELogicActionBar(param, mParent);
			if (!uELogicActionBar.SetActionData(actionInList.ActionData))
			{
				uELogicActionBar.OnDestroy();
				return false;
			}
			uELogicActionBar.LifeOver = true;
			if (!QueueChannelAction(value, uELogicActionBar))
			{
				uELogicActionBar.OnDestroy();
				return false;
			}
			return true;
		}

		public UELogicActionBar GetAction(string actname)
		{
			if (string.IsNullOrEmpty(actname))
			{
				return null;
			}
			Dictionary<UEACTIONLAYER, UELogicActionBarChannel>.Enumerator enumerator = mActionChannelMap.GetEnumerator();
			while (enumerator.MoveNext())
			{
				UELogicActionBarChannel value = enumerator.Current.Value;
				if (value != null && value.IsActionPlaying(actname))
				{
					return value.ActiveAct;
				}
			}
			return null;
		}

		public bool StopActionByName(string name)
		{
			Dictionary<UEACTIONLAYER, UELogicActionBarChannel>.Enumerator enumerator = mActionChannelMap.GetEnumerator();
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

		internal void StopAllChannelAction()
		{
			Dictionary<UEACTIONLAYER, UELogicActionBarChannel>.Enumerator enumerator = mActionChannelMap.GetEnumerator();
			while (enumerator.MoveNext())
			{
				enumerator.Current.Value.StopAllAction();
			}
		}

		internal void StopChannelExceptDeath()
		{
			Dictionary<UEACTIONLAYER, UELogicActionBarChannel>.Enumerator enumerator = mActionChannelMap.GetEnumerator();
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
			UELogicActionBar curActiveChannelAction = GetCurActiveChannelAction();
			if (curActiveChannelAction != mCurActiveAct)
			{
				mCurActiveAct = curActiveChannelAction;
				DoChangeHanger();
				CheckAnimation();
			}
		}

		public void CheckAnimation()
		{
			if (mCurActiveAct != null && !mCurActiveAct.CheckAnim())
			{
			}
		}

		public UELogicActionBar GetCurActiveChannelAction()
		{
			UELogicActionBar uELogicActionBar = null;
			Dictionary<UEACTIONLAYER, UELogicActionBarChannel>.Enumerator enumerator = mActionChannelMap.GetEnumerator();
			while (enumerator.MoveNext())
			{
				UELogicActionBar uELogicActionBar2 = ((enumerator.Current.Value == null) ? null : enumerator.Current.Value.ActiveAct);
				if (uELogicActionBar2 == null)
				{
					continue;
				}
				if (uELogicActionBar == null)
				{
					uELogicActionBar = uELogicActionBar2;
					continue;
				}
				UEAnimationLayer highestLayer = uELogicActionBar.GetHighestLayer();
				UEAnimationLayer highestLayer2 = uELogicActionBar2.GetHighestLayer();
				if (highestLayer2 > highestLayer)
				{
					uELogicActionBar = uELogicActionBar2;
				}
				else if (highestLayer2 == highestLayer && uELogicActionBar.LocalTime > uELogicActionBar2.LocalTime)
				{
					uELogicActionBar = uELogicActionBar2;
				}
			}
			return uELogicActionBar;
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
			Dictionary<UEACTIONLAYER, UELogicActionBarChannel>.Enumerator enumerator = mActionChannelMap.GetEnumerator();
			while (enumerator.MoveNext())
			{
				enumerator.Current.Value.StartCacheAction();
			}
		}

		internal void Destroy()
		{
			mManActionList = null;
			Dictionary<UEACTIONLAYER, UELogicActionBarChannel>.Enumerator enumerator = mActionChannelMap.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.Value != null)
				{
					enumerator.Current.Value.OnDestroy();
				}
			}
			mActionChannelMap.Clear();
		}

		protected bool PlayChannelAction(UELogicActionBarChannel channel, UELogicActionBar action, bool restart = false)
		{
			if (channel == null || action == null)
			{
				return false;
			}
			return channel.PlayAction(action, restart);
		}

		protected bool QueueChannelAction(UELogicActionBarChannel channel, UELogicActionBar action)
		{
			if (channel == null || action == null)
			{
				return false;
			}
			return channel.QueueAction(action);
		}

		public List<string> GetActionNameList()
		{
			List<string> list = new List<string>();
			if (ActionList == null)
			{
				return list;
			}
			for (int i = 0; i < ActionList.Count; i++)
			{
				list.Add(ActionList[i].ActionData.ActName);
			}
			return list;
		}

		public void AddAction(UELogicActionBar action)
		{
			action.Owner = mParent;
			UEActionAnimation uEActionAnimation = new UEActionAnimation();
			action.AddAction();
			ActionList.Add(action);
		}

		public void RemoveAction(int index)
		{
			if (index >= 0 && index < ActionList.Count)
			{
				ActionList.RemoveAt(index);
			}
		}

		public UELogicActionBar GetActionInList(int index)
		{
			if (index >= 0 && index < ActionList.Count)
			{
				return ActionList[index];
			}
			return null;
		}

		protected UELogicActionBar GetActionInList(string name)
		{
			for (int i = 0; i < ActionList.Count; i++)
			{
				if (ActionList[i].IsActionBar(name))
				{
					return ActionList[i];
				}
			}
			return null;
		}

		internal bool SetData(UELogicActionBarMan man)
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
				ActionList = new List<UELogicActionBar>();
			}
			ActionList.Clear();
			int num = fs.Reader.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				UELogicActionBar uELogicActionBar = new UELogicActionBar(default(UEActionParam), mParent);
				if (uELogicActionBar.Load(fs, version))
				{
					ActionList.Add(uELogicActionBar);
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
			Dictionary<UEACTIONLAYER, UELogicActionBarChannel>.Enumerator enumerator = mActionChannelMap.GetEnumerator();
			while (enumerator.MoveNext())
			{
				enumerator.Current.Value.Update();
			}
		}

		public static int DecSortAction(UELogicActionBar left, UELogicActionBar right)
		{
			return -IncSortAction(left, right);
		}

		public static int IncSortAction(UELogicActionBar left, UELogicActionBar right)
		{
			if (left == null || right == null || string.IsNullOrEmpty(left.ActionData.ActName) || string.IsNullOrEmpty(right.ActionData.ActName))
			{
				return 1;
			}
			int length = left.ActionData.ActName.Length;
			int length2 = right.ActionData.ActName.Length;
			int num = Math.Min(length, length2);
			for (int i = 0; i < num; i++)
			{
				int spellByOneChar = GetSpellByOneChar(left.ActionData.ActName[i]);
				int spellByOneChar2 = GetSpellByOneChar(right.ActionData.ActName[i]);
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
