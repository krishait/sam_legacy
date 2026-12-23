using GNET.Common;

public class UEGSS2CSendDetailFightValue : UEGSCmd
{
	public long player_id;

	public int[] fight_values = new int[74];

	public UEGSS2CSendDetailFightValue()
		: base(380)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		player_id = os.unmarshal_long();
		for (int i = 0; i < fight_values.Length; i++)
		{
			fight_values[i] = os.unmarshal_int();
		}
	}
}
