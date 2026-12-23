using GNET.Common;
using UnityEngine;

public class InfoPlayer
{
	public long cid;

	public Vector3 pos;

	public ushort equipCRC;

	public byte dir;

	public byte profession;

	public byte branch;

	public byte level;

	public byte pkLevel;

	public byte equipHideMask;

	public int power;

	public uint faction;

	public ushort skinId;

	public long spouseId;

	public byte marry_status;

	public int title_big_level;

	public int title_small_level;

	public PlayerInfoState infoState;

	public void UnMarshal(OctetsStreamLE os)
	{
		cid = os.unmarshal_long();
		pos.x = os.unmarshal_float();
		pos.y = os.unmarshal_float();
		pos.z = os.unmarshal_float();
		equipCRC = os.unmarshal_ushort();
		dir = os.unmarshal_byte();
		profession = os.unmarshal_byte();
		branch = os.unmarshal_byte();
		level = os.unmarshal_byte();
		pkLevel = os.unmarshal_byte();
		equipHideMask = os.unmarshal_byte();
		power = os.unmarshal_int();
		faction = os.unmarshal_uint();
		skinId = os.unmarshal_ushort();
		spouseId = os.unmarshal_long();
		marry_status = os.unmarshal_byte();
		title_big_level = os.unmarshal_int();
		title_small_level = os.unmarshal_int();
		infoState = new PlayerInfoState();
		infoState.UnMarshal(os);
	}
}
