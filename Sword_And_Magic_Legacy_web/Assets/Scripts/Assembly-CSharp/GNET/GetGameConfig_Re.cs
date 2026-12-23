using GNET.Common;

namespace GNET
{
	public class GetGameConfig_Re : Protocol
	{
		public int result;

		public long roleid;

		public OctetsStreamLE game_config;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 89;

		public GetGameConfig_Re()
			: base(89)
		{
			result = 0;
			roleid = 0L;
			game_config = new OctetsStreamLE();
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			GetGameConfig_Re getGameConfig_Re = new GetGameConfig_Re();
			getGameConfig_Re.result = result;
			getGameConfig_Re.roleid = roleid;
			getGameConfig_Re.game_config = (OctetsStreamLE)game_config.Clone();
			getGameConfig_Re.uclient_sid = uclient_sid;
			return getGameConfig_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(result);
			os.marshal(roleid);
			os.marshal(game_config);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref result);
			os.unmarshal(ref roleid);
			os.unmarshal(game_config);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 1024000;
		}
	}
}
