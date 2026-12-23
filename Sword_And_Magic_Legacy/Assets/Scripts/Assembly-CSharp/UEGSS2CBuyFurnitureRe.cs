using GNET.Common;

public class UEGSS2CBuyFurnitureRe : UEGSCmd
{
	public int buyType;

	public int size;

	public UEGSS2CSyncFurnitureInfo.Furniture_Info_GS_AddPreViewInfo[] infos;

	public UEGSS2CBuyFurnitureRe()
		: base(297)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		buyType = os.unmarshal_int();
		size = os.unmarshal_int();
		infos = new UEGSS2CSyncFurnitureInfo.Furniture_Info_GS_AddPreViewInfo[size];
		for (int i = 0; i < infos.Length; i++)
		{
			infos[i] = new UEGSS2CSyncFurnitureInfo.Furniture_Info_GS_AddPreViewInfo();
			infos[i].UnMarshal(os);
		}
	}
}
