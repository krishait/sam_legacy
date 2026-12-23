using GNET.Common;

namespace GNET.Rpcdata
{
	public class LeagueMessageInfo : MarshalData
	{
		public long roleid;

		public Octets role_name;

		public long affect_id;

		public Octets affect_name;

		public byte category;

		public byte forever;

		public Octets data;

		public LeagueMessageInfo()
		{
			roleid = 0L;
			role_name = new Octets();
			affect_id = 0L;
			affect_name = new Octets();
			category = 0;
			forever = 0;
			data = new Octets();
		}

		public override object Clone()
		{
			LeagueMessageInfo leagueMessageInfo = new LeagueMessageInfo();
			leagueMessageInfo.roleid = roleid;
			leagueMessageInfo.role_name = (Octets)role_name.Clone();
			leagueMessageInfo.affect_id = affect_id;
			leagueMessageInfo.affect_name = (Octets)affect_name.Clone();
			leagueMessageInfo.category = category;
			leagueMessageInfo.forever = forever;
			leagueMessageInfo.data = (Octets)data.Clone();
			return leagueMessageInfo;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(role_name);
			os.marshal(affect_id);
			os.marshal(affect_name);
			os.marshal(category);
			os.marshal(forever);
			os.marshal(data);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(role_name);
			os.unmarshal(ref affect_id);
			os.unmarshal(affect_name);
			os.unmarshal(ref category);
			os.unmarshal(ref forever);
			os.unmarshal(data);
			return os;
		}
	}
}
