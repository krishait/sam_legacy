using GNET.Common;

namespace GNET
{
	public class TeamInvite : Protocol
	{
		public long inviter_id;

		public long invitee_id;

		public const int PROTOCOL_TYPE = 603;

		public TeamInvite()
			: base(603)
		{
			inviter_id = 0L;
			invitee_id = 0L;
		}

		public override object Clone()
		{
			TeamInvite teamInvite = new TeamInvite();
			teamInvite.inviter_id = inviter_id;
			teamInvite.invitee_id = invitee_id;
			return teamInvite;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(inviter_id);
			os.marshal(invitee_id);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref inviter_id);
			os.unmarshal(ref invitee_id);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
