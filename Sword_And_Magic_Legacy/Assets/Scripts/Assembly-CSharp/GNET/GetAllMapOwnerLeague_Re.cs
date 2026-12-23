using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class GetAllMapOwnerLeague_Re : Protocol
	{
		public int retcode;

		public long roleid;

		public uint uclient_sid;

		public RpcDataVector<MapOwnerLeague> owner_infos;

		public const int PROTOCOL_TYPE = 983;

		public GetAllMapOwnerLeague_Re()
			: base(983)
		{
			retcode = 0;
			roleid = 0L;
			uclient_sid = 0u;
			owner_infos = new RpcDataVector<MapOwnerLeague>();
		}

		public override object Clone()
		{
			GetAllMapOwnerLeague_Re getAllMapOwnerLeague_Re = new GetAllMapOwnerLeague_Re();
			getAllMapOwnerLeague_Re.retcode = retcode;
			getAllMapOwnerLeague_Re.roleid = roleid;
			getAllMapOwnerLeague_Re.uclient_sid = uclient_sid;
			getAllMapOwnerLeague_Re.owner_infos = (RpcDataVector<MapOwnerLeague>)owner_infos.Clone();
			return getAllMapOwnerLeague_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(owner_infos);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(owner_infos);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 1024;
		}
	}
}
