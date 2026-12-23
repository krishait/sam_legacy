using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class JoinCamp_Re : Protocol
	{
		public uint retcode;

		public long roleid;

		public uint uclient_sid;

		public RpcDataVector<CampScore> camp_scores;

		public CampRewards rewards;

		public const int PROTOCOL_TYPE = 1104;

		public JoinCamp_Re()
			: base(1104)
		{
			retcode = 0u;
			roleid = 0L;
			uclient_sid = 0u;
			camp_scores = new RpcDataVector<CampScore>();
			rewards = new CampRewards();
		}

		public override object Clone()
		{
			JoinCamp_Re joinCamp_Re = new JoinCamp_Re();
			joinCamp_Re.retcode = retcode;
			joinCamp_Re.roleid = roleid;
			joinCamp_Re.uclient_sid = uclient_sid;
			joinCamp_Re.camp_scores = (RpcDataVector<CampScore>)camp_scores.Clone();
			joinCamp_Re.rewards = (CampRewards)rewards.Clone();
			return joinCamp_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(camp_scores);
			os.marshal(rewards);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(camp_scores);
			os.unmarshal(rewards);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 256;
		}
	}
}
