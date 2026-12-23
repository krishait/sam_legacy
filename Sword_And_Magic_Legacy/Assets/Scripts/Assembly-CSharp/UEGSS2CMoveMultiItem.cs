using GNET.Common;

public class UEGSS2CMoveMultiItem : UEGSCmd
{
	public class Request
	{
		public ushort src_index;

		public ushort dst_index;

		public ushort amount;

		public void UnMarshal(OctetsStreamLE os)
		{
			src_index = os.unmarshal_ushort();
			dst_index = os.unmarshal_ushort();
			amount = os.unmarshal_ushort();
		}
	}

	public byte where;

	public ushort req_total_count;

	public ushort req_ok_count;

	public Request[] req;

	public UEGSS2CMoveMultiItem()
		: base(72)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		where = os.unmarshal_byte();
		req_total_count = os.unmarshal_ushort();
		req_ok_count = os.unmarshal_ushort();
		req = new Request[req_ok_count];
		for (int i = 0; i < req.Length; i++)
		{
			req[i] = new Request();
			req[i].UnMarshal(os);
		}
	}
}
