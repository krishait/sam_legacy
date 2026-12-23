using System.Collections.Generic;
using GNET.Common;

public class TaskFinishCounterInfo
{
	public class InnerData
	{
		public uint groupID;

		public uint timeStampDeliver;

		public uint timeStampComplete;

		public uint finishCount;

		public uint updateTime;
	}

	public uint count;

	public List<InnerData> dataList = new List<InnerData>();

	public void UnMarshal(OctetsStreamLE os)
	{
		count = os.unmarshal_uint();
		for (int i = 0; i < count; i++)
		{
			InnerData innerData = new InnerData();
			innerData.groupID = os.unmarshal_uint();
			innerData.timeStampDeliver = os.unmarshal_uint();
			innerData.timeStampComplete = os.unmarshal_uint();
			innerData.finishCount = os.unmarshal_uint();
			innerData.updateTime = os.unmarshal_uint();
			dataList.Add(innerData);
		}
	}
}
