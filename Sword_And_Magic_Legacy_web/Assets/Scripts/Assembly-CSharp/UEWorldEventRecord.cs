using System.Collections.Generic;
using GNET.Common;
using UEEngine;

public class UEWorldEventRecord
{
	private Dictionary<uint, REGION_EVENT_TRIGGER_TYPE> mDictEventRec = new Dictionary<uint, REGION_EVENT_TRIGGER_TYPE>();

	public bool DataReady { get; set; }

	public UEWorldEventRecord()
	{
		ResetWorldOnceEventRecords();
	}

	public void Init()
	{
	}

	private void ClearEventRecords()
	{
		mDictEventRec.Clear();
	}

	public void ResetWorldOnceEventRecords()
	{
		List<uint> list = new List<uint>();
		Dictionary<uint, REGION_EVENT_TRIGGER_TYPE>.Enumerator enumerator = mDictEventRec.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.Value == REGION_EVENT_TRIGGER_TYPE.WORLD_ONCE)
			{
				list.Add(enumerator.Current.Key);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			mDictEventRec.Remove(list[i]);
		}
	}

	private void RemoveEventRecord(uint idevent)
	{
		if (idevent != 0 && mDictEventRec.ContainsKey(idevent))
		{
			mDictEventRec.Remove(idevent);
		}
	}

	public void SetEventRecord(uint idevent, REGION_EVENT_TRIGGER_TYPE type)
	{
		if (DataReady && idevent != 0 && !mDictEventRec.ContainsKey(idevent))
		{
			mDictEventRec.Add(idevent, type);
		}
	}

	public REGION_EVENT_TRIGGER_TYPE GetEventRecord(uint idevent)
	{
		REGION_EVENT_TRIGGER_TYPE value = REGION_EVENT_TRIGGER_TYPE.NO_LIMIT;
		if (DataReady && mDictEventRec.TryGetValue(idevent, out value))
		{
			return value;
		}
		return value;
	}

	public OctetsStreamLE Marshal(OctetsStreamLE os)
	{
		List<uint> list = new List<uint>();
		Dictionary<uint, REGION_EVENT_TRIGGER_TYPE>.Enumerator enumerator = mDictEventRec.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.Value == REGION_EVENT_TRIGGER_TYPE.LIFE_ONCE)
			{
				list.Add(enumerator.Current.Key);
			}
		}
		os.marshal(list.Count);
		for (int i = 0; i < list.Count; i++)
		{
			os.marshal(list[i]);
		}
		return os;
	}

	public bool UnMarshal(OctetsStreamLE os, int confver)
	{
		int num = os.unmarshal_int();
		for (int i = 0; i < num; i++)
		{
			uint key = os.unmarshal_uint();
			if (!mDictEventRec.ContainsKey(key))
			{
				mDictEventRec.Add(key, REGION_EVENT_TRIGGER_TYPE.LIFE_ONCE);
			}
		}
		DataReady = true;
		UEWorld curWorld = UEGlobal.GetCurWorld();
		if (curWorld != null)
		{
			curWorld.ResetRegionCheckCnt();
		}
		return true;
	}
}
