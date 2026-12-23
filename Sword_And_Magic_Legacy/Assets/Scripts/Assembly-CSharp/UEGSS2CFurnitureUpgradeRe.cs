using GNET.Common;

public class UEGSS2CFurnitureUpgradeRe : UEGSCmd
{
	public UEGSS2CSyncFurnitureInfo.Furniture_Info_GS_AddPreViewInfo info = new UEGSS2CSyncFurnitureInfo.Furniture_Info_GS_AddPreViewInfo();

	public int deleteId;

	public UEGSS2CFurnitureUpgradeRe()
		: base(328)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		info.UnMarshal(os);
		deleteId = os.unmarshal_int();
	}
}
