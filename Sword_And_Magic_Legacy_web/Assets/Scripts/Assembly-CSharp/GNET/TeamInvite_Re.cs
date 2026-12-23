using GNET.Common;

namespace GNET
{
	public class TeamInvite_Re : Protocol
	{
		public int retcode;

		public long invitee_id;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 604;

		public TeamInvite_Re()
			: base(604)
		{
			retcode = 0;
			invitee_id = 0L;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			TeamInvite_Re teamInvite_Re = new TeamInvite_Re();
			teamInvite_Re.retcode = retcode;
			teamInvite_Re.invitee_id = invitee_id;
			teamInvite_Re.uclient_sid = uclient_sid;
			return teamInvite_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(invitee_id);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(ref invitee_id);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
