using GNET.Common;

namespace GNET
{
	public class ClientLogReport : Protocol
	{
		public long roleid;

		public Octets data;

		public const int PROTOCOL_TYPE = 996;

		public ClientLogReport()
			: base(996)
		{
			roleid = 0L;
			data = new Octets();
		}

		public override object Clone()
		{
			ClientLogReport clientLogReport = new ClientLogReport();
			clientLogReport.roleid = roleid;
			clientLogReport.data = (Octets)data.Clone();
			return clientLogReport;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(data);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(data);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 102400;
		}
	}
}
