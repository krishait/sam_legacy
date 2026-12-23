using System.Collections.Generic;

namespace UEEngine
{
	public class UEAttackActionMan
	{
		private List<UEAttackAction> mAttackActionList = new List<UEAttackAction>();

		private Dictionary<string, List<UEAttackAction>> mPreLoadDic = new Dictionary<string, List<UEAttackAction>>();

		public void Update()
		{
			if (mAttackActionList.Count != 0)
			{
				for (int i = 0; i < mAttackActionList.Count; i++)
				{
					mAttackActionList[i].Update();
				}
				if (!UEEngineRoot.IsEditor)
				{
					DestroyInValid();
				}
			}
		}

		public void PreLoad(UEAttackActionParam param)
		{
			if (!mPreLoadDic.ContainsKey(param.AttName))
			{
				UEAttackAction uEAttackAction = new UEAttackAction(param);
				uEAttackAction.PreLoadData();
				if (!mPreLoadDic.ContainsKey(param.AttName))
				{
					List<UEAttackAction> list = new List<UEAttackAction>();
					list.Add(uEAttackAction);
					mPreLoadDic.Add(param.AttName, list);
				}
				else
				{
					mPreLoadDic[param.AttName].Add(uEAttackAction);
				}
			}
		}

		public UEAttackAction AddAttackAction(UEAttackActionParam param)
		{
			UEAttackAction uEAttackAction = GetPreLoadAttackAction(param.AttName);
			if (uEAttackAction == null)
			{
				uEAttackAction = new UEAttackAction(param);
			}
			else
			{
				uEAttackAction.Param = param;
				uEAttackAction.PlayState = ATTACK_ACTION_PLAY_STATE.LOADED_DATA;
			}
			mAttackActionList.Add(uEAttackAction);
			return uEAttackAction;
		}

		public void PlayAttackAction(int guid)
		{
			UEAttackAction attackAction = GetAttackAction(guid);
			if (attackAction != null && attackAction.CanPlayCachedAction())
			{
				attackAction.BeginAction();
			}
		}

		public void StopAttackAction(int guid)
		{
			UEAttackAction attackAction = GetAttackAction(guid);
			if (attackAction != null)
			{
				attackAction.Stop();
			}
		}

		public void RemoveAttackAction(int guid)
		{
			for (int i = 0; i < mAttackActionList.Count; i++)
			{
				if (mAttackActionList[i].GetHashCode() == guid)
				{
					mAttackActionList[i].Stop();
					mAttackActionList.RemoveAt(i);
					break;
				}
			}
		}

		public void OnLeaveScene()
		{
			Dictionary<string, List<UEAttackAction>>.Enumerator enumerator = mPreLoadDic.GetEnumerator();
			while (enumerator.MoveNext())
			{
				for (int num = enumerator.Current.Value.Count - 1; num >= 0; num--)
				{
					enumerator.Current.Value[num].Stop();
				}
				enumerator.Current.Value.Clear();
			}
			mPreLoadDic.Clear();
		}

		public void Destroy()
		{
			Dictionary<string, List<UEAttackAction>>.Enumerator enumerator = mPreLoadDic.GetEnumerator();
			while (enumerator.MoveNext())
			{
				for (int num = enumerator.Current.Value.Count - 1; num >= 0; num--)
				{
					enumerator.Current.Value[num].Stop();
				}
				enumerator.Current.Value.Clear();
			}
			mPreLoadDic.Clear();
			for (int num2 = mAttackActionList.Count - 1; num2 >= 0; num2--)
			{
				mAttackActionList[num2].Stop();
			}
			mAttackActionList.Clear();
		}

		public void DestroyInValid()
		{
			if (mAttackActionList.Count == 0)
			{
				return;
			}
			for (int num = mAttackActionList.Count - 1; num >= 0; num--)
			{
				if (mAttackActionList[num].IsStop())
				{
					mAttackActionList[num].Stop();
					mAttackActionList.RemoveAt(num);
				}
			}
		}

		public UEAttackAction GetAttackAction(int guid)
		{
			for (int i = 0; i < mAttackActionList.Count; i++)
			{
				if (mAttackActionList[i].GetHashCode() == guid)
				{
					return mAttackActionList[i];
				}
			}
			return null;
		}

		public UEAttackAction GetPreLoadAttackAction(string name)
		{
			if (!mPreLoadDic.ContainsKey(name))
			{
				return null;
			}
			List<UEAttackAction> list = mPreLoadDic[name];
			if (list != null && list.Count > 0)
			{
				UEAttackAction result = list[0];
				list.RemoveAt(0);
				if (list.Count == 0)
				{
					mPreLoadDic.Remove(name);
				}
				return result;
			}
			return null;
		}
	}
}
