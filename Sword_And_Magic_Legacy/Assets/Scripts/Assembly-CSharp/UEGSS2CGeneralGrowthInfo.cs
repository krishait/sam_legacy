using GNET.Common;

public class UEGSS2CGeneralGrowthInfo : UEGSCmd
{
	public class Pack
	{
		public uint pack_id;

		public byte level;

		public short blessing;

		public short[] train = new short[6];
	}

	public class Lib
	{
		public uint lib_id;

		public int pack_num;

		public Pack[] packs;
	}

	public int lib_num;

	public Lib[] libs;

	public UEGSS2CGeneralGrowthInfo()
		: base(376)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		lib_num = os.unmarshal_int();
		libs = new Lib[lib_num];
		for (int i = 0; i < libs.Length; i++)
		{
			libs[i] = new Lib();
			libs[i].lib_id = os.unmarshal_uint();
			libs[i].pack_num = os.unmarshal_int();
			libs[i].packs = new Pack[libs[i].pack_num];
			for (int j = 0; j < libs[i].packs.Length; j++)
			{
				libs[i].packs[j] = new Pack();
				libs[i].packs[j].pack_id = os.unmarshal_uint();
				libs[i].packs[j].level = os.unmarshal_byte();
				libs[i].packs[j].blessing = os.unmarshal_short();
				for (int k = 0; k < libs[i].packs[j].train.Length; k++)
				{
					libs[i].packs[j].train[k] = os.unmarshal_short();
				}
			}
		}
	}
}
