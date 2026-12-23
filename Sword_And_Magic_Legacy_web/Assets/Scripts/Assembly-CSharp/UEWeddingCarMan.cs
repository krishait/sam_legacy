using System.Collections.Generic;
using UnityEngine;

public class UEWeddingCarMan : UEManager
{
	public class WeddingParam
	{
		public long BrideId;

		public long GroomId;
	}

	private List<UEWeddingCar> mWeddingCars = new List<UEWeddingCar>();

	public UEWeddingCarMan(UEWorld world)
		: base(world)
	{
		base.idManger = 4;
		base.ManObj = UEMonoTools.NewGameObject("WeddingCars");
		Object.DontDestroyOnLoad(base.ManObj);
	}

	public void Parade(long brideId, long groomId, long StartTime, int weddIndex)
	{
		MARRIED_CONFIG marryConfig = UEDataUtil.GetMarryConfig();
		if (marryConfig == null || UEGlobal.GetCurWorld() == null || UEGlobal.GetCurWorld().InstanceID != marryConfig.world_tid)
		{
			return;
		}
		int num = UEGlobal.GetGame().GetServGMTTime() - (int)StartTime;
		if (marryConfig.cruise_duration >= num)
		{
			int time = num * 1000;
			UEWeddingCar uEWeddingCar = GetWeddingCar(brideId, groomId);
			if (uEWeddingCar == null)
			{
				WeddingParam weddingParam = new WeddingParam();
				weddingParam.BrideId = brideId;
				weddingParam.GroomId = groomId;
				uEWeddingCar = new UEWeddingCar(weddingParam);
				uEWeddingCar.SetParent(base.ManObj.transform);
				mWeddingCars.Add(uEWeddingCar);
			}
			uEWeddingCar.Parade((uint)time, weddIndex);
		}
	}

	public UEWeddingCar GetWeddingCar(long brideId, long groomId)
	{
		for (int i = 0; i < mWeddingCars.Count; i++)
		{
			if (mWeddingCars[i].GetBrideId() == brideId && mWeddingCars[i].GetGroomId() == groomId)
			{
				return mWeddingCars[i];
			}
		}
		return null;
	}

	public UEWeddingCar GetWeddingCar(long roleId)
	{
		for (int i = 0; i < mWeddingCars.Count; i++)
		{
			if (mWeddingCars[i].GetBrideId() == roleId || mWeddingCars[i].GetGroomId() == roleId)
			{
				return mWeddingCars[i];
			}
		}
		return null;
	}

	public override void Tick(uint deltime)
	{
		for (int i = 0; i < mWeddingCars.Count; i++)
		{
			mWeddingCars[i].Tick(deltime);
		}
		for (int j = 0; j < mWeddingCars.Count; j++)
		{
			if (!mWeddingCars[j].IsParade)
			{
				mWeddingCars[j].Release();
				mWeddingCars.RemoveAt(j);
				j--;
			}
		}
	}

	public override bool OnLeaveWorld()
	{
		base.OnLeaveWorld();
		for (int i = 0; i < mWeddingCars.Count; i++)
		{
			if (mWeddingCars[i] != null)
			{
				mWeddingCars[i].OnLeaveWorld();
				mWeddingCars[i].Release();
				mWeddingCars[i] = null;
			}
		}
		mWeddingCars.Clear();
		return true;
	}
}
