using GNET.Common;

namespace GNET
{
	public class InviteAccountFriend : Protocol
	{
		public long roleid;

		public Octets src_aid;

		public Octets dest_aid;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 1704;

		public InviteAccountFriend()
			: base(1704)
		{
			roleid = 0L;
			src_aid = new Octets();
			dest_aid = new Octets();
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			InviteAccountFriend inviteAccountFriend = new InviteAccountFriend();
			inviteAccountFriend.roleid = roleid;
			inviteAccountFriend.src_aid = (Octets)src_aid.Clone();
			inviteAccountFriend.dest_aid = (Octets)dest_aid.Clone();
			inviteAccountFriend.uclient_sid = uclient_sid;
			return inviteAccountFriend;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(src_aid);
			os.marshal(dest_aid);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(src_aid);
			os.unmarshal(dest_aid);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 512;
		}
	}
}
