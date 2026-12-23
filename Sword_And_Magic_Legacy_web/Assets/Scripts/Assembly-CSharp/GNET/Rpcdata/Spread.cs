using GNET.Common;

namespace GNET.Rpcdata
{
	public class Spread : MarshalData
	{
		public SpreadMember leader;

		public RpcDataVector<SpreadMember> followers;

		public byte followers_capacity;

		public Spread()
		{
			leader = new SpreadMember();
			followers = new RpcDataVector<SpreadMember>();
			followers_capacity = 0;
		}

		public override object Clone()
		{
			Spread spread = new Spread();
			spread.leader = (SpreadMember)leader.Clone();
			spread.followers = (RpcDataVector<SpreadMember>)followers.Clone();
			spread.followers_capacity = followers_capacity;
			return spread;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(leader);
			os.marshal(followers);
			os.marshal(followers_capacity);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(leader);
			os.unmarshal(followers);
			os.unmarshal(ref followers_capacity);
			return os;
		}
	}
}
