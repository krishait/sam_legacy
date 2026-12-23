using GNET.Common;

public class UEGSS2CPlayerInfoList : UEGSCmd
{
	public int count;

	public InfoPlayer[] infoList;

	public UEGSS2CPlayerInfoList()
		: base(2)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		count = os.unmarshal_int();
		if (count > 0)
		{
			infoList = new InfoPlayer[count];
			for (int i = 0; i < count; i++)
			{
				infoList[i] = new InfoPlayer();
				infoList[i].UnMarshal(os);
			}
		}
	}
}
