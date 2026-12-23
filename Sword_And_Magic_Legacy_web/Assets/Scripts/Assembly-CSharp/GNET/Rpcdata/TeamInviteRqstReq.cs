using GNET.Common;

namespace GNET.Rpcdata
{
	public class TeamInviteRqstReq : MarshalData
	{
		public long inviter_id;

		public Octets name;

		public byte prof;

		public byte level;

		public int line_id;

		public uint uclient_sid;

		public TeamInviteRqstReq()
		{
			inviter_id = 0L;
			name = new Octets();
			prof = 0;
			level = 0;
			line_id = 0;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			TeamInviteRqstReq teamInviteRqstReq = new TeamInviteRqstReq();
			teamInviteRqstReq.inviter_id = inviter_id;
			teamInviteRqstReq.name = (Octets)name.Clone();
			teamInviteRqstReq.prof = prof;
			teamInviteRqstReq.level = level;
			teamInviteRqstReq.line_id = line_id;
			teamInviteRqstReq.uclient_sid = uclient_sid;
			return teamInviteRqstReq;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(inviter_id);
			os.marshal(name);
			os.marshal(prof);
			os.marshal(level);
			os.marshal(line_id);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref inviter_id);
			os.unmarshal(name);
			os.unmarshal(ref prof);
			os.unmarshal(ref level);
			os.unmarshal(ref line_id);
			os.unmarshal(ref uclient_sid);
			return os;
		}
	}
}
