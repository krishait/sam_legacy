using System.Collections.Generic;

public class UIDataBatchAward : UIDataBase
{
	public class AwardInfo
	{
		public int awardId;

		public int mount;

		public int prof;
	}

	public string name;

	public int ico_path_id;

	public List<AwardInfo> awards = new List<AwardInfo>();

	public string desc;

	protected override bool ReadData()
	{
		base.ReadData();
		name = ReadStringByID();
		ico_path_id = ReadInt();
		for (int i = 0; i < 26; i++)
		{
			AwardInfo awardInfo = new AwardInfo();
			awardInfo.awardId = ReadInt();
			awardInfo.mount = ReadInt();
			awardInfo.prof = ReadInt();
			awards.Add(awardInfo);
		}
		desc = ReadString();
		return true;
	}
}
