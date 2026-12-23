using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class PlayerChangeLine_Re : Protocol
	{
		public int retcode;

		public long roleid;

		public uint uclient_sid;

		public int line_id;

		public UCoordinate world_pos;

		public int world_tid;

		public int reason;

		public Octets aux_data;

		public const int PROTOCOL_TYPE = 141;

		public PlayerChangeLine_Re()
			: base(141)
		{
			retcode = 0;
			roleid = 0L;
			uclient_sid = 0u;
			line_id = 0;
			world_pos = new UCoordinate();
			world_tid = 0;
			reason = 0;
			aux_data = new Octets();
		}

		public override object Clone()
		{
			PlayerChangeLine_Re playerChangeLine_Re = new PlayerChangeLine_Re();
			playerChangeLine_Re.retcode = retcode;
			playerChangeLine_Re.roleid = roleid;
			playerChangeLine_Re.uclient_sid = uclient_sid;
			playerChangeLine_Re.line_id = line_id;
			playerChangeLine_Re.world_pos = (UCoordinate)world_pos.Clone();
			playerChangeLine_Re.world_tid = world_tid;
			playerChangeLine_Re.reason = reason;
			playerChangeLine_Re.aux_data = (Octets)aux_data.Clone();
			return playerChangeLine_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(line_id);
			os.marshal(world_pos);
			os.marshal(world_tid);
			os.marshal(reason);
			os.marshal(aux_data);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref line_id);
			os.unmarshal(world_pos);
			os.unmarshal(ref world_tid);
			os.unmarshal(ref reason);
			os.unmarshal(aux_data);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 256;
		}
	}
}
