using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class GetCampInfo_Re : Protocol
	{
		public long roleid;

		public uint uclient_sid;

		public RpcDataVector<CampScore> camp_scores;

		public CampRewards Camp_rewards;

		public int end_week;

		public const int PROTOCOL_TYPE = 1101;

		public GetCampInfo_Re()
			: base(1101)
		{
			roleid = 0L;
			uclient_sid = 0u;
			camp_scores = new RpcDataVector<CampScore>();
			Camp_rewards = new CampRewards();
			end_week = 0;
		}

		public override object Clone()
		{
			GetCampInfo_Re getCampInfo_Re = new GetCampInfo_Re();
			getCampInfo_Re.roleid = roleid;
			getCampInfo_Re.uclient_sid = uclient_sid;
			getCampInfo_Re.camp_scores = (RpcDataVector<CampScore>)camp_scores.Clone();
			getCampInfo_Re.Camp_rewards = (CampRewards)Camp_rewards.Clone();
			getCampInfo_Re.end_week = end_week;
			return getCampInfo_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(camp_scores);
			os.marshal(Camp_rewards);
			os.marshal(end_week);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(camp_scores);
			os.unmarshal(Camp_rewards);
			os.unmarshal(ref end_week);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 256;
		}
	}
}
