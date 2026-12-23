using System.IO;

public class EQUIP_MATERIAL_ESSENCE : DATA_ESSENCE
{
	public uint level_icon;

	public override void load_data(BinaryReader br)
	{
		level_icon = br.ReadUInt32();
	}
}
