using GNET.Common;

namespace GNET.Rpcdata
{
	public class NetRoleInfo : MarshalData
	{
		public long id;

		public Octets name;

		public int create_time;

		public ushort rename_time;

		public byte gender;

		public byte prof;

		public byte branch;

		public byte level;

		public ushort skin_id;

		public byte effect_level;

		public RoleItem weapon;

		public sbyte status;

		public int delete_time;

		public int last_login_time;

		public RpcDataVector<RoleForbid> forbid;

		public long spouse_id;

		public long league_id;

		public int league_join_time;

		public byte league_caste;

		public uint league_contribution;

		public uint league_contribution_total;

		public Octets game_config;

		public int world_tid;

		public float posx;

		public float posy;

		public float posz;

		public long team_id;

		public int instance_line_id;

		public int src_cluster_id;

		public int data_timestamp;

		public sbyte spread_status;

		public uint fight_value;

		public byte auction_bar_unlocked;

		public long marry_id;

		public sbyte is_return_role;

		public int last_return_time;

		public int last_update_time;

		public NetRoleInfo()
		{
			id = 0L;
			name = new Octets();
			create_time = 0;
			rename_time = 0;
			gender = 0;
			prof = 0;
			branch = 0;
			level = 0;
			skin_id = 0;
			effect_level = 0;
			weapon = new RoleItem();
			status = 0;
			delete_time = 0;
			last_login_time = 0;
			forbid = new RpcDataVector<RoleForbid>();
			spouse_id = 0L;
			league_id = 0L;
			league_join_time = 0;
			league_caste = 0;
			league_contribution = 0u;
			league_contribution_total = 0u;
			game_config = new Octets();
			world_tid = 0;
			posx = 0f;
			posy = 0f;
			posz = 0f;
			team_id = 0L;
			instance_line_id = 0;
			src_cluster_id = 0;
			data_timestamp = 0;
			spread_status = 0;
			fight_value = 0u;
			auction_bar_unlocked = 0;
			marry_id = 0L;
			is_return_role = 0;
			last_return_time = 0;
			last_update_time = 0;
		}

		public override object Clone()
		{
			NetRoleInfo netRoleInfo = new NetRoleInfo();
			netRoleInfo.id = id;
			netRoleInfo.name = (Octets)name.Clone();
			netRoleInfo.create_time = create_time;
			netRoleInfo.rename_time = rename_time;
			netRoleInfo.gender = gender;
			netRoleInfo.prof = prof;
			netRoleInfo.branch = branch;
			netRoleInfo.level = level;
			netRoleInfo.skin_id = skin_id;
			netRoleInfo.effect_level = effect_level;
			netRoleInfo.weapon = (RoleItem)weapon.Clone();
			netRoleInfo.status = status;
			netRoleInfo.delete_time = delete_time;
			netRoleInfo.last_login_time = last_login_time;
			netRoleInfo.forbid = (RpcDataVector<RoleForbid>)forbid.Clone();
			netRoleInfo.spouse_id = spouse_id;
			netRoleInfo.league_id = league_id;
			netRoleInfo.league_join_time = league_join_time;
			netRoleInfo.league_caste = league_caste;
			netRoleInfo.league_contribution = league_contribution;
			netRoleInfo.league_contribution_total = league_contribution_total;
			netRoleInfo.game_config = (Octets)game_config.Clone();
			netRoleInfo.world_tid = world_tid;
			netRoleInfo.posx = posx;
			netRoleInfo.posy = posy;
			netRoleInfo.posz = posz;
			netRoleInfo.team_id = team_id;
			netRoleInfo.instance_line_id = instance_line_id;
			netRoleInfo.src_cluster_id = src_cluster_id;
			netRoleInfo.data_timestamp = data_timestamp;
			netRoleInfo.spread_status = spread_status;
			netRoleInfo.fight_value = fight_value;
			netRoleInfo.auction_bar_unlocked = auction_bar_unlocked;
			netRoleInfo.marry_id = marry_id;
			netRoleInfo.is_return_role = is_return_role;
			netRoleInfo.last_return_time = last_return_time;
			netRoleInfo.last_update_time = last_update_time;
			return netRoleInfo;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(id);
			os.marshal(name);
			os.marshal(create_time);
			os.marshal(rename_time);
			os.marshal(gender);
			os.marshal(prof);
			os.marshal(branch);
			os.marshal(level);
			os.marshal(skin_id);
			os.marshal(effect_level);
			os.marshal(weapon);
			os.marshal(status);
			os.marshal(delete_time);
			os.marshal(last_login_time);
			os.marshal(forbid);
			os.marshal(spouse_id);
			os.marshal(league_id);
			os.marshal(league_join_time);
			os.marshal(league_caste);
			os.marshal(league_contribution);
			os.marshal(league_contribution_total);
			os.marshal(game_config);
			os.marshal(world_tid);
			os.marshal(posx);
			os.marshal(posy);
			os.marshal(posz);
			os.marshal(team_id);
			os.marshal(instance_line_id);
			os.marshal(src_cluster_id);
			os.marshal(data_timestamp);
			os.marshal(spread_status);
			os.marshal(fight_value);
			os.marshal(auction_bar_unlocked);
			os.marshal(marry_id);
			os.marshal(is_return_role);
			os.marshal(last_return_time);
			os.marshal(last_update_time);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref id);
			os.unmarshal(name);
			os.unmarshal(ref create_time);
			os.unmarshal(ref rename_time);
			os.unmarshal(ref gender);
			os.unmarshal(ref prof);
			os.unmarshal(ref branch);
			os.unmarshal(ref level);
			os.unmarshal(ref skin_id);
			os.unmarshal(ref effect_level);
			os.unmarshal(weapon);
			os.unmarshal(ref status);
			os.unmarshal(ref delete_time);
			os.unmarshal(ref last_login_time);
			os.unmarshal(forbid);
			os.unmarshal(ref spouse_id);
			os.unmarshal(ref league_id);
			os.unmarshal(ref league_join_time);
			os.unmarshal(ref league_caste);
			os.unmarshal(ref league_contribution);
			os.unmarshal(ref league_contribution_total);
			os.unmarshal(game_config);
			os.unmarshal(ref world_tid);
			os.unmarshal(ref posx);
			os.unmarshal(ref posy);
			os.unmarshal(ref posz);
			os.unmarshal(ref team_id);
			os.unmarshal(ref instance_line_id);
			os.unmarshal(ref src_cluster_id);
			os.unmarshal(ref data_timestamp);
			os.unmarshal(ref spread_status);
			os.unmarshal(ref fight_value);
			os.unmarshal(ref auction_bar_unlocked);
			os.unmarshal(ref marry_id);
			os.unmarshal(ref is_return_role);
			os.unmarshal(ref last_return_time);
			os.unmarshal(ref last_update_time);
			return os;
		}
	}
}
