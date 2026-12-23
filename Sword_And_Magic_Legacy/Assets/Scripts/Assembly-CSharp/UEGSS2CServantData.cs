using GNET.Common;

public class UEGSS2CServantData : UEGSCmd
{
	public short servant_count;

	public InfoServant[] servant;

	public short shape_count;

	public uint[] active_shape;

	public byte summon_location_num;

	public byte summon_count;

	public SummonServant[] summon_info;

	public UEGSS2CServantData()
		: base(211)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		servant_count = os.unmarshal_short();
		if (servant_count > 0)
		{
			servant = new InfoServant[servant_count];
			for (int i = 0; i < servant_count; i++)
			{
				servant[i] = new InfoServant();
				servant[i].UnMarshal(os);
			}
		}
		shape_count = os.unmarshal_short();
		if (shape_count > 0)
		{
			active_shape = new uint[shape_count];
			for (int j = 0; j < shape_count; j++)
			{
				active_shape[j] = os.unmarshal_uint();
			}
		}
		summon_location_num = os.unmarshal_byte();
		summon_count = os.unmarshal_byte();
		if (summon_count > 0)
		{
			summon_info = new SummonServant[summon_count];
			for (int k = 0; k < summon_count; k++)
			{
				summon_info[k] = new SummonServant();
				summon_info[k].tid = os.unmarshal_uint();
				summon_info[k].location = os.unmarshal_sbyte();
			}
		}
	}
}
