public class UIDataVip : UIDataBase
{
	public struct PRIVILEGE_STRUCT
	{
		public int privilege_level;

		public string privilege_name;

		public string privilege_desc;

		public string privilege_ico;

		public int privilege_linkid;

		public int privilege_isrecommand;
	}

	public string name;

	public int gift_id;

	public PRIVILEGE_STRUCT[] privilegeInfos = new PRIVILEGE_STRUCT[15];

	protected override bool ReadData()
	{
		base.ReadData();
		name = ReadString();
		gift_id = ReadInt();
		for (int i = 0; i < privilegeInfos.Length; i++)
		{
			privilegeInfos[i] = default(PRIVILEGE_STRUCT);
			privilegeInfos[i].privilege_level = ReadInt();
			privilegeInfos[i].privilege_name = ReadStringByID();
			privilegeInfos[i].privilege_desc = ReadStringByID();
			privilegeInfos[i].privilege_ico = ReadString();
			privilegeInfos[i].privilege_linkid = ReadInt();
			privilegeInfos[i].privilege_isrecommand = ReadInt();
		}
		return true;
	}
}
