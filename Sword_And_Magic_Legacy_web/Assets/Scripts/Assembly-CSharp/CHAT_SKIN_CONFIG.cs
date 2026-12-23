using System.IO;

public class CHAT_SKIN_CONFIG : DATA_CONFIG
{
	public int skin_path1;

	public int skin_path2;

	public int dayLimit;

	public int unlockType;

	public int unlockParam1;

	public int unlockParam2;

	public override void load_data(BinaryReader br)
	{
		skin_path1 = br.ReadInt32();
		skin_path2 = br.ReadInt32();
		dayLimit = br.ReadInt32();
		unlockType = br.ReadInt32();
		unlockParam1 = br.ReadInt32();
		unlockParam2 = br.ReadInt32();
	}
}
