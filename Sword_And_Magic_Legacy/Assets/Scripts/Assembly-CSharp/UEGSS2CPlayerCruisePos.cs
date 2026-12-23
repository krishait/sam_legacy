using GNET.Common;
using UnityEngine;

public class UEGSS2CPlayerCruisePos : UEGSCmd
{
	public long GroomId;

	public long BrideId;

	public bool FormGroom;

	public long StartTime;

	public byte stop_move;

	public Vector3 Pos;

	public int WeddingIndex;

	public UEGSS2CPlayerCruisePos()
		: base(186)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		GroomId = os.unmarshal_long();
		BrideId = os.unmarshal_long();
		FormGroom = os.unmarshal_boolean();
		StartTime = os.unmarshal_long();
		stop_move = os.unmarshal_byte();
		Pos.x = os.unmarshal_float();
		Pos.y = os.unmarshal_float();
		Pos.z = os.unmarshal_float();
		WeddingIndex = os.unmarshal_int();
	}
}
