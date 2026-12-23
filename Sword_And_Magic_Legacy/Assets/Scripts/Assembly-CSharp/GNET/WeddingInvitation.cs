using GNET.Common;

namespace GNET
{
	public class WeddingInvitation : Protocol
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

		public long time;

		public Octets vdata;

		public uint flag;

		public const int PROTOCOL_TYPE = 890;

		public WeddingInvitation()
			: base(890)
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
			time = 0L;
			vdata = new Octets();
			flag = 0u;
		}

		public override object Clone()
		{
			WeddingInvitation weddingInvitation = new WeddingInvitation();
			weddingInvitation.roleid = roleid;
			weddingInvitation.uclient_sid = uclient_sid;
			weddingInvitation.receiver = receiver;
			weddingInvitation.title = (Octets)title.Clone();
			weddingInvitation.context = (Octets)context.Clone();
			weddingInvitation.location = location;
			weddingInvitation.attach_obj_pos = attach_obj_pos;
			weddingInvitation.attach_obj_num = attach_obj_num;
			weddingInvitation.receiver_name = (Octets)receiver_name.Clone();
			weddingInvitation.sender_name = (Octets)sender_name.Clone();
			weddingInvitation.time = time;
			weddingInvitation.vdata = (Octets)vdata.Clone();
			weddingInvitation.flag = flag;
			return weddingInvitation;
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
			os.marshal(time);
			os.marshal(vdata);
			os.marshal(flag);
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
			os.unmarshal(ref time);
			os.unmarshal(vdata);
			os.unmarshal(ref flag);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 409600;
		}
	}
}
