using GNET.Common;

namespace GNET
{
	public class InviteAccountFriend_Re : Protocol
	{
		public int retcode;

		public long roleid;

		public Octets dest_aid;

		public uint gate_id;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 1705;

		public InviteAccountFriend_Re()
			: base(1705)
		{
			retcode = 0;
			roleid = 0L;
			dest_aid = new Octets();
			gate_id = 0u;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			InviteAccountFriend_Re inviteAccountFriend_Re = new InviteAccountFriend_Re();
			inviteAccountFriend_Re.retcode = retcode;
			inviteAccountFriend_Re.roleid = roleid;
			inviteAccountFriend_Re.dest_aid = (Octets)dest_aid.Clone();
			inviteAccountFriend_Re.gate_id = gate_id;
			inviteAccountFriend_Re.uclient_sid = uclient_sid;
			return inviteAccountFriend_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(roleid);
			os.marshal(dest_aid);
			os.marshal(gate_id);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(ref roleid);
			os.unmarshal(dest_aid);
			os.unmarshal(ref gate_id);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 512;
		}
	}
}
