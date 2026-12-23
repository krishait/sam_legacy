using GNET.Common;

public class PlayerInfoState
{
	public ulong state;

	public ushort idChanged;

	public sbyte emote;

	public long idLeague;

	public sbyte caste;

	public sbyte effectNum;

	public int aerocraft;

	public sbyte ridingLvl;

	public int idRiding;

	public sbyte ridingType;

	public sbyte bindType;

	public long idBuddy;

	public sbyte buddyPos;

	public int show_title;

	public uint followingId;

	public long idSpouse;

	public long idDoctorPlayer;

	public uint tidPathMove;

	public sbyte pathMoveSeg;

	public int wingId;

	public uint horcruxId;

	public int homeServerId;

	public int idHook;

	public byte vipLv;

	public int shield;

	public uint servantId;

	public long idDuelTarget;

	public void UnMarshal(OctetsStreamLE os)
	{
		state = os.unmarshal_ulong();
		if ((state & 2) != 0)
		{
			idChanged = os.unmarshal_ushort();
		}
		if ((state & 4) != 0)
		{
			emote = os.unmarshal_sbyte();
		}
		if ((state & 0x100000) != 0)
		{
			idLeague = os.unmarshal_long();
			caste = os.unmarshal_sbyte();
		}
		if ((state & 0x2000000) != 0)
		{
			effectNum = os.unmarshal_sbyte();
			for (int i = 0; i < effectNum; i++)
			{
				os.unmarshal_ushort();
			}
		}
		if ((state & 0x1000) != 0)
		{
			aerocraft = os.unmarshal_int();
		}
		if ((state & 0x2000) != 0)
		{
			ridingLvl = os.unmarshal_sbyte();
			idRiding = os.unmarshal_int();
			ridingType = os.unmarshal_sbyte();
		}
		if ((state & 0x8000) != 0)
		{
			bindType = os.unmarshal_sbyte();
			idBuddy = os.unmarshal_long();
			buddyPos = os.unmarshal_sbyte();
		}
		if ((state & 0x200000) != 0)
		{
			show_title = os.unmarshal_int();
		}
		if ((state & 0x4000) != 0)
		{
			followingId = os.unmarshal_uint();
		}
		if ((state & 0x400000) != 0)
		{
			idSpouse = os.unmarshal_long();
		}
		if ((state & 0x100000000L) != 0)
		{
			idDoctorPlayer = os.unmarshal_long();
		}
		if ((state & 0x8000000000L) != 0)
		{
			tidPathMove = os.unmarshal_uint();
			pathMoveSeg = os.unmarshal_sbyte();
		}
		if ((state & 0x1000000) != 0)
		{
			wingId = os.unmarshal_int();
		}
		if ((state & 0x20) != 0)
		{
			horcruxId = os.unmarshal_uint();
		}
		if ((state & 0x8000000) != 0)
		{
			homeServerId = os.unmarshal_int();
		}
		if ((state & 0x2000000000L) != 0)
		{
			idHook = os.unmarshal_int();
		}
		if ((state & 0x2000000000000000L) != 0)
		{
			vipLv = os.unmarshal_byte();
		}
		if ((state & 0x4000000000000000L) != 0)
		{
			shield = os.unmarshal_int();
		}
		if ((state & 0x4000000000L) != 0)
		{
			servantId = os.unmarshal_uint();
		}
		if ((state & 0x100) != 0)
		{
			idDuelTarget = os.unmarshal_long();
		}
	}
}
