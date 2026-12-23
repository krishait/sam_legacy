using System.IO;

public class SERVANT_EQUIP_DECOMPOSE_CONFIG : DATA_CONFIG
{
	public uint decompose_item_id;

	public int[] decompose_item_nums = new int[31];

	public override void load_data(BinaryReader br)
	{
		decompose_item_id = br.ReadUInt32();
		for (int i = 0; i < decompose_item_nums.Length; i++)
		{
			decompose_item_nums[i] = br.ReadInt32();
		}
	}
}
