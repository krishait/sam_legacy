using GNET.Common;

namespace GNET
{
	public class SetAutoJoinLeagueCfg_Re : Protocol
	{
		public int retcode;

		public long roleid;

		public uint uclient_sid;

		public byte auto_join_switch;

		public byte level_min;

		public const int PROTOCOL_TYPE = 975;

		public SetAutoJoinLeagueCfg_Re()
			: base(975)
		{
			retcode = 0;
			roleid = 0L;
			uclient_sid = 0u;
			auto_join_switch = 0;
			level_min = 0;
		}

		public override object Clone()
		{
			SetAutoJoinLeagueCfg_Re setAutoJoinLeagueCfg_Re = new SetAutoJoinLeagueCfg_Re();
			setAutoJoinLeagueCfg_Re.retcode = retcode;
			setAutoJoinLeagueCfg_Re.roleid = roleid;
			setAutoJoinLeagueCfg_Re.uclient_sid = uclient_sid;
			setAutoJoinLeagueCfg_Re.auto_join_switch = auto_join_switch;
			setAutoJoinLeagueCfg_Re.level_min = level_min;
			return setAutoJoinLeagueCfg_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(auto_join_switch);
			os.marshal(level_min);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref auto_join_switch);
			os.unmarshal(ref level_min);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 64;
		}
	}
}
