using GNET.Common;

namespace GNET
{
	public class PlayerSendMail_Re : Protocol
	{
		public int retcode;

		public long roleid;

		public uint uclient_sid;

		public long receiver;

		public int attach_obj_num;

		public int attach_obj_pos;

		public const int PROTOCOL_TYPE = 413;

		public PlayerSendMail_Re()
			: base(413)
		{
			retcode = 0;
			roleid = 0L;
			uclient_sid = 0u;
			receiver = 0L;
			attach_obj_num = 0;
			attach_obj_pos = 0;
		}

		public override object Clone()
		{
			PlayerSendMail_Re playerSendMail_Re = new PlayerSendMail_Re();
			playerSendMail_Re.retcode = retcode;
			playerSendMail_Re.roleid = roleid;
			playerSendMail_Re.uclient_sid = uclient_sid;
			playerSendMail_Re.receiver = receiver;
			playerSendMail_Re.attach_obj_num = attach_obj_num;
			playerSendMail_Re.attach_obj_pos = attach_obj_pos;
			return playerSendMail_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(receiver);
			os.marshal(attach_obj_num);
			os.marshal(attach_obj_pos);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref receiver);
			os.unmarshal(ref attach_obj_num);
			os.unmarshal(ref attach_obj_pos);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 4096;
		}
	}
}
