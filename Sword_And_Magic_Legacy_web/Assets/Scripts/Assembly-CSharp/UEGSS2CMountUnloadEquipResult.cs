using GNET.Common;

public class UEGSS2CMountUnloadEquipResult : UEGSCmd
{
	public int mountID;

	public int slotPositon;

	public UEGSS2CMountUnloadEquipResult()
		: base(264)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		mountID = os.unmarshal_int();
		slotPositon = os.unmarshal_int();
	}
}
