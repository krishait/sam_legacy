using GNET.Common;

namespace GNET
{
	public class TeamInstanceReset : Protocol
	{
		public long roleid;

		public const int PROTOCOL_TYPE = 613;

		public TeamInstanceReset()
			: base(613)
		{
			roleid = 0L;
		}

		public override object Clone()
		{
			TeamInstanceReset teamInstanceReset = new TeamInstanceReset();
			teamInstanceReset.roleid = roleid;
			return teamInstanceReset;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
