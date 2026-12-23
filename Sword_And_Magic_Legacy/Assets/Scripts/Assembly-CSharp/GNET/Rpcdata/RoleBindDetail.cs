using GNET.Common;

namespace GNET.Rpcdata
{
	public class RoleBindDetail : MarshalData
	{
		public long roleid;

		public int act_id;

		public Octets accountid;

		public Octets name;

		public byte prof;

		public byte gender;

		public RoleBindDetail()
		{
			roleid = 0L;
			act_id = 0;
			accountid = new Octets();
			name = new Octets();
			prof = 0;
			gender = 0;
		}

		public override object Clone()
		{
			RoleBindDetail roleBindDetail = new RoleBindDetail();
			roleBindDetail.roleid = roleid;
			roleBindDetail.act_id = act_id;
			roleBindDetail.accountid = (Octets)accountid.Clone();
			roleBindDetail.name = (Octets)name.Clone();
			roleBindDetail.prof = prof;
			roleBindDetail.gender = gender;
			return roleBindDetail;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(act_id);
			os.marshal(accountid);
			os.marshal(name);
			os.marshal(prof);
			os.marshal(gender);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref act_id);
			os.unmarshal(accountid);
			os.unmarshal(name);
			os.unmarshal(ref prof);
			os.unmarshal(ref gender);
			return os;
		}
	}
}
