using System.Collections.Generic;

public class UIDataWelfareTask : UIDataBase
{
	public struct WelfareTaskData
	{
		public string typeName;

		public List<int> taskIdLst;
	}

	public List<WelfareTaskData> lst = new List<WelfareTaskData>();

	public List<WelfareTaskData> AllLst = new List<WelfareTaskData>();

	protected override bool ReadData()
	{
		base.ReadData();
		for (int i = 0; i < 3; i++)
		{
			WelfareTaskData item = new WelfareTaskData
			{
				typeName = ReadStringByID(),
				taskIdLst = new List<int>()
			};
			string text = ReadString();
			string[] array = text.Split(',');
			for (int j = 0; j < array.Length; j++)
			{
				int result;
				if (int.TryParse(array[j], out result) && result > 0)
				{
					item.taskIdLst.Add(result);
				}
			}
			AllLst.Add(item);
			if (item.taskIdLst.Count > 0)
			{
				lst.Add(item);
			}
		}
		return true;
	}
}
