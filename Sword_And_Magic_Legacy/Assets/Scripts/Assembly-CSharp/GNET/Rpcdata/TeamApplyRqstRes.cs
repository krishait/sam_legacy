using GNET.Common;

namespace GNET.Rpcdata
{
	public class TeamApplyRqstRes : MarshalData
	{
		public int retcode;

		public TeamApplyRqstRes()
		{
			retcode = 0;
		}

		public override object Clone()
		{
			TeamApplyRqstRes teamApplyRqstRes = new TeamApplyRqstRes();
			teamApplyRqstRes.retcode = retcode;
			return teamApplyRqstRes;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			return os;
		}
	}
}
