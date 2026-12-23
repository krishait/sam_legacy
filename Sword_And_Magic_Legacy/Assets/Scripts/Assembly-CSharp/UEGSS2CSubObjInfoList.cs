using GNET.Common;

public class UEGSS2CSubObjInfoList : UEGSCmd
{
	public uint count;

	public InfoSubObj[] infoList;

	public UEGSS2CSubObjInfoList()
		: base(55)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		count = os.unmarshal_uint();
		if (count != 0)
		{
			infoList = new InfoSubObj[count];
			for (int i = 0; i < count; i++)
			{
				infoList[i] = new InfoSubObj();
				infoList[i].UnMarshal(os);
			}
		}
	}
}
