using GNET.Common;

namespace GNET
{
	public class PlatformCancel_Re : Protocol
	{
		public int retcode;

		public long roleid;

		public int platform_type;

		public int tid;

		public int pool_id;

		public uint gate_sid;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 706;

		public PlatformCancel_Re()
			: base(706)
		{
			retcode = 0;
			roleid = 0L;
			platform_type = 0;
			tid = 0;
			pool_id = 0;
			gate_sid = 0u;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			PlatformCancel_Re platformCancel_Re = new PlatformCancel_Re();
			platformCancel_Re.retcode = retcode;
			platformCancel_Re.roleid = roleid;
			platformCancel_Re.platform_type = platform_type;
			platformCancel_Re.tid = tid;
			platformCancel_Re.pool_id = pool_id;
			platformCancel_Re.gate_sid = gate_sid;
			platformCancel_Re.uclient_sid = uclient_sid;
			return platformCancel_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(roleid);
			os.marshal(platform_type);
			os.marshal(tid);
			os.marshal(pool_id);
			os.marshal(gate_sid);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(ref roleid);
			os.unmarshal(ref platform_type);
			os.unmarshal(ref tid);
			os.unmarshal(ref pool_id);
			os.unmarshal(ref gate_sid);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
