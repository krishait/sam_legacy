using System.IO;

public class MOUNT_TRANS_CARD_ESSENCE : DATA_ESSENCE
{
	public uint mount_id;

	public int mount_stage;

	public override void load_data(BinaryReader br)
	{
		mount_id = br.ReadUInt32();
		mount_stage = br.ReadInt32();
	}
}
