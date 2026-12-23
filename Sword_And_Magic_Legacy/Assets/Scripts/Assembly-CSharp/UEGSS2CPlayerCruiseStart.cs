using GNET.Common;
using UnityEngine;

public class UEGSS2CPlayerCruiseStart : UEGSCmd
{
	public long GroomId;

	public long BrideId;

	public long StartTime;

	public Vector3 Pos;

	public int WeddingIndex;

	public UEGSS2CPlayerCruiseStart()
		: base(185)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		GroomId = os.unmarshal_long();
		BrideId = os.unmarshal_long();
		StartTime = os.unmarshal_long();
		Pos.x = os.unmarshal_float();
		Pos.y = os.unmarshal_float();
		Pos.z = os.unmarshal_float();
		WeddingIndex = os.unmarshal_int();
	}
}
