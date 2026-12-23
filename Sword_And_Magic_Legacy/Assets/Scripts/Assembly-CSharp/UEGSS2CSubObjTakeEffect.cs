using GNET.Common;
using UnityEngine;

public class UEGSS2CSubObjTakeEffect : UEGSCmd
{
	public long idSubObj;

	public ushort idPerform;

	public ushort performTimeMS;

	public Vector3 pos;

	public long idTarget;

	public UEGSS2CSubObjTakeEffect()
		: base(49)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		idSubObj = os.unmarshal_long();
		idPerform = os.unmarshal_ushort();
		performTimeMS = os.unmarshal_ushort();
		pos.x = os.unmarshal_float();
		pos.y = os.unmarshal_float();
		pos.z = os.unmarshal_float();
		idTarget = os.unmarshal_long();
	}
}
