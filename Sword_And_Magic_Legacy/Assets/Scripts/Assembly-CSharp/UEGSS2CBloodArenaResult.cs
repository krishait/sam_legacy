using System.Text;
using GNET.Common;

public class UEGSS2CBloodArenaResult : UEGSCmd
{
	public struct Player_Blood_Info
	{
		public long roleid;

		public uint name_len;

		public string name;

		public byte level;

		public byte prof;

		public byte gender;

		public long pass;

		public byte kill_npc_num;

		public byte death_num;
	}

	public uint pass;

	public Player_Blood_Info[] info = new Player_Blood_Info[3];

	public UEGSS2CBloodArenaResult()
		: base(289)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		pass = os.unmarshal_uint();
		for (int i = 0; i < info.Length; i++)
		{
			info[i].roleid = os.unmarshal_long();
			info[i].name_len = os.unmarshal_uint();
			if (info[i].name_len != 0)
			{
				byte[] array = new byte[info[i].name_len];
				for (int j = 0; j < array.Length; j++)
				{
					array[j] = os.unmarshal_byte();
				}
				info[i].name = Encoding.Unicode.GetString(array).TrimEnd(default(char));
			}
			else
			{
				info[i].name = null;
			}
			info[i].level = os.unmarshal_byte();
			info[i].prof = os.unmarshal_byte();
			info[i].gender = os.unmarshal_byte();
			info[i].pass = os.unmarshal_long();
			info[i].kill_npc_num = os.unmarshal_byte();
			info[i].death_num = os.unmarshal_byte();
		}
	}
}
