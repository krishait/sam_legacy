using GNET.Common;

namespace GNET
{
	public class SetGameConfig : Protocol
	{
		public long roleid;

		public OctetsStreamLE game_config;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 86;

		public SetGameConfig()
			: base(86)
		{
			roleid = 0L;
			game_config = new OctetsStreamLE();
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			SetGameConfig setGameConfig = new SetGameConfig();
			setGameConfig.roleid = roleid;
			setGameConfig.game_config = (OctetsStreamLE)game_config.Clone();
			setGameConfig.uclient_sid = uclient_sid;
			return setGameConfig;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(game_config);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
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
