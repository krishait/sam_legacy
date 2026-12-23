public class UIDataActivityInfo : UIDataBase
{
	public string name;

	public string bgPath;

	public string openDes;

	public string prizeDes;

	public bool alwaysShow;

	public float showPriority;

	public int level;

	public int openType;

	public int parentType;

	public string stateTaskID;

	public string mainTaskID;

	public string mainTaskDes;

	public string mainTaskDes1;

	public string relateTaskID1;

	public string relateTaskID2;

	public string relateTaskID3;

	public string relateTaskID4;

	public string relateTaskID5;

	public string relateTaskID6;

	public string relateTaskID7;

	public string relateTaskID8;

	public string relateTaskID9;

	public string relateTaskID10;

	public string relateTaskPrizes1;

	public string relateTaskPrizes2;

	public string relateTaskPrizes3;

	public string relateTaskPrizes4;

	public string relateTaskPrizes5;

	public string relateTaskPrizes6;

	public string relateTaskPrizes7;

	public string relateTaskPrizes8;

	public string relateTaskPrizes9;

	public string relateTaskPrizes10;

	public string path1;

	public string path2;

	public string path3;

	public string path4;

	public string path5;

	public string path6;

	public string path7;

	public string path8;

	public string path9;

	public string path10;

	public string tips1;

	public string tips2;

	public string tips3;

	public string tips4;

	public string tips5;

	public string tips6;

	public string tips7;

	public string tips8;

	public string tips9;

	public string tips10;

	public uint dungeonSingleID;

	public uint dungeonSingleLevel;

	public uint dungeonTeamID;

	public uint dungeonTeamLevel;

	public uint prize1;

	public uint prize2;

	public uint prize3;

	public uint prize4;

	public uint prize5;

	public uint prize6;

	public uint prize7;

	public uint prize8;

	public uint prize9;

	public uint priority;

	public uint wipeoutVipLevel;

	protected override bool ReadData()
	{
		base.ReadData();
		name = ReadStringByID();
		bgPath = ReadString();
		openDes = ReadStringByID();
		prizeDes = ReadStringByID();
		alwaysShow = ReadInt() > 0;
		showPriority = ReadFloat();
		level = ReadInt();
		openType = ReadInt();
		parentType = ReadInt();
		stateTaskID = ReadString();
		mainTaskID = ReadString();
		mainTaskDes = ReadStringByID();
		mainTaskDes1 = ReadStringByID();
		relateTaskID1 = ReadString();
		relateTaskID2 = ReadString();
		relateTaskID3 = ReadString();
		relateTaskID4 = ReadString();
		relateTaskID5 = ReadString();
		relateTaskID6 = ReadString();
		relateTaskID7 = ReadString();
		relateTaskID8 = ReadString();
		relateTaskID9 = ReadString();
		relateTaskID10 = ReadString();
		relateTaskPrizes1 = ReadString();
		relateTaskPrizes2 = ReadString();
		relateTaskPrizes3 = ReadString();
		relateTaskPrizes4 = ReadString();
		relateTaskPrizes5 = ReadString();
		relateTaskPrizes6 = ReadString();
		relateTaskPrizes7 = ReadString();
		relateTaskPrizes8 = ReadString();
		relateTaskPrizes9 = ReadString();
		relateTaskPrizes10 = ReadString();
		path1 = ReadString();
		path2 = ReadString();
		path3 = ReadString();
		path4 = ReadString();
		path5 = ReadString();
		path6 = ReadString();
		path7 = ReadString();
		path8 = ReadString();
		path9 = ReadString();
		path10 = ReadString();
		tips1 = ReadStringByID();
		tips2 = ReadStringByID();
		tips3 = ReadStringByID();
		tips4 = ReadStringByID();
		tips5 = ReadStringByID();
		tips6 = ReadStringByID();
		tips7 = ReadStringByID();
		tips8 = ReadStringByID();
		tips9 = ReadStringByID();
		tips10 = ReadStringByID();
		dungeonSingleID = ReadUInt();
		dungeonSingleLevel = ReadUInt();
		dungeonTeamID = ReadUInt();
		dungeonTeamLevel = ReadUInt();
		prize1 = ReadUInt();
		prize2 = ReadUInt();
		prize3 = ReadUInt();
		prize4 = ReadUInt();
		prize5 = ReadUInt();
		prize6 = ReadUInt();
		prize7 = ReadUInt();
		prize8 = ReadUInt();
		prize9 = ReadUInt();
		priority = ReadUInt();
		wipeoutVipLevel = ReadUInt();
		return true;
	}
}
