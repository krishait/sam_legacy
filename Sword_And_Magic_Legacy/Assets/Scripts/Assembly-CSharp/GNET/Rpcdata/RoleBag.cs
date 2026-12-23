using GNET.Common;

namespace GNET.Rpcdata
{
	public class RoleBag : MarshalData
	{
		public int db_save_counter;

		public int bind_cash;

		public long money;

		public ushort normal_capacity;

		public ushort equip_capacity;

		public ushort servant_capacity;

		public RpcDataVector<RoleItem> normal_backpack;

		public RpcDataVector<RoleItem> equip_backpack;

		public RpcDataVector<RoleItem> servant_backpack;

		public RpcDataVector<RoleItem> equipment;

		public RpcDataVector<RoleItem> temp_backpack;

		public RpcDataVector<RoleItem> buy_backpack;

		public int reserved0;

		public int reserved1;

		public int reserved2;

		public int reserved3;

		public int reserved4;

		public RoleBag()
		{
			db_save_counter = 0;
			bind_cash = 0;
			money = 0L;
			normal_capacity = 0;
			equip_capacity = 0;
			servant_capacity = 0;
			normal_backpack = new RpcDataVector<RoleItem>();
			equip_backpack = new RpcDataVector<RoleItem>();
			servant_backpack = new RpcDataVector<RoleItem>();
			equipment = new RpcDataVector<RoleItem>();
			temp_backpack = new RpcDataVector<RoleItem>();
			buy_backpack = new RpcDataVector<RoleItem>();
			reserved0 = 0;
			reserved1 = 0;
			reserved2 = 0;
			reserved3 = 0;
			reserved4 = 0;
		}

		public override object Clone()
		{
			RoleBag roleBag = new RoleBag();
			roleBag.db_save_counter = db_save_counter;
			roleBag.bind_cash = bind_cash;
			roleBag.money = money;
			roleBag.normal_capacity = normal_capacity;
			roleBag.equip_capacity = equip_capacity;
			roleBag.servant_capacity = servant_capacity;
			roleBag.normal_backpack = (RpcDataVector<RoleItem>)normal_backpack.Clone();
			roleBag.equip_backpack = (RpcDataVector<RoleItem>)equip_backpack.Clone();
			roleBag.servant_backpack = (RpcDataVector<RoleItem>)servant_backpack.Clone();
			roleBag.equipment = (RpcDataVector<RoleItem>)equipment.Clone();
			roleBag.temp_backpack = (RpcDataVector<RoleItem>)temp_backpack.Clone();
			roleBag.buy_backpack = (RpcDataVector<RoleItem>)buy_backpack.Clone();
			roleBag.reserved0 = reserved0;
			roleBag.reserved1 = reserved1;
			roleBag.reserved2 = reserved2;
			roleBag.reserved3 = reserved3;
			roleBag.reserved4 = reserved4;
			return roleBag;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(db_save_counter);
			os.marshal(bind_cash);
			os.marshal(money);
			os.marshal(normal_capacity);
			os.marshal(equip_capacity);
			os.marshal(servant_capacity);
			os.marshal(normal_backpack);
			os.marshal(equip_backpack);
			os.marshal(servant_backpack);
			os.marshal(equipment);
			os.marshal(temp_backpack);
			os.marshal(buy_backpack);
			os.marshal(reserved0);
			os.marshal(reserved1);
			os.marshal(reserved2);
			os.marshal(reserved3);
			os.marshal(reserved4);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref db_save_counter);
			os.unmarshal(ref bind_cash);
			os.unmarshal(ref money);
			os.unmarshal(ref normal_capacity);
			os.unmarshal(ref equip_capacity);
			os.unmarshal(ref servant_capacity);
			os.unmarshal(normal_backpack);
			os.unmarshal(equip_backpack);
			os.unmarshal(servant_backpack);
			os.unmarshal(equipment);
			os.unmarshal(temp_backpack);
			os.unmarshal(buy_backpack);
			os.unmarshal(ref reserved0);
			os.unmarshal(ref reserved1);
			os.unmarshal(ref reserved2);
			os.unmarshal(ref reserved3);
			os.unmarshal(ref reserved4);
			return os;
		}
	}
}
