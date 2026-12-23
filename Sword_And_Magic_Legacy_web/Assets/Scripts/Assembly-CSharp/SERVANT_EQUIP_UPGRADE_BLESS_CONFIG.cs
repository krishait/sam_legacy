using System.IO;

public class SERVANT_EQUIP_UPGRADE_BLESS_CONFIG : DATA_CONFIG
{
	public uint bless_item_id;

	public int bless_item_use_max;

	public float[] add_success_ratio = new float[60];

	public override void load_data(BinaryReader br)
	{
		bless_item_id = br.ReadUInt32();
		bless_item_use_max = br.ReadInt32();
		for (int i = 0; i < add_success_ratio.Length; i++)
		{
			add_success_ratio[i] = br.ReadSingle();
		}
	}
}
