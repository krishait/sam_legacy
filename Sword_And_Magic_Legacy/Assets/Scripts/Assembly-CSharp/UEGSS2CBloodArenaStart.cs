using System.Text;
using GNET.Common;

public class UEGSS2CBloodArenaStart : UEGSCmd
{
	public struct Player_Blood_Info
	{
		public long roleid;

		public uint name_len;

		public string name;

		public byte level;

		public byte prof;

		public byte gender;
	}

	public struct Npc_Blood_Info
	{
		public long roleid;

		public bool isplayer;

		public byte prof;

		public byte gender;

		public uint fight_value;
	}

	public int count_down;

	public Player_Blood_Info[] playerinfo = new Player_Blood_Info[3];

	public Npc_Blood_Info[] npcinfo = new Npc_Blood_Info[3];

	public UEGSS2CBloodArenaStart()
		: base(288)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		count_down = os.unmarshal_int();
		for (int i = 0; i < playerinfo.Length; i++)
		{
			playerinfo[i].roleid = os.unmarshal_long();
			playerinfo[i].name_len = os.unmarshal_uint();
			byte[] array = new byte[playerinfo[i].name_len];
			for (int j = 0; j < array.Length; j++)
			{
				array[j] = os.unmarshal_byte();
			}
			playerinfo[i].name = Encoding.Unicode.GetString(array).TrimEnd(default(char));
			playerinfo[i].level = os.unmarshal_byte();
			playerinfo[i].prof = os.unmarshal_byte();
			playerinfo[i].gender = os.unmarshal_byte();
		}
		for (int k = 0; k < npcinfo.Length; k++)
		{
			npcinfo[k].roleid = os.unmarshal_long();
			npcinfo[k].isplayer = os.unmarshal_boolean();
			npcinfo[k].prof = os.unmarshal_byte();
			npcinfo[k].gender = os.unmarshal_byte();
			npcinfo[k].fight_value = os.unmarshal_uint();
		}
	}
}
