using GNET.Common;

namespace GNET
{
	public class AddFriend : Protocol
	{
		public long src_roleid;

		public long dst_roleid;

		public uint uclient_sid;

		public Octets name;

		public const int PROTOCOL_TYPE = 801;

		public AddFriend()
			: base(801)
		{
			src_roleid = 0L;
			dst_roleid = 0L;
			uclient_sid = 0u;
			name = new Octets();
		}

		public override object Clone()
		{
			AddFriend addFriend = new AddFriend();
			addFriend.src_roleid = src_roleid;
			addFriend.dst_roleid = dst_roleid;
			addFriend.uclient_sid = uclient_sid;
			addFriend.name = (Octets)name.Clone();
			return addFriend;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(src_roleid);
			os.marshal(dst_roleid);
			os.marshal(uclient_sid);
			os.marshal(name);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref src_roleid);
			os.unmarshal(ref dst_roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(name);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 256;
		}
	}
}
