using System.Text;
using GNET.Common;

public class UEGSS2CBattleResult : UEGSCmd
{
	public struct battle_info
	{
		public long roleId;

		public uint name_len;

		public string name;

		public byte battle_faction;

		public byte level;

		public byte prof;

		public byte gender;

		public int src_serverId;

		public byte rank;

		public int score;

		public byte mine_num;

		public byte kill_player_num;

		public byte kill_npc_num;

		public byte death_num;

		public long damage;

		public long exp;

		public int item_num;
	}

	public sbyte win_faction;

	public byte player_count;

	public battle_info[] info;

	public UEGSS2CBattleResult()
		: base(176)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		win_faction = os.unmarshal_sbyte();
		player_count = os.unmarshal_byte();
		info = new battle_info[player_count];
		for (int i = 0; i < player_count; i++)
		{
			info[i].roleId = os.unmarshal_long();
			info[i].name_len = os.unmarshal_uint();
			byte[] array = new byte[info[i].name_len];
			for (int j = 0; j < array.Length; j++)
			{
				array[j] = os.unmarshal_byte();
			}
			info[i].name = Encoding.Unicode.GetString(array).TrimEnd(default(char));
			info[i].battle_faction = os.unmarshal_byte();
			info[i].level = os.unmarshal_byte();
			info[i].prof = os.unmarshal_byte();
			info[i].gender = os.unmarshal_byte();
			info[i].src_serverId = os.unmarshal_int();
			info[i].rank = os.unmarshal_byte();
			info[i].score = os.unmarshal_int();
			info[i].mine_num = os.unmarshal_byte();
			info[i].kill_player_num = os.unmarshal_byte();
			info[i].kill_npc_num = os.unmarshal_byte();
			info[i].death_num = os.unmarshal_byte();
			info[i].damage = os.unmarshal_long();
			info[i].exp = os.unmarshal_long();
			info[i].item_num = os.unmarshal_int();
		}
	}
}
