using GNET.Common;

namespace GNET
{
	public class GetMailAndFriend : Protocol
	{
		public long roleid;

		public int friend_ver;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 433;

		public GetMailAndFriend()
			: base(433)
		{
			roleid = 0L;
			friend_ver = 0;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			GetMailAndFriend getMailAndFriend = new GetMailAndFriend();
			getMailAndFriend.roleid = roleid;
			getMailAndFriend.friend_ver = friend_ver;
			getMailAndFriend.uclient_sid = uclient_sid;
			return getMailAndFriend;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(friend_ver);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref friend_ver);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
