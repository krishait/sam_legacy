using GNET.Common;
using UnityEngine;

public class UEGSS2CObjPerformSkill : UEGSCmd
{
	public long who;

	public ushort skill;

	public byte level;

	public byte stage;

	public ushort perform_time;

	public bool castByServer;

	public byte extra_flag;

	public long target;

	public Vector3 self_pos;

	public byte self_pos_change;

	public ushort face_dir;

	public byte has_facedir;

	public byte cycle_count;

	public byte has_cycle;

	public ushort charge_time;

	public ushort charge_time_max;

	public Vector3 perform_pos;

	public byte has_performpos;

	public float[] actParam = new float[8];

	public UEGSS2CObjPerformSkill()
		: base(42)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		who = os.unmarshal_long();
		skill = os.unmarshal_ushort();
		level = os.unmarshal_byte();
		stage = os.unmarshal_byte();
		perform_time = os.unmarshal_ushort();
		castByServer = os.unmarshal_byte() != 0;
		extra_flag = os.unmarshal_byte();
		target = os.unmarshal_long();
		if ((extra_flag & 2) != 0)
		{
			self_pos.x = os.unmarshal_float();
			self_pos.y = os.unmarshal_float();
			self_pos.z = os.unmarshal_float();
			self_pos_change = 1;
		}
		if ((extra_flag & 4) != 0)
		{
			face_dir = os.unmarshal_ushort();
			has_facedir = 1;
		}
		if ((extra_flag & 8) != 0)
		{
			cycle_count = os.unmarshal_byte();
			has_cycle = 1;
		}
		if ((extra_flag & 0x10) != 0)
		{
			charge_time = os.unmarshal_ushort();
			charge_time_max = os.unmarshal_ushort();
		}
		if ((extra_flag & 0x20) != 0)
		{
			perform_pos.x = os.unmarshal_float();
			perform_pos.y = os.unmarshal_float();
			perform_pos.z = os.unmarshal_float();
			has_performpos = 1;
		}
		for (int i = 0; i < actParam.Length; i++)
		{
			actParam[i] = os.unmarshal_float();
		}
	}
}
