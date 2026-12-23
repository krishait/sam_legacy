using GNET.Common;

namespace GNET
{
	public class PvpLadderEventNotify : Protocol
	{
		public long attacker;

		public long defender;

		public Octets attacker_name;

		public Octets defender_name;

		public int attacker_old_combo;

		public int attacker_new_combo;

		public int attacker_old_rank;

		public int attacker_new_rank;

		public int defender_old_combo;

		public int defender_new_combo;

		public int defender_old_rank;

		public int defender_new_rank;

		public int battle_result;

		public uint uclient_sid;

		public sbyte is_ko;

		public const int PROTOCOL_TYPE = 861;

		public PvpLadderEventNotify()
			: base(861)
		{
			attacker = 0L;
			defender = 0L;
			attacker_name = new Octets();
			defender_name = new Octets();
			attacker_old_combo = 0;
			attacker_new_combo = 0;
			attacker_old_rank = 0;
			attacker_new_rank = 0;
			defender_old_combo = 0;
			defender_new_combo = 0;
			defender_old_rank = 0;
			defender_new_rank = 0;
			battle_result = 0;
			uclient_sid = 0u;
			is_ko = 0;
		}

		public override object Clone()
		{
			PvpLadderEventNotify pvpLadderEventNotify = new PvpLadderEventNotify();
			pvpLadderEventNotify.attacker = attacker;
			pvpLadderEventNotify.defender = defender;
			pvpLadderEventNotify.attacker_name = (Octets)attacker_name.Clone();
			pvpLadderEventNotify.defender_name = (Octets)defender_name.Clone();
			pvpLadderEventNotify.attacker_old_combo = attacker_old_combo;
			pvpLadderEventNotify.attacker_new_combo = attacker_new_combo;
			pvpLadderEventNotify.attacker_old_rank = attacker_old_rank;
			pvpLadderEventNotify.attacker_new_rank = attacker_new_rank;
			pvpLadderEventNotify.defender_old_combo = defender_old_combo;
			pvpLadderEventNotify.defender_new_combo = defender_new_combo;
			pvpLadderEventNotify.defender_old_rank = defender_old_rank;
			pvpLadderEventNotify.defender_new_rank = defender_new_rank;
			pvpLadderEventNotify.battle_result = battle_result;
			pvpLadderEventNotify.uclient_sid = uclient_sid;
			pvpLadderEventNotify.is_ko = is_ko;
			return pvpLadderEventNotify;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(attacker);
			os.marshal(defender);
			os.marshal(attacker_name);
			os.marshal(defender_name);
			os.marshal(attacker_old_combo);
			os.marshal(attacker_new_combo);
			os.marshal(attacker_old_rank);
			os.marshal(attacker_new_rank);
			os.marshal(defender_old_combo);
			os.marshal(defender_new_combo);
			os.marshal(defender_old_rank);
			os.marshal(defender_new_rank);
			os.marshal(battle_result);
			os.marshal(uclient_sid);
			os.marshal(is_ko);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref attacker);
			os.unmarshal(ref defender);
			os.unmarshal(attacker_name);
			os.unmarshal(defender_name);
			os.unmarshal(ref attacker_old_combo);
			os.unmarshal(ref attacker_new_combo);
			os.unmarshal(ref attacker_old_rank);
			os.unmarshal(ref attacker_new_rank);
			os.unmarshal(ref defender_old_combo);
			os.unmarshal(ref defender_new_combo);
			os.unmarshal(ref defender_old_rank);
			os.unmarshal(ref defender_new_rank);
			os.unmarshal(ref battle_result);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref is_ko);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 512;
		}
	}
}
