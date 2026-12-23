using GNET.Common;

namespace GNET
{
	public class SetGameConfig_Re : Protocol
	{
		public int result;

		public long roleid;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 87;

		public SetGameConfig_Re()
			: base(87)
		{
			result = 0;
			roleid = 0L;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			SetGameConfig_Re setGameConfig_Re = new SetGameConfig_Re();
			setGameConfig_Re.result = result;
			setGameConfig_Re.roleid = roleid;
			setGameConfig_Re.uclient_sid = uclient_sid;
			return setGameConfig_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(result);
			os.marshal(roleid);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref result);
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
