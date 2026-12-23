using System.Collections.Generic;

namespace UEEngine
{
	public class UEEffectPool : UEPool
	{
		protected List<UEEffect> _EffectLst = new List<UEEffect>();

		public override void PreLoad(string name)
		{
			UEEffect effect = GetEffect(name);
			if (effect != null)
			{
				UEPoolResInfo resInfo = GetResInfo(name, effect.ID);
				if (resInfo != null)
				{
					resInfo.Status = PoolObjStatus.IDLE;
				}
				effect.Visible = false;
				if (!effect.IsLoaded())
				{
					effect.Load();
				}
			}
		}

		public override bool Push(string name, object res)
		{
			if (string.IsNullOrEmpty(name))
			{
				return false;
			}
			if (!base.Push(name, res))
			{
				AddEffect(res);
			}
			return true;
		}

		public override UEPoolResInfo CreateInfo(object res)
		{
			UEPoolEffectRes uEPoolEffectRes = new UEPoolEffectRes();
			uEPoolEffectRes.ResObj = res;
			uEPoolEffectRes.HashCode = (res as UEEffect).ID;
			uEPoolEffectRes.Status = PoolObjStatus.BUSY;
			return uEPoolEffectRes;
		}

		public override bool ReleaseRes(string name, long hashcode)
		{
			if (string.IsNullOrEmpty(name))
			{
				return false;
			}
			UEPoolResInfo resInfo = GetResInfo(name, hashcode);
			if (resInfo != null)
			{
				return resInfo.ReleaseRes();
			}
			return DelEffect(hashcode);
		}

		public override void OnLeaveScene()
		{
			base.OnLeaveScene();
			for (int num = _EffectLst.Count - 1; num >= 0; num--)
			{
				_EffectLst[num].Destroy();
			}
			_EffectLst.Clear();
		}

		public override void OnDestroy()
		{
			base.OnDestroy();
			for (int i = 0; i < _EffectLst.Count; i++)
			{
				_EffectLst[i].Destroy();
			}
			_EffectLst.Clear();
		}

		public bool ReleaseRes(long hashcode)
		{
			Dictionary<string, UEPoolResMap>.Enumerator enumerator = _PoolDic.GetEnumerator();
			while (enumerator.MoveNext())
			{
				UEPoolResInfo resInfo = enumerator.Current.Value.GetResInfo(hashcode);
				if (resInfo != null)
				{
					return resInfo.ReleaseRes();
				}
			}
			DelEffect(hashcode);
			return false;
		}

		public void AddEffect(object res)
		{
			if (!_EffectLst.Contains(res as UEEffect))
			{
				_EffectLst.Add(res as UEEffect);
			}
		}

		public bool DelEffect(long id)
		{
			for (int num = _EffectLst.Count - 1; num >= 0; num--)
			{
				if (_EffectLst[num].ID == id)
				{
					_EffectLst[num].Destroy();
					_EffectLst.RemoveAt(num);
					return true;
				}
			}
			return false;
		}

		public static UEEffect GetEffect(string name)
		{
			return null;
		}
	}
}
