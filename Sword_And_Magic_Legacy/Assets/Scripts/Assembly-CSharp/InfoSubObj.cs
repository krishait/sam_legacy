using GNET.Common;
using UnityEngine;

public class InfoSubObj
{
	public const byte EM_WEAPON = 1;

	public const byte EM_CIRCLE = 2;

	public const byte EM_HITBACK = 4;

	public const byte EM_SPECSIZE = 8;

	public long sid;

	public uint tid;

	public Vector3 pos;

	public float height;

	public byte dir;

	public ushort dirY;

	public float speed;

	public long owner_id;

	public long target_id;

	public float cur_move_distance;

	public float cur_delay_time;

	public byte extend_mask;

	public uint weapon_tid;

	public int weapon_mid;

	public byte reinforce_level;

	public Vector3 center;

	public float angle_speed;

	public uint hit_back_tid;

	public float custom_scale;

	public void UnMarshal(OctetsStreamLE os)
	{
		sid = os.unmarshal_long();
		tid = os.unmarshal_uint();
		pos.x = os.unmarshal_float();
		pos.y = os.unmarshal_float();
		pos.z = os.unmarshal_float();
		height = os.unmarshal_float();
		dir = os.unmarshal_byte();
		dirY = 0;
		speed = os.unmarshal_float();
		owner_id = os.unmarshal_long();
		target_id = os.unmarshal_long();
		cur_move_distance = os.unmarshal_float();
		cur_delay_time = os.unmarshal_int() * 20;
		extend_mask = os.unmarshal_byte();
		if ((extend_mask & 1) > 0)
		{
			weapon_tid = os.unmarshal_uint();
			weapon_mid = os.unmarshal_int();
			reinforce_level = os.unmarshal_byte();
		}
		if ((extend_mask & 2) > 0)
		{
			center.x = os.unmarshal_float();
			center.y = os.unmarshal_float();
			center.z = os.unmarshal_float();
			angle_speed = os.unmarshal_float();
		}
		if ((extend_mask & 4) > 0)
		{
			hit_back_tid = os.unmarshal_uint();
		}
		if ((extend_mask & 8) > 0)
		{
			custom_scale = os.unmarshal_float();
		}
	}
}
