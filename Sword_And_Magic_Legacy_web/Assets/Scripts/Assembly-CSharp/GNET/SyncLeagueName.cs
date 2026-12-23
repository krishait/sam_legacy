using GNET.Common;

namespace GNET
{
	public class SyncLeagueName : Protocol
	{
		public long leagueid;

		public Octets league_name;

		public const int PROTOCOL_TYPE = 973;

		public SyncLeagueName()
			: base(973)
		{
			leagueid = 0L;
			league_name = new Octets();
		}

		public override object Clone()
		{
			SyncLeagueName syncLeagueName = new SyncLeagueName();
			syncLeagueName.leagueid = leagueid;
			syncLeagueName.league_name = (Octets)league_name.Clone();
			return syncLeagueName;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(leagueid);
			os.marshal(league_name);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref leagueid);
			os.unmarshal(league_name);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 256;
		}
	}
}
