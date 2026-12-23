using GNET.Common;

public class UEGSC2STeamGetTeammatePos : UEGSCmd
{
	public ushort count;

	public long[] aIds;

	public UEGSC2STeamGetTeammatePos()
		: base(47)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(count);
		if (count > 0 && aIds != null)
		{
			for (int i = 0; i < count; i++)
			{
				octetsStreamLE.marshal(aIds[i]);
			}
		}
		return octetsStreamLE;
	}
}
