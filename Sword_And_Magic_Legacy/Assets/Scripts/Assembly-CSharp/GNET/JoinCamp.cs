using GNET.Common;

namespace GNET
{
	public class JoinCamp : Protocol
	{
		public long roleid;

		public uint uclient_sid;

		public byte camp_id;

		public const int PROTOCOL_TYPE = 1103;

		public JoinCamp()
			: base(1103)
		{
			roleid = 0L;
			uclient_sid = 0u;
			camp_id = 0;
		}

		public override object Clone()
		{
			JoinCamp joinCamp = new JoinCamp();
			joinCamp.roleid = roleid;
			joinCamp.uclient_sid = uclient_sid;
			joinCamp.camp_id = camp_id;
			return joinCamp;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(camp_id);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref camp_id);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 256;
		}
	}
}
