using System.IO;

public class TALK_PROC : DATA_BASE
{
	public enum TalkType
	{
		NORMAL = 0,
		FULL_SCREEN = 1,
		NOTICE_TEXT = 2,
		NOTICE_NEW = 3
	}

	public enum ModelDirType
	{
		LEFT = 0,
		RIGHT = 1
	}

	public uint id_talk;

	public uint talk_name_ID;

	public uint text_name;

	public uint text;

	public TalkType type;

	public uint audioPath;

	public uint showTime;

	public int modelID;

	public ModelDirType modelDir;

	public uint nextDialogID;

	public uint delayTime;

	public uint help_hint_id;

	public const int HOST_PLAYER_MODEL = -1;

	public override void load(Stream s)
	{
		BinaryReader binaryReader = new BinaryReader(s);
		id_talk = binaryReader.ReadUInt32();
		talk_name_ID = binaryReader.ReadUInt32();
		text_name = binaryReader.ReadUInt32();
		text = binaryReader.ReadUInt32();
		type = (TalkType)binaryReader.ReadUInt32();
		audioPath = binaryReader.ReadUInt32();
		showTime = binaryReader.ReadUInt32();
		modelID = binaryReader.ReadInt32();
		modelDir = (ModelDirType)binaryReader.ReadUInt32();
		nextDialogID = binaryReader.ReadUInt32();
		delayTime = binaryReader.ReadUInt32();
		help_hint_id = binaryReader.ReadUInt32();
	}
}
