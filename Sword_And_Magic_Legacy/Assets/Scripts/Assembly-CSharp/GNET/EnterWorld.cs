using GNET.Common;

namespace GNET
{
	public class EnterWorld : Protocol
	{
		public long roleid;

		public int gate_id;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 18;

		public EnterWorld()
			: base(18)
		{
			roleid = 0L;
			gate_id = 0;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			EnterWorld enterWorld = new EnterWorld();
			enterWorld.roleid = roleid;
			enterWorld.gate_id = gate_id;
			enterWorld.uclient_sid = uclient_sid;
			return enterWorld;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(gate_id);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref gate_id);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
