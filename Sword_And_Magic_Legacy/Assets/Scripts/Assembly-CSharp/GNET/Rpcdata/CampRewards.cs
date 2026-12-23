using GNET.Common;

namespace GNET.Rpcdata
{
	public class CampRewards : MarshalData
	{
		public byte reward_level;

		public RpcDataVector<CampRewardState> rewards_state;

		public CampRewards()
		{
			reward_level = 0;
			rewards_state = new RpcDataVector<CampRewardState>();
		}

		public override object Clone()
		{
			CampRewards campRewards = new CampRewards();
			campRewards.reward_level = reward_level;
			campRewards.rewards_state = (RpcDataVector<CampRewardState>)rewards_state.Clone();
			return campRewards;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(reward_level);
			os.marshal(rewards_state);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref reward_level);
			os.unmarshal(rewards_state);
			return os;
		}
	}
}
