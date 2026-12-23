using GNET.Common;

public class UEGSS2CPlayerReinforceResult : UEGSCmd
{
	public ushort item_index;

	public sbyte level;

	public sbyte op_result;

	public UEGSS2CPlayerReinforceResult()
		: base(127)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		item_index = os.unmarshal_ushort();
		level = os.unmarshal_sbyte();
		op_result = os.unmarshal_sbyte();
	}
}
