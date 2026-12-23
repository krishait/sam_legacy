using GNET.Common;

public class UEGSS2CPlayerEquipDetail : UEGSCmd
{
	public class EquipIteam
	{
		public uint tid;

		public int expire_date;

		public int ProctypeState;

		public byte[] content;

		public void UnMarshal(OctetsStreamLE os)
		{
			int num = os.unmarshal_int();
			if (num == -1)
			{
				return;
			}
			tid = os.unmarshal_uint();
			expire_date = os.unmarshal_int();
			ProctypeState = os.unmarshal_int();
			uint num2 = os.unmarshal_uint();
			ushort num3 = os.unmarshal_ushort();
			short num4 = os.unmarshal_short();
			if (num4 > 0)
			{
				content = new byte[num4];
				for (ushort num5 = 0; num5 < content.Length; num5++)
				{
					content[num5] = os.unmarshal_byte();
				}
			}
		}
	}

	public long id;

	public uint equip_length;

	public EquipIteam[] equipIteams;

	public UEGSS2CPlayerEquipDetail()
		: base(87)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		id = os.unmarshal_long();
		uint num = os.unmarshal_uint();
		equip_length = os.unmarshal_uint();
		equipIteams = new EquipIteam[equip_length];
		for (int i = 0; i < equipIteams.Length; i++)
		{
			equipIteams[i] = new EquipIteam();
			equipIteams[i].UnMarshal(os);
		}
	}
}
