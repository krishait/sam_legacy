using GNET.Common;

namespace GNET.Rpcdata
{
	public class LeagueMemberChangeInfo : MarshalData
	{
		public long roleid;

		public ushort level;

		public long offline_time;

		public byte caste;

		public uint status;

		public uint contribution;

		public uint contribution_total;

		public LeagueMemberChangeInfo()
		{
			roleid = 0L;
			level = 0;
			offline_time = 0L;
			caste = 0;
			status = 0u;
			contribution = 0u;
			contribution_total = 0u;
		}

		public override object Clone()
		{
			LeagueMemberChangeInfo leagueMemberChangeInfo = new LeagueMemberChangeInfo();
			leagueMemberChangeInfo.roleid = roleid;
			leagueMemberChangeInfo.level = level;
			leagueMemberChangeInfo.offline_time = offline_time;
			leagueMemberChangeInfo.caste = caste;
			leagueMemberChangeInfo.status = status;
			leagueMemberChangeInfo.contribution = contribution;
			leagueMemberChangeInfo.contribution_total = contribution_total;
			return leagueMemberChangeInfo;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(level);
			os.marshal(offline_time);
			os.marshal(caste);
			os.marshal(status);
			os.marshal(contribution);
			os.marshal(contribution_total);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref level);
			os.unmarshal(ref offline_time);
			os.unmarshal(ref caste);
			os.unmarshal(ref status);
			os.unmarshal(ref contribution);
			os.unmarshal(ref contribution_total);
			return os;
		}
	}
}
