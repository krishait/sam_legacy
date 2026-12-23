using GNET.Common;
using UnityEngine;

public class UEGSS2CCameraCtrlStart : UEGSCmd
{
	public long targetid;

	public Vector3 pos = default(Vector3);

	public int durationsec;

	public UEGSS2CCameraCtrlStart()
		: base(158)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		targetid = os.unmarshal_long();
		pos.x = os.unmarshal_float();
		pos.y = os.unmarshal_float();
		pos.z = os.unmarshal_float();
		durationsec = os.unmarshal_int();
	}
}
