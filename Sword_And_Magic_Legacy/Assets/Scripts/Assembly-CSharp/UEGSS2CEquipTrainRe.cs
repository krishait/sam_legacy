using GNET.Common;

public class UEGSS2CEquipTrainRe : UEGSCmd
{
	public int retcode;

	public byte location;

	public ushort index;

	public int tid;

	public UEGSS2CEquipTrainRe()
		: base(361)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		retcode = os.unmarshal_int();
		location = os.unmarshal_byte();
		index = os.unmarshal_ushort();
		tid = os.unmarshal_int();
	}
}
