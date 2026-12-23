using GNET.Common;

namespace GNET
{
	public class PlayerSendMail : Protocol
	{
		public long roleid;

		public uint uclient_sid;

		public long receiver;

		public Octets title;

		public Octets context;

		public int location;

		public int attach_obj_pos;

		public int attach_obj_num;

		public Octets receiver_name;

		public Octets sender_name;

		public Octets vdata;

		public const int PROTOCOL_TYPE = 412;

		public PlayerSendMail()
			: base(412)
		{
			roleid = 0L;
			uclient_sid = 0u;
			receiver = 0L;
			title = new Octets();
			context = new Octets();
			location = 0;
			attach_obj_pos = 0;
			attach_obj_num = 0;
			receiver_name = new Octets();
			sender_name = new Octets();
			vdata = new Octets();
		}

		public override object Clone()
		{
			PlayerSendMail playerSendMail = new PlayerSendMail();
			playerSendMail.roleid = roleid;
			playerSendMail.uclient_sid = uclient_sid;
			playerSendMail.receiver = receiver;
			playerSendMail.title = (Octets)title.Clone();
			playerSendMail.context = (Octets)context.Clone();
			playerSendMail.location = location;
			playerSendMail.attach_obj_pos = attach_obj_pos;
			playerSendMail.attach_obj_num = attach_obj_num;
			playerSendMail.receiver_name = (Octets)receiver_name.Clone();
			playerSendMail.sender_name = (Octets)sender_name.Clone();
			playerSendMail.vdata = (Octets)vdata.Clone();
			return playerSendMail;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(receiver);
			os.marshal(title);
			os.marshal(context);
			os.marshal(location);
			os.marshal(attach_obj_pos);
			os.marshal(attach_obj_num);
			os.marshal(receiver_name);
			os.marshal(sender_name);
			os.marshal(vdata);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref receiver);
			os.unmarshal(title);
			os.unmarshal(context);
			os.unmarshal(ref location);
			os.unmarshal(ref attach_obj_pos);
			os.unmarshal(ref attach_obj_num);
			os.unmarshal(receiver_name);
			os.unmarshal(sender_name);
			os.unmarshal(vdata);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 102400;
		}
	}
}
