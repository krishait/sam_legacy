using GNET.Common;

namespace GNET.Rpcdata
{
	public class LeagueBossInfo : MarshalData
	{
		public byte kill_nums;

		public byte call_nums;

		public LeagueBossInfo()
		{
			kill_nums = 0;
			call_nums = 0;
		}

		public override object Clone()
		{
			LeagueBossInfo leagueBossInfo = new LeagueBossInfo();
			leagueBossInfo.kill_nums = kill_nums;
			leagueBossInfo.call_nums = call_nums;
			return leagueBossInfo;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(kill_nums);
			os.marshal(call_nums);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref kill_nums);
			os.unmarshal(ref call_nums);
			return os;
		}
	}
}
