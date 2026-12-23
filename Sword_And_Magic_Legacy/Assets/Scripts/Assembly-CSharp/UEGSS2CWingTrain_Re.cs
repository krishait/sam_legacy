using GNET.Common;

public class UEGSS2CWingTrain_Re : UEGSCmd
{
	public int wingID;

	public byte slot;

	public int[] sub_level;

	public int item_index;

	public UEGSS2CWingTrain_Re()
		: base(246)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		wingID = os.unmarshal_int();
		slot = os.unmarshal_byte();
		sub_level = new int[10];
		for (int i = 0; i < sub_level.Length; i++)
		{
			sub_level[i] = os.unmarshal_int();
		}
		item_index = os.unmarshal_int();
	}
}
