using UnityEngine;

namespace UEEngine
{
	public class UEPoolResInfo
	{
		public static float MAXLEFTTIME = 30f;

		public object ResObj;

		public long HashCode;

		public PoolObjStatus Status;

		public float DestroyTime = MAXLEFTTIME;

		public virtual bool ReleaseRes()
		{
			if (Status == PoolObjStatus.BUSY)
			{
				Status = PoolObjStatus.IDLE;
				DestroyTime = MAXLEFTTIME;
				return true;
			}
			return false;
		}

		public virtual void Release()
		{
			ResObj = null;
			HashCode = 0L;
			Status = PoolObjStatus.NONE;
			DestroyTime = MAXLEFTTIME;
		}

		public virtual void Update()
		{
			if (Status == PoolObjStatus.DEL)
			{
				DestroyTime -= Time.deltaTime;
			}
		}

		public virtual void OnDestroy()
		{
			ResObj = null;
			HashCode = 0L;
			Status = PoolObjStatus.NONE;
			DestroyTime = MAXLEFTTIME;
		}
	}
}
