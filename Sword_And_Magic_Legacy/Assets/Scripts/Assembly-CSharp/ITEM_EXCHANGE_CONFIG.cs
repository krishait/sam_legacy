using System.IO;

public class ITEM_EXCHANGE_CONFIG : DATA_CONFIG
{
	public struct COST_ITEM
	{
		public uint id;

		public int count;
	}

	public uint item_id;

	public int item_count;

	public uint is_bind;

	public uint is_limited;

	public int reset_type;

	public uint description;

	public bool confirm_again;

	public int require_player_level_min;

	public int require_player_level_max;

	public uint prof_mask;

	public int require_fight_power;

	public uint require_exchanged;

	public uint require_task;

	public uint mutex_task;

	public uint require_repu;

	public int require_repu_value;

	public COST_ITEM[] cost_items = new COST_ITEM[6];

	public int cost_money;

	public int cost_bindcash;

	public int cost_cash;

	public uint cost_repu;

	public int cost_repu_value;

	public int cost_store_exp;

	public int unlock_need_league_lvl;

	public uint unlock_need_league_repu_id;

	public int unlock_need_league_repu_val;

	public int unlock_need_league_limit;

	public uint pack_exchange;

	public int tower_layer;

	public override void load_data(BinaryReader br)
	{
		item_id = br.ReadUInt32();
		item_count = br.ReadInt32();
		is_bind = br.ReadUInt32();
		is_limited = br.ReadUInt32();
		reset_type = br.ReadInt32();
		description = br.ReadUInt32();
		confirm_again = br.ReadUInt32() == 1;
		require_player_level_min = br.ReadInt32();
		require_player_level_max = br.ReadInt32();
		prof_mask = br.ReadUInt32();
		require_fight_power = br.ReadInt32();
		require_exchanged = br.ReadUInt32();
		require_task = br.ReadUInt32();
		mutex_task = br.ReadUInt32();
		require_repu = br.ReadUInt32();
		require_repu_value = br.ReadInt32();
		for (int i = 0; i < cost_items.Length; i++)
		{
			cost_items[i].id = br.ReadUInt32();
			cost_items[i].count = br.ReadInt32();
		}
		cost_money = br.ReadInt32();
		cost_bindcash = br.ReadInt32();
		cost_cash = br.ReadInt32();
		cost_repu = br.ReadUInt32();
		cost_repu_value = br.ReadInt32();
		cost_store_exp = br.ReadInt32();
		unlock_need_league_lvl = br.ReadInt32();
		unlock_need_league_repu_id = br.ReadUInt32();
		unlock_need_league_repu_val = br.ReadInt32();
		unlock_need_league_repu_id = br.ReadUInt32();
		pack_exchange = br.ReadUInt32();
		tower_layer = br.ReadInt32();
	}
}
