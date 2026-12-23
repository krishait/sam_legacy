using System.IO;

public class MERGE_EQUIP_CONFIG : DATA_CONFIG
{
	public struct rating_difference
	{
		public int diff;

		public float rate;
	}

	public rating_difference rating_high;

	public rating_difference rating_low;

	public rating_difference[] rating_diff = new rating_difference[15];

	public int special_item_id;

	public int special_add_ratio;

	public int[] stage_consume_num = new int[20];

	public float[] ptype = new float[77];

	public override void load_data(BinaryReader br)
	{
		rating_high.diff = br.ReadInt32();
		rating_high.rate = br.ReadSingle();
		rating_low.diff = br.ReadInt32();
		rating_low.rate = br.ReadSingle();
		for (int i = 0; i < rating_diff.Length; i++)
		{
			rating_diff[i].diff = br.ReadInt32();
			rating_diff[i].rate = br.ReadSingle();
		}
		special_item_id = br.ReadInt32();
		special_add_ratio = br.ReadInt32();
		for (int j = 0; j < stage_consume_num.Length; j++)
		{
			stage_consume_num[j] = br.ReadInt32();
		}
		for (int k = 0; k < ptype.Length; k++)
		{
			ptype[k] = br.ReadSingle();
		}
	}
}
