using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class GetMailAndFriend_Re : Protocol
	{
		public int retcode;

		public long roleid;

		public int friend_ver;

		public int unread_mail_count;

		public int temp_friend_count;

		public int black_count;

		public RpcDataVector<FriendInfo> friends;

		public RpcDataVector<MessageInfo> messages;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 434;

		public GetMailAndFriend_Re()
			: base(434)
		{
			retcode = 0;
			roleid = 0L;
			friend_ver = 0;
			unread_mail_count = 0;
			temp_friend_count = 0;
			black_count = 0;
			friends = new RpcDataVector<FriendInfo>();
			messages = new RpcDataVector<MessageInfo>();
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			GetMailAndFriend_Re getMailAndFriend_Re = new GetMailAndFriend_Re();
			getMailAndFriend_Re.retcode = retcode;
			getMailAndFriend_Re.roleid = roleid;
			getMailAndFriend_Re.friend_ver = friend_ver;
			getMailAndFriend_Re.unread_mail_count = unread_mail_count;
			getMailAndFriend_Re.temp_friend_count = temp_friend_count;
			getMailAndFriend_Re.black_count = black_count;
			getMailAndFriend_Re.friends = (RpcDataVector<FriendInfo>)friends.Clone();
			getMailAndFriend_Re.messages = (RpcDataVector<MessageInfo>)messages.Clone();
			getMailAndFriend_Re.uclient_sid = uclient_sid;
			return getMailAndFriend_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(roleid);
			os.marshal(friend_ver);
			os.marshal(unread_mail_count);
			os.marshal(temp_friend_count);
			os.marshal(black_count);
			os.marshal(friends);
			os.marshal(messages);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(ref roleid);
			os.unmarshal(ref friend_ver);
			os.unmarshal(ref unread_mail_count);
			os.unmarshal(ref temp_friend_count);
			os.unmarshal(ref black_count);
			os.unmarshal(friends);
			os.unmarshal(messages);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 1048576;
		}
	}
}
