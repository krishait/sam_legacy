using System.Text;
using GNET.Common;

public class UEGSS2CPlayerTransformInstResult : UEGSCmd
{
	public class Player_Transform_Result_Player_Info
	{
		public long roleId;

		public uint name_len;

		public string name;

		public byte level;

		public byte prof;

		public byte gender;

		public int src_cluster_id;

		public int score;

		public byte kill_player_num;

		public byte death_num;

		public byte rank;

		public int item_num;

		public void UnMarshal(OctetsStreamLE os)
		{
			roleId = os.unmarshal_long();
			name_len = os.unmarshal_uint();
			if (name_len != 0)
			{
				byte[] array = new byte[name_len];
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = os.unmarshal_byte();
				}
				name = Encoding.Unicode.GetString(array).TrimEnd(default(char));
			}
			else
			{
				name = string.Empty;
			}
			level = os.unmarshal_byte();
			prof = os.unmarshal_byte();
			gender = os.unmarshal_byte();
			src_cluster_id = os.unmarshal_int();
			score = os.unmarshal_int();
			kill_player_num = os.unmarshal_byte();
			death_num = os.unmarshal_byte();
			rank = os.unmarshal_byte();
			item_num = os.unmarshal_int();
		}
	}

	public byte player_count;

	public Player_Transform_Result_Player_Info[] playerInfos;

	public UEGSS2CPlayerTransformInstResult()
		: base(353)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		player_count = os.unmarshal_byte();
		if (player_count > 0)
		{
			playerInfos = new Player_Transform_Result_Player_Info[player_count];
			for (int i = 0; i < playerInfos.Length; i++)
			{
				playerInfos[i] = new Player_Transform_Result_Player_Info();
				playerInfos[i].UnMarshal(os);
			}
		}
	}
}
