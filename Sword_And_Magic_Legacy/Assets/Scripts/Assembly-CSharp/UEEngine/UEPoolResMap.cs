using System.Collections.Generic;

namespace UEEngine
{
	public class UEPoolResMap
	{
		public static int MaxStayCount = 5;

		public int MaxInfoCount = 20;

		protected List<UEPoolResInfo> _ListPool = new List<UEPoolResInfo>();

		protected UEPool _Parent;

		protected RES_POOL_PRIORITY _Priority = RES_POOL_PRIORITY.LOW;

		public string Name { get; set; }

		public RES_POOL_PRIORITY Priority
		{
			get
			{
				return _Priority;
			}
			set
			{
				_Priority = value;
			}
		}

		public int Count
		{
			get
			{
				return _ListPool.Count;
			}
		}

		public UEPoolResMap(string name, UEPool parent)
		{
			Name = name;
			_Parent = parent;
		}

		public bool Push(string name, object res)
		{
			if (string.IsNullOrEmpty(name) || res == null)
			{
				return false;
			}
			if (Count >= MaxInfoCount)
			{
				return false;
			}
			UEPoolResInfo item = _Parent.CreateInfo(res);
			_ListPool.Add(item);
			return true;
		}

		public object Pop(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				UELogMan.LogWarning(" Name Is NULL or Empty :pool ");
				return null;
			}
			for (int i = 0; i < _ListPool.Count; i++)
			{
				if (_ListPool[i].Status == PoolObjStatus.IDLE && _ListPool[i].ResObj != null)
				{
					_ListPool[i].Status = PoolObjStatus.BUSY;
					return _ListPool[i].ResObj;
				}
			}
			return null;
		}

		public bool ReleaseRes(string name, long hashcode)
		{
			if (string.IsNullOrEmpty(name))
			{
				return false;
			}
			UEPoolResInfo resInfo = GetResInfo(hashcode);
			if (resInfo != null)
			{
				resInfo.Status = PoolObjStatus.IDLE;
				resInfo.DestroyTime = UEPoolResInfo.MAXLEFTTIME;
				return true;
			}
			return false;
		}

		public void Update()
		{
			for (int num = _ListPool.Count - 1; num >= 0; num--)
			{
				if (_ListPool[num].Status != PoolObjStatus.BUSY)
				{
					_ListPool[num].Update();
					if (_ListPool[num].DestroyTime <= 0f && _ListPool[num].Status == PoolObjStatus.DEL)
					{
						_ListPool.RemoveAt(num);
					}
				}
			}
		}

		public void OnDestroy()
		{
			for (int i = 0; i < _ListPool.Count; i++)
			{
				_ListPool[i].Release();
			}
			_ListPool.Clear();
		}

		public void OnLeaveScene()
		{
			int num = 0;
			for (int num2 = _ListPool.Count - 1; num2 >= 0; num2--)
			{
				if (_ListPool[num2].Status != PoolObjStatus.BUSY)
				{
					num++;
					if (num >= MaxStayCount)
					{
						_ListPool[num2].Release();
						_ListPool.RemoveAt(num2);
					}
				}
			}
		}

		public void DestroyResInfo(long id)
		{
			for (int i = 0; i < _ListPool.Count; i++)
			{
				if (_ListPool[i].Status != PoolObjStatus.BUSY && _ListPool[i].HashCode == id)
				{
					_ListPool[i].Release();
					_ListPool.RemoveAt(i);
					break;
				}
			}
		}

		public UEPoolResInfo GetResInfo(long id)
		{
			for (int i = 0; i < _ListPool.Count; i++)
			{
				if (_ListPool[i].HashCode == id)
				{
					return _ListPool[i];
				}
			}
			return null;
		}
	}
}
