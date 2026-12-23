using GNET.Common;

public class UEGSS2CMountEquipUpgradeResult : UEGSCmd
{
	public int mountID;

	public int slotPositon;

	public int mountEquipTid;

	public uint power;

	public UEGSS2CMountEquipUpgradeResult()
		: base(269)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		mountID = os.unmarshal_int();
		slotPositon = os.unmarshal_int();
		mountEquipTid = os.unmarshal_int();
		power = os.unmarshal_uint();
	}
}
