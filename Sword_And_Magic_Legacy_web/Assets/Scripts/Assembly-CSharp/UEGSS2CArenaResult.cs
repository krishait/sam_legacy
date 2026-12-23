using System.Text;
using GNET.Common;

public class UEGSS2CArenaResult : UEGSCmd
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

		public byte kill_num;

		public long damage;
	}

	public sbyte win_faction;

	public sbyte player_count;

	public battle_info[] info;

	public UEGSS2CArenaResult()
		: base(156)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		win_faction = os.unmarshal_sbyte();
		player_count = os.unmarshal_sbyte();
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
			info[i].kill_num = os.unmarshal_byte();
			info[i].damage = os.unmarshal_long();
		}
	}
}
