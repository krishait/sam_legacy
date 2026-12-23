using GNET.Common;
using UnityEngine;

public class UEGSS2CPlayerRevive : UEGSCmd
{
	public enum REVIVETYPE
	{
		NORMAL = 0,
		CASH = 1
	}

	public long idPlayer;

	public int sReviveType;

	public Vector3 pos;

	public UEGSS2CPlayerRevive()
		: base(24)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		idPlayer = os.unmarshal_long();
		sReviveType = os.unmarshal_int();
		pos.x = os.unmarshal_float();
		pos.y = os.unmarshal_float();
		pos.z = os.unmarshal_float();
	}
}
