using GNET.Common;

namespace GNET.Rpcdata
{
	public class LeagueInfo : MarshalData
	{
		public long league_id;

		public Octets league_name;

		public Octets announce;

		public ushort level;

		public uint development;

		public uint status;

		public Octets reputation;

		public Octets inc_reputation;

		public long create_time;

		public long dismiss_time;

		public long chairman_id;

		public RpcDataVector<LeagueMemberInfo> members;

		public RpcDataVector<LeagueCasteNameInfo> castenames;

		public RpcDataVector<LeagueRightsInfo> rights;

		public RpcDataVector<LeagueApplyInfo> applys;

		public RpcDataVector<LeagueMessageInfo> messages;

		public sbyte banquet_open_times;

		public byte full_members_num;

		public byte reserve_members_num;

		public byte auto_join_switch;

		public byte auto_join_level_min;

		public RpcDataVector<LeagueBossInfo> boss_infos;

		public Octets update_boss_info_time;

		public int save_time;

		public RpcDataVector<LeagueCasteSkillItemInfo> skill_info;

		public byte camp_id;

		public RpcDataVector<LeagueImpeachInfo> impeach_infos;

		public int impeach_start_time;

		public int reserved0;

		public int reserved1;

		public int reserved2;

		public int reserved3;

		public int reserved4;

		public int reserved5;

		public int reserved6;

		public int reserved7;

		public int reserved8;

		public int reserved9;

		public LeagueInfo()
		{
			league_id = 0L;
			league_name = new Octets();
			announce = new Octets();
			level = 0;
			development = 0u;
			status = 0u;
			reputation = new Octets();
			inc_reputation = new Octets();
			create_time = 0L;
			dismiss_time = 0L;
			chairman_id = 0L;
			members = new RpcDataVector<LeagueMemberInfo>();
			castenames = new RpcDataVector<LeagueCasteNameInfo>();
			rights = new RpcDataVector<LeagueRightsInfo>();
			applys = new RpcDataVector<LeagueApplyInfo>();
			messages = new RpcDataVector<LeagueMessageInfo>();
			banquet_open_times = 0;
			full_members_num = 0;
			reserve_members_num = 0;
			auto_join_switch = 0;
			auto_join_level_min = 0;
			boss_infos = new RpcDataVector<LeagueBossInfo>();
			update_boss_info_time = new Octets();
			save_time = 0;
			skill_info = new RpcDataVector<LeagueCasteSkillItemInfo>();
			camp_id = 0;
			impeach_infos = new RpcDataVector<LeagueImpeachInfo>();
			impeach_start_time = 0;
			reserved0 = 0;
			reserved1 = 0;
			reserved2 = 0;
			reserved3 = 0;
			reserved4 = 0;
			reserved5 = 0;
			reserved6 = 0;
			reserved7 = 0;
			reserved8 = 0;
			reserved9 = 0;
		}

