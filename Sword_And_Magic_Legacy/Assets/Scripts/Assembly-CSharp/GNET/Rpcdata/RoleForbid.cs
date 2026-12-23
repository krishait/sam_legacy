using GNET.Common;

namespace GNET.Rpcdata
{
	public class RoleForbid : MarshalData
	{
		public byte type;

		public int time;

		public int create_time;

		public Octets reason;

		public Octets real_reason;

		public RoleForbid()
		{
			type = 0;
			time = 0;
			create_time = 0;
			reason = new Octets();
			real_reason = new Octets();
		}

		public override object Clone()
		{
			RoleForbid roleForbid = new RoleForbid();
			roleForbid.type = type;
			roleForbid.time = time;
			roleForbid.create_time = create_time;
			roleForbid.reason = (Octets)reason.Clone();
			roleForbid.real_reason = (Octets)real_reason.Clone();
			return roleForbid;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(type);
			os.marshal(time);
			os.marshal(create_time);
			os.marshal(reason);
			os.marshal(real_reason);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref type);
			os.unmarshal(ref time);
			os.unmarshal(ref create_time);
			os.unmarshal(reason);
			os.unmarshal(real_reason);
			return os;
		}
	}
}
