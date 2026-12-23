using GNET.Common;

namespace GNET
{
	public class TeamApply : Protocol
	{
		public long applyer_id;

		public long dest_role_id;

		public const int PROTOCOL_TYPE = 601;

		public TeamApply()
			: base(601)
		{
			applyer_id = 0L;
			dest_role_id = 0L;
		}

		public override object Clone()
		{
			TeamApply teamApply = new TeamApply();
			teamApply.applyer_id = applyer_id;
			teamApply.dest_role_id = dest_role_id;
			return teamApply;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(applyer_id);
			os.marshal(dest_role_id);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref applyer_id);
			os.unmarshal(ref dest_role_id);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
