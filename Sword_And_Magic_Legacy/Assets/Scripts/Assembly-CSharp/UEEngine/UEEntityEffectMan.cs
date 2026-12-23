using System.Collections.Generic;

namespace UEEngine
{
	public class UEEntityEffectMan : UEEntityComponent
	{
		protected Dictionary<long, EffectParam> mAddList = new Dictionary<long, EffectParam>();

		protected Dictionary<long, EffectParam> _EffectLst = new Dictionary<long, EffectParam>();

		internal long AddEffect(EffectParam param)
		{
			long result = -1L;
			if (string.IsNullOrEmpty(param.Name))
			{
				return result;
			}
			if (!base.Entity.IsLoaded())
			{
				result = param.GetEffect(base.Entity, param.EffectLv, false);
				if (result != -1 && !mAddList.ContainsKey(result))
				{
					mAddList.Add(result, param);
				}
			}
			else
			{
				result = param.GetEffect(base.Entity, param.EffectLv);
				if (result != -1 && !_EffectLst.ContainsKey(result))
				{
					_EffectLst.Add(result, param);
				}
			}
			return result;
		}

		internal UEEntity GetEffectByID(long id)
		{
			EffectParam effectInAddList = GetEffectInAddList(id);
			if (effectInAddList == null)
			{
				effectInAddList = GetEffectInList(id);
				if (effectInAddList != null)
				{
					return effectInAddList.Effect;
				}
				return null;
			}
			return effectInAddList.Effect;
		}

		internal bool RemoveEffect(long id)
		{
			EffectParam effectInAddList = GetEffectInAddList(id);
			if (effectInAddList == null)
			{
				effectInAddList = GetEffectInList(id);
				if (effectInAddList != null)
				{
					effectInAddList.Destroy();
					_EffectLst.Remove(id);
					return true;
				}
				return false;
			}
			effectInAddList.Destroy();
			mAddList.Remove(id);
			return true;
		}

		internal bool RemoveEffect(UEEffect effect)
		{
			if (effect == null)
			{
				return false;
			}
			return RemoveEffect(effect.UseMask);
		}

		protected EffectParam GetEffectInList(long id)
		{
			if (_EffectLst.ContainsKey(id))
			{
				return _EffectLst[id];
			}
			return null;
		}

		protected EffectParam GetEffectInAddList(long id)
		{
			if (mAddList.ContainsKey(id))
			{
				return mAddList[id];
			}
			return null;
		}

		internal override void OnDestroy()
		{
			Dictionary<long, EffectParam>.Enumerator enumerator = mAddList.GetEnumerator();
			while (enumerator.MoveNext())
			{
				enumerator.Current.Value.Destroy();
			}
			mAddList.Clear();
			enumerator = _EffectLst.GetEnumerator();
			while (enumerator.MoveNext())
			{
				enumerator.Current.Value.Destroy();
			}
			_EffectLst.Clear();
		}

		internal override void OnLoadGameObject()
		{
			Dictionary<long, EffectParam>.Enumerator enumerator = mAddList.GetEnumerator();
			while (enumerator.MoveNext())
			{
				enumerator.Current.Value.ApplyEffectInfo(base.Entity);
			}
			mAddList.Clear();
		}

		protected void OnNotFollowBindCallBack()
		{
		}
	}
}
