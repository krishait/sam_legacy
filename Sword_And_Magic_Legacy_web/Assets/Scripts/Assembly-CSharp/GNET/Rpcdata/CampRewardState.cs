using GNET.Common;

namespace GNET.Rpcdata
{
	public class CampRewardState : MarshalData
	{
		public byte reward_state;

		public CampRewardState()
		{
			reward_state = 0;
		}

		public override object Clone()
		{
			CampRewardState campRewardState = new CampRewardState();
			campRewardState.reward_state = reward_state;
			return campRewardState;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(reward_state);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref reward_state);
			return os;
		}
	}
}
