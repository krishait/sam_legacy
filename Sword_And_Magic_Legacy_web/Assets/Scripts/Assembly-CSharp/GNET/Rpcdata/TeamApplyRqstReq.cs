using GNET.Common;

namespace GNET.Rpcdata
{
	public class TeamApplyRqstReq : MarshalData
	{
		public long applyer_id;

		public Octets name;

		public byte prof;

		public byte level;

		public int line_id;

		public uint uclient_sid;

		public TeamApplyRqstReq()
		{
			applyer_id = 0L;
			name = new Octets();
			prof = 0;
			level = 0;
			line_id = 0;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			TeamApplyRqstReq teamApplyRqstReq = new TeamApplyRqstReq();
			teamApplyRqstReq.applyer_id = applyer_id;
			teamApplyRqstReq.name = (Octets)name.Clone();
			teamApplyRqstReq.prof = prof;
			teamApplyRqstReq.level = level;
			teamApplyRqstReq.line_id = line_id;
			teamApplyRqstReq.uclient_sid = uclient_sid;
			return teamApplyRqstReq;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(applyer_id);
			os.marshal(name);
			os.marshal(prof);
			os.marshal(level);
			os.marshal(line_id);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref applyer_id);
			os.unmarshal(name);
			os.unmarshal(ref prof);
			os.unmarshal(ref level);
			os.unmarshal(ref line_id);
			os.unmarshal(ref uclient_sid);
			return os;
		}
	}
}
