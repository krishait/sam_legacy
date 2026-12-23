using System.Collections.Generic;
using GNET.Common;
using UEEngine;

public class InfoTask
{
	public uint taskTID;

	public int taskState;

	public uint quality;

	public uint timeStampReceiveTask;

	public uint timeStampLastIO;

	public uint timeUsedOnLastIO;

	public uint timeLimit;

	public long NPCID;

	public List<uint> finishedSubTargetList = new List<uint>();

	public List<uint> subTargetIDList = new List<uint>();

	public List<long> summonedUniteList = new List<long>();

	public Dictionary<uint, uint> slotNumMap = new Dictionary<uint, uint>();

	public void UnMarshal(OctetsStreamLE os)
	{
		taskTID = os.unmarshal_uint();
		taskState = os.unmarshal_int();
		quality = os.unmarshal_uint();
		timeStampReceiveTask = os.unmarshal_uint();
		timeStampLastIO = os.unmarshal_uint();
		timeUsedOnLastIO = os.unmarshal_uint();
		timeLimit = os.unmarshal_uint();
		NPCID = os.unmarshal_long();
		uint num = os.unmarshal_uint();
		for (uint num2 = 0u; num2 < num; num2++)
		{
			finishedSubTargetList.Add(os.unmarshal_uint());
		}
		num = os.unmarshal_uint();
		for (uint num3 = 0u; num3 < num; num3++)
		{
			subTargetIDList.Add(os.unmarshal_uint());
		}
		num = os.unmarshal_uint();
		for (uint num4 = 0u; num4 < num; num4++)
		{
			summonedUniteList.Add(os.unmarshal_long());
		}
		num = os.unmarshal_uint();
		for (uint num5 = 0u; num5 < num; num5++)
		{
			uint key = os.unmarshal_uint();
			uint value = os.unmarshal_uint();
			if (slotNumMap.ContainsKey(key))
			{
				UELogMan.LogError("find the same task key!");
			}
			else
			{
				slotNumMap.Add(key, value);
			}
		}
	}
}
