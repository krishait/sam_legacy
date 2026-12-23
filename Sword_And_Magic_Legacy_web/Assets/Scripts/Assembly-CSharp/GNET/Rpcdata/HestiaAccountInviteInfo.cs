using GNET.Common;

namespace GNET.Rpcdata
{
	public class HestiaAccountInviteInfo : MarshalData
	{
		public Octets accountid;

		public int time;

		public long roleid;

		public int status;

		public HestiaAccountInviteInfo()
		{
			accountid = new Octets();
			time = 0;
			roleid = 0L;
			status = 0;
		}

		public override object Clone()
		{
			HestiaAccountInviteInfo hestiaAccountInviteInfo = new HestiaAccountInviteInfo();
			hestiaAccountInviteInfo.accountid = (Octets)accountid.Clone();
			hestiaAccountInviteInfo.time = time;
			hestiaAccountInviteInfo.roleid = roleid;
			hestiaAccountInviteInfo.status = status;
			return hestiaAccountInviteInfo;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(accountid);
			os.marshal(time);
			os.marshal(roleid);
			os.marshal(status);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(accountid);
			os.unmarshal(ref time);
			os.unmarshal(ref roleid);
			os.unmarshal(ref status);
			return os;
		}
	}
}
