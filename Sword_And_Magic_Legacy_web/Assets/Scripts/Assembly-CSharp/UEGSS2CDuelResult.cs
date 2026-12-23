using GNET.Common;

public class UEGSS2CDuelResult : UEGSCmd
{
	public long player_id_1;

	public long player_id_2;

	public byte result;

	public UEGSS2CDuelResult()
		: base(197)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		player_id_1 = os.unmarshal_long();
		player_id_2 = os.unmarshal_long();
		result = os.unmarshal_byte();
	}
}
