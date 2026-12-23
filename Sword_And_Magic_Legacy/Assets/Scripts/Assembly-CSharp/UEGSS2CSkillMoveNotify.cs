using GNET.Common;
using UnityEngine;

public class UEGSS2CSkillMoveNotify : UEGSCmd
{
	public long who;

	public short duration;

	public byte type;

	public Vector3 pos;

	public float height;

	public UEGSS2CSkillMoveNotify()
		: base(47)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		who = os.unmarshal_long();
		duration = os.unmarshal_short();
		type = os.unmarshal_byte();
		pos.x = os.unmarshal_float();
		pos.y = os.unmarshal_float();
		pos.z = os.unmarshal_float();
		height = os.unmarshal_float();
	}
}
