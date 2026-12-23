using GNET.Common;

public class UEGSC2SSummonServant : UEGSCmd
{
	public struct SUMMON_INFO
	{
		public uint tid;

		public sbyte location;
	}

	public byte count;

	public SUMMON_INFO[] summon_info;

	public UEGSC2SSummonServant()
		: base(104)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(count);
		if (summon_info != null && count > 0)
		{
			for (int i = 0; i < summon_info.Length; i++)
			{
				octetsStreamLE.marshal(summon_info[i].tid);
				octetsStreamLE.marshal(summon_info[i].location);
			}
		}
		return octetsStreamLE;
	}
}
