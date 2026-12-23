using GNET.Common;

public class UEGSS2CGeneralGrowthOpRe : UEGSCmd
{
	public byte op_type;

	public uint lib_id;

	public uint pack_id;

	public byte upgrade_suc;

	public byte train_index;

	public byte level;

	public short blessing;

	public short[] train = new short[6];

	public UEGSS2CGeneralGrowthOpRe()
		: base(375)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		op_type = os.unmarshal_byte();
		lib_id = os.unmarshal_uint();
		pack_id = os.unmarshal_uint();
		upgrade_suc = os.unmarshal_byte();
		train_index = os.unmarshal_byte();
		level = os.unmarshal_byte();
		blessing = os.unmarshal_short();
		for (int i = 0; i < train.Length; i++)
		{
			train[i] = os.unmarshal_short();
		}
	}
}
