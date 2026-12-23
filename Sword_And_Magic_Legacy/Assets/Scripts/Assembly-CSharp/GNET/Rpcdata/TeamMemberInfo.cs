using GNET.Common;

namespace GNET.Rpcdata
{
	public class TeamMemberInfo : MarshalData
	{
		public long roleid;

		public byte combat_state;

		public byte wallow_level;

		public byte pk_level;

		public int hp;

		public int mp;

		public int max_hp;

		public int max_mp;

		public int world_tid;

		public float posx;

		public float posy;

		public float posz;

		public TeamMemberInfo()
		{
			roleid = 0L;
			combat_state = 0;
			wallow_level = 0;
			pk_level = 0;
			hp = 0;
			mp = 0;
			max_hp = 0;
			max_mp = 0;
			world_tid = 0;
			posx = 0f;
			posy = 0f;
			posz = 0f;
		}

		public override object Clone()
		{
			TeamMemberInfo teamMemberInfo = new TeamMemberInfo();
			teamMemberInfo.roleid = roleid;
			teamMemberInfo.combat_state = combat_state;
			teamMemberInfo.wallow_level = wallow_level;
			teamMemberInfo.pk_level = pk_level;
			teamMemberInfo.hp = hp;
			teamMemberInfo.mp = mp;
			teamMemberInfo.max_hp = max_hp;
			teamMemberInfo.max_mp = max_mp;
			teamMemberInfo.world_tid = world_tid;
			teamMemberInfo.posx = posx;
			teamMemberInfo.posy = posy;
			teamMemberInfo.posz = posz;
			return teamMemberInfo;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(combat_state);
			os.marshal(wallow_level);
			os.marshal(pk_level);
			os.marshal(hp);
			os.marshal(mp);
			os.marshal(max_hp);
			os.marshal(max_mp);
			os.marshal(world_tid);
			os.marshal(posx);
			os.marshal(posy);
			os.marshal(posz);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref combat_state);
			os.unmarshal(ref wallow_level);
			os.unmarshal(ref pk_level);
			os.unmarshal(ref hp);
			os.unmarshal(ref mp);
			os.unmarshal(ref max_hp);
			os.unmarshal(ref max_mp);
			os.unmarshal(ref world_tid);
			os.unmarshal(ref posx);
			os.unmarshal(ref posy);
			os.unmarshal(ref posz);
			return os;
		}
	}
}
