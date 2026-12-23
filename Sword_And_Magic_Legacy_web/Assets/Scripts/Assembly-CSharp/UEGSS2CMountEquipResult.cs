using GNET.Common;

public class UEGSS2CMountEquipResult : UEGSCmd
{
	public int mountID;

	public int slotPositon;

	public int mountEquipTid;

	public short index;

	public UEGSS2CMountEquipResult()
		: base(263)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		mountID = os.unmarshal_int();
		slotPositon = os.unmarshal_int();
		mountEquipTid = os.unmarshal_int();
		index = os.unmarshal_short();
	}
}
