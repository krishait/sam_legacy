using GNET.Common;

public class UEGSS2CSortInventory : UEGSCmd
{
	public class Request
	{
		public ushort srcIndex;

		public ushort dstIndex;

		public void UnMarshal(OctetsStreamLE os)
		{
			srcIndex = os.unmarshal_ushort();
			dstIndex = os.unmarshal_ushort();
		}
	}

	public byte where;

	public ushort req_total_count;

	public Request[] req;

	public UEGSS2CSortInventory()
		: base(74)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		where = os.unmarshal_byte();
		req_total_count = os.unmarshal_ushort();
		req = new Request[req_total_count];
		for (int i = 0; i < req_total_count; i++)
		{
			req[i] = new Request();
			req[i].UnMarshal(os);
		}
	}
}
