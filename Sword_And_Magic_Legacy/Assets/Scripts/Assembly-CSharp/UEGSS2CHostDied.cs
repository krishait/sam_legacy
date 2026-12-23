using GNET.Common;
using UnityEngine;

public class UEGSS2CHostDied : UEGSCmd
{
	public long idKiller;

	public Vector3 pos;

	public bool autoRevive;

	public UEGSS2CHostDied()
		: base(23)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		idKiller = os.unmarshal_long();
		pos.x = os.unmarshal_float();
		pos.y = os.unmarshal_float();
		pos.z = os.unmarshal_float();
		autoRevive = os.unmarshal_boolean();
	}
}
