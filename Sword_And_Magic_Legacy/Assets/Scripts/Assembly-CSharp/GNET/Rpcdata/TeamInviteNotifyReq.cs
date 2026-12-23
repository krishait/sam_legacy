using GNET.Common;

namespace GNET.Rpcdata
{
	public class TeamInviteNotifyReq : MarshalData
	{
		public long leader_id;

		public long inviter_id;

		public long invitee_id;

		public Octets invitee_name;

		public uint uclient_sid;

		public TeamInviteNotifyReq()
		{
			leader_id = 0L;
			inviter_id = 0L;
			invitee_id = 0L;
			invitee_name = new Octets();
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			TeamInviteNotifyReq teamInviteNotifyReq = new TeamInviteNotifyReq();
			teamInviteNotifyReq.leader_id = leader_id;
			teamInviteNotifyReq.inviter_id = inviter_id;
			teamInviteNotifyReq.invitee_id = invitee_id;
			teamInviteNotifyReq.invitee_name = (Octets)invitee_name.Clone();
			teamInviteNotifyReq.uclient_sid = uclient_sid;
			return teamInviteNotifyReq;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(leader_id);
			os.marshal(inviter_id);
			os.marshal(invitee_id);
			os.marshal(invitee_name);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref leader_id);
			os.unmarshal(ref inviter_id);
			os.unmarshal(ref invitee_id);
			os.unmarshal(invitee_name);
			os.unmarshal(ref uclient_sid);
			return os;
		}
	}
}
