using GNET.Common;
using UnityEngine;

public class UEGSS2CSelfInfo : UEGSCmd
{
	public long exp;

	public long cid;

	public Vector3 pos;

	public ushort crcE;

	public byte dir;

	public byte prof;

	public byte branch;

	public byte level;

	public byte pkLevel;

	public byte equipHideMask;

	public uint faction;

	public ushort skinId;

	public uint flowers;

	public byte help_sacrifice_time;

	public long spouseId;

	public byte marry_status;

	public float exp_enhance_ratio;

	public byte server_state;

	public int title_big_level;

	public int title_small_level;

	public PlayerInfoState infoState;

	public UEGSS2CSelfInfo()
		: base(3)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		exp = os.unmarshal_long();
		cid = os.unmarshal_long();
		pos.x = os.unmarshal_float();
		pos.y = os.unmarshal_float();
		pos.z = os.unmarshal_float();
		crcE = os.unmarshal_ushort();
		dir = os.unmarshal_byte();
		prof = os.unmarshal_byte();
		branch = os.unmarshal_byte();
		level = os.unmarshal_byte();
		pkLevel = os.unmarshal_byte();
		equipHideMask = os.unmarshal_byte();
		faction = os.unmarshal_uint();
		skinId = os.unmarshal_ushort();
		flowers = os.unmarshal_uint();
		help_sacrifice_time = os.unmarshal_byte();
		spouseId = os.unmarshal_long();
		marry_status = os.unmarshal_byte();
		exp_enhance_ratio = os.unmarshal_float();
		server_state = os.unmarshal_byte();
		title_big_level = os.unmarshal_int();
		title_small_level = os.unmarshal_int();
		infoState = new PlayerInfoState();
		infoState.UnMarshal(os);
	}
}
