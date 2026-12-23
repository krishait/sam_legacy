using System.Text;
using GNET.Common;
using UnityEngine;

public class InfoNPC
{
	public long nid;

	public uint sourceTid;

	public uint tid;

	public Vector3 pos;

	public ushort seed;

	public byte dir;

	public byte level;

	public float strong_factor;

	public int stand_action;

	public uint faction;

	public byte incombat;

	public long portrait_roleId;

	public ulong state;

	public byte chQuality;

	public int[] clothes = new int[3];

	public string name;

	public ushort idChanged;

	public long idSummonedMaster;

	public long idSummonedTeam;

	public long idSummonedLeague;

	public uint tidSummonPack;

	public bool isAggressive;

	public long attributionPlayer;

	public long attributionTeam;

	public int moveTid;

	public int moveTime;

	public uint affixMask;

	public int extraState;

	public uint shield;

	public void UnMarshal(OctetsStreamLE os)
	{
		nid = os.unmarshal_long();
		sourceTid = os.unmarshal_uint();
		tid = os.unmarshal_uint();
		pos.x = os.unmarshal_float();
		pos.y = os.unmarshal_float();
		pos.z = os.unmarshal_float();
		seed = os.unmarshal_ushort();
		dir = os.unmarshal_byte();
		level = os.unmarshal_byte();
		strong_factor = os.unmarshal_float();
		stand_action = os.unmarshal_int();
		faction = os.unmarshal_uint();
		incombat = os.unmarshal_byte();
		portrait_roleId = os.unmarshal_long();
		state = os.unmarshal_ulong();
		if ((state & 0x80000000000L) != 0)
		{
			byte b = os.unmarshal_byte();
			byte[] array = new byte[b];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = os.unmarshal_byte();
			}
			name = Encoding.Unicode.GetString(array).TrimEnd(default(char));
		}
		if ((state & 2) != 0)
		{
			idChanged = os.unmarshal_ushort();
		}
		if ((state & 0x10000000000L) != 0)
		{
			idSummonedMaster = os.unmarshal_long();
			idSummonedTeam = os.unmarshal_long();
			idSummonedLeague = os.unmarshal_long();
			tidSummonPack = os.unmarshal_uint();
		}
		isAggressive = (((state & 0x1000000000L) != 0) ? true : false);
		if ((state & 0x20000000000L) != 0)
		{
			attributionPlayer = os.unmarshal_long();
			attributionTeam = os.unmarshal_long();
		}
		if ((state & 0x1000000000000L) != 0)
		{
			moveTid = os.unmarshal_int();
			moveTime = os.unmarshal_int();
		}
		if ((state & 0x2000000000000L) != 0)
		{
			affixMask = os.unmarshal_uint();
		}
		if ((state & 0x4000000000000000L) != 0)
		{
			shield = os.unmarshal_uint();
		}
	}
}
