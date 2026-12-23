using GNET.Common;

namespace GNET.Rpcdata
{
	public class RegisterInfo : MarshalData
	{
		public int tid;

		public long team_id;

		public RegisterInfo()
		{
			tid = 0;
			team_id = 0L;
		}

		public override object Clone()
		{
			RegisterInfo registerInfo = new RegisterInfo();
			registerInfo.tid = tid;
			registerInfo.team_id = team_id;
			return registerInfo;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(tid);
			os.marshal(team_id);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref tid);
			os.unmarshal(ref team_id);
			return os;
		}
	}
}
