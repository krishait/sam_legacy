using GNET.Common;

namespace GNET
{
	public class Response : Protocol
	{
		public Octets accountname;

		public Octets response;

		public Octets mac;

		public const int PROTOCOL_TYPE = 2;

		public Response()
			: base(2)
		{
			accountname = new Octets();
			response = new Octets();
			mac = new Octets();
		}

		public override object Clone()
		{
			Response response = new Response();
			response.accountname = (Octets)accountname.Clone();
			response.response = (Octets)this.response.Clone();
			response.mac = (Octets)mac.Clone();
			return response;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(accountname);
			os.marshal(response);
			os.marshal(mac);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(accountname);
			os.unmarshal(response);
			os.unmarshal(mac);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 256;
		}
	}
}
