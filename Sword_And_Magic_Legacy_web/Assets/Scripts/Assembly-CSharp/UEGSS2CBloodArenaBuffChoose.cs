using GNET.Common;

public class UEGSS2CBloodArenaBuffChoose : UEGSCmd
{
	public struct Buff_Blood_Info
	{
		public int id;

		public int price;
	}

	public struct NPC_Blood_Info
	{
		public long roleid;

		public bool isplayer;

		public byte prof;

		public byte gender;

		public uint fight_value;
	}

	public uint next_section;

	public long pass;

	public NPC_Blood_Info[] npc = new NPC_Blood_Info[3];

	public Buff_Blood_Info[] buff_cumulative = new Buff_Blood_Info[4];

	public Buff_Blood_Info[] buff_non_cumulative = new Buff_Blood_Info[1];

	public uint token;

	public uint time_out;

	public bool ready;

	public UEGSS2CBloodArenaBuffChoose()
		: base(290)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		next_section = os.unmarshal_uint();
		pass = os.unmarshal_long();
		for (int i = 0; i < npc.Length; i++)
		{
			npc[i].roleid = os.unmarshal_long();
			npc[i].isplayer = os.unmarshal_boolean();
			npc[i].prof = os.unmarshal_byte();
			npc[i].gender = os.unmarshal_byte();
			npc[i].fight_value = os.unmarshal_uint();
		}
		for (int j = 0; j < buff_cumulative.Length; j++)
		{
			buff_cumulative[j].id = os.unmarshal_int();
			buff_cumulative[j].price = os.unmarshal_int();
		}
		for (int k = 0; k < buff_non_cumulative.Length; k++)
		{
			buff_non_cumulative[k].id = os.unmarshal_int();
			buff_non_cumulative[k].price = os.unmarshal_int();
		}
		token = os.unmarshal_uint();
		time_out = os.unmarshal_uint();
		ready = os.unmarshal_boolean();
	}
}
