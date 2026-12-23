using System.IO;

public class TOWER_CONFIG : DATA_CONFIG
{
	public class TOWER_TEMPLATE_LAYER_INFO
	{
		public int inst_tid;

		public int[] boss_drop_tid = new int[3];
	}

	public int difficult;

	public int default_free_num;

	public int item_tid;

	public int[] cash_cost = new int[8];

	public TOWER_TEMPLATE_LAYER_INFO[] layerInfos = new TOWER_TEMPLATE_LAYER_INFO[400];

	public override void load_data(BinaryReader br)
	{
		difficult = br.ReadInt32();
		default_free_num = br.ReadInt32();
		item_tid = br.ReadInt32();
		for (int i = 0; i < cash_cost.Length; i++)
		{
			cash_cost[i] = br.ReadInt32();
		}
		for (int j = 0; j < layerInfos.Length; j++)
		{
			layerInfos[j] = new TOWER_TEMPLATE_LAYER_INFO();
			layerInfos[j].inst_tid = br.ReadInt32();
			for (int k = 0; k < layerInfos[j].boss_drop_tid.Length; k++)
			{
				layerInfos[j].boss_drop_tid[k] = br.ReadInt32();
			}
		}
	}
}
