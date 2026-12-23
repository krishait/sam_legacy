using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class AddFriend_Re : Protocol
	{
		public int retcode;

		public long src_roleid;

		public uint uclient_sid;

		public FriendInfo friendinfo;

		public const int PROTOCOL_TYPE = 802;

		public AddFriend_Re()
			: base(802)
		{
			retcode = 0;
			src_roleid = 0L;
			uclient_sid = 0u;
			friendinfo = new FriendInfo();
		}

		public override object Clone()
		{
			AddFriend_Re addFriend_Re = new AddFriend_Re();
			addFriend_Re.retcode = retcode;
			addFriend_Re.src_roleid = src_roleid;
			addFriend_Re.uclient_sid = uclient_sid;
			addFriend_Re.friendinfo = (FriendInfo)friendinfo.Clone();
			return addFriend_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(src_roleid);
			os.marshal(uclient_sid);
			os.marshal(friendinfo);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(ref src_roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(friendinfo);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 256;
		}
	}
}
