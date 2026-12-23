using GNET.Common;

public class UEGSS2CPutFurnitureRe : UEGSCmd
{
	public int size;

	public UEGSS2CSyncFurnitureInfo.Furniture_Info_GS[] infos;

	public UEGSS2CPutFurnitureRe()
		: base(298)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		size = os.unmarshal_int();
		infos = new UEGSS2CSyncFurnitureInfo.Furniture_Info_GS[size];
		for (int i = 0; i < size; i++)
		{
			infos[i] = new UEGSS2CSyncFurnitureInfo.Furniture_Info_GS();
			infos[i].UnMarshal(os);
		}
	}
}
