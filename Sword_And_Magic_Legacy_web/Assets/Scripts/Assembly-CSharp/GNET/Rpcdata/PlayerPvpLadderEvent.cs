using GNET.Common;

namespace GNET.Rpcdata
{
	public class PlayerPvpLadderEvent : MarshalData
	{
		public sbyte isattacker;

		public sbyte iswin;

		public long target_id;

		public Octets target_name;

		public int newrank;

		public uint timestamp;

		public byte level;

		public uint fight_value;

		public int oldrank;

		public byte prof;

		public PlayerPvpLadderEvent()
		{
			isattacker = 0;
			iswin = 0;
			target_id = 0L;
			target_name = new Octets();
			newrank = 0;
			timestamp = 0u;
			level = 0;
			fight_value = 0u;
			oldrank = 0;
			prof = 0;
		}

		public override object Clone()
		{
			PlayerPvpLadderEvent playerPvpLadderEvent = new PlayerPvpLadderEvent();
			playerPvpLadderEvent.isattacker = isattacker;
			playerPvpLadderEvent.iswin = iswin;
			playerPvpLadderEvent.target_id = target_id;
			playerPvpLadderEvent.target_name = (Octets)target_name.Clone();
			playerPvpLadderEvent.newrank = newrank;
			playerPvpLadderEvent.timestamp = timestamp;
			playerPvpLadderEvent.level = level;
			playerPvpLadderEvent.fight_value = fight_value;
			playerPvpLadderEvent.oldrank = oldrank;
			playerPvpLadderEvent.prof = prof;
			return playerPvpLadderEvent;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(isattacker);
			os.marshal(iswin);
			os.marshal(target_id);
			os.marshal(target_name);
			os.marshal(newrank);
			os.marshal(timestamp);
			os.marshal(level);
			os.marshal(fight_value);
			os.marshal(oldrank);
			os.marshal(prof);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref isattacker);
			os.unmarshal(ref iswin);
			os.unmarshal(ref target_id);
			os.unmarshal(target_name);
			os.unmarshal(ref newrank);
			os.unmarshal(ref timestamp);
			os.unmarshal(ref level);
			os.unmarshal(ref fight_value);
			os.unmarshal(ref oldrank);
			os.unmarshal(ref prof);
			return os;
		}
	}
}
