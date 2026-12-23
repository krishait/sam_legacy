using System.Collections.Generic;

namespace UEEngine
{
	public class UEPool
	{
		public int MaxCount = 200;

		protected Dictionary<string, UEPoolResMap> _PoolDic = new Dictionary<string, UEPoolResMap>();

		public Dictionary<string, UEPoolResMap> PoolDic
		{
			get
			{
				return _PoolDic;
			}
		}

		public int ResCountInPool()
		{
			int num = 0;
			Dictionary<string, UEPoolResMap>.Enumerator enumerator = _PoolDic.GetEnumerator();
			while (enumerator.MoveNext())
			{
				num += enumerator.Current.Value.Count;
			}
			return num;
		}

		public virtual void PreLoad(string name)
		{
		}

		public virtual UEPoolResInfo CreateInfo(object res)
		{
			UEPoolResInfo uEPoolResInfo = new UEPoolResInfo();
			uEPoolResInfo.ResObj = res;
			uEPoolResInfo.HashCode = res.GetHashCode();
			uEPoolResInfo.Status = PoolObjStatus.BUSY;
			return uEPoolResInfo;
		}

		public virtual bool Push(string name, object res)
		{
			if (string.IsNullOrEmpty(name) || res == null)
			{
				return false;
			}
			if (ResCountInPool() >= MaxCount)
			{
				return false;
			}
			UEPoolResMap uEPoolResMap = GetPoolMap(name);
			if (uEPoolResMap == null)
			{
				uEPoolResMap = new UEPoolResMap(name, this);
				_PoolDic.Add(name, uEPoolResMap);
			}
			return uEPoolResMap.Push(name, res);
		}

		public virtual object Pop(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				UELogMan.LogWarning(" Name Is NULL or Empty :pool ");
				return null;
			}
			UEPoolResMap poolMap = GetPoolMap(name);
			if (poolMap == null)
			{
				return null;
			}
			return poolMap.Pop(name);
		}

		public virtual bool ReleaseRes(string name, long hashcode)
		{
			if (string.IsNullOrEmpty(name))
			{
				return false;
			}
			UEPoolResMap poolMap = GetPoolMap(name);
			if (poolMap == null)
			{
				return false;
			}
			return poolMap.ReleaseRes(name, hashcode);
		}

		public virtual void Update()
		{
			Dictionary<string, UEPoolResMap>.Enumerator enumerator = _PoolDic.GetEnumerator();
			while (enumerator.MoveNext())
			{
				enumerator.Current.Value.Update();
			}
		}

		public virtual void OnDestroy()
		{
			Dictionary<string, UEPoolResMap>.Enumerator enumerator = _PoolDic.GetEnumerator();
			while (enumerator.MoveNext())
			{
				enumerator.Current.Value.OnDestroy();
			}
			_PoolDic.Clear();
		}

		public virtual void OnLeaveScene()
		{
			Dictionary<string, UEPoolResMap>.Enumerator enumerator = _PoolDic.GetEnumerator();
			while (enumerator.MoveNext())
			{
				enumerator.Current.Value.OnLeaveScene();
			}
		}

		public virtual void DestroyResInfo(string name, long hashcode)
		{
			UEPoolResMap poolMap = GetPoolMap(name);
			if (poolMap != null)
			{
				poolMap.DestroyResInfo(hashcode);
			}
		}

		public UEPoolResInfo GetResInfo(string name, long hashcode)
		{
			UEPoolResMap poolMap = GetPoolMap(name);
			if (poolMap == null)
			{
				return null;
			}
			return poolMap.GetResInfo(hashcode);
		}

		public UEPoolResMap GetPoolMap(string name)
		{
			if (_PoolDic.ContainsKey(name))
			{
				return _PoolDic[name];
			}
			return null;
		}
	}
}
