using GNET.Common;

public class UEGSS2CNPCInfoList : UEGSCmd
{
	public uint count;

	public InfoNPC[] infoList;

	public UEGSS2CNPCInfoList()
		: base(4)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		count = os.unmarshal_uint();
		if (count != 0)
		{
			infoList = new InfoNPC[count];
			for (int i = 0; i < count; i++)
			{
				infoList[i] = new InfoNPC();
				infoList[i].UnMarshal(os);
			}
		}
	}
}
