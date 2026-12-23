using GNET.Common;

namespace GNET
{
	public class EnterReturnServer_Re : Protocol
	{
		public int retcode;

		public Octets aid;

		public uint uclient_sid;

		public int rolelevel;

		public int validbegin;

		public int singularity;

		public const int PROTOCOL_TYPE = 3052;

		public EnterReturnServer_Re()
			: base(3052)
		{
			retcode = 0;
			aid = new Octets();
			uclient_sid = 0u;
			rolelevel = 0;
			validbegin = 0;
			singularity = 0;
		}

		public override object Clone()
		{
			EnterReturnServer_Re enterReturnServer_Re = new EnterReturnServer_Re();
			enterReturnServer_Re.retcode = retcode;
			enterReturnServer_Re.aid = (Octets)aid.Clone();
			enterReturnServer_Re.uclient_sid = uclient_sid;
			enterReturnServer_Re.rolelevel = rolelevel;
			enterReturnServer_Re.validbegin = validbegin;
			enterReturnServer_Re.singularity = singularity;
			return enterReturnServer_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(aid);
			os.marshal(uclient_sid);
			os.marshal(rolelevel);
			os.marshal(validbegin);
			os.marshal(singularity);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(aid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref rolelevel);
			os.unmarshal(ref validbegin);
			os.unmarshal(ref singularity);
			return os;
		}
	}
}
