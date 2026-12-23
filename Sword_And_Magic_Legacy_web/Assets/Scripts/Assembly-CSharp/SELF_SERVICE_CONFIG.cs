using System.IO;

public class SELF_SERVICE_CONFIG : DATA_CONFIG
{
	public int[] vip_serv_npc_id = new int[16];

	public int[] custom_npc_id = new int[20];

	public override void load_data(BinaryReader br)
	{
		for (int i = 0; i < vip_serv_npc_id.Length; i++)
		{
			vip_serv_npc_id[i] = br.ReadInt32();
		}
		for (int j = 0; j < custom_npc_id.Length; j++)
		{
			custom_npc_id[j] = br.ReadInt32();
		}
	}
}
