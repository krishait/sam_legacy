using System.Text;
using GNET.Common;

public class UEGSS2CBattleKillInfo : UEGSCmd
{
	public struct victim_info
	{
		public long roleId;

		public int faction;

		public uint name_len;

		public string name;

		public byte level;

		public byte prof;

		public byte gender;

		public int src_cluster_id;
	}

	public struct killer_info
	{
		public long roleId;

		public int faction;

		public uint name_len;

		public string name;

		public byte level;

		public byte prof;

		public byte gender;

		public int src_cluster_id;
	}

	public victim_info victimInfo = default(victim_info);

	public killer_info killerInfo = default(killer_info);

	public UEGSS2CBattleKillInfo()
		: base(190)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		victimInfo.roleId = os.unmarshal_long();
		victimInfo.faction = os.unmarshal_int();
		victimInfo.name_len = os.unmarshal_uint();
		byte[] array = new byte[victimInfo.name_len];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = os.unmarshal_byte();
		}
		victimInfo.name = Encoding.Unicode.GetString(array).TrimEnd(default(char));
		victimInfo.level = os.unmarshal_byte();
		victimInfo.prof = os.unmarshal_byte();
		victimInfo.gender = os.unmarshal_byte();
		victimInfo.src_cluster_id = os.unmarshal_int();
		killerInfo.roleId = os.unmarshal_long();
		if (killerInfo.roleId != 0)
		{
			killerInfo.faction = os.unmarshal_int();
			killerInfo.name_len = os.unmarshal_uint();
			byte[] array2 = new byte[killerInfo.name_len];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = os.unmarshal_byte();
			}
			killerInfo.name = Encoding.Unicode.GetString(array2).TrimEnd(default(char));
			killerInfo.level = os.unmarshal_byte();
			killerInfo.prof = os.unmarshal_byte();
			killerInfo.gender = os.unmarshal_byte();
			killerInfo.src_cluster_id = os.unmarshal_int();
		}
	}
}
