using System.Collections.Generic;

namespace UEEngine
{
	public class UEPerformanceWrapper
	{
		protected UEPerformance _Perf;

		protected int _PerfIdx;

		public Dictionary<string, List<ResDebugData>> DicInfo { get; set; }

		public UEPerformanceWrapper(UEPerformance perf, int index)
		{
			_Perf = perf;
			_PerfIdx = index;
		}

		public void AddLoadTime(string name, float time)
		{
			if (!string.IsNullOrEmpty(name))
			{
				if (DicInfo == null)
				{
					DicInfo = new Dictionary<string, List<ResDebugData>>();
				}
				List<ResDebugData> value = null;
				DicInfo.TryGetValue(name, out value);
				if (value == null)
				{
					value = new List<ResDebugData>();
					ResDebugData resDebugData = new ResDebugData();
					resDebugData.Time = time;
					value.Add(resDebugData);
					DicInfo.Add(name, value);
				}
				else
				{
					ResDebugData resDebugData2 = new ResDebugData();
					resDebugData2.Time = time;
					DicInfo[name].Add(resDebugData2);
				}
			}
		}

		public void WriteLog()
		{
			Dictionary<string, List<ResDebugData>>.Enumerator enumerator = DicInfo.GetEnumerator();
			while (enumerator.MoveNext())
			{
				float num = 0f;
				foreach (ResDebugData item in enumerator.Current.Value)
				{
					num += item.Time;
					UELogMan.LogMsg(enumerator.Current.Key + ":" + item.Time);
				}
				UELogMan.LogMsg("range: " + enumerator.Current.Key + " count:" + enumerator.Current.Value.Count + " time: " + num / (float)enumerator.Current.Value.Count);
			}
		}
	}
}
