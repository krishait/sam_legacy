using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class GetPvpladderRecord_Re : Protocol
	{
		public long roleid;

		public int combo;

		public RpcDataVector<PlayerPvpLadderEvent> events;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 862;

		public GetPvpladderRecord_Re()
			: base(862)
		{
			roleid = 0L;
			combo = 0;
			events = new RpcDataVector<PlayerPvpLadderEvent>();
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			GetPvpladderRecord_Re getPvpladderRecord_Re = new GetPvpladderRecord_Re();
			getPvpladderRecord_Re.roleid = roleid;
			getPvpladderRecord_Re.combo = combo;
			getPvpladderRecord_Re.events = (RpcDataVector<PlayerPvpLadderEvent>)events.Clone();
			getPvpladderRecord_Re.uclient_sid = uclient_sid;
			return getPvpladderRecord_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(combo);
			os.marshal(events);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref combo);
			os.unmarshal(events);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 10240;
		}
	}
}
