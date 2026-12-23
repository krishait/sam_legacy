using System.Collections.Generic;

namespace UEEngine
{
	public class UEPerformance
	{
		private Dictionary<PERF_TYPE, UEPerformanceWrapper> mDicPerformance = new Dictionary<PERF_TYPE, UEPerformanceWrapper>();

		private static UEPerformance mPerform;

		public UEPerformance()
		{
			mDicPerformance.Add(PERF_TYPE.PERF_RD_ESWORLD, new UEPerformanceWrapper(this, 3));
			mDicPerformance.Add(PERF_TYPE.PERF_ELSET_PLAYER, new UEPerformanceWrapper(this, 81));
			mDicPerformance.Add(PERF_TYPE.PERF_NPCT_MODEL, new UEPerformanceWrapper(this, 94));
		}

		public static UEPerformance GetInstance()
		{
			if (mPerform == null)
			{
				mPerform = new UEPerformance();
			}
			return mPerform;
		}

		public void Release()
		{
			mDicPerformance.Clear();
		}

		public void WriteAllLog()
		{
			Dictionary<PERF_TYPE, UEPerformanceWrapper>.Enumerator enumerator = mDicPerformance.GetEnumerator();
			while (enumerator.MoveNext())
			{
				enumerator.Current.Value.WriteLog();
			}
		}

		public void AddLoadWorldTime(string name, float time)
		{
			mDicPerformance[PERF_TYPE.PERF_RD_ESWORLD].AddLoadTime(name, time);
		}

		public void AddLoadNpcTime(string name, float time)
		{
			mDicPerformance[PERF_TYPE.PERF_ELSET_PLAYER].AddLoadTime(name, time);
		}

		public void AddLoadPlayerTime(string name, float time)
		{
			mDicPerformance[PERF_TYPE.PERF_NPCT_MODEL].AddLoadTime(name, time);
		}
	}
}
