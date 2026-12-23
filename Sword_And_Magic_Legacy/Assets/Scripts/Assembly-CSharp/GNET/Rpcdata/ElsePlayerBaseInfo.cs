using GNET.Common;

namespace GNET.Rpcdata
{
	public class ElsePlayerBaseInfo : MarshalData
	{
		public byte version;

		public long id;

		public Octets accountid;

		public Octets name;

		public ushort rename_time;

		public byte gender;

		public byte prof;

		public byte branch;

		public ushort skin_id;

		public RoleItem weapon;

		public long spouse_id;

		public long league_id;

		public ElsePlayerBaseInfo()
		{
			version = 0;
			id = 0L;
			accountid = new Octets();
			name = new Octets();
			rename_time = 0;
			gender = 0;
			prof = 0;
			branch = 0;
			skin_id = 0;
			weapon = new RoleItem();
			spouse_id = 0L;
			league_id = 0L;
		}

		public override object Clone()
		{
			ElsePlayerBaseInfo elsePlayerBaseInfo = new ElsePlayerBaseInfo();
			elsePlayerBaseInfo.version = version;
			elsePlayerBaseInfo.id = id;
			elsePlayerBaseInfo.accountid = (Octets)accountid.Clone();
			elsePlayerBaseInfo.name = (Octets)name.Clone();
			elsePlayerBaseInfo.rename_time = rename_time;
			elsePlayerBaseInfo.gender = gender;
			elsePlayerBaseInfo.prof = prof;
			elsePlayerBaseInfo.branch = branch;
			elsePlayerBaseInfo.skin_id = skin_id;
			elsePlayerBaseInfo.weapon = (RoleItem)weapon.Clone();
			elsePlayerBaseInfo.spouse_id = spouse_id;
			elsePlayerBaseInfo.league_id = league_id;
			return elsePlayerBaseInfo;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal((byte)1);
			os.marshal(id);
			os.marshal(accountid);
			os.marshal(name);
			os.marshal(rename_time);
			os.marshal(gender);
			os.marshal(prof);
			os.marshal(branch);
			os.marshal(skin_id);
			os.marshal(weapon);
			os.marshal(spouse_id);
			os.marshal(league_id);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref version);
			os.unmarshal(ref id);
			os.unmarshal(accountid);
			os.unmarshal(name);
			os.unmarshal(ref rename_time);
			os.unmarshal(ref gender);
			os.unmarshal(ref prof);
			os.unmarshal(ref branch);
			os.unmarshal(ref skin_id);
			os.unmarshal(weapon);
			os.unmarshal(ref spouse_id);
			os.unmarshal(ref league_id);
			return os;
		}
	}
}
