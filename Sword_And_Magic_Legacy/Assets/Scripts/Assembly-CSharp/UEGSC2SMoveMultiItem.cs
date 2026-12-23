using GNET.Common;

public class UEGSC2SMoveMultiItem : UEGSCmd
{
	public class Request
	{
		public ushort src_index;

		public ushort dst_index;

		public ushort amount;
	}

	public byte where;

	public ushort req_total_count;

	public Request[] req;

	public UEGSC2SMoveMultiItem()
		: base(17)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(where);
		octetsStreamLE.marshal(req_total_count);
		for (int i = 0; i < req.Length; i++)
		{
			octetsStreamLE.marshal(req[i].src_index);
			octetsStreamLE.marshal(req[i].dst_index);
			octetsStreamLE.marshal(req[i].amount);
		}
		return octetsStreamLE;
	}
}
