using System.Text;
using GNET.Common;

public class UEGSS2CPlayerTransformInstStart : UEGSCmd
{
	public class Player_Transform_Start_Player_Info
	{
		public long roleId;

		public uint name_len;

		public string name;

		public byte level;

		public byte prof;

		public byte gender;

		public int src_cluster_id;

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
		}
	}

	public int count_down;

	public byte player_count;

	public Player_Transform_Start_Player_Info[] playerInfos;

	public UEGSS2CPlayerTransformInstStart()
		: base(352)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		count_down = os.unmarshal_int();
		player_count = os.unmarshal_byte();
		if (player_count > 0)
		{
			playerInfos = new Player_Transform_Start_Player_Info[player_count];
			for (int i = 0; i < playerInfos.Length; i++)
			{
				playerInfos[i] = new Player_Transform_Start_Player_Info();
				playerInfos[i].UnMarshal(os);
			}
		}
	}
}
