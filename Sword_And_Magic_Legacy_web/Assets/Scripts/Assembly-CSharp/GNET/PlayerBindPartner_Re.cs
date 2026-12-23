using GNET.Common;

namespace GNET
{
	public class PlayerBindPartner_Re : Protocol
	{
		public int retcode;

		public long bind_rid;

		public long bound_rid;

		public const int PROTOCOL_TYPE = 3056;

		public PlayerBindPartner_Re()
			: base(3056)
		{
			retcode = 0;
			bind_rid = 0L;
			bound_rid = 0L;
		}

		public override object Clone()
		{
			PlayerBindPartner_Re playerBindPartner_Re = new PlayerBindPartner_Re();
			playerBindPartner_Re.retcode = retcode;
			playerBindPartner_Re.bind_rid = bind_rid;
			playerBindPartner_Re.bound_rid = bound_rid;
			return playerBindPartner_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(bind_rid);
			os.marshal(bound_rid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(ref bind_rid);
			os.unmarshal(ref bound_rid);
			return os;
		}
	}
}
