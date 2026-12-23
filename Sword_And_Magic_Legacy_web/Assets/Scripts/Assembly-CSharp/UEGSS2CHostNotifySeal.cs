using GNET.Common;
using UnityEngine;

public class UEGSS2CHostNotifySeal : UEGSCmd
{
	public Vector3 pos;

	public ulong hostStateFlag;

	public UEGSS2CHostNotifySeal()
		: base(58)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		pos = default(Vector3);
		pos.x = os.unmarshal_float();
		pos.y = os.unmarshal_float();
		pos.z = os.unmarshal_float();
		hostStateFlag = os.unmarshal_ulong();
	}
}