		public override object Clone()
		{
			LeagueInfo leagueInfo = new LeagueInfo();
			leagueInfo.league_id = league_id;
			leagueInfo.league_name = (Octets)league_name.Clone();
			leagueInfo.announce = (Octets)announce.Clone();
			leagueInfo.level = level;
			leagueInfo.development = development;
			leagueInfo.status = status;
			leagueInfo.reputation = (Octets)reputation.Clone();
			leagueInfo.inc_reputation = (Octets)inc_reputation.Clone();
			leagueInfo.create_time = create_time;
			leagueInfo.dismiss_time = dismiss_time;
			leagueInfo.chairman_id = chairman_id;
			leagueInfo.members = (RpcDataVector<LeagueMemberInfo>)members.Clone();
			leagueInfo.castenames = (RpcDataVector<LeagueCasteNameInfo>)castenames.Clone();
			leagueInfo.rights = (RpcDataVector<LeagueRightsInfo>)rights.Clone();
			leagueInfo.applys = (RpcDataVector<LeagueApplyInfo>)applys.Clone();
			leagueInfo.messages = (RpcDataVector<LeagueMessageInfo>)messages.Clone();
			leagueInfo.banquet_open_times = banquet_open_times;
			leagueInfo.full_members_num = full_members_num;
			leagueInfo.reserve_members_num = reserve_members_num;
			leagueInfo.auto_join_switch = auto_join_switch;
			leagueInfo.auto_join_level_min = auto_join_level_min;
			leagueInfo.boss_infos = (RpcDataVector<LeagueBossInfo>)boss_infos.Clone();
			leagueInfo.update_boss_info_time = (Octets)update_boss_info_time.Clone();
			leagueInfo.save_time = save_time;
			leagueInfo.skill_info = (RpcDataVector<LeagueCasteSkillItemInfo>)skill_info.Clone();
			leagueInfo.camp_id = camp_id;
			leagueInfo.impeach_infos = (RpcDataVector<LeagueImpeachInfo>)impeach_infos.Clone();
			leagueInfo.impeach_start_time = impeach_start_time;
			leagueInfo.reserved0 = reserved0;
			leagueInfo.reserved1 = reserved1;
			leagueInfo.reserved2 = reserved2;
			leagueInfo.reserved3 = reserved3;
			leagueInfo.reserved4 = reserved4;
			leagueInfo.reserved5 = reserved5;
			leagueInfo.reserved6 = reserved6;
			leagueInfo.reserved7 = reserved7;
			leagueInfo.reserved8 = reserved8;
			leagueInfo.reserved9 = reserved9;
			return leagueInfo;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(league_id);
			os.marshal(league_name);
			os.marshal(announce);
			os.marshal(level);
			os.marshal(development);
			os.marshal(status);
			os.marshal(reputation);
			os.marshal(inc_reputation);
			os.marshal(create_time);
			os.marshal(dismiss_time);
			os.marshal(chairman_id);
			os.marshal(members);
			os.marshal(castenames);
			os.marshal(rights);
			os.marshal(applys);
			os.marshal(messages);
			os.marshal(banquet_open_times);
			os.marshal(full_members_num);
			os.marshal(reserve_members_num);
			os.marshal(auto_join_switch);
			os.marshal(auto_join_level_min);
			os.marshal(boss_infos);
			os.marshal(update_boss_info_time);
			os.marshal(save_time);
			os.marshal(skill_info);
			os.marshal(camp_id);
			os.marshal(impeach_infos);
			os.marshal(impeach_start_time);
			os.marshal(reserved0);
			os.marshal(reserved1);
			os.marshal(reserved2);
			os.marshal(reserved3);
			os.marshal(reserved4);
			os.marshal(reserved5);
			os.marshal(reserved6);
			os.marshal(reserved7);
			os.marshal(reserved8);
			os.marshal(reserved9);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref league_id);
			os.unmarshal(league_name);
			os.unmarshal(announce);
			os.unmarshal(ref level);
			os.unmarshal(ref development);
			os.unmarshal(ref status);
			os.unmarshal(reputation);
			os.unmarshal(inc_reputation);
			os.unmarshal(ref create_time);
			os.unmarshal(ref dismiss_time);
			os.unmarshal(ref chairman_id);
			os.unmarshal(members);
			os.unmarshal(castenames);
			os.unmarshal(rights);
			os.unmarshal(applys);
			os.unmarshal(messages);
			os.unmarshal(ref banquet_open_times);
			os.unmarshal(ref full_members_num);
			os.unmarshal(ref reserve_members_num);
			os.unmarshal(ref auto_join_switch);
			os.unmarshal(ref auto_join_level_min);
			os.unmarshal(boss_infos);
			os.unmarshal(update_boss_info_time);
			os.unmarshal(ref save_time);
			os.unmarshal(skill_info);
			os.unmarshal(ref camp_id);
			os.unmarshal(impeach_infos);
			os.unmarshal(ref impeach_start_time);
			os.unmarshal(ref reserved0);
			os.unmarshal(ref reserved1);
			os.unmarshal(ref reserved2);
			os.unmarshal(ref reserved3);
			os.unmarshal(ref reserved4);
			os.unmarshal(ref reserved5);
			os.unmarshal(ref reserved6);
			os.unmarshal(ref reserved7);
			os.unmarshal(ref reserved8);
			os.unmarshal(ref reserved9);
			return os;
		}
	}
}
