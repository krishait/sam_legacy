using GNET.Common;

public class UEGSS2CMatterInfoList : UEGSCmd
{
	public uint count;

	public InfoMatter[] infoList;

	public UEGSS2CMatterInfoList()
		: base(5)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		count = os.unmarshal_uint();
		if (count != 0)
		{
			infoList = new InfoMatter[count];
			for (int i = 0; i < count; i++)
			{
				infoList[i] = new InfoMatter();
				infoList[i].UnMarshal(os);
			}
		}
	}
}
