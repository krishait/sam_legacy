using GNET.Common;

namespace GNET.Rpcdata
{
	public class HouseItem : MarshalData
	{
		public ushort house_id;

		public byte prof;

		public byte gender;

		public long roleid;

		public Octets role_name;

		public int house_type;

		public sbyte is_friend;

		public sbyte is_leaguemate;

		public int indoor_tid;

		public byte is_have_gift;

		public HouseItem()
		{
			house_id = 0;
			prof = 0;
			gender = 0;
			roleid = 0L;
			role_name = new Octets();
			house_type = 0;
			is_friend = 0;
			is_leaguemate = 0;
			indoor_tid = 0;
			is_have_gift = 0;
		}

		public override object Clone()
		{
			HouseItem houseItem = new HouseItem();
			houseItem.house_id = house_id;
			houseItem.prof = prof;
			houseItem.gender = gender;
			houseItem.roleid = roleid;
			houseItem.role_name = (Octets)role_name.Clone();
			houseItem.house_type = house_type;
			houseItem.is_friend = is_friend;
			houseItem.is_leaguemate = is_leaguemate;
			houseItem.indoor_tid = indoor_tid;
			houseItem.is_have_gift = is_have_gift;
			return houseItem;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(house_id);
			os.marshal(prof);
			os.marshal(gender);
			os.marshal(roleid);
			os.marshal(role_name);
			os.marshal(house_type);
			os.marshal(is_friend);
			os.marshal(is_leaguemate);
			os.marshal(indoor_tid);
			os.marshal(is_have_gift);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref house_id);
			os.unmarshal(ref prof);
			os.unmarshal(ref gender);
			os.unmarshal(ref roleid);
			os.unmarshal(role_name);
			os.unmarshal(ref house_type);
			os.unmarshal(ref is_friend);
			os.unmarshal(ref is_leaguemate);
			os.unmarshal(ref indoor_tid);
			os.unmarshal(ref is_have_gift);
			return os;
		}
	}
}
