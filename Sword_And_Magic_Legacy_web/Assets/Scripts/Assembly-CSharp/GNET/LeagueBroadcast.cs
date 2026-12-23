using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class LeagueBroadcast : Protocol
	{
		public LeagueMessageInfo msginfo;

		public const int PROTOCOL_TYPE = 932;

		public LeagueBroadcast()
			: base(932)
		{
			msginfo = new LeagueMessageInfo();
		}

		public override object Clone()
		{
			LeagueBroadcast leagueBroadcast = new LeagueBroadcast();
			leagueBroadcast.msginfo = (LeagueMessageInfo)msginfo.Clone();
			return leagueBroadcast;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(msginfo);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(msginfo);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 10240;
		}
	}
}
