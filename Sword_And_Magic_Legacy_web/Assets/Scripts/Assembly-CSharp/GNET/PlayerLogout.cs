using GNET.Common;

namespace GNET
{
	public class PlayerLogout : Protocol
	{
		public int result;

		public long roleid;

		public int gate_id;

		public uint uclient_sid;

		public int world_tid;

		public float x;

		public float y;

		public float z;

		public const int PROTOCOL_TYPE = 23;

		public PlayerLogout()
			: base(23)
		{
			result = 0;
			roleid = 0L;
			gate_id = 0;
			uclient_sid = 0u;
			world_tid = 0;
			x = 0f;
			y = 0f;
			z = 0f;
		}

		public override object Clone()
		{
			PlayerLogout playerLogout = new PlayerLogout();
			playerLogout.result = result;
			playerLogout.roleid = roleid;
			playerLogout.gate_id = gate_id;
			playerLogout.uclient_sid = uclient_sid;
			playerLogout.world_tid = world_tid;
			playerLogout.x = x;
			playerLogout.y = y;
			playerLogout.z = z;
			return playerLogout;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(result);
			os.marshal(roleid);
			os.marshal(gate_id);
			os.marshal(uclient_sid);
			os.marshal(world_tid);
			os.marshal(x);
			os.marshal(y);
			os.marshal(z);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref result);
			os.unmarshal(ref roleid);
			os.unmarshal(ref gate_id);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref world_tid);
			os.unmarshal(ref x);
			os.unmarshal(ref y);
			os.unmarshal(ref z);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
