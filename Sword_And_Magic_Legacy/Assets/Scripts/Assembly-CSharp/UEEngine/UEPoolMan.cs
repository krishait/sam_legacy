using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	public class UEPoolMan
	{
		private List<UEPool> _PoolLst = new List<UEPool>();

		public GameObject PoolManObj { get; set; }

		public UEEffectPool EffectPool { get; set; }

		public UEPoolMan()
		{
			EffectPool = new UEEffectPool();
			_PoolLst.Add(EffectPool);
		}

		public void Update()
		{
			if (_PoolLst.Count != 0)
			{
				for (int i = 0; i < _PoolLst.Count; i++)
				{
					_PoolLst[i].Update();
				}
			}
		}

		public void Destroy()
		{
			for (int num = _PoolLst.Count - 1; num >= 0; num--)
			{
				_PoolLst[num].OnDestroy();
			}
			_PoolLst.Clear();
			if (null != PoolManObj)
			{
				if (UEEngineRoot.IsEditor)
				{
					UEGameObjectUtil.Destroy(PoolManObj);
				}
				else
				{
					UEGameObjectUtil.Destroy(PoolManObj);
				}
			}
			PoolManObj = null;
		}

		public void OnLeaveScene()
		{
			for (int num = _PoolLst.Count - 1; num >= 0; num--)
			{
				_PoolLst[num].OnLeaveScene();
			}
		}
	}
}
