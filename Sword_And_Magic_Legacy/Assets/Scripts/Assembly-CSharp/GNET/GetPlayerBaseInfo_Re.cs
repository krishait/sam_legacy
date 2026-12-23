using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class GetPlayerBaseInfo_Re : Protocol
	{
		public int retcode;

		public long roleid;

		public uint uclient_sid;

		public ElsePlayerBaseInfo player;

		public const int PROTOCOL_TYPE = 130;

		public GetPlayerBaseInfo_Re()
			: base(130)
		{
			retcode = 0;
			roleid = 0L;
			uclient_sid = 0u;
			player = new ElsePlayerBaseInfo();
		}

		public override object Clone()
		{
			GetPlayerBaseInfo_Re getPlayerBaseInfo_Re = new GetPlayerBaseInfo_Re();
			getPlayerBaseInfo_Re.retcode = retcode;
			getPlayerBaseInfo_Re.roleid = roleid;
			getPlayerBaseInfo_Re.uclient_sid = uclient_sid;
			getPlayerBaseInfo_Re.player = (ElsePlayerBaseInfo)player.Clone();
			return getPlayerBaseInfo_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(player);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(player);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 2048;
		}
	}
}
